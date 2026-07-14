import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../environments/environment';
import { ContentItem } from '../models/content-item.model';
import { ContentItemService } from './content-item.service';

describe('ContentItemService', () => {
  let service: ContentItemService;
  let httpMock: HttpTestingController;
  const baseUrl = `${environment.apiBaseUrl}/content-items`;

  const sampleItem: ContentItem = {
    id: '1',
    externalId: 'ext-1',
    title: 'Sample',
    language: 'en',
    status: 'draft',
    tags: ['a'],
    publishedAt: null,
    body: 'body'
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [ContentItemService]
    });
    service = TestBed.inject(ContentItemService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should fetch all items without filters', () => {
    service.getAll({}).subscribe((items) => {
      expect(items).toEqual([sampleItem]);
    });

    const req = httpMock.expectOne(baseUrl);
    expect(req.request.method).toBe('GET');
    req.flush([sampleItem]);
  });

  it('should include language and status query params when provided', () => {
    service.getAll({ language: 'en', status: 'published' }).subscribe();

    const req = httpMock.expectOne(
      (r) => r.url === baseUrl && r.params.get('language') === 'en' && r.params.get('status') === 'published'
    );
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  it('should post a new item on create', () => {
    const payload = {
      externalId: 'ext-2',
      title: 'New',
      language: 'en',
      status: 'draft',
      tags: [],
      publishedAt: null,
      body: ''
    };

    service.create(payload).subscribe((item) => {
      expect(item).toEqual(sampleItem);
    });

    const req = httpMock.expectOne(baseUrl);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    req.flush(sampleItem);
  });

  it('should surface a friendly error message on failure', () => {
    service.getAll({}).subscribe({
      next: () => fail('expected an error'),
      error: (err: Error) => {
        expect(err.message).toContain('Validation failed');
      }
    });

    const req = httpMock.expectOne(baseUrl);
    req.flush(
      { message: 'Validation failed.', errors: ['title is required.'] },
      { status: 400, statusText: 'Bad Request' }
    );
  });

  it('should delete an item', () => {
    service.delete('1').subscribe();

    const req = httpMock.expectOne(`${baseUrl}/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });
});
