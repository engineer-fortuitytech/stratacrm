import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ApiClient } from './api-client.service';

describe('ApiClient', () => {
  let client: ApiClient;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    client = TestBed.inject(ApiClient);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('prefixes feature requests with the configured API version', () => {
    client.get<{ name: string }>('customers/42').subscribe(result => expect(result.name).toBe('Acme'));
    const request = http.expectOne('/api/v1/customers/42');
    expect(request.request.method).toBe('GET');
    request.flush({ name: 'Acme' });
  });

  it('supports platform endpoints outside the versioned API', () => {
    client.getPlatform('health/live').subscribe();
    http.expectOne('/health/live').flush({ status: 'Healthy' });
  });
});
