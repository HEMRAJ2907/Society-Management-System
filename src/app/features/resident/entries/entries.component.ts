import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';

@Component({
  selector: 'app-entries',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatTableModule, MatPaginatorModule, MatIconModule, MatChipsModule],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>My Entry/Exit History</h1>
        <p>View your complete entry and exit logs</p>
      </div>
      
      <mat-card class="stats-card">
        <div class="stats-grid">
          <div class="stat"><mat-icon class="entry">login</mat-icon><span class="value">23</span><span class="label">Entries This Month</span></div>
          <div class="stat"><mat-icon class="exit">logout</mat-icon><span class="value">22</span><span class="label">Exits This Month</span></div>
          <div class="stat"><mat-icon class="inside">home</mat-icon><span class="value">Currently</span><span class="label">Inside Society</span></div>
        </div>
      </mat-card>
      
      <mat-card class="table-card">
        <table mat-table [dataSource]="entries">
          <ng-container matColumnDef="type">
            <th mat-header-cell *matHeaderCellDef>Type</th>
            <td mat-cell *matCellDef="let e">
              <mat-chip [class]="e.type.toLowerCase()">
                <mat-icon>{{ e.type === 'Entry' ? 'login' : 'logout' }}</mat-icon>
                {{ e.type }}
              </mat-chip>
            </td>
          </ng-container>
          <ng-container matColumnDef="gate">
            <th mat-header-cell *matHeaderCellDef>Gate</th>
            <td mat-cell *matCellDef="let e">{{ e.gate }}</td>
          </ng-container>
          <ng-container matColumnDef="method">
            <th mat-header-cell *matHeaderCellDef>Method</th>
            <td mat-cell *matCellDef="let e">{{ e.method }}</td>
          </ng-container>
          <ng-container matColumnDef="timestamp">
            <th mat-header-cell *matHeaderCellDef>Date & Time</th>
            <td mat-cell *matCellDef="let e">{{ e.timestamp }}</td>
          </ng-container>
          <tr mat-header-row *matHeaderRowDef="columns"></tr>
          <tr mat-row *matRowDef="let row; columns: columns;"></tr>
        </table>
        <mat-paginator [length]="100" [pageSize]="10" [pageSizeOptions]="[5, 10, 25]"></mat-paginator>
      </mat-card>
    </div>
  `,
  styles: [`
    .page-container { max-width: 1200px; margin: 0 auto; }
    .page-header { margin-bottom: 1.5rem;
      h1 { margin: 0; background: var(--primary-gradient); -webkit-background-clip: text; -webkit-text-fill-color: transparent; }
      p { margin: 0; color: var(--text-secondary); }
    }
    .stats-card { border-radius: var(--border-radius-lg); margin-bottom: 1.5rem; padding: 1.5rem; }
    .stats-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 1.5rem; }
    .stat { display: flex; flex-direction: column; align-items: center; text-align: center;
      mat-icon { font-size: 32px; width: 32px; height: 32px; margin-bottom: 0.5rem;
        &.entry { color: var(--success-color); }
        &.exit { color: var(--warning-color); }
        &.inside { color: var(--primary-color); }
      }
      .value { font-size: 1.75rem; font-weight: 700; color: var(--text-primary); }
      .label { font-size: 0.875rem; color: var(--text-secondary); }
    }
    .table-card { border-radius: var(--border-radius-lg); overflow: hidden; }
    table { width: 100%; }
    mat-chip {
      &.entry { background: rgba(72, 187, 120, 0.2) !important; color: var(--success-color) !important; }
      &.exit { background: rgba(237, 137, 54, 0.2) !important; color: var(--warning-color) !important; }
    }
  `]
})
export class EntriesComponent {
  columns = ['type', 'gate', 'method', 'timestamp'];
  entries = [
    { type: 'Entry', gate: 'Main Gate', method: 'QR Code', timestamp: 'Today, 9:30 AM' },
    { type: 'Exit', gate: 'Gate 2', method: 'QR Code', timestamp: 'Yesterday, 6:45 PM' },
    { type: 'Entry', gate: 'Main Gate', method: 'Manual', timestamp: 'Yesterday, 8:00 AM' },
    { type: 'Exit', gate: 'Main Gate', method: 'QR Code', timestamp: 'Jan 18, 2026, 7:30 PM' },
    { type: 'Entry', gate: 'Gate 2', method: 'QR Code', timestamp: 'Jan 18, 2026, 9:15 AM' }
  ];
}
