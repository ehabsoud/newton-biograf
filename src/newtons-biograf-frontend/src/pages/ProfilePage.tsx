import { useState, useEffect } from "react";
import { useAuth } from "../context/AuthContext";
import { getCustomerBookings, cancelBooking, CustomerBooking } from "../services/bookingService";
import { Link } from "react-router-dom";

export default function ProfilePage() {
    const { token, handleSessionExpired } = useAuth();

    const [bookings, setBookings] = useState<CustomerBooking[]>([]);
    const [listError, setListError] = useState("");
    const [isLoading, setIsLoading] = useState(true);

    // Loads the customer's booking history and handles API errors.
    const loadBookings = async () => {
        setListError("");
        setIsLoading(true);

        try {
            const list = await getCustomerBookings(token, handleSessionExpired);
            setBookings(list);
        } catch (err) {
            console.error("Failed to load bookings:", err);
            setListError("We could not load your bookings. Please try again later.");
        } finally {
            setIsLoading(false);
        }
    };

    useEffect(() => {
        loadBookings();
    }, []);

    const handleCancel = async (booking: CustomerBooking) => {
        if (!window.confirm(`Cancel booking #${booking.id}?`)) {
            return;
        }
        try {
            await cancelBooking(booking.id, token, handleSessionExpired);
            loadBookings();
        } catch (err: any) {
            setListError(err.message || "Failed to cancel booking.");
        }
    };

    return (
        <div>
            <h1>My Bookings</h1>

            {isLoading && <p>Loading bookings...</p>}

            {listError && <p style={{ color: "red" }}>{listError}</p>}

            {/* Show a clear empty state when the customer has no booking history. */}
            {!isLoading && !listError && bookings.length === 0 && (
                <p>You have no bookings yet.</p>
            )}

            {!isLoading && bookings.length > 0 && (
                <table border={1} cellPadding={8} style={{ borderCollapse: "collapse" }}>
                    <thead>
                        <tr>
                            <th>Booking Id</th>
                            <th>Showtime Id</th>
                            <th>Date</th>
                            <th>Status</th>
                            <th>Details</th>
                            <th></th>
                        </tr>
                    </thead>
                    <tbody>
                        {[...bookings]
                            .sort(
                                (a, b) =>
                                    new Date(b.bookingDate).getTime() -
                                    new Date(a.bookingDate).getTime()
                            )
                            .map((booking) => (
                                <tr key={booking.id}>
                                    <td>{booking.id}</td>
                                    <td>{booking.showtimeId}</td>
                                    <td>{new Date(booking.bookingDate).toLocaleString()}</td>
                                    <td>{booking.status}</td>
                                    <td>
                                        <Link to={`/bookings/${booking.id}`}>View details</Link>
                                    </td>
                                    <td>
                                        {booking.status !== "Cancelled" && (
                                            <button type="button" onClick={() => handleCancel(booking)}>
                                                Cancel
                                            </button>
                                        )}
                                    </td>
                                </tr>
                            ))}
                    </tbody>
                </table>
            )}
        </div>
    );
}