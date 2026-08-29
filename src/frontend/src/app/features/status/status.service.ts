import { Injectable, inject } from '@angular/core';
import { catchError, forkJoin, map, Observable, of } from 'rxjs';
import {
  HealthReport,
  StrataCRMAPIService,
} from '../../core/api/generated/strata-api';

export interface ServiceHealth {
  name: string;
  state: 'healthy' | 'degraded' | 'unavailable';
  detail: string;
}

export interface StatusSnapshot {
  overall: 'operational' | 'degraded';
  checkedAt: Date;
  services: ServiceHealth[];
}

@Injectable({ providedIn: 'root' })
export class StatusService {
  private readonly api = inject(StrataCRMAPIService);

  check(): Observable<StatusSnapshot> {
    return forkJoin({
      api: this.readHealth(this.api.getLiveness(), 'API'),
      database: this.readHealth(this.api.getReadiness(), 'PostgreSQL'),
    }).pipe(
      map(results => {
        const services = [results.api, results.database];
        return {
          overall: services.every(service => service.state === 'healthy') ? 'operational' : 'degraded',
          checkedAt: new Date(),
          services,
        };
      }),
    );
  }

  private readHealth(request: Observable<HealthReport>, name: string): Observable<ServiceHealth> {
    return request.pipe(
      map(result => ({
        name,
        state: result.status.toLowerCase() === 'healthy' ? 'healthy' as const : 'degraded' as const,
        detail: result.checks[0]?.description ?? `${name} responded in ${result.duration}`,
      })),
      catchError(() => of({ name, state: 'unavailable' as const, detail: `${name} could not be reached.` })),
    );
  }
}
