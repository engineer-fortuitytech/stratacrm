import { Injectable, signal } from '@angular/core';

export interface AppErrorNotice {
  message: string;
  correlationId?: string;
}

@Injectable({ providedIn: 'root' })
export class AppErrorService {
  private readonly current = signal<AppErrorNotice | null>(null);
  readonly latest = this.current.asReadonly();

  report(error: AppErrorNotice): void { this.current.set(error); }
  clear(): void { this.current.set(null); }
}
