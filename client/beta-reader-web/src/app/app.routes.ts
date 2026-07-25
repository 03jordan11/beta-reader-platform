import { Routes } from '@angular/router';

import { BookCatalogComponent } from './features/catalog/book-catalog.component';
import { LoginComponent } from './features/account/login.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'books' },
  { path: 'books', component: BookCatalogComponent, title: 'Book catalog | Beta Reader' },
  { path: 'login', component: LoginComponent, title: 'Log in | Beta Reader' },
  { path: '**', redirectTo: 'books' }
];
