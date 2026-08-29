import { TestBed } from '@angular/core/testing';
import { AuthSessionService } from './auth-session.service';

describe('AuthSessionService', () => {
  it('exposes explicit anonymous and authenticated UI states', () => {
    const service = TestBed.inject(AuthSessionService);
    expect(service.state().status).toBe('anonymous');

    service.setAuthenticated('Ada Lovelace', 'ada@example.com');
    expect(service.state().status).toBe('authenticated');
    expect(service.initials()).toBe('AL');

    service.signOut();
    expect(service.state().status).toBe('anonymous');
  });
});
