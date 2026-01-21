import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatMenuModule } from '@angular/material/menu';

@Component({
  selector: 'app-residents',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatTableModule,
    MatPaginatorModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatMenuModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <div>
          <h1>Residents</h1>
          <p>Manage society residents and their profiles</p>
        </div>
        <button mat-raised-button color="primary">
          <mat-icon>person_add</mat-icon>
          Add Resident
        </button>
      </div>
      
      <mat-card class="content-card">
        <div class="table-container">
          <table mat-table [dataSource]="residents">
            <ng-container matColumnDef="name">
              <th mat-header-cell *matHeaderCellDef>Resident</th>
              <td mat-cell *matCellDef="let r">
                <div class="resident-cell">
                  <div class="avatar">{{ r.initials }}</div>
                  <div>
                    <strong>{{ r.name }}</strong>
                    <small>{{ r.email }}</small>
                  </div>
                </div>
              </td>
            </ng-container>
            
            <ng-container matColumnDef="unit">
              <th mat-header-cell *matHeaderCellDef>Unit</th>
              <td mat-cell *matCellDef="let r">{{ r.unit }}</td>
            </ng-container>
            
            <ng-container matColumnDef="type">
              <th mat-header-cell *matHeaderCellDef>Type</th>
              <td mat-cell *matCellDef="let r">
                <mat-chip [class]="r.type.toLowerCase()">{{ r.type }}</mat-chip>
              </td>
            </ng-container>
            
            <ng-container matColumnDef="status">
              <th mat-header-cell *matHeaderCellDef>Status</th>
              <td mat-cell *matCellDef="let r">
                <mat-chip [class]="r.status.toLowerCase()">{{ r.status }}</mat-chip>
              </td>
            </ng-container>
            
            <ng-container matColumnDef="actions">
              <th mat-header-cell *matHeaderCellDef>Actions</th>
              <td mat-cell *matCellDef="let r">
                <button mat-icon-button [matMenuTriggerFor]="menu">
                  <mat-icon>more_vert</mat-icon>
                </button>
                <mat-menu #menu="matMenu">
                  <button mat-menu-item><mat-icon>visibility</mat-icon> View</button>
                  <button mat-menu-item><mat-icon>edit</mat-icon> Edit</button>
                  <button mat-menu-item><mat-icon>delete</mat-icon> Delete</button>
                </mat-menu>
              </td>
            </ng-container>
            
            <tr mat-header-row *matHeaderRowDef="columns"></tr>
            <tr mat-row *matRowDef="let row; columns: columns;"></tr>
          </table>
        </div>
        
        <mat-paginator [length]="100" [pageSize]="10" [pageSizeOptions]="[5, 10, 25]"></mat-paginator>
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
    .content-card { border-radius: var(--border-radius-lg); }
    .table-container { overflow-x: auto; }
    table { width: 100%; }
    .resident-cell { display: flex; align-items: center; gap: 1rem;
      .avatar { width: 40px; height: 40px; border-radius: 10px; background: var(--primary-gradient); color: white; display: flex; align-items: center; justify-content: center; font-weight: 600; }
      small { display: block; color: var(--text-muted); font-size: 0.75rem; }
    }
    mat-chip {
      &.owner { background: rgba(102, 126, 234, 0.2) !important; color: var(--primary-color) !important; }
      &.tenant { background: rgba(237, 137, 54, 0.2) !important; color: var(--warning-color) !important; }
      &.approved { background: rgba(72, 187, 120, 0.2) !important; color: var(--success-color) !important; }
      &.pending { background: rgba(245, 101, 101, 0.2) !important; color: var(--danger-color) !important; }
    }
  `]
})
export class ResidentsComponent {
  columns = ['name', 'unit', 'type', 'status', 'actions'];
  residents = [
    { name: 'Rahul Sharma', initials: 'RS', email: 'rahul@email.com', unit: 'A-101', type: 'Owner', status: 'Approved' },
    { name: 'Priya Patel', initials: 'PP', email: 'priya@email.com', unit: 'B-205', type: 'Tenant', status: 'Approved' },
    { name: 'Amit Kumar', initials: 'AK', email: 'amit@email.com', unit: 'C-302', type: 'Owner', status: 'Pending' }
  ];
}
