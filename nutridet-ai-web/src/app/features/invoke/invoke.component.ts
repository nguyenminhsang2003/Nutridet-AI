import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { NutriDetApiService } from '../../core/services/nutridet-api.service';
import { HealthInvoiceDetail, NutritionExercise } from '../../core/models/api.models';

@Component({
  selector: 'app-invoke',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './invoke.component.html',
  styleUrl: './invoke.component.css'
})
export class InvokeComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(NutriDetApiService);
  private readonly router = inject(Router);

  data: HealthInvoiceDetail | null = null;
  loading = false;
  error = '';

  ngOnInit(): void {
    const scanImageId = Number(this.route.snapshot.paramMap.get('id'));
    if (scanImageId > 0) this.getInvoke(scanImageId);
  }

  getInvoke(scanImageId: number): void {
    this.loading = true;
    this.error = '';
    this.api.getHealthInvoice(scanImageId).subscribe({
      next: (invoice) => {
        this.data = invoice;
        this.loading = false;
      },
      error: () => {
        this.error = 'Không thể tải hóa đơn sức khỏe.';
        this.loading = false;
      }
    });
  }

  changeIsDone(exercise: NutritionExercise): void {
    this.api.updateExerciseCompletion(exercise).subscribe({
      next: () => (exercise.isDone = !exercise.isDone),
      error: () => (this.error = 'Không thể cập nhật trạng thái bài tập.')
    });
  }

  goBack(): void {
    this.router.navigate(['/invoke-list']);
  }
}
