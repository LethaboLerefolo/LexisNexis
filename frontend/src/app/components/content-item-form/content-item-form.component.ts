import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  ContentItem,
  CreateContentItemRequest,
  LANGUAGES,
  STATUSES,
  UpdateContentItemRequest
} from '../../models/content-item.model';

/**
 * Combined create/edit form. When `editingItem` is set, the form is pre-populated
 * and emits `updateSubmit`; otherwise it behaves as a create form and emits `createSubmit`.
 * Sharing one component avoids duplicating field markup/validation for both flows.
 */
@Component({
  selector: 'app-content-item-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './content-item-form.component.html',
  styleUrl: './content-item-form.component.scss'
})
export class ContentItemFormComponent implements OnChanges {
  @Input() editingItem: ContentItem | null = null;
  @Input() submitting = false;

  @Output() createSubmit = new EventEmitter<CreateContentItemRequest>();
  @Output() updateSubmit = new EventEmitter<{ id: string; request: UpdateContentItemRequest }>();
  @Output() cancelEdit = new EventEmitter<void>();

  readonly languages = LANGUAGES;
  readonly statuses = STATUSES;

  readonly form = this.fb.nonNullable.group({
    externalId: ['', [Validators.required, Validators.maxLength(100)]],
    title: ['', [Validators.required, Validators.maxLength(200)]],
    language: ['', [Validators.required]],
    status: ['draft', [Validators.required]],
    tags: [''],
    publishedAt: [''],
    body: ['']
  });

  constructor(private readonly fb: FormBuilder) {}

  get isEditMode(): boolean {
    return this.editingItem !== null;
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['editingItem']) {
      if (this.editingItem) {
        this.form.patchValue({
          externalId: this.editingItem.externalId,
          title: this.editingItem.title,
          language: this.editingItem.language,
          status: this.editingItem.status,
          tags: this.editingItem.tags.join(', '),
          publishedAt: this.editingItem.publishedAt
            ? this.toDateTimeLocal(this.editingItem.publishedAt)
            : '',
          body: this.editingItem.body
        });
      } else {
        this.resetForm();
      }
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();
    const tags = raw.tags
      .split(',')
      .map((tag) => tag.trim())
      .filter((tag) => tag.length > 0);

    const publishedAt = raw.publishedAt
      ? new Date(raw.publishedAt).toISOString()
      : null;

    if (this.isEditMode && this.editingItem) {
      this.updateSubmit.emit({
        id: this.editingItem.id,
        request: {
          externalId: raw.externalId.trim(),
          title: raw.title.trim(),
          language: raw.language,
          status: raw.status,
          tags,
          publishedAt,
          body: raw.body
        }
      });
    } else {
      this.createSubmit.emit({
        externalId: raw.externalId.trim(),
        title: raw.title.trim(),
        language: raw.language,
        status: raw.status,
        tags,
        publishedAt,
        body: raw.body
      });
    }
  }

  onCancel(): void {
    this.resetForm();
    this.cancelEdit.emit();
  }

  resetForm(): void {
    this.form.reset({
      externalId: '',
      title: '',
      language: '',
      status: 'draft',
      tags: '',
      publishedAt: '',
      body: ''
    });
  }

  private toDateTimeLocal(isoString: string): string {
    const date = new Date(isoString);
    const offsetMs = date.getTimezoneOffset() * 60000;
    return new Date(date.getTime() - offsetMs).toISOString().slice(0, 16);
  }
}
