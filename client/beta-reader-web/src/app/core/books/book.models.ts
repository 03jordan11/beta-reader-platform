export interface BookSummary {
  id: string;
  title: string;
  description: string;
  genre: string | null;
  status: string;
  authorUserId: string;
  createdAtUtc: string;
}
