import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatChipsModule } from '@angular/material/chips';

@Component({
  selector: 'app-logs',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatTableModule,
    MatPaginatorModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatChipsModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <div>
          <h1>Entry/Exit Logs</h1>
          <p>View and filter all entry and exit records</p>
        </div>
        <button mat-raised-button color="primary">
          <mat-icon>download</mat-icon>
          Export
        </button>
      </div>
      
      <!-- Filters -->
      <mat-card class="filter-card">
        <div class="filters">
          <mat-form-field appearance="outline">
            <mat-label>Search</mat-label>
            <input matInput placeholder="Search by name...">
            <mat-icon matPrefix>search</mat-icon>
          </mat-form-field>
          
          <mat-form-field appearance="outline">
            <mat-label>Type</mat-label>
            <mat-select>
              <mat-option value="">All</mat-option>
              <mat-option value="entry">Entry</mat-option>
              <mat-option value="exit">Exit</mat-option>
            </mat-select>
          </mat-form-field>
          
          <mat-form-field appearance="outline">
            <mat-label>Gate</mat-label>
            <mat-select>
              <mat-option value="">All Gates</mat-option>
              <mat-option value="main">Main Gate</mat-option>
              <mat-option value="gate2">Gate 2</mat-option>
            </mat-select>
          </mat-form-field>
          
          <button mat-stroked-button>
            <mat-icon>filter_list</mat-icon>
            Apply Filters
          </button>
        </div>
      </mat-card>
      
      <!-- Logs Table -->
      <mat-card class="table-card">
        <table mat-table [dataSource]="logs">
          <ng-container matColumnDef="type">
            <th mat-header-cell *matHeaderCellDef>Type</th>
            <td mat-cell *matCellDef="let log">
              <mat-chip [class]="log.type.toLowerCase()">
                <mat-icon>{{ log.type === 'Entry' ? 'login' : 'logout' }}</mat-icon>
                {{ log.type }}
              </mat-chip>
            </td>
          </ng-container>
          
          <ng-container matColumnDef="resident">
            <th mat-header-cell *matHeaderCellDef>Resident</th>
            <td mat-cell *matCellDef="let log">
              <div class="resident-cell">
                <div class="avatar">{{ log.initials }}</div>
                <div>
                  <strong>{{ log.resident }}</strong>
                  <small>{{ log.unit }}</small>
                </div>
              </div>
            </td>
          </ng-container>
          
          <ng-container matColumnDef="gate">
            <th mat-header-cell *matHeaderCellDef>Gate</th>
            <td mat-cell *matCellDef="let log">{{ log.gate }}</td>
          </ng-container>
          
          <ng-container matColumnDef="method">
            <th mat-header-cell *matHeaderCellDef>Method</th>
            <td mat-cell *matCellDef="let log">
              <mat-chip class="method-chip">{{ log.method }}</mat-chip>
            </td>
          </ng-container>
          
          <ng-container matColumnDef="timestamp">
            <th mat-header-cell *matHeaderCellDef>Date & Time</th>
            <td mat-cell *matCellDef="let log">{{ log.timestamp }}</td>
          </ng-container>
          
          <tr mat-header-row *matHeaderRowDef="columns"></tr>
          <tr mat-row *matRowDef="let row; columns: columns;"></tr>
        </table>
        
        <mat-paginator [length]="100" [pageSize]="10" [pageSizeOptions]="[5, 10, 25, 50]" showFirstLastButtons></mat-paginator>
      </mat-card>
    </div>
  `,
  styles: [`
    .page-container { max-width: 1400px; margin: 0 auto; }
    .page-header {
      display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 1.5rem;
      h1 { margin: 0; background: var(--primary-gradient); -webkit-background-clip: text; -webkit-text-fill-color: transparent; }
      p { margin: 0; color: var(--text-secondary); }
      button { background: var(--primary-gradient); }
    }
    .filter-card { border-radius: var(--border-radius-lg); margin-bottom: 1.5rem; padding: 1rem; }
    .filters { display: flex; gap: 1rem; align-items: flex-start; flex-wrap: wrap;
      mat-form-field { flex: 1; min-width: 180px; }
    }
    .table-card { border-radius: var(--border-radius-lg); overflow: hidden; }
    table { width: 100%; }
    .resident-cell { display: flex; align-items: center; gap: 0.75rem;
      .avatar { width: 36px; height: 36px; border-radius: 8px; background: var(--primary-gradient); color: white; display: flex; align-items: center; justify-content: center; font-weight: 600; font-size: 0.75rem; }
      small { display: block; color: var(--text-muted); font-size: 0.75rem; }
    }
    mat-chip {
      &.entry { background: rgba(72, 187, 120, 0.2) !important; color: var(--success-color) !important; }
      &.exit { background: rgba(237, 137, 54, 0.2) !important; color: var(--warning-color) !important; }
      &.method-chip { background: rgba(102, 126, 234, 0.1) !important; color: var(--primary-color) !important; font-size: 0.7rem; }
    }
    @media (max-width: 768px) {
      .page-header { flex-direction: column; gap: 1rem; }
    }
  `]
})
export class LogsComponent {
  columns = ['type', 'resident', 'gate', 'method', 'timestamp'];
  logs = [
    { type: 'Entry', resident: 'Rahul Sharma', initials: 'RS', unit: 'A-101', gate: 'Main Gate', method: 'QR Code', timestamp: 'Today, 9:30 AM' },
    { type: 'Exit', resident: 'Priya Patel', initials: 'PP', unit: 'B-205', gate: 'Gate 2', method: 'Manual', timestamp: 'Today, 9:15 AM' },
    { type: 'Entry', resident: 'Amit Kumar', initials: 'AK', unit: 'C-302', gate: 'Main Gate', method: 'RFID', timestamp: 'Today, 8:45 AM' },
    { type: 'Exit', resident: 'Sneha Gupta', initials: 'SG', unit: 'A-203', gate: 'Main Gate', method: 'QR Code', timestamp: 'Today, 8:30 AM' },
    { type: 'Entry', resident: 'Vikram Singh', initials: 'VS', unit: 'D-101', gate: 'Gate 2', method: 'Manual', timestamp: 'Today, 8:00 AM' }
  ];
}
