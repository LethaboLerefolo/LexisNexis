import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LANGUAGES, STATUSES } from '../../models/content-item.model';

export interface FilterChange {
  language: string;
  status: string;
}

@Component({
  selector: 'app-filter-bar',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './filter-bar.component.html',
  styleUrl: './filter-bar.component.scss'
})
export class FilterBarComponent {
  @Input() language = '';
  @Input() status = '';
  @Output() filterChange = new EventEmitter<FilterChange>();

  readonly languages = LANGUAGES;
  readonly statuses = STATUSES;

  onLanguageChange(value: string): void {
    this.language = value;
    this.emitChange();
  }

  onStatusChange(value: string): void {
    this.status = value;
    this.emitChange();
  }

  clearFilters(): void {
    this.language = '';
    this.status = '';
    this.emitChange();
  }

  private emitChange(): void {
    this.filterChange.emit({ language: this.language, status: this.status });
  }
}
