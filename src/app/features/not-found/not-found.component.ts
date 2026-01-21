import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-not-found',
  standalone: true,
  imports: [CommonModule, RouterLink, MatButtonModule, MatIconModule],
  template: `
    <div class="not-found-container">
      <div class="content">
        <div class="error-code">404</div>
        <h1>Page Not Found</h1>
        <p>The page you're looking for doesn't exist.</p>
        <div class="actions">
          <a mat-raised-button color="primary" routerLink="/dashboard">
            <mat-icon>home</mat-icon>
            Go to Dashboard
          </a>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .not-found-container { min-height: 100vh; display: flex; align-items: center; justify-content: center; }
    .content { text-align: center; }
    .error-code { font-size: 6rem; font-weight: 800; background: var(--primary-gradient); -webkit-background-clip: text; -webkit-text-fill-color: transparent; }
    h1 { margin: 0 0 1rem; }
    p { color: var(--text-secondary); margin: 0 0 2rem; }
    .actions { display: flex; justify-content: center; }
  `]
})
export class NotFoundComponent {}
