import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatTableModule, MatButtonModule, MatIconModule, MatChipsModule],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>User Management</h1>
        <p>Manage system users and their roles</p>
      </div>
      
      <mat-card class="content-card">
        <table mat-table [dataSource]="users">
          <ng-container matColumnDef="user">
            <th mat-header-cell *matHeaderCellDef>User</th>
            <td mat-cell *matCellDef="let u">
              <div class="user-cell">
                <div class="avatar">{{ u.initials }}</div>
                <div><strong>{{ u.name }}</strong><small>{{ u.email }}</small></div>
              </div>
            </td>
          </ng-container>
          <ng-container matColumnDef="roles">
            <th mat-header-cell *matHeaderCellDef>Roles</th>
            <td mat-cell *matCellDef="let u">
              @for (role of u.roles; track role) {
                <mat-chip class="role-chip">{{ role }}</mat-chip>
              }
            </td>
          </ng-container>
          <ng-container matColumnDef="status">
            <th mat-header-cell *matHeaderCellDef>Status</th>
            <td mat-cell *matCellDef="let u">
              <mat-chip [class.active]="u.isActive">{{ u.isActive ? 'Active' : 'Inactive' }}</mat-chip>
            </td>
          </ng-container>
          <ng-container matColumnDef="actions">
            <th mat-header-cell *matHeaderCellDef>Actions</th>
            <td mat-cell *matCellDef="let u">
              <button mat-icon-button><mat-icon>edit</mat-icon></button>
              <button mat-icon-button><mat-icon>delete</mat-icon></button>
            </td>
          </ng-container>
          <tr mat-header-row *matHeaderRowDef="columns"></tr>
          <tr mat-row *matRowDef="let row; columns: columns;"></tr>
        </table>
      </mat-card>
    </div>
  `,
  styles: [`
    .page-container { max-width: 1200px; margin: 0 auto; }
    .page-header { margin-bottom: 1.5rem;
      h1 { margin: 0; background: var(--primary-gradient); -webkit-background-clip: text; -webkit-text-fill-color: transparent; }
      p { margin: 0; color: var(--text-secondary); }
    }
    .content-card { border-radius: var(--border-radius-lg); overflow: hidden; }
    table { width: 100%; }
    .user-cell { display: flex; align-items: center; gap: 1rem;
      .avatar { width: 40px; height: 40px; border-radius: 10px; background: var(--primary-gradient); color: white; display: flex; align-items: center; justify-content: center; font-weight: 600; }
      small { display: block; color: var(--text-muted); font-size: 0.75rem; }
    }
    .role-chip { margin-right: 0.5rem; background: rgba(102, 126, 234, 0.1) !important; color: var(--primary-color) !important; font-size: 0.75rem; }
    mat-chip.active { background: rgba(72, 187, 120, 0.2) !important; color: var(--success-color) !important; }
  `]
})
export class UsersComponent {
  columns = ['user', 'roles', 'status', 'actions'];
  users = [
    { name: 'Admin User', initials: 'AU', email: 'admin@society.com', roles: ['SuperAdmin'], isActive: true },
    { name: 'Society Admin', initials: 'SA', email: 'societyadmin@email.com', roles: ['Admin'], isActive: true },
    { name: 'Gate Guard', initials: 'GG', email: 'guard@email.com', roles: ['Guard'], isActive: true }
  ];
}
