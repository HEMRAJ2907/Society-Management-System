import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

interface PendingApproval {
  id: string;
  name: string;
  email: string;
  phone: string;
  unit: string;
  building: string;
  type: string;
  requestDate: string;
}

@Component({
  selector: 'app-approvals',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatButtonModule, MatIconModule, MatChipsModule],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Pending Approvals</h1>
        <p>Review and approve resident registration requests</p>
      </div>
      
      <div class="approvals-grid">
        @for (item of pendingApprovals(); track item.id) {
          <mat-card class="approval-card animate-fadeIn">
            <div class="card-header">
              <div class="avatar">{{ getInitials(item.name) }}</div>
              <div class="info">
                <h3>{{ item.name }}</h3>
                <mat-chip>{{ item.type }}</mat-chip>
              </div>
            </div>
            
            <div class="card-body">
              <div class="detail"><mat-icon>email</mat-icon> {{ item.email }}</div>
              <div class="detail"><mat-icon>phone</mat-icon> {{ item.phone }}</div>
              <div class="detail"><mat-icon>home</mat-icon> {{ item.unit }}, {{ item.building }}</div>
              <div class="detail"><mat-icon>schedule</mat-icon> Requested: {{ item.requestDate }}</div>
            </div>
            
            <div class="card-actions">
              <button mat-raised-button color="primary" (click)="approve(item)">
                <mat-icon>check_circle</mat-icon> Approve
              </button>
              <button mat-stroked-button color="warn" (click)="reject(item)">
                <mat-icon>cancel</mat-icon> Reject
              </button>
            </div>
          </mat-card>
        }
        
        @if (pendingApprovals().length === 0) {
          <div class="empty-state">
            <mat-icon>check_circle_outline</mat-icon>
            <h3>All caught up!</h3>
            <p>No pending approvals at the moment.</p>
          </div>
        }
      </div>
    </div>
  `,
  styles: [`
    .page-container { max-width: 1200px; margin: 0 auto; }
    .page-header {
      margin-bottom: 1.5rem;
      h1 { margin: 0; background: var(--primary-gradient); -webkit-background-clip: text; -webkit-text-fill-color: transparent; }
      p { margin: 0; color: var(--text-secondary); }
    }
    .approvals-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(350px, 1fr)); gap: 1.5rem; }
    .approval-card {
      border-radius: var(--border-radius-lg); padding: 1.5rem;
      .card-header {
        display: flex; align-items: center; gap: 1rem; margin-bottom: 1rem;
        .avatar { width: 56px; height: 56px; border-radius: 14px; background: var(--primary-gradient); color: white; display: flex; align-items: center; justify-content: center; font-weight: 700; font-size: 1.25rem; }
        h3 { margin: 0 0 0.25rem; }
      }
      .card-body {
        margin-bottom: 1.5rem;
        .detail { display: flex; align-items: center; gap: 0.75rem; margin-bottom: 0.5rem; color: var(--text-secondary);
          mat-icon { font-size: 18px; width: 18px; height: 18px; color: var(--primary-color); }
        }
      }
      .card-actions { display: flex; gap: 1rem;
        button { flex: 1; }
      }
    }
    .empty-state { grid-column: 1 / -1; text-align: center; padding: 4rem 2rem; color: var(--text-muted);
      mat-icon { font-size: 64px; width: 64px; height: 64px; color: var(--success-color); }
      h3 { margin: 1rem 0 0.5rem; color: var(--text-primary); }
    }
  `]
})
export class ApprovalsComponent {
  private snackBar = inject(MatSnackBar);
  
  pendingApprovals = signal<PendingApproval[]>([
    { id: '1', name: 'John Doe', email: 'john@email.com', phone: '+91 98765 43210', unit: 'B-202', building: 'Tower B', type: 'Owner', requestDate: '2 days ago' },
    { id: '2', name: 'Alice Smith', email: 'alice@email.com', phone: '+91 87654 32109', unit: 'C-105', building: 'Tower C', type: 'Tenant', requestDate: '3 days ago' },
    { id: '3', name: 'Bob Johnson', email: 'bob@email.com', phone: '+91 76543 21098', unit: 'A-401', building: 'Tower A', type: 'Family Member', requestDate: '5 days ago' }
  ]);
  
  getInitials(name: string): string {
    return name.split(' ').map(n => n[0]).join('');
  }
  
  approve(item: PendingApproval): void {
    this.pendingApprovals.update((list: PendingApproval[]) => list.filter((i: PendingApproval) => i.id !== item.id));
  }
  
  reject(item: PendingApproval): void {
    this.pendingApprovals.update((list: PendingApproval[]) => list.filter((i: PendingApproval) => i.id !== item.id));
  }
}

