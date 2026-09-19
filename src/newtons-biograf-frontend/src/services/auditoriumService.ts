import { apiFetch } from "./api";

// The API returns each auditorium together with its seats, but the frontend
// only needs the basic fields here.
export interface Auditorium {
  id: number;
  name: string;
  capacity: number;
}

// ---- List auditoriums (public, no auth required) ----
export async function getAuditoriums(): Promise<Auditorium[]> {
  const response = await apiFetch("/Auditoriums");
  if (!response.ok) {
    throw new Error(`Failed to load auditoriums (status ${response.status})`);
  }
  return response.json();
}
