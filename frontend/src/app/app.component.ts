import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FilterBarComponent, FilterChange } from './components/filter-bar/filter-bar.component';
import {
  ContentItemFormComponent
} from './components/content-item-form/content-item-form.component';
import {
  ContentItemTableComponent
} from './components/content-item-table/content-item-table.component';
import { ContentItemService } from './services/content-item.service';
import {
  ContentItem,
  ContentItemFilter,
  CreateContentItemRequest,
  UpdateContentItemRequest
} from './models/content-item.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    FilterBarComponent,
    ContentItemFormComponent,
    ContentItemTableComponent
  ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit {
  items: ContentItem[] = [];
  filter: ContentItemFilter = {};

  loading = false;
  submitting = false;
  errorMessage: string | null = null;
  successMessage: string | null = null;

  editingItem: ContentItem | null = null;

  constructor(private readonly contentItemService: ContentItemService) {}

  ngOnInit(): void {
    this.loadItems();
  }

  onFilterChange(change: FilterChange): void {
    this.filter = {
      language: change.language || undefined,
      status: change.status || undefined
    };
    this.loadItems();
  }

  loadItems(): void {
    this.loading = true;
    this.errorMessage = null;

    this.contentItemService.getAll(this.filter).subscribe({
      next: (items) => {
        this.items = items;
        this.loading = false;
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.loading = false;
      }
    });
  }

  onCreate(request: CreateContentItemRequest): void {
    this.submitting = true;
    this.clearMessages();

    this.contentItemService.create(request).subscribe({
      next: () => {
        this.submitting = false;
        this.successMessage = 'Content item created successfully.';
        this.loadItems();
      },
      error: (err: Error) => {
        this.submitting = false;
        this.errorMessage = err.message;
      }
    });
  }

  onEditRequested(item: ContentItem): void {
    this.editingItem = item;
    this.clearMessages();
    // Scroll the form into view for a smoother editing experience.
    setTimeout(() => {
      document.getElementById('content-item-form-anchor')?.scrollIntoView({ behavior: 'smooth' });
    });
  }

  onUpdate(event: { id: string; request: UpdateContentItemRequest }): void {
    this.submitting = true;
    this.clearMessages();

    this.contentItemService.update(event.id, event.request).subscribe({
      next: () => {
        this.submitting = false;
        this.successMessage = 'Content item updated successfully.';
        this.editingItem = null;
        this.loadItems();
      },
      error: (err: Error) => {
        this.submitting = false;
        this.errorMessage = err.message;
      }
    });
  }

  onCancelEdit(): void {
    this.editingItem = null;
  }

  onDelete(item: ContentItem): void {
    this.clearMessages();

    this.contentItemService.delete(item.id).subscribe({
      next: () => {
        this.successMessage = `"${item.title}" was deleted.`;
        if (this.editingItem?.id === item.id) {
          this.editingItem = null;
        }
        this.loadItems();
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
      }
    });
  }

  private clearMessages(): void {
    this.errorMessage = null;
    this.successMessage = null;
  }
}
