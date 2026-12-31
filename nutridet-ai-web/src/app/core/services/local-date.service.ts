import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class LocalDateService {
  private readonly timeZone = 'Asia/Ho_Chi_Minh';

  today(): string {
    const parts = new Intl.DateTimeFormat('en-CA', {
      timeZone: this.timeZone,
      year: 'numeric',
      month: '2-digit',
      day: '2-digit'
    }).formatToParts(new Date());

    const values = new Map(parts.map((part) => [part.type, part.value]));
    return `${values.get('year')}-${values.get('month')}-${values.get('day')}`;
  }
}
