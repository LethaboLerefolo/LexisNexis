import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { ContentItem } from '../../models/content-item.model';

@Component({
  selector: 'app-content-item-table',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './content-item-table.component.html',
  styleUrl: './content-item-table.component.scss'
})
export class ContentItemTableComponent {
  @Input() items: ContentItem[] = [];
  @Input() loading = false;

  @Output() edit = new EventEmitter<ContentItem>();
  @Output() delete = new EventEmitter<ContentItem>();

  trackById(_index: number, item: ContentItem): string {
    return item.id;
  }

  onDelete(item: ContentItem): void {
    const confirmed = window.confirm(
      `Delete "${item.title}"? This action cannot be undone.`
    );
    if (confirmed) {
      this.delete.emit(item);
    }
  }
}
