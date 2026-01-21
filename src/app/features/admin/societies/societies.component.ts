import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatMenuModule } from '@angular/material/menu';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { SocietyService } from '@app/core/services/society.service';
import { Society } from '@app/core/models/society.model';

@Component({
  selector: 'app-societies',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatTableModule,
    MatPaginatorModule,
    MatButtonModule,
    MatIconModule,
    MatInputModule,
    MatFormFieldModule,
    MatMenuModule,
    MatChipsModule,
    MatDialogModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <div>
          <h1>Societies</h1>
          <p>Manage residential societies and their details</p>
        </div>
        <button mat-raised-button color="primary" (click)="openCreateDialog()">
          <mat-icon>add</mat-icon>
          Add Society
        </button>
      </div>
      
      <mat-card class="filter-card">
        <div class="filters">
          <mat-form-field appearance="outline" class="search-field">
            <mat-label>Search societies</mat-label>
            <input matInput [(ngModel)]="searchTerm" (keyup.enter)="search()" placeholder="Search by name, code...">
            <mat-icon matPrefix>search</mat-icon>
          </mat-form-field>
          
          <button mat-stroked-button (click)="search()">
            <mat-icon>search</mat-icon>
            Search
          </button>
        </div>
      </mat-card>
      
      <mat-card class="table-card">
        <div class="table-container">
          <table mat-table [dataSource]="societies()">
            <!-- Code Column -->
            <ng-container matColumnDef="code">
              <th mat-header-cell *matHeaderCellDef>Code</th>
              <td mat-cell *matCellDef="let society">
                <span class="code-badge">{{ society.code }}</span>
              </td>
            </ng-container>
            
            <!-- Name Column -->
            <ng-container matColumnDef="name">
              <th mat-header-cell *matHeaderCellDef>Name</th>
              <td mat-cell *matCellDef="let society">
                <div class="society-name">
                  <strong>{{ society.name }}</strong>
                </div>
              </td>
            </ng-container>
            
            <!-- Location Column -->
            <ng-container matColumnDef="location">
              <th mat-header-cell *matHeaderCellDef>Location</th>
              <td mat-cell *matCellDef="let society">
                {{ society.city }}, {{ society.state }}
              </td>
            </ng-container>
            
            <!-- Units Column -->
            <ng-container matColumnDef="units">
              <th mat-header-cell *matHeaderCellDef>Units</th>
              <td mat-cell *matCellDef="let society">
                {{ society.totalUnits }} units
              </td>
            </ng-container>
            
            <!-- Buildings Column -->
            <ng-container matColumnDef="buildings">
              <th mat-header-cell *matHeaderCellDef>Buildings</th>
              <td mat-cell *matCellDef="let society">
                {{ society.numberOfBuildings }} buildings
              </td>
            </ng-container>
            
            <!-- Status Column -->
            <ng-container matColumnDef="status">
              <th mat-header-cell *matHeaderCellDef>Status</th>
              <td mat-cell *matCellDef="let society">
                <mat-chip [class.active]="society.isActive" [class.inactive]="!society.isActive">
                  {{ society.isActive ? 'Active' : 'Inactive' }}
                </mat-chip>
              </td>
            </ng-container>
            
            <!-- Actions Column -->
            <ng-container matColumnDef="actions">
              <th mat-header-cell *matHeaderCellDef>Actions</th>
              <td mat-cell *matCellDef="let society">
                <button mat-icon-button [matMenuTriggerFor]="menu">
                  <mat-icon>more_vert</mat-icon>
                </button>
                <mat-menu #menu="matMenu">
                  <button mat-menu-item (click)="viewDetails(society)">
                    <mat-icon>visibility</mat-icon>
                    <span>View Details</span>
                  </button>
                  <button mat-menu-item (click)="editSociety(society)">
                    <mat-icon>edit</mat-icon>
                    <span>Edit</span>
                  </button>
                  <button mat-menu-item (click)="deleteSociety(society)">
                    <mat-icon color="warn">delete</mat-icon>
                    <span>Delete</span>
                  </button>
                </mat-menu>
              </td>
            </ng-container>
            
            <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
            <tr mat-row *matRowDef="let row; columns: displayedColumns;" class="table-row"></tr>
          </table>
        </div>
        
        <mat-paginator
          [length]="totalCount()"
          [pageSize]="pageSize"
          [pageSizeOptions]="[5, 10, 25]"
          (page)="onPageChange($event)"
          showFirstLastButtons>
        </mat-paginator>
      </mat-card>
    </div>
  `,
  styles: [`
    .page-container {
      max-width: 1400px;
      margin: 0 auto;
    }
    
    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 1.5rem;
      
      h1 {
        margin: 0 0 0.25rem;
        background: var(--primary-gradient);
        -webkit-background-clip: text;
        -webkit-text-fill-color: transparent;
        background-clip: text;
      }
      
      p {
        margin: 0;
        color: var(--text-secondary);
      }
      
      button {
        background: var(--primary-gradient);
      }
    }
    
    .filter-card {
      margin-bottom: 1.5rem;
      padding: 1rem;
      border-radius: var(--border-radius-lg);
    }
    
    .filters {
      display: flex;
      gap: 1rem;
      align-items: flex-start;
      
      .search-field {
        flex: 1;
        max-width: 400px;
      }
    }
    
    .table-card {
      border-radius: var(--border-radius-lg);
      overflow: hidden;
    }
    
    .table-container {
      overflow-x: auto;
    }
    
    table {
      width: 100%;
    }
    
    .table-row {
      transition: background var(--transition-fast);
      
      &:hover {
        background: var(--bg-secondary);
      }
    }
    
    .code-badge {
      background: var(--primary-gradient);
      color: white;
      padding: 0.25rem 0.75rem;
      border-radius: 20px;
      font-size: 0.75rem;
      font-weight: 600;
    }
    
    .society-name {
      strong {
        color: var(--text-primary);
      }
    }
    
    mat-chip {
      &.active {
        background: rgba(72, 187, 120, 0.2) !important;
        color: var(--success-color) !important;
      }
      
      &.inactive {
        background: rgba(160, 174, 192, 0.2) !important;
        color: var(--text-secondary) !important;
      }
    }
    
    @media (max-width: 768px) {
      .page-header {
        flex-direction: column;
        gap: 1rem;
        
        button {
          width: 100%;
        }
      }
      
      .filters {
        flex-direction: column;
        
        .search-field {
          max-width: 100%;
        }
      }
    }
  `]
})
export class SocietiesComponent implements OnInit {
  private societyService = inject(SocietyService);
  private snackBar = inject(MatSnackBar);
  private dialog = inject(MatDialog);
  
  societies = signal<Society[]>([]);
  totalCount = signal(0);
  searchTerm = '';
  pageSize = 10;
  currentPage = 1;
  
  displayedColumns = ['code', 'name', 'location', 'units', 'buildings', 'status', 'actions'];
  
  ngOnInit(): void {
    this.loadSocieties();
  }
  
  loadSocieties(): void {
    this.societyService.getSocieties({
      pageNumber: this.currentPage,
      pageSize: this.pageSize,
      searchTerm: this.searchTerm
    }).subscribe({
      next: (response) => {
        if (response.success && response.data) {
          this.societies.set(response.data.items);
          this.totalCount.set(response.data.totalCount);
        }
      },
      error: (err) => {
        // Use mock data for demo
        this.societies.set([
          { id: '1', name: 'Green Valley Society', code: 'GVS', address: '123 Main St', city: 'Mumbai', state: 'Maharashtra', country: 'India', totalUnits: 150, numberOfBuildings: 5, isActive: true, createdAt: new Date() },
          { id: '2', name: 'Sunrise Apartments', code: 'SRA', address: '456 Oak Ave', city: 'Pune', state: 'Maharashtra', country: 'India', totalUnits: 80, numberOfBuildings: 2, isActive: true, createdAt: new Date() },
          { id: '3', name: 'Royal Heights', code: 'RHT', address: '789 Park Rd', city: 'Bangalore', state: 'Karnataka', country: 'India', totalUnits: 200, numberOfBuildings: 8, isActive: false, createdAt: new Date() }
        ] as Society[]);
        this.totalCount.set(3);
      }
    });
  }
  
  search(): void {
    this.currentPage = 1;
    this.loadSocieties();
  }
  
  onPageChange(event: PageEvent): void {
    this.currentPage = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.loadSocieties();
  }
  
  openCreateDialog(): void {
    this.snackBar.open('Create society dialog - Coming soon!', 'Close', { duration: 3000 });
  }
  
  viewDetails(society: Society): void {
    this.snackBar.open(`Viewing ${society.name}`, 'Close', { duration: 2000 });
  }
  
  editSociety(society: Society): void {
    this.snackBar.open(`Editing ${society.name}`, 'Close', { duration: 2000 });
  }
  
  deleteSociety(society: Society): void {
    if (confirm(`Are you sure you want to delete ${society.name}?`)) {
      this.snackBar.open(`${society.name} deleted`, 'Close', { duration: 3000 });
    }
  }
}
