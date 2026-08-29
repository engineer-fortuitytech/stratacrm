import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-not-found-page',
  imports: [RouterLink],
  template: `<section class="page"><p class="eyebrow">404</p><h1>Page not found</h1><p class="lede">The page may have moved or the address may be incorrect.</p><a class="button" routerLink="/">Return to overview</a></section>`,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NotFoundPage {}
