import { apiFetch } from "./api";

export interface Showtime {
    id: number;
    movieId: number;
    movieTitle: string;
    auditoriumId: number;
    auditoriumName: string;
    startTime: string;
    basePrice: number;
}

// Gets all public showtimes from the backend.
export async function getShowtimes(): Promise<Showtime[]> {
    const response = await apiFetch("/Showtimes", { method: "GET" });

    if (!response.ok) {
        throw new Error(`Failed to load showtimes (${response.status})`);
    }

    return response.json();
}