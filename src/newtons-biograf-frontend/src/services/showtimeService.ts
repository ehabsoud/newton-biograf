import { apiFetch } from "./api";

export interface Showtime {
  id: number;
  movieId: number;
  auditoriumId: number;
  startTime: string;
  basePrice: number;
  movieTitle: string | null;
  auditoriumName: string | null;
}

// What the API needs to create a showtime. startTime is a local date-time
// string without time zone, e.g. "2026-09-22T19:00:00".
export interface ShowtimeInput {
  movieId: number;
  auditoriumId: number;
  startTime: string;
  basePrice: number;
}

// Reads validation errors out of ASP.NET Core's ValidationProblemDetails shape
// ({ errors: { Field: ["message"] } }) or the { message } body returned for
// missing movies/auditoriums (400) and overlapping showtimes (409).
async function parseErrorMessage(response: Response): Promise<string> {
  const text = await response.text();
  try {
    const data = JSON.parse(text);
    const firstError = data?.errors && Object.values(data.errors)[0];
    if (Array.isArray(firstError) && firstError.length > 0) {
      return firstError[0];
    }
    if (data?.message) {
      return data.message;
    }
  } catch {
    // Not JSON - fall through and use the raw text below.
  }
  return text || `Request failed with status ${response.status}`;
}

// ---- List showtimes (public, no auth required) ----
// Optional filters match the backend's query parameters: date (matches the
// whole day, time ignored), auditoriumId, and genre.
export async function getShowtimes(filters?: {
  date?: string;
  auditoriumId?: number;
  genre?: string;
}): Promise<Showtime[]> {
  const params = new URLSearchParams();
  if (filters?.date) params.append("date", filters.date);
  if (filters?.auditoriumId !== undefined) params.append("auditoriumId", String(filters.auditoriumId));
  if (filters?.genre) params.append("genre", filters.genre);
  
  const query = params.toString();
  const response = await apiFetch(`/Showtimes${query ? `?${query}` : ""}`);
  
  if (!response.ok) {
    throw new Error(`Failed to load showtimes (status ${response.status})`);
  }
  return response.json();
}

// ---- Create showtime (admin only) ----
export async function createShowtime(
  data: ShowtimeInput,
  token: string | null,
  onSessionExpired?: () => void
): Promise<Showtime> {
  const response = await apiFetch(
    "/Showtimes",
    { method: "POST", body: JSON.stringify(data) },
    token,
    onSessionExpired
  );

  if (!response.ok) {
    throw new Error(await parseErrorMessage(response));
  }

  return response.json();
}

// ---- Delete showtime (admin and staff) ----
export async function deleteShowtime(
  id: number,
  token: string | null,
  onSessionExpired?: () => void
): Promise<void> {
  const response = await apiFetch(
    `/Showtimes/${id}`,
    { method: "DELETE" },
    token,
    onSessionExpired
  );

  if (!response.ok) {
    throw new Error(await parseErrorMessage(response));
  }
}

// ---- Update showtime (admin and staff) ----
export async function updateShowtime(
    id: number,
    data: ShowtimeInput,
    token: string | null,
    onSessionExpired?: () => void
): Promise<Showtime> {
  const response = await apiFetch(
      `/Showtimes/${id}`,
      { method: "PUT", body: JSON.stringify(data) },
      token,
      onSessionExpired
  );

  if (!response.ok) {
    throw new Error(await parseErrorMessage(response));
  }

  return response.json();
}