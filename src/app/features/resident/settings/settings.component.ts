import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-settings',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatSlideToggleModule,
    MatSelectModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Settings</h1>
        <p>Manage your account preferences</p>
      </div>
      
      <!-- Account Settings -->
      <mat-card class="settings-card">
        <mat-card-header>
          <mat-icon mat-card-avatar>person</mat-icon>
          <mat-card-title>Account Settings</mat-card-title>
          <mat-card-subtitle>Update your account information</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <div class="form-grid">
            <mat-form-field appearance="outline">
              <mat-label>First Name</mat-label>
              <input matInput value="John">
            </mat-form-field>
            <mat-form-field appearance="outline">
              <mat-label>Last Name</mat-label>
              <input matInput value="Doe">
            </mat-form-field>
            <mat-form-field appearance="outline">
              <mat-label>Email</mat-label>
              <input matInput value="john@email.com" type="email">
            </mat-form-field>
            <mat-form-field appearance="outline">
              <mat-label>Phone</mat-label>
              <input matInput value="+91 98765 43210">
            </mat-form-field>
          </div>
          <button mat-raised-button color="primary" class="save-btn">
            <mat-icon>save</mat-icon>
            Save Changes
          </button>
        </mat-card-content>
      </mat-card>
      
      <!-- Security Settings -->
      <mat-card class="settings-card">
        <mat-card-header>
          <mat-icon mat-card-avatar>security</mat-icon>
          <mat-card-title>Security</mat-card-title>
          <mat-card-subtitle>Manage your password and security options</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <div class="form-grid">
            <mat-form-field appearance="outline">
              <mat-label>Current Password</mat-label>
              <input matInput type="password">
            </mat-form-field>
            <mat-form-field appearance="outline">
              <mat-label>New Password</mat-label>
              <input matInput type="password">
            </mat-form-field>
            <mat-form-field appearance="outline">
              <mat-label>Confirm New Password</mat-label>
              <input matInput type="password">
            </mat-form-field>
          </div>
          <button mat-raised-button color="primary" class="save-btn">
            <mat-icon>lock</mat-icon>
            Update Password
          </button>
        </mat-card-content>
      </mat-card>
      
      <!-- Notification Settings -->
      <mat-card class="settings-card">
        <mat-card-header>
          <mat-icon mat-card-avatar>notifications</mat-icon>
          <mat-card-title>Notifications</mat-card-title>
          <mat-card-subtitle>Configure notification preferences</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <div class="toggle-list">
            <div class="toggle-item">
              <div>
                <strong>Email Notifications</strong>
                <p>Receive email updates about your activity</p>
              </div>
              <mat-slide-toggle [checked]="emailNotifications()" (change)="emailNotifications.set($event.checked)"></mat-slide-toggle>
            </div>
            <div class="toggle-item">
              <div>
                <strong>Entry/Exit Alerts</strong>
                <p>Get notified when you check in or out</p>
              </div>
              <mat-slide-toggle [checked]="entryAlerts()" (change)="entryAlerts.set($event.checked)"></mat-slide-toggle>
            </div>
            <div class="toggle-item">
              <div>
                <strong>Security Alerts</strong>
                <p>Important security notifications</p>
              </div>
              <mat-slide-toggle [checked]="securityAlerts()" (change)="securityAlerts.set($event.checked)"></mat-slide-toggle>
            </div>
          </div>
        </mat-card-content>
      </mat-card>
      
      <!-- Appearance -->
      <mat-card class="settings-card">
        <mat-card-header>
          <mat-icon mat-card-avatar>palette</mat-icon>
          <mat-card-title>Appearance</mat-card-title>
          <mat-card-subtitle>Customize your experience</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <div class="toggle-list">
            <div class="toggle-item">
              <div>
                <strong>Dark Mode</strong>
                <p>Use dark theme for the application</p>
              </div>
              <mat-slide-toggle [checked]="darkMode()" (change)="darkMode.set($event.checked)"></mat-slide-toggle>
            </div>
          </div>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .page-container { max-width: 800px; margin: 0 auto; }
    .page-header { margin-bottom: 1.5rem;
      h1 { margin: 0; background: var(--primary-gradient); -webkit-background-clip: text; -webkit-text-fill-color: transparent; }
      p { margin: 0; color: var(--text-secondary); }
    }
    .settings-card { border-radius: var(--border-radius-lg); margin-bottom: 1.5rem;
      mat-card-header { margin-bottom: 1rem;
        mat-icon[mat-card-avatar] { background: var(--primary-gradient); color: white; padding: 8px; border-radius: 10px; font-size: 24px; width: 40px; height: 40px; }
      }
    }
    .form-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 1rem; margin-bottom: 1rem; }
    .save-btn { background: var(--primary-gradient); }
    .toggle-list { display: flex; flex-direction: column; gap: 1rem; }
    .toggle-item { display: flex; align-items: center; justify-content: space-between; padding: 1rem; background: var(--bg-secondary); border-radius: var(--border-radius);
      strong { display: block; color: var(--text-primary); }
      p { margin: 0.25rem 0 0; font-size: 0.875rem; color: var(--text-secondary); }
    }
  `]
})
export class SettingsComponent {
  emailNotifications = signal(true);
  entryAlerts = signal(true);
  securityAlerts = signal(true);
  darkMode = signal(false);
}
