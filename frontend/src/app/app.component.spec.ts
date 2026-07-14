import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AppComponent } from './app.component';
import { environment } from '../environments/environment';

describe('AppComponent', () => {
  let fixture: ComponentFixture<AppComponent>;
  let httpMock: HttpTestingController;
  const baseUrl = `${environment.apiBaseUrl}/content-items`;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent, HttpClientTestingModule]
    }).compileComponents();

    fixture = TestBed.createComponent(AppComponent);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should create the app and load items on init', () => {
    const app = fixture.componentInstance;
    fixture.detectChanges();

    const req = httpMock.expectOne(baseUrl);
    req.flush([]);

    expect(app).toBeTruthy();
    expect(app.loading).toBeFalse();
  });

  it('should render the title', () => {
    fixture.detectChanges();
    httpMock.expectOne(baseUrl).flush([]);

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('h1')?.textContent).toContain('Content Metadata Manager');
  });

  it('should show an error message when loading fails', () => {
    const app = fixture.componentInstance;
    fixture.detectChanges();

    const req = httpMock.expectOne(baseUrl);
    req.flush({ message: 'Server error' }, { status: 500, statusText: 'Server Error' });

    expect(app.errorMessage).toContain('Server error');
  });
});
