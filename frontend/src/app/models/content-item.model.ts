export const LANGUAGES = ['en', 'fr'] as const;
export const STATUSES = ['draft', 'published', 'archived'] as const;

export type Language = (typeof LANGUAGES)[number];
export type Status = (typeof STATUSES)[number];

export interface ContentItem {
  id: string;
  externalId: string;
  title: string;
  language: Language | string;
  status: Status | string;
  tags: string[];
  publishedAt: string | null;
  body: string;
  createdAt?: string;
  updatedAt?: string;
}

export interface CreateContentItemRequest {
  externalId: string;
  title: string;
  language: string;
  status?: string;
  tags?: string[];
  publishedAt?: string | null;
  body?: string;
}

/** Payload sent to the API when updating an existing item. */
export interface UpdateContentItemRequest {
  externalId: string;
  title: string;
  language: string;
  status: string;
  tags?: string[];
  publishedAt?: string | null;
  body?: string;
}

export interface ContentItemFilter {
  language?: string;
  status?: string;
}

/** Shape returned by the API for validation/not-found errors. */
export interface ApiError {
  message: string;
  errors?: string[];
}
