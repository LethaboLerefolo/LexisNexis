import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ReactiveFormsModule } from '@angular/forms';
import { ContentItemFormComponent } from './content-item-form.component';

describe('ContentItemFormComponent', () => {
  let component: ContentItemFormComponent;
  let fixture: ComponentFixture<ContentItemFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ReactiveFormsModule, ContentItemFormComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(ContentItemFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should be invalid when required fields are empty', () => {
    expect(component.form.invalid).toBeTrue();
  });

  it('should not emit createSubmit when the form is invalid', () => {
    spyOn(component.createSubmit, 'emit');
    component.onSubmit();
    expect(component.createSubmit.emit).not.toHaveBeenCalled();
  });

  it('should emit createSubmit with parsed tags when the form is valid', () => {
    spyOn(component.createSubmit, 'emit');

    component.form.setValue({
      externalId: 'ext-1',
      title: 'My Title',
      language: 'en',
      status: 'draft',
      tags: 'a, b, c',
      publishedAt: '',
      body: 'Some body'
    });

    component.onSubmit();

    expect(component.createSubmit.emit).toHaveBeenCalledWith(
      jasmine.objectContaining({
        externalId: 'ext-1',
        title: 'My Title',
        language: 'en',
        status: 'draft',
        tags: ['a', 'b', 'c'],
        publishedAt: null
      })
    );
  });

  it('should switch to edit mode and prefill values when editingItem is set', () => {
    component.editingItem = {
      id: '1',
      externalId: 'ext-1',
      title: 'Existing',
      language: 'en',
      status: 'published',
      tags: ['x', 'y'],
      publishedAt: null,
      body: 'body'
    };
    component.ngOnChanges({
      editingItem: {
        currentValue: component.editingItem,
        previousValue: null,
        firstChange: true,
        isFirstChange: () => true
      }
    });

    expect(component.isEditMode).toBeTrue();
    expect(component.form.controls.title.value).toBe('Existing');
    expect(component.form.controls.tags.value).toBe('x, y');
  });
});
