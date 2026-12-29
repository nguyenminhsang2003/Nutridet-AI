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
      cholesterolMg: null
    };
  }

  private withNutritionDefaults(nutrition: NutritionData | null): NutritionData {
    return { ...this.emptyNutrition(), ...(nutrition ?? {}) };
  }
}
