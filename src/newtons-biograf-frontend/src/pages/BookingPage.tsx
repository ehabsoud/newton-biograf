import { useState, useEffect } from "react";
import { useAuth } from "../context/AuthContext";
import { getCustomerBookings, cancelBooking, CustomerBooking } from "../services/bookingService";

export default function BookingPage() {
    const { token, handleSessionExpired } = useAuth();

    const [bookings, setBookings] = useState<CustomerBooking[]>([]);
    const [listError, setListError] = useState("");

    const loadBookings = async () => {
        setListError("");
        try {
            const list = await getCustomerBookings(token, handleSessionExpired);
            setBookings(list);
        } catch (err: any) {
            setListError(err.message || "Failed to load bookings.");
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
            {listError && <p style={{ color: "red" }}>{listError}</p>}
            <table border={1} cellPadding={8} style={{ borderCollapse: "collapse" }}>
                <thead>
                <tr>
                    <th>Booking Id</th>
                    <th>Showtime Id</th>
                    <th>Date</th>
                    <th>Status</th>
                    <th></th>
                </tr>
                </thead>
                <tbody>
                {bookings.map((booking) => (
                    <tr key={booking.id}>
                        <td>{booking.id}</td>
                        <td>{booking.showtimeId}</td>
                        <td>{new Date(booking.bookingDate).toLocaleString()}</td>
                        <td>{booking.status}</td>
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
        </div>
    );
}