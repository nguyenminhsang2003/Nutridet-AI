import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { NutriDetApiService } from '../../core/services/nutridet-api.service';
import { DailyLedger } from '../../core/models/api.models';

@Component({
  selector: 'app-ledger',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ledger.component.html',
  styleUrl: './ledger.component.css'
})
export class LedgerComponent implements OnInit {
  private readonly api = inject(NutriDetApiService);

  loading = false;
  ledger: DailyLedger | null = null;
  error = '';

  ngOnInit(): void {
    this.loadToday();
  }

  loadToday(): void {
    this.loading = true;
    this.error = '';
    const now = new Date();
    const date = [
      now.getFullYear(),
      String(now.getMonth() + 1).padStart(2, '0'),
      String(now.getDate()).padStart(2, '0')
    ].join('-');

    this.api.getDailyLedger(date).subscribe({
      next: (result) => {
        this.ledger = result;
        this.loading = false;
      },
      error: () => {
        this.error = 'Không thể tải sổ nợ sức khỏe.';
        this.loading = false;
      }
    });
  }
}
