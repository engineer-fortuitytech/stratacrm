import { Injectable, signal } from '@angular/core';

export interface RuntimeConfig {
  apiBaseUrl: string;
  applicationName: string;
}

const DEFAULT_CONFIG: RuntimeConfig = {
  apiBaseUrl: '/api/v1',
  applicationName: 'Strata CRM',
};

@Injectable({ providedIn: 'root' })
export class RuntimeConfigService {
  private readonly value = signal<RuntimeConfig>(DEFAULT_CONFIG);
  readonly config = this.value.asReadonly();

  async load(): Promise<void> {
    try {
      const response = await fetch('/config/app-config.json', { cache: 'no-store' });
      if (!response.ok) return;
      const loaded = (await response.json()) as Partial<RuntimeConfig>;
      this.value.set({ ...DEFAULT_CONFIG, ...loaded });
    } catch {
      // Local development and tests can safely use the same-origin defaults.
    }
  }
}
