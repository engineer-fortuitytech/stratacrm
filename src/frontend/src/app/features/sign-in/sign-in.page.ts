import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-sign-in-page',
  imports: [RouterLink],
  template: `<section class="page"><p class="eyebrow">Secure access</p><h1>Sign in</h1><div class="card panel"><h2>Identity connection pending</h2><p>Phase 1 establishes the authentication state boundary. Microsoft Entra ID will be connected without changing feature components.</p><a class="button secondary" routerLink="/">Return to overview</a></div></section>`,
  styles: `.panel { max-width: 34rem; padding: 2rem; } .panel p { color: var(--muted); line-height: 1.6; }`,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SignInPage {}
