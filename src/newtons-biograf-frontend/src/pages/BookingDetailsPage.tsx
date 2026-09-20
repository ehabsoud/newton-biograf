import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import {
    getBookingDetails,
    type BookingDetails,
} from "../services/bookingService";
import { useAuth } from "../context/AuthContext";

export default function BookingDetailsPage() {
    const { id } = useParams();
    const { token, handleSessionExpired } = useAuth();

    const [booking, setBooking] = useState<BookingDetails | null>(null);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState("");

    // Load the selected booking when the details page is opened.
    useEffect(() => {
        async function loadBooking() {
            const bookingId = Number(id);

            if (!bookingId) {
                setError("Invalid booking.");
                setIsLoading(false);
                return;
            }

            try {
                const data = await getBookingDetails(
                    bookingId,
                    token,
                    handleSessionExpired
                );

                setBooking(data);
            } catch (err) {
                console.error(err);
                setError("Could not load booking details.");
            } finally {
                setIsLoading(false);
            }
        }

        loadBooking();
    }, [id, token, handleSessionExpired]);

    if (isLoading) {
        return <p>Loading booking details...</p>;
    }

    if (error || !booking) {
        return <p>{error || "Booking not found."}</p>;
    }

    return (
        <div>
            <h1>Booking Details</h1>

            <p>
                <strong>Booking reference:</strong> {booking.id}
            </p>

            <p>
                <strong>Status:</strong> {booking.status}
            </p>

            <p>
                <strong>Showtime:</strong>{" "}
                {new Date(booking.showtimeStartTime).toLocaleString()}
            </p>

            <p>
                <strong>Booked:</strong>{" "}
                {new Date(booking.bookingDate).toLocaleString()}
            </p>

            <h2>Seats</h2>

            {booking.seats.length === 0 ? (
                <p>No seats found for this booking.</p>
            ) : (
                <ul>
                    {booking.seats.map((seat) => (
                        <li key={seat.seatId}>
                            Seat {seat.seatNumber} – {seat.seatType} –{" "}
                            {seat.price} SEK
                        </li>
                    ))}
                </ul>
            )}

            <p>
                <strong>Total price:</strong> {booking.totalPrice} SEK
            </p>
        </div>
    );
}