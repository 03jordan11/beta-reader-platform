import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';

import { BookSummary } from '../../core/books/book.models';
import { BookApiService } from '../../core/books/book-api.service';

@Component({
  selector: 'app-book-catalog',
  template: `
    <section class="catalog-heading">
      <p class="eyebrow">Discover stories in progress</p>
      <h1>Beta reader catalog</h1>
      <p>Browse books currently looking for thoughtful early readers.</p>
    </section>

    @if (isLoading()) {
      <p class="status">Loading books…</p>
    } @else if (errorMessage()) {
      <p class="status error" role="alert">{{ errorMessage() }}</p>
    } @else if (books().length === 0) {
      <p class="status">No books are accepting readers yet.</p>
    } @else {
      <section class="book-grid" aria-label="Available books">
        @for (book of books(); track book.id) {
          <article class="book-card">
            <p class="genre">{{ book.genre ?? 'General fiction' }}</p>
            <h2>{{ book.title }}</h2>
            <p>{{ book.description }}</p>
            <span class="status-badge">{{ book.status }}</span>
          </article>
        }
      </section>
    }
  `,
  styles: `
    .catalog-heading { max-width: 42rem; }
    h1 { color: #0f172a; font-size: clamp(2rem, 5vw, 3rem); letter-spacing: -.04em; margin: .25rem 0 .5rem; }
    .catalog-heading > p:last-child, .book-card > p { color: #64748b; line-height: 1.6; }
    .eyebrow, .genre { color: #4f46e5; font-size: .8rem; font-weight: 700; letter-spacing: .08em; text-transform: uppercase; }
    .book-grid { display: grid; gap: 1rem; grid-template-columns: repeat(auto-fit, minmax(16rem, 1fr)); margin-top: 2rem; }
    .book-card { background: #fff; border: 1px solid #e2e8f0; border-radius: .75rem; display: flex; flex-direction: column; padding: 1.4rem; }
    .book-card h2 { color: #1e293b; margin: 0; }
    .genre { margin: 0 0 .65rem; }
    .status-badge { align-self: flex-start; background: #e0e7ff; border-radius: 999px; color: #3730a3; font-size: .8rem; font-weight: 700; margin-top: auto; padding: .35rem .65rem; }
    .status { color: #475569; margin-top: 2rem; }
    .error { color: #b91c1c; }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class BookCatalogComponent {
  private readonly bookApi = inject(BookApiService);

  readonly books = signal<BookSummary[]>([]);
  readonly isLoading = signal(true);
  readonly errorMessage = signal<string | null>(null);

  constructor() {
    this.bookApi.getCatalog().subscribe({
      next: (books) => {
        this.books.set(books);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('We could not load the catalog. Please try again.');
        this.isLoading.set(false);
      }
    });
  }
}
