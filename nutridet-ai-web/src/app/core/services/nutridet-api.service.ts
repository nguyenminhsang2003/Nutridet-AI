import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  DailyLedger,
  HealthInvoice,
  HealthInvoiceDetail,
  NutritionConfirmationRequest,
  NutritionExercise,
  PagedScanHistory,
  ScanHistoryFilter
} from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class NutriDetApiService {
  private readonly http = inject(HttpClient);
  private readonly apiV1 = `${environment.apiUrl}/v1`;

  uploadScan(file: File): Observable<HealthInvoice> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<HealthInvoice>(`${this.apiV1}/scan-image/upload`, formData);
  }

  confirmNutrition(
    scanImageId: number,
    request: NutritionConfirmationRequest
  ): Observable<HealthInvoice> {
    return this.http.post<HealthInvoice>(
      `${this.apiV1}/scan-image/${scanImageId}/nutrition-confirmation`,
      request
    );
  }

  getHealthInvoice(scanImageId: number): Observable<HealthInvoiceDetail> {
    return this.http.get<HealthInvoiceDetail>(
      `${this.apiV1}/invoke/get-invoke`,
      { params: new HttpParams().set('scanImageId', scanImageId) }
    );
  }

  getScanHistory(filter: ScanHistoryFilter): Observable<PagedScanHistory> {
    let params = new HttpParams()
      .set('page', filter.page)
      .set('pageSize', filter.pageSize);

    if (filter.startDate) params = params.set('startDate', filter.startDate);
    if (filter.endDate) params = params.set('endDate', filter.endDate);

    return this.http.get<PagedScanHistory>(`${this.apiV1}/invoke`, { params });
  }

  getDailyLedger(date: string): Observable<DailyLedger> {
    return this.http.get<DailyLedger>(`${this.apiV1}/ledger/daily`, {
      params: new HttpParams().set('date', date)
    });
  }

  updateExerciseCompletion(exercise: NutritionExercise): Observable<{ message: string }> {
    return this.http.patch<{ message: string }>(
      `${this.apiV1}/exercise/${exercise.id}/completion`,
      {}
    );
  }
}
