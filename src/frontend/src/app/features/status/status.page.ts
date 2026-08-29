import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { finalize } from 'rxjs';
import { StatusService, StatusSnapshot } from './status.service';

@Component({
  selector: 'app-status-page',
  imports: [DatePipe],
  template: `
    <section class="page">
      <div class="heading">
        <div><p class="eyebrow">Live service health</p><h1>System status</h1><p class="lede">Current availability of the Strata CRM application services.</p></div>
        <button class="button secondary" type="button" [disabled]="loading()" (click)="refresh()">{{ loading() ? 'Checking…' : 'Refresh status' }}</button>
      </div>

      @if (snapshot(); as status) {
        <div class="summary" [class.degraded]="status.overall === 'degraded'" role="status">
          <span class="pulse" aria-hidden="true"></span>
          <div><strong>{{ status.overall === 'operational' ? 'All systems operational' : 'Service interruption detected' }}</strong><small>Last checked {{ status.checkedAt | date:'medium' }}</small></div>
        </div>
        <div class="services" aria-label="Service health checks">
          @for (service of status.services; track service.name) {
            <article class="card service">
              <div><h2>{{ service.name }}</h2><p>{{ service.detail }}</p></div>
              <span class="badge" [class]="service.state">{{ service.state }}</span>
            </article>
          }
        </div>
      } @else {
        <div class="card loading" role="status">Checking application services…</div>
      }
    </section>
  `,
  styles: `
    .heading { display: flex; align-items: end; justify-content: space-between; gap: 2rem; }
    .heading .button { flex: 0 0 auto; }
    .summary { display: flex; align-items: center; gap: 1rem; margin: 3rem 0 1rem; padding: 1.25rem; border: 1px solid #a7d8c4; border-radius: 1rem; background: var(--accent-soft); color: var(--accent-dark); }
    .summary.degraded { border-color: #f1cc93; background: #fff8e8; color: var(--warning); }
    .pulse { width: .75rem; height: .75rem; border-radius: 50%; background: currentColor; box-shadow: 0 0 0 .35rem color-mix(in srgb, currentColor 16%, transparent); }
    .summary strong, .summary small { display: block; }
    .summary small { margin-top: .2rem; opacity: .8; }
    .services { display: grid; grid-template-columns: repeat(2, 1fr); gap: 1rem; }
    .service { display: flex; align-items: start; justify-content: space-between; gap: 1rem; padding: 1.4rem; }
    .service h2 { font-size: 1rem; }
    .service p { margin: 0; color: var(--muted); font-size: .9rem; line-height: 1.5; }
    .badge { padding: .3rem .55rem; border-radius: 1rem; background: var(--accent-soft); color: var(--accent-dark); font-size: .7rem; font-weight: 800; text-transform: capitalize; }
    .badge.degraded { background: #fff8e8; color: var(--warning); }
    .badge.unavailable { background: var(--danger-soft); color: var(--danger); }
    .loading { margin-top: 3rem; padding: 2rem; color: var(--muted); }
    @media (max-width: 42rem) { .heading { align-items: start; flex-direction: column; } .services { grid-template-columns: 1fr; } }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StatusPage {
  private readonly statusService = inject(StatusService);
  protected readonly snapshot = signal<StatusSnapshot | null>(null);
  protected readonly loading = signal(false);

  constructor() { this.refresh(); }

  protected refresh(): void {
    this.loading.set(true);
    this.statusService.check().pipe(finalize(() => this.loading.set(false))).subscribe(result => this.snapshot.set(result));
  }
}
