import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NutriDetApiService } from '../../core/services/nutridet-api.service';
import {
  HealthInvoice,
  NutritionData,
  NutritionConfirmationRequest
} from '../../core/models/api.models';

@Component({
  selector: 'app-scan',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './scan.component.html',
  styleUrl: './scan.component.css'
})
export class ScanComponent {
  private readonly router = inject(Router);
  private readonly api = inject(NutriDetApiService);

  imagePreview: string | ArrayBuffer | null = null;
  selectedFile: File | null = null;
  result: HealthInvoice | null = null;
  loading = false;
  confirmationLoading = false;
  error = '';
  confirmationError = '';
  confirmationDecision: 'confirm' | 'reject' = 'confirm';
  confirmationNutrition: NutritionData = this.emptyNutrition();

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) return;
    if (!file.type.startsWith('image/')) {
      this.error = 'Vui lòng chọn một file hình ảnh!';
      return;
    }

    this.error = '';
    this.result = null;
    this.selectedFile = file;
    const reader = new FileReader();
    reader.onload = () => (this.imagePreview = reader.result);
    reader.readAsDataURL(file);
  }

  save(): void {
    if (!this.selectedFile) {
      this.error = 'Chưa chọn ảnh!';
      return;
    }

    this.loading = true;
    this.error = '';
    this.api.uploadScan(this.selectedFile).subscribe({
      next: (invoice) => {
        this.result = invoice;
        this.confirmationNutrition = this.withNutritionDefaults(invoice.nutrition);
        this.loading = false;
      },
      error: (err: { status?: number; error?: { message?: string } }) => {
        this.loading = false;
        if (err.status === 401) {
          this.router.navigate(['/login']);
        } else {
          this.error = err.error?.message ?? 'Upload thất bại';
        }
      }
    });
  }

  submitConfirmation(): void {
    if (!this.result || this.result.status !== 'needs_confirmation') return;

    if (this.confirmationDecision === 'confirm' && !this.isConfirmationNutritionValid()) {
      this.confirmationError = 'Vui lòng nhập đủ năng lượng, đường và phần thực phẩm đã dùng.';
      return;
    }

    const request: NutritionConfirmationRequest = {
      decision: this.confirmationDecision,
      nutrition: this.confirmationDecision === 'confirm' ? this.confirmationNutrition : null
    };

    this.confirmationLoading = true;
    this.confirmationError = '';
    this.api.confirmNutrition(this.result.scanImageId, request).subscribe({
      next: (invoice) => {
        this.result = invoice;
        this.confirmationLoading = false;
      },
      error: (err: { error?: { message?: string } }) => {
        this.confirmationLoading = false;
        this.confirmationError = err.error?.message ?? 'Không thể xử lý xác nhận dinh dưỡng.';
      }
    });
  }

  viewInvoke(): void {
    if (this.result?.scanImageId) {
      this.router.navigate(['/invoke', this.result.scanImageId]);
    }
  }

  private emptyNutrition(): NutritionData {
    return {
      energyKcal: null,
      carbohydrateG: null,
      sugarG: null,
      proteinG: null,
      fatG: null,
      saturatedFatG: null,
      fiberG: null,
      sodiumMg: null,
      cholesterolMg: null,
      basis: 'unknown',
      basisUnit: 'unknown',
      servingSizeG: null,
      servingSizeMl: null,
      servingsPerContainer: null,
      netWeightG: null,
      netVolumeMl: null,
      consumedAmountG: null,
      consumedAmountMl: null,
      consumedServings: null,
      sourceBasis: 'unknown',
      sourceBasisUnit: 'unknown',
      consumedBasis: 'unknown',
      portionMultiplier: 1
    };
  }

  setConfirmationBasis(basis: string): void {
    if (basis !== 'wholePack' && basis !== 'perServing' && basis !== 'per100') {
      return;
    }

    this.confirmationNutrition.basis = basis;
    this.confirmationNutrition.consumedBasis = 'unknown';
    this.confirmationNutrition.consumedAmountG = null;
    this.confirmationNutrition.consumedAmountMl = null;
    this.confirmationNutrition.consumedServings = null;
  }

  setConfirmationBasisUnit(unit: string): void {
    if (unit !== 'g' && unit !== 'ml') {
      return;
    }

    this.confirmationNutrition.basisUnit = unit;
    this.confirmationNutrition.consumedAmountG = null;
    this.confirmationNutrition.consumedAmountMl = null;
  }

  private withNutritionDefaults(nutrition: NutritionData | null): NutritionData {
    return { ...this.emptyNutrition(), ...(nutrition ?? {}) };
  }

  private isConfirmationNutritionValid(): boolean {
    const nutrition = this.confirmationNutrition;
    if (nutrition.energyKcal == null || nutrition.sugarG == null) return false;
    if (nutrition.basis === 'unknown') return false;
    const consumedBasis = nutrition.consumedBasis ?? nutrition.basis;
    if (nutrition.basis === 'per100' && !['per100', 'wholePack'].includes(consumedBasis)) return false;
    if (nutrition.basis === 'perServing' && !['perServing', 'wholePack'].includes(consumedBasis)) return false;
    if (nutrition.basis === 'wholePack' && consumedBasis !== 'wholePack') return false;
    if (consumedBasis === 'wholePack') {
      if (nutrition.basis === 'per100') {
        return nutrition.basisUnit === 'g'
          ? (nutrition.netWeightG ?? 0) > 0
          : nutrition.basisUnit === 'ml'
            ? (nutrition.netVolumeMl ?? 0) > 0
            : false;
      }
      if (nutrition.basis === 'perServing') return (nutrition.servingsPerContainer ?? 0) > 0;
      return true;
    }
    if (consumedBasis === 'per100') {
      return nutrition.basisUnit === 'g'
        ? (nutrition.consumedAmountG ?? 0) > 0
        : nutrition.basisUnit === 'ml'
          ? (nutrition.consumedAmountMl ?? 0) > 0
          : false;
    }
    if (consumedBasis === 'perServing') return (nutrition.consumedServings ?? 0) > 0;
    return false;
  }
}
