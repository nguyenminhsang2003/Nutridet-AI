import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ImageUrlService {
  private readonly apiOrigin = new URL(environment.apiUrl).origin;

  resolve(imageUrl: string | null): string | null {
    if (!imageUrl) return null;
    if (/^https?:\/\//i.test(imageUrl)) return imageUrl;
    return new URL(imageUrl, `${this.apiOrigin}/`).toString();
  }
}
