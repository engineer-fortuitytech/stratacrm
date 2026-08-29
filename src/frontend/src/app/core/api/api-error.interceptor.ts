import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AppErrorService } from '../errors/app-error.service';
import { ApiError, ApiProblemDetails } from './api-error';

export const apiErrorInterceptor: HttpInterceptorFn = (request, next) => {
  const errorService = inject(AppErrorService);
  const correlationId = crypto.randomUUID();
  const tracedRequest = request.clone({ setHeaders: { 'X-Correlation-ID': correlationId } });

  return next(tracedRequest).pipe(
    catchError((response: HttpErrorResponse) => {
      const problem = (response.error ?? {}) as ApiProblemDetails;
      const reference = response.headers.get('X-Correlation-ID') ?? problem.traceId ?? correlationId;
      const error = new ApiError(
        problem.detail ?? problem.title ?? friendlyMessage(response.status),
        response.status,
        reference,
        problem.errors,
      );
      errorService.report({ message: error.message, correlationId: error.correlationId });
      return throwError(() => error);
    }),
  );
};

function friendlyMessage(status: number): string {
  if (status === 0) return 'The service could not be reached. Check your connection and try again.';
  if (status === 401 || status === 403) return 'Your session is not authorized for this request.';
  if (status >= 500) return 'The service is temporarily unavailable. Please try again.';
  return 'The request could not be completed.';
}
