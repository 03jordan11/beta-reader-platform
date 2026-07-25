import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { BookSummary } from './book.models';

@Injectable({ providedIn: 'root' })
export class BookApiService {
  private readonly http = inject(HttpClient);

  getCatalog(): Observable<BookSummary[]> {
    return this.http.get<BookSummary[]>('/api/books');
  }
}
