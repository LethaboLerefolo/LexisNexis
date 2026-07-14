import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from '../../environments/environment';
import {
  ApiError,
  ContentItem,
  ContentItemFilter,
  CreateContentItemRequest,
  UpdateContentItemRequest
} from '../models/content-item.model';

/**
 * Typed HTTP client wrapper for the Content Items API.
 * Kept as a thin service so components stay focused on presentation/state,
 * and so the API surface is easy to mock in unit tests.
 */
@Injectable({ providedIn: 'root' })
export class ContentItemService {
  private readonly baseUrl = `${environment.apiBaseUrl}/content-items`;

  constructor(private readonly http: HttpClient) {}

  getAll(filter: ContentItemFilter): Observable<ContentItem[]> {
    let params = new HttpParams();
    if (filter.language) {
      params = params.set('language', filter.language);
    }
    if (filter.status) {
      params = params.set('status', filter.status);
    }

    return this.http
      .get<ContentItem[]>(this.baseUrl, { params })
      .pipe(catchError(this.handleError));
  }

  getById(id: string): Observable<ContentItem> {
    return this.http
      .get<ContentItem>(`${this.baseUrl}/${id}`)
      .pipe(catchError(this.handleError));
  }

  create(request: CreateContentItemRequest): Observable<ContentItem> {
    return this.http
      .post<ContentItem>(this.baseUrl, request)
      .pipe(catchError(this.handleError));
  }

  update(id: string, request: UpdateContentItemRequest): Observable<ContentItem> {
    return this.http
      .put<ContentItem>(`${this.baseUrl}/${id}`, request)
      .pipe(catchError(this.handleError));
  }

  delete(id: string): Observable<void> {
    return this.http
      .delete<void>(`${this.baseUrl}/${id}`)
      .pipe(catchError(this.handleError));
  }

  /** Normalizes HTTP errors into a friendly message the UI can display directly. */
  private handleError(error: HttpErrorResponse) {
    let message = 'Something went wrong. Please try again.';

    if (error.error instanceof ErrorEvent) {
      message = `Network error: ${error.error.message}`;
    } else if (error.error) {
      const apiError = error.error as ApiError;
      if (apiError?.message) {
        message = apiError.errors?.length
          ? `${apiError.message} ${apiError.errors.join(' ')}`
          : apiError.message;
      } else if (error.status === 0) {
        message = 'Could not reach the API. Is the backend running?';
      }
    }

    return throwError(() => new Error(message));
  }
}
