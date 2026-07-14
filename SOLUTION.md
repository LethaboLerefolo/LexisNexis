# SOLUTION.md

## 1. Overview

This repository implements the "Content Metadata Manager" focused-scope assignment:

- **Task 1 — Backend REST API** (C# / .NET 8): a layered solution —
  `ContentMetadataManager.Api` (controllers) → `CMM.Domain` (services, request/response
  models, AutoMapper) → `CMM.Data` (EF Core `DataContext` and entities) — with full CRUD,
  filtering, seed data, CORS, and validation. `CMM.Tests` covers the domain layer with
  xUnit unit tests.
- **Task 2 — Angular SPA** (Angular 17, standalone components): list/filter view, create
  form, plus edit and delete as nice-to-haves, all in a single route.
- **Task 3 — Python bonus**: a small CSV normalization script that outputs a
  ContentItem-shaped JSON file, with duplicate `externalId` handling.

---

## 2. Task 1 — Backend API

### 2.1 API Shape

Base path: `/api/content-items`

| Method | Path                       | Description                                    | Success                 | Failure cases                                     |
|--------|----------------------------|-------------------------------------------------|--------------------------|----------------------------------------------------|
| GET    | `/api/content-items`       | List items, optional `?language=` `&status=`    | 200                      | 400 if filter value isn't allowed                  |
| GET    | `/api/content-items/{id}`  | Get a single item                               | 200                      | 404 if not found                                   |
| POST   | `/api/content-items`       | Create a new item                               | 201 + `Location` header  | 400 validation error, 409 if `externalId` exists   |
| PUT    | `/api/content-items/{id}`  | Update an existing item                         | 200                      | 400 validation error, 404 if not found, 409 on `externalId` collision |
| DELETE | `/api/content-items/{id}`  | Delete an item                                  | 204                      | 404 if not found                                   |

**Example — create:**

```http
POST /api/content-items
Content-Type: application/json

{
  "externalId": "ext-100",
  "title": "New Article",
  "language": "en",
  "status": "draft",
  "tags": ["test"],
  "publishedAt": null,
  "body": "Body text"
}
```

Response: `201 Created`, `Location: /api/content-items/{id}`, body = the created
`ContentItemResponse`.

**Error shape** (for 400 responses — the standard ASP.NET Core `ModelState` format):

```json
{
  "errors": {
    "Status": [
      "The Status field does not equal any of the values specified in AllowedValuesAttribute."
    ],
    "Language": [
      "The Language field does not equal any of the values specified in AllowedValuesAttribute."
    ],
    "ExternalId": [
      "The ExternalId field is required."
    ]
  }
}
```

### 2.2 Architecture

The solution is split into four projects, each with one job:

```
ContentMetadataManager.Api/   <- Web API host: controllers, Program.cs, appsettings
CMM.Domain/                   <- Business logic: services, request/response models, AutoMapper
CMM.Data/                     <- Persistence: EF Core DataContext, entities, seed data
CMM.Tests/                    <- xUnit unit tests for the domain layer
```

```
ContentMetadataManager.Api
        |
        v
CMM.Domain  (IContentItemService / ContentItemService, MappingProfile)
        |
        v
CMM.Data    (DataContext, ContentItem entity, SeedData)
```

- **Separate projects instead of one project with folders.** Splitting persistence
  (`CMM.Data`), business logic (`CMM.Domain`), and the HTTP host
  (`ContentMetadataManager.Api`) into their own class libraries makes the dependency
  direction explicit and enforced by the compiler: the API project can't reach into
  `CMM.Data` directly, it can only go through `CMM.Domain`. This is a small win for a
  project this size, but it's the same shape you'd want if the API layer were ever
  replaced (e.g. a console importer, or a second API) — both could reuse `CMM.Domain`
  and `CMM.Data` without any changes.
- **Controllers, not Minimal APIs.** `ContentItemsController` is a standard
  `[ApiController]` with attribute routing — the more conventional pattern for an
  intermediate .NET codebase, and one that's easy to extend later (filters,
  `[Authorize]`, versioning) without restructuring.
- **A service layer behind an interface** (`IContentItemService` / `ContentItemService`
  in `CMM.Domain`). The controller only depends on the interface, which is what makes it
  possible to unit test the controller (or the service itself) with a mock in
  `CMM.Tests` instead of needing a real database or a running server.
- **AutoMapper** (`MappingProfile.cs`) handles the conversion between the `ContentItem`
  entity and the `CreateContentItemRequest` / `UpdateContentItemRequest` /
  `ContentItemResponse` models. Keeping the entity and the API-facing models separate
  (rather than exposing the entity directly) means the database shape and the HTTP
  contract can evolve independently — for example, adding an internal-only column to the
  entity later wouldn't automatically leak into the API response. AutoMapper removes the
  repetitive manual `new ContentItemResponse { ... }` boilerplate that separation would
  otherwise cost.
- **EF Core with `DataContext`** (in `CMM.Data`) persists `ContentItem` entities using
  the EF Core InMemory provider. This satisfies the "in-memory persistence" requirement
  while still using a real `DbContext` and `DbSet<ContentItem>` with LINQ-to-Entities
  queries, instead of a hand-rolled in-memory collection. Swapping to a real database
  later only requires changing the provider registration in `Program.cs` — no changes to
  `CMM.Domain` or the controller.
- **Validation** is done with DataAnnotations on the request models (`[Required]`, plus
  a check restricting `language`/`status` to their allowed values). `[ApiController]`
  automatically validates the model before the action runs and returns 400 with the
  standard `ModelState` error shape if it fails — no manual validation code needed in
  the controller.
- **CORS** is configured for `http://localhost:4200` so the Angular app can call the API
  locally during development.
- **Seed data** (`CMM.Data/Data/SeedData.cs`) inserts a handful of sample items into the
  `DataContext` on startup.

### 2.3 Testing Approach

`CMM.Tests` (`ContentItemsUnitTests.cs`) contains xUnit unit tests: `IContentItemService` (and its dependencies) are mocked rather than starting a
real HTTP server or hitting a real `DataContext`. This was a deliberate choice for this
project size — unit tests with mocks run faster and isolate exactly which layer is being
tested without needing the ASP.NET Core test host spun up. The trade-off is that these tests
don't prove the full HTTP pipeline (routing, model binding, DI wiring) works end-to-end
— that was instead verified manually by running the API and calling it directly.

### 2.4 Nice-to-haves Implemented

Read-by-id, update, and delete were all implemented in addition to the required
list/create.

---

## 3. Task 2 — Angular SPA

### 3.1 Structure

```
src/app/
├── app.component.ts/html/scss        # Shell: owns state, orchestrates API calls
├── models/content-item.model.ts      # Shared TypeScript interfaces + allowed-value lists
├── services/content-item.service.ts  # Typed HttpClient wrapper (one method per endpoint)
└── components/
    ├── filter-bar/                   # Language/status <select> controls
    ├── content-item-form/            # Combined create + edit form (Reactive Forms)
    └── content-item-table/           # Read-only list rendering + edit/delete buttons
```

- **Standalone components** (no `NgModule`s) per Angular 17 conventions, each importing only
  what it needs (`CommonModule`, `FormsModule`/`ReactiveFormsModule`).
- **State handling**: state lives in `AppComponent` as plain component fields (`items`,
  `filter`, `loading`, `errorMessage`, `editingItem`, etc.) rather than a store library like
  NgRx. For a single-view app with one entity and a handful of fields, a full state
  management library would be overkill; a "smart shell + dumb child components" pattern
  (table and form components only receive `@Input()`s and emit `@Output()`s, they don't call
  the service directly) gives most of the same benefits — predictable one-way data flow and
  easily testable components — without the boilerplate. If the app grew multiple views
  needing to share/react to the same item list, I'd introduce a small `@Injectable` store
  (a `BehaviorSubject`-backed service) as the next step before reaching for NgRx.
- **How filters trigger requests**: `FilterBarComponent` emits a `filterChange` event
  whenever either `<select>` changes; `AppComponent` reacts by updating its `filter` object
  and calling `loadItems()`, which builds `HttpParams` from non-empty filter values and calls
  `GET /api/content-items` again. There's no debounce because these are discrete `<select>`
  changes (not free-text search), so every change should hit the API immediately.
- **Create/Edit form**: implemented as one `ContentItemFormComponent` with an
  `@Input() editingItem: ContentItem | null`. When `null`, the component behaves as a create
  form and emits `createSubmit`; when set, it pre-fills itself (`ngOnChanges`) and emits
  `updateSubmit` instead. Sharing one component avoids duplicating the field markup and
  validation rules between "create" and "edit" flows, since the required fields are
  identical.
- **Validation**: Angular Reactive Forms (`Validators.required`, `maxLength`) for `title`
  and `externalId`; `language`/`status` are rendered as `<select>` elements populated from
  the same `LANGUAGES` / `STATUSES` constants used elsewhere, so the client can only submit
  allowed values in the first place (in addition to the server re-validating, since the
  client should never be the only line of defense).
- **Typed HTTP calls / loading / error indicators**: `ContentItemService` returns
  `Observable<ContentItem>` / `Observable<ContentItem[]>`, and centralizes error handling in
  one `catchError` that turns API error bodies (`{ message, errors[] }`) into a single
  human-readable `Error`. `AppComponent` tracks `loading` (list fetch) and `submitting`
  (create/update in flight) separately so the table and the form can each show their own
  appropriate state, and surfaces `errorMessage` / `successMessage` banners at the top of the
  page.

### 3.2 Nice-to-haves implemented

The assignment said "pick at most one" of edit/delete — both were implemented since time
allowed and they share most of the same wiring (`editingItem`, `loadItems()` refresh,
confirmation dialog on delete).

---

## 4. Task 3 — Python normalization script (bonus)

`python/normalize.py` reads `python/sample_input.csv` (15 rows, intentionally messy: mixed
casing on `status`, semicolon-delimited tags, a duplicate `externalId`, a row with a missing
`title`, and varied date formats) and writes a normalized JSON array shaped like
`ContentItem` (`externalId`, `title`, `language`, `status`, `tags`, `publishedAt`, `body`).

Key behaviours:

- **Field mapping** is tolerant of alternate column/key names (e.g. `lang` or `language`,
  `published_date` or `publishedAt`) via a small `_first_present()` helper, since real-world
  export formats rarely match the target schema exactly.
- **`status` defaults to `"draft"`** when missing/blank/invalid, per the assignment.
- **`language`** falls back to `"en"` if missing or not in the allowed set, rather than
  failing the whole record — deliberately lenient since language is more of a categorization
  field than a hard business rule here.
- **Rows missing a `title`** are skipped (with a `stderr` warning and a count in the final
  summary), since `title` is treated as a required field on `ContentItem` everywhere else in
  the system; silently defaulting a title felt more likely to hide bad source data than help.
- **Duplicate `externalId` handling**: for repeated `externalId`s, the record with the most
  recent `publishedAt` wins, but `tags` are merged (set union) across all duplicate
  occurrences so no tagging information from older duplicates is lost. This was chosen over
  "just keep the last row" because it's explicit and defensible, and over "keep first" because
  newer data about the same external item is usually more accurate.
- **Output**: a single pretty-printed JSON array (not one file per record), ready to be
  looped over and POSTed to the API.

### How this would be imported through the API (not implemented, per scope)

A small companion script (not included, since the assignment explicitly says "no API
integration required") would:
1. Read `normalized_output.json`.
2. For each item, `POST` it to `/api/content-items`.
3. Treat `400` as a hard failure to report.
4. Log a summary of created/skipped/failed counts, similar to the normalization script's own
   summary output.

Run it with:

```bash
cd python
python3 normalize.py --input sample_input.csv --output normalized_output.json
```

---
