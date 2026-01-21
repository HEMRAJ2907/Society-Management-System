import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

@Component({
  selector: 'app-check',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatSnackBarModule
  ],
  template: `
    <div class="check-container">
      <div class="page-header">
        <h1>Quick Check In/Out</h1>
        <p>Record your entry or exit from the society</p>
      </div>
      
      <!-- Current Status -->
      <mat-card class="status-card" [class.inside]="isInside()" [class.outside]="!isInside()">
        <div class="status-content">
          <div class="status-icon">
            <mat-icon>{{ isInside() ? 'home' : 'directions_walk' }}</mat-icon>
          </div>
          <div class="status-info">
            <span class="status-label">Current Status</span>
            <span class="status-value">{{ isInside() ? 'Inside Society' : 'Outside Society' }}</span>
          </div>
        </div>
      </mat-card>
      
      <!-- Check In/Out Buttons -->
      <div class="action-buttons">
        <mat-card class="action-card check-in" [class.disabled]="isInside()" (click)="!isInside() && checkIn()">
          <div class="action-icon">
            <mat-icon>login</mat-icon>
          </div>
          <h2>Check In</h2>
          <p>Record your entry into the society</p>
          @if (isInside()) {
            <span class="disabled-text">Already inside</span>
          }
        </mat-card>
        
        <mat-card class="action-card check-out" [class.disabled]="!isInside()" (click)="isInside() && checkOut()">
          <div class="action-icon">
            <mat-icon>logout</mat-icon>
          </div>
          <h2>Check Out</h2>
          <p>Record your exit from the society</p>
          @if (!isInside()) {
            <span class="disabled-text">Already outside</span>
          }
        </mat-card>
      </div>
      
      <!-- Additional Options -->
      <mat-card class="options-card">
        <mat-card-header>
          <mat-card-title>Additional Information</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <div class="form-grid">
            <mat-form-field appearance="outline">
              <mat-label>Gate</mat-label>
              <mat-select [(value)]="selectedGate">
                <mat-option value="main">Main Gate</mat-option>
                <mat-option value="gate2">Gate 2</mat-option>
                <mat-option value="gate3">Gate 3</mat-option>
              </mat-select>
            </mat-form-field>
            
            <mat-form-field appearance="outline">
              <mat-label>Vehicle (Optional)</mat-label>
              <mat-select [(value)]="selectedVehicle">
                <mat-option value="">None</mat-option>
                <mat-option value="MH12AB1234">MH 12 AB 1234 (Car)</mat-option>
                <mat-option value="MH12CD5678">MH 12 CD 5678 (Bike)</mat-option>
              </mat-select>
            </mat-form-field>
            
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Purpose / Notes (Optional)</mat-label>
              <textarea matInput [(ngModel)]="notes" rows="2"></textarea>
            </mat-form-field>
          </div>
        </mat-card-content>
      </mat-card>
      
      <!-- QR Code Section -->
      <mat-card class="qr-card">
        <mat-card-header>
          <mat-card-title>
            <mat-icon>qr_code_2</mat-icon>
            Quick QR Scan
          </mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <div class="qr-content">
            <div class="qr-placeholder">
              <mat-icon>qr_code_scanner</mat-icon>
              <p>Show this QR code at the gate for quick verification</p>
            </div>
            <button mat-raised-button color="primary" class="scan-btn">
              <mat-icon>qr_code_scanner</mat-icon>
              Generate My QR Code
            </button>
          </div>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .check-container { max-width: 800px; margin: 0 auto; }
    .page-header { text-align: center; margin-bottom: 2rem;
      h1 { margin: 0; background: var(--primary-gradient); -webkit-background-clip: text; -webkit-text-fill-color: transparent; font-size: 2rem; }
      p { margin: 0.5rem 0 0; color: var(--text-secondary); }
    }
    
    .status-card { border-radius: var(--border-radius-xl); padding: 1.5rem; margin-bottom: 2rem; transition: all var(--transition-normal);
      &.inside { background: linear-gradient(135deg, rgba(72, 187, 120, 0.2), rgba(56, 161, 105, 0.1)); border: 2px solid var(--success-color);
        .status-icon { background: var(--success-color); }
      }
      &.outside { background: linear-gradient(135deg, rgba(160, 174, 192, 0.2), rgba(113, 128, 150, 0.1)); border: 2px solid var(--text-muted);
        .status-icon { background: var(--text-muted); }
      }
      .status-content { display: flex; align-items: center; justify-content: center; gap: 1.5rem; }
      .status-icon { width: 64px; height: 64px; border-radius: 50%; display: flex; align-items: center; justify-content: center;
        mat-icon { color: white; font-size: 32px; width: 32px; height: 32px; }
      }
      .status-info { text-align: left;
        .status-label { display: block; font-size: 0.875rem; color: var(--text-secondary); text-transform: uppercase; letter-spacing: 1px; }
        .status-value { font-size: 1.5rem; font-weight: 700; color: var(--text-primary); }
      }
    }
    
    .action-buttons { display: grid; grid-template-columns: 1fr 1fr; gap: 1.5rem; margin-bottom: 2rem; }
    .action-card { padding: 2rem; text-align: center; cursor: pointer; border-radius: var(--border-radius-xl); transition: all var(--transition-normal);
      &:hover:not(.disabled) { transform: translateY(-4px); box-shadow: var(--shadow-lg); }
      .action-icon { width: 80px; height: 80px; border-radius: 50%; margin: 0 auto 1rem; display: flex; align-items: center; justify-content: center;
        mat-icon { font-size: 40px; width: 40px; height: 40px; color: white; }
      }
      h2 { margin: 0 0 0.5rem; }
      p { margin: 0; color: var(--text-secondary); }
      &.check-in .action-icon { background: linear-gradient(135deg, #48bb78, #38a169); }
      &.check-out .action-icon { background: linear-gradient(135deg, #ed8936, #dd6b20); }
      &.disabled { opacity: 0.5; cursor: not-allowed;
        .disabled-text { display: block; margin-top: 0.5rem; font-size: 0.75rem; color: var(--text-muted); }
      }
    }
    
    .options-card, .qr-card { border-radius: var(--border-radius-lg); margin-bottom: 1.5rem; }
    .form-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem;
      .full-width { grid-column: 1 / -1; }
    }
    
    .qr-card mat-card-title { display: flex; align-items: center; gap: 0.5rem; }
    .qr-content { text-align: center; }
    .qr-placeholder { padding: 2rem; background: var(--bg-secondary); border-radius: var(--border-radius-lg); margin-bottom: 1rem;
      mat-icon { font-size: 64px; width: 64px; height: 64px; color: var(--text-muted); }
      p { margin: 1rem 0 0; color: var(--text-secondary); }
    }
    .scan-btn { background: var(--primary-gradient); }
    
    @media (max-width: 600px) {
      .action-buttons { grid-template-columns: 1fr; }
      .form-grid { grid-template-columns: 1fr; }
    }
  `]
})
export class CheckComponent {
  private snackBar = inject(MatSnackBar);
  
  isInside = signal(true);
  selectedGate = 'main';
  selectedVehicle = '';
  notes = '';
  
  checkIn(): void {
    this.isInside.set(true);
    this.snackBar.open('Checked in successfully!', 'Close', { duration: 3000 });
  }
  
  checkOut(): void {
    this.isInside.set(false);
    this.snackBar.open('Checked out successfully!', 'Close', { duration: 3000 });
  }
}

