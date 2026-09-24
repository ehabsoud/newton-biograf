import { apiFetch } from "./api";

export interface CustomerBooking {
    id: number;
    bookingDate: string;
    status: string;
    showtimeId: number;
}

export interface BookingDetails {
    id: number;
    bookingDate: string;
    status: string;
    showtimeId: number;
    showtimeStartTime: string;
    seats: {
        seatId: number;
        rowNumber: number;
        seatNumber: string;
        seatType: string;
        price: number;
    }[];
    totalPrice: number;
}

// Reads validation errors out of ASP.NET Core's ValidationProblemDetails shape
// ({ errors: { Field: ["message"] } }), or falls back to the raw response text
// (the Bookings endpoints return plain-text error messages, not JSON).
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

// ---- Get the logged-in customer's bookings ----
export async function getCustomerBookings(
    token: string | null,
    onSessionExpired?: () => void
): Promise<CustomerBooking[]> {
    const response = await apiFetch("/Bookings", { method: "GET" }, token, onSessionExpired);

    if (!response.ok) {
        throw new Error(await parseErrorMessage(response));
    }

    return response.json();
}

// ---- Get details for a specific booking ----
export async function getBookingDetails(
    id: number,
    token: string | null,
    onSessionExpired?: () => void
): Promise<BookingDetails> {
    const response = await apiFetch(`/Bookings/${id}`, { method: "GET" }, token, onSessionExpired);

    if (!response.ok) {
        throw new Error(await parseErrorMessage(response));
    }

    return response.json();
}

// ---- Cancel a booking ----
export async function cancelBooking(
    id: number,
    token: string | null,
    onSessionExpired?: () => void
): Promise<void> {
    const response = await apiFetch(`/Bookings/${id}/cancel`, { method: "PUT" }, token, onSessionExpired);

    if (!response.ok) {
        throw new Error(await parseErrorMessage(response));
    }
}

export interface Seat {
    id: number;
    rowNumber: number;
    seatNumber: string;
    seatType: string;
    isAvailable: boolean;
    price: number;
}

export interface BookingConfirmation {
    id: number;
    bookingDate: string;
    status: string;
    showtimeId: number;
    seats: {
        seatId: number;
        rowNumber: number;
        seatNumber: string;
        seatType: string;
        price: number;
    }[];
    totalPrice: number;
}

// ---- Get seat availability for a showtime ----
export async function getSeatAvailability(
    showtimeId: number,
    token: string | null,
    onSessionExpired?: () => void
): Promise<Seat[]> {
    const response = await apiFetch(`/Bookings/showtimes/${showtimeId}/seats`, { method: "GET" }, token, onSessionExpired);

    if (!response.ok) {
        throw new Error(await parseErrorMessage(response));
    }

    return response.json();
}

// ---- Create a booking ----
export async function createBooking(
    showtimeId: number,
    seatIds: number[],
    token: string | null,
    onSessionExpired?: () => void
): Promise<BookingConfirmation> {
    const response = await apiFetch(
        "/Bookings",
        { method: "POST", body: JSON.stringify({ showtimeId, seatIds }) },
        token,
        onSessionExpired
    );

    if (!response.ok) {
        throw new Error(await parseErrorMessage(response));
    }

    return response.json();
}