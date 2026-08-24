import { HttpErrorResponse } from '@angular/common/http';
import { ProblemDetails } from './models';

export function problemMessage(error: unknown, fallback: string): string {
  if (!(error instanceof HttpErrorResponse)) {
    return fallback;
  }

  if (error.status === 0) {
    return 'Nao foi possivel falar com a API. Ela esta rodando?';
  }

  const problem = error.error as ProblemDetails | string | null;

  if (problem && typeof problem === 'object') {
    return problem.detail ?? problem.title ?? fallback;
  }

  return fallback;
}
