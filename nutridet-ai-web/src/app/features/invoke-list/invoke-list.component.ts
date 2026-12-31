import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NutriDetApiService } from '../../core/services/nutridet-api.service';
import { ImageUrlService } from '../../core/services/image-url.service';
import { ScanHistoryFilter, ScanHistoryItem } from '../../core/models/api.models';

export interface DisplayScanHistoryItem extends ScanHistoryItem {
  resolvedImageUrl: string | null;
}

@Component({
  selector: 'app-invoke-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './invoke-list.component.html',
  styleUrls: ['./invoke-list.component.css']
})
export class InvokeListComponent implements OnInit {
  private readonly api = inject(NutriDetApiService);
  private readonly imageUrl = inject(ImageUrlService);
  private readonly router = inject(Router);

  invokes: DisplayScanHistoryItem[] = [];
  loading = false;
  total = 0;
  totalPages = 0;
  filter: ScanHistoryFilter = { startDate: '', endDate: '', page: 1, pageSize: 10 };

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;
    this.api.getScanHistory(this.filter).subscribe({
      next: (response) => {
        const items = response.items ?? [];
        this.invokes = items.map((item) => ({
          ...item,
          resolvedImageUrl: this.imageUrl.resolve(item.imageUrl)
        }));
        this.total = response.totalItems ?? 0;
        this.totalPages = response.totalPages ?? 0;
        this.loading = false;
      },
      error: () => {
        this.invokes = [];
        this.total = 0;
        this.totalPages = 0;
        this.loading = false;
      }
    });
  }

  goDetail(id: number): void {
    this.router.navigate(['/invoke', id]);
  }

  search(): void {
    this.filter.page = 1;
    this.loadData();
  }

  nextPage(): void {
    if (this.totalPages > this.filter.page) {
      this.filter.page++;
      this.loadData();
    }
  }

  prevPage(): void {
    if (this.filter.page > 1) {
      this.filter.page--;
      this.loadData();
    }
  }

  getCompletion(item: DisplayScanHistoryItem): number {
    if (!item.exercises.length) return 0;
    const done = item.exercises.filter((exercise) => exercise.isDone).length;
    return Math.round((done / item.exercises.length) * 100);
  }
}
