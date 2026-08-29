import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-dashboard-page',
  imports: [RouterLink],
  template: `
    <section class="page">
      <p class="eyebrow">Customer acquisition workspace</p>
      <h1>Build stronger B2B relationships.</h1>
      <p class="lede">A focused workspace for customer records, onboarding workflows, communications, and documents.</p>
      <div class="actions">
        <a class="button" routerLink="/customers">View customers</a>
        <a class="button secondary" routerLink="/status">Check system status</a>
      </div>

      <section class="feature-grid" aria-labelledby="workspace-heading">
        <h2 id="workspace-heading" class="sr-only">Workspace features</h2>
        <a class="card feature" routerLink="/customers"><span aria-hidden="true">01</span><h2>Customers</h2><p>Business profiles, contacts, addresses, and custom fields.</p></a>
        <a class="card feature" routerLink="/workflows"><span aria-hidden="true">02</span><h2>Workflows</h2><p>Trigger customer actions and orchestrate follow-up work.</p></a>
        <a class="card feature" routerLink="/templates"><span aria-hidden="true">03</span><h2>Templates</h2><p>Manage consistent HTML email communications.</p></a>
        <a class="card feature" routerLink="/documents"><span aria-hidden="true">04</span><h2>Documents</h2><p>Keep customer files organized in secure storage.</p></a>
      </section>
    </section>
  `,
  styles: `
    .page { position: relative; overflow: hidden; }
    .page::after { content: ''; position: absolute; z-index: -1; width: 24rem; height: 24rem; top: -10rem; right: -8rem; border-radius: 50%; background: radial-gradient(circle, #b9e6d4, transparent 68%); }
    .actions { display: flex; flex-wrap: wrap; gap: .75rem; margin-top: 2rem; }
    .feature-grid { display: grid; grid-template-columns: repeat(4, 1fr); gap: 1rem; margin-top: clamp(3rem, 8vw, 6rem); }
    .feature { min-height: 13rem; padding: 1.4rem; color: inherit; text-decoration: none; transition: transform .18s ease, box-shadow .18s ease; }
    .feature:hover { transform: translateY(-3px); box-shadow: var(--shadow); }
    .feature span { color: var(--accent); font-size: .75rem; font-weight: 800; }
    .feature h2 { margin: 2.5rem 0 .5rem; font-size: 1.2rem; }
    .feature p { margin: 0; color: var(--muted); line-height: 1.55; }
    @media (max-width: 54rem) { .feature-grid { grid-template-columns: repeat(2, 1fr); } }
    @media (max-width: 32rem) { .feature-grid { grid-template-columns: 1fr; } }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardPage {}
