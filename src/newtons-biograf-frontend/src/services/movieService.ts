import { apiFetch } from "./api";

export interface Movie {
    id: number;
    title: string;
    description: string;
    durationMinutes: number;
    genre: string;
    ageRating: number;
    posterUrl: string | null;
}

export type MovieInput = Omit<Movie, "id">;

// Reads validation errors out of ASP.NET Core's ValidationProblemDetails shape
// ({ errors: { Field: ["message"] } }) so the form can show a real message
// instead of the raw JSON body.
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

// ---- List movies (public, no auth required) ----
// genre and ageRating are optional filters, sent to the backend as query parameters.
export async function getMovies(genre?: string, ageRating?: number): Promise<Movie[]> {
    const params = new URLSearchParams();
    if (genre) params.set("genre", genre);
    if (ageRating !== undefined) params.set("ageRating", String(ageRating));

    const query = params.toString();
    const response = await apiFetch(`/Movies${query ? `?${query}` : ""}`);
    if (!response.ok) {
        throw new Error(`Failed to load movies (status ${response.status})`);
    }
    return response.json();
}

// ---- Create movie (admin only) ----
export async function createMovie(
    data: MovieInput,
    token: string | null,
    onSessionExpired?: () => void
): Promise<Movie> {
    const response = await apiFetch(
        "/Movies",
        { method: "POST", body: JSON.stringify(data) },
        token,
        onSessionExpired
    );

    if (!response.ok) {
        throw new Error(await parseErrorMessage(response));
    }

    return response.json();
}

// ---- Update movie (admin only) ----
export async function updateMovie(
    id: number,
    data: MovieInput,
    token: string | null,
    onSessionExpired?: () => void
): Promise<Movie> {
    const response = await apiFetch(
        `/Movies/${id}`,
        { method: "PUT", body: JSON.stringify(data) },
        token,
        onSessionExpired
    );

    if (!response.ok) {
        throw new Error(await parseErrorMessage(response));
    }

    return response.json();
}

// ---- Delete movie (admin only) ----
export async function deleteMovie(
    id: number,
    token: string | null,
    onSessionExpired?: () => void
): Promise<void> {
    const response = await apiFetch(
        `/Movies/${id}`,
        { method: "DELETE" },
        token,
        onSessionExpired
    );

    if (!response.ok) {
        throw new Error(await parseErrorMessage(response));
    }
}

// ---- Search TMDB for movies (admin only) ----
export interface TmdbMovieResult {
    title: string;
    description: string;
    posterUrl: string | null;
    genre: string;
    durationMinutes: number;
}

export async function searchMovies(
    title: string,
    token: string | null,
    onSessionExpired?: () => void
): Promise<TmdbMovieResult[]> {
    const response = await apiFetch(
        `/MovieSearch?title=${encodeURIComponent(title)}`,
        {},
        token,
        onSessionExpired
    );

    if (!response.ok) {
        throw new Error(await parseErrorMessage(response));
    }

    return response.json();
}