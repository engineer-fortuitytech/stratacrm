import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({ imports: [App], providers: [provideRouter([])] }).compileComponents();
  });

  it('creates the accessible application shell', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const element = fixture.nativeElement as HTMLElement;

    expect(element.querySelector('.brand')?.textContent).toContain('Strata CRM');
    expect(element.querySelector('nav')?.getAttribute('aria-label')).toBe('Primary');
    expect(element.querySelector('.skip-link')?.getAttribute('href')).toBe('#main-content');
  });

  it('shows the anonymous session action by default', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    expect((fixture.nativeElement as HTMLElement).querySelector('.sign-in')?.textContent).toContain('Sign in');
  });
});
