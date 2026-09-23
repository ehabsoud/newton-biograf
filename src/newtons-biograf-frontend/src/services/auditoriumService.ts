import { apiFetch } from "./api";

export interface Seat {
  rowNumber: number;
  seatNumber: string;
  seatType: string;
}
export interface SeatInput {
  rowNumber: number;
  seatNumber: string;
  type: string;
}

// The API returns each auditorium together with its seats, but the frontend
// only needs the basic fields here.
export interface Auditorium {
  id: number;
  name: string;
  capacity: number;
  seats: Seat[];
}

export interface AuditoriumInput {
  name: string;
  capacity: number;
  seats: SeatInput[];
}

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
    // Ignore JSON parsing errors
  }
  return text || `Request failed with status ${response.status}`;
}

// ---- List auditoriums (public, no auth required) ----
export async function getAuditoriums(): Promise<Auditorium[]> {
  const response = await apiFetch("/Auditoriums");
  if (!response.ok) {
    throw new Error(`Failed to load auditoriums (status ${response.status})`);
  }
  return response.json();
}

// create auditorium (admin only)
export async function createAuditorium(
  data: AuditoriumInput,
  token: string | null,
  onSessionExpired?: () => void
): Promise<Auditorium> {
  const response = await apiFetch(
    "/Auditoriums",
    {
      method: "POST",
      body: JSON.stringify(data),
    },
    token,
    onSessionExpired
  );

  if (!response.ok) {
    throw new Error(await parseErrorMessage(response));
  }

  return response.json();
}

// Update auditorium (admin only)
export async function updateAuditorium(
  id: number,
  data: AuditoriumInput,
  token: string | null,
  onSessionExpired?: () => void
): Promise<Auditorium> {
  const response = await apiFetch(
    `/Auditoriums/${id}`,
    {
      method: "PUT",
      body: JSON.stringify(data),
    },
    token,
    onSessionExpired
  );

  if (!response.ok) {
    throw new Error(await parseErrorMessage(response));
  }

  return response.json();
}

// Delete auditorium (admin only)
export async function deleteAuditorium(
  id: number,
  token: string | null,
  onSessionExpired?: () => void
): Promise<void> {
  const response = await apiFetch(
    `/Auditoriums/${id}`,
    { method: "DELETE" },
    token,
    onSessionExpired
  );

  if (!response.ok) {
    throw new Error(await parseErrorMessage(response));
  }
}

