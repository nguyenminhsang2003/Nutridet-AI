import { Injectable, inject } from '@angular/core';
import { Observable, shareReplay } from 'rxjs';
import { NutriDetApiService } from './nutridet-api.service';
import { Profile } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class ProfileService {
  private readonly api = inject(NutriDetApiService);
  readonly profile$: Observable<Profile> = this.api.getProfile().pipe(shareReplay({ bufferSize: 1, refCount: true }));
}
