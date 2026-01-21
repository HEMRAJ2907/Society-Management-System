import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, ActivatedRoute } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { AuthService } from '@app/core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatCheckboxModule,
    MatProgressSpinnerModule
  ],
  template: `
    <div class="auth-container">
      <div class="auth-background">
        <div class="gradient-overlay"></div>
      </div>
      
      <div class="auth-content animate-fadeIn">
        <div class="auth-card glass">
          <!-- Logo -->
          <div class="auth-logo">
            <div class="logo-icon">
              <mat-icon>apartment</mat-icon>
            </div>
            <h1>Society Management</h1>
            <p>Welcome back! Please sign in to continue.</p>
          </div>
          
          <!-- Login Form -->
          <form [formGroup]="loginForm" (ngSubmit)="onSubmit()" class="auth-form">
            <mat-form-field appearance="outline">
              <mat-label>Email</mat-label>
              <input matInput type="email" formControlName="email" placeholder="Enter your email">
              <mat-icon matPrefix>email</mat-icon>
              @if (loginForm.get('email')?.hasError('required') && loginForm.get('email')?.touched) {
                <mat-error>Email is required</mat-error>
              }
              @if (loginForm.get('email')?.hasError('email') && loginForm.get('email')?.touched) {
                <mat-error>Please enter a valid email</mat-error>
              }
            </mat-form-field>
            
            <mat-form-field appearance="outline">
              <mat-label>Password</mat-label>
              <input matInput [type]="hidePassword() ? 'password' : 'text'" 
                     formControlName="password" placeholder="Enter your password">
              <mat-icon matPrefix>lock</mat-icon>
              <button mat-icon-button matSuffix type="button" (click)="hidePassword.set(!hidePassword())">
                <mat-icon>{{ hidePassword() ? 'visibility_off' : 'visibility' }}</mat-icon>
              </button>
              @if (loginForm.get('password')?.hasError('required') && loginForm.get('password')?.touched) {
                <mat-error>Password is required</mat-error>
              }
            </mat-form-field>
            
            <div class="form-options">
              <mat-checkbox formControlName="rememberMe" color="primary">
                Remember me
              </mat-checkbox>
              <a routerLink="/auth/forgot-password" class="forgot-link">Forgot password?</a>
            </div>
            
            <button mat-raised-button color="primary" type="submit" 
                    [disabled]="loginForm.invalid || isLoading()" class="submit-btn">
              @if (isLoading()) {
                <mat-spinner diameter="20"></mat-spinner>
                Signing in...
              } @else {
                <ng-container>
                  <mat-icon>login</mat-icon>
                  Sign In
                </ng-container>
              }
            </button>
          </form>
          
          <!-- Register Link -->
          <div class="auth-footer">
            <p>Don't have an account? <a routerLink="/auth/register">Create Account</a></p>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .auth-container {
      min-height: 100vh;
      display: flex;
      align-items: center;
      justify-content: center;
      position: relative;
      overflow: hidden;
    }
    
    .auth-background {
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      background: url('/assets/images/society-bg.jpg') center/cover;
      z-index: 0;
      
      &::before {
        content: '';
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background: var(--primary-gradient);
        opacity: 0.9;
      }
    }
    
    .gradient-overlay {
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      background: linear-gradient(135deg, rgba(102, 126, 234, 0.8) 0%, rgba(118, 75, 162, 0.8) 100%);
    }
    
    .auth-content {
      position: relative;
      z-index: 1;
      width: 100%;
      max-width: 420px;
      padding: 1rem;
    }
    
    .auth-card {
      background: rgba(255, 255, 255, 0.95);
      border-radius: var(--border-radius-xl);
      padding: 2.5rem;
      box-shadow: var(--shadow-xl);
    }
    
    .auth-logo {
      text-align: center;
      margin-bottom: 2rem;
      
      .logo-icon {
        width: 72px;
        height: 72px;
        margin: 0 auto 1rem;
        border-radius: 20px;
        background: var(--primary-gradient);
        display: flex;
        align-items: center;
        justify-content: center;
        
        mat-icon {
          color: white;
          font-size: 40px;
          width: 40px;
          height: 40px;
        }
      }
      
      h1 {
        font-size: 1.75rem;
        margin: 0 0 0.5rem;
        background: var(--primary-gradient);
        -webkit-background-clip: text;
        -webkit-text-fill-color: transparent;
        background-clip: text;
      }
      
      p {
        margin: 0;
        color: var(--text-secondary);
      }
    }
    
    .auth-form {
      display: flex;
      flex-direction: column;
      gap: 0.5rem;
      
      mat-form-field {
        width: 100%;
      }
    }
    
    .form-options {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin: 0.5rem 0 1rem;
      
      .forgot-link {
        font-size: 0.875rem;
        color: var(--primary-color);
        
        &:hover {
          text-decoration: underline;
        }
      }
    }
    
    .submit-btn {
      height: 50px;
      font-size: 1rem;
      font-weight: 600;
      border-radius: var(--border-radius);
      background: var(--primary-gradient);
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 0.5rem;
      
      mat-icon {
        font-size: 20px;
      }
      
      mat-spinner {
        margin-right: 0.5rem;
      }
    }
    
    .auth-footer {
      text-align: center;
      margin-top: 1.5rem;
      padding-top: 1.5rem;
      border-top: 1px solid var(--border-color);
      
      p {
        margin: 0;
        color: var(--text-secondary);
      }
      
      a {
        color: var(--primary-color);
        font-weight: 600;
        
        &:hover {
          text-decoration: underline;
        }
      }
    }
    
    .demo-info {
      margin-top: 1rem;
      padding: 1rem;
      border-radius: var(--border-radius);
      background: rgba(255, 255, 255, 0.9);
      
      h4 {
        margin: 0 0 0.75rem;
        font-size: 0.875rem;
        color: var(--text-secondary);
      }
      
      .demo-cred {
        display: flex;
        align-items: center;
        gap: 0.5rem;
        margin-bottom: 0.5rem;
        font-size: 0.8rem;
        
        &:last-child {
          margin-bottom: 0;
        }
        
        span {
          font-weight: 500;
          min-width: 60px;
        }
        
        code {
          background: var(--bg-secondary);
          padding: 0.25rem 0.5rem;
          border-radius: 4px;
          font-family: monospace;
        }
      }
    }
    
    @media (max-width: 480px) {
      .auth-card {
        padding: 1.5rem;
      }
    }
  `]
})
export class LoginComponent {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private snackBar = inject(MatSnackBar);
  
  hidePassword = signal(true);
  isLoading = signal(false);
  
  loginForm: FormGroup = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
    rememberMe: [false]
  });
  
  onSubmit(): void {
    if (this.loginForm.invalid) return;
    
    this.isLoading.set(true);
    
    this.authService.login(this.loginForm.value).subscribe({
      next: (response) => {
        if (response.success) {
          this.snackBar.open('Login successful!', 'Close', { duration: 3000 });
          
          // Navigate to return URL or dashboard
          const returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/dashboard';
          this.router.navigateByUrl(returnUrl);
        } else {
          this.snackBar.open(response.message || 'Login failed', 'Close', { duration: 5000 });
        }
        this.isLoading.set(false);
      },
      error: (error) => {
        this.snackBar.open(error.error?.message || 'Login failed', 'Close', { duration: 5000 });
        this.isLoading.set(false);
      }
    });
  }
}
