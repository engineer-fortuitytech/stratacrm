import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  selector: 'app-feature-placeholder',
  imports: [RouterLink],
  template: `
    <section class="page">
      <p class="eyebrow">Phase 1 foundation</p>
      <h1>{{ route.snapshot.data['feature'] }}</h1>
      <p class="lede">{{ route.snapshot.data['description'] }}</p>
      <div class="card panel">
        <span class="status">Foundation ready</span>
        <h2>{{ route.snapshot.data['next'] }}</h2>
        <p>The feature boundary is lazy-loaded and ready for its API-backed implementation.</p>
        <a class="button secondary" routerLink="/">Return to overview</a>
      </div>
    </section>
  `,
  styles: `
    .panel { max-width: 42rem; margin-top: 3rem; padding: clamp(1.5rem, 4vw, 2.5rem); }
    .status { display: inline-block; margin-bottom: 1.5rem; padding: .35rem .65rem; border-radius: 2rem; background: var(--accent-soft); color: var(--accent-dark); font-size: .75rem; font-weight: 800; }
    .panel p { color: var(--muted); line-height: 1.6; }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FeaturePlaceholderComponent {
  protected readonly route = inject(ActivatedRoute);
}
