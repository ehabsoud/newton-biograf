import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import {
    getBookingDetails,
    type BookingDetails,
} from "../services/bookingService";
import { getShowtimes, type Showtime } from "../services/showtimeService";
import { rowLetter } from "../components/SeatPicker";
import { useAuth } from "../context/AuthContext";

export default function BookingDetailsPage() {
    const { id } = useParams();
    const { token, handleSessionExpired } = useAuth();

    const [booking, setBooking] = useState<BookingDetails | null>(null);
    const [showtime, setShowtime] = useState<Showtime | null>(null);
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

                // Movie title and auditorium come from the showtime list; the page still
                // works without them if that request fails.
                const all = await getShowtimes().catch(() => [] as Showtime[]);
                setShowtime(all.find((s) => s.id === data.showtimeId) ?? null);
            } catch (err) {
                console.error(err);
                setError("Could not load booking details.");
            } finally {
                setIsLoading(false);
            }
        }

        loadBooking();
    }, [id, token, handleSessionExpired]);

    const backLink = (
        <Link to="/profile" className="small text-decoration-none">
            <i className="bi bi-arrow-left me-1"></i>Back to my bookings
        </Link>
    );

    if (isLoading) {
        return (
            <div className="container py-4">
                <div className="d-flex align-items-center justify-content-center gap-2 text-body-secondary py-5">
                    <span className="spinner-border spinner-border-sm" aria-hidden="true"></span>
                    <span>Loading booking details...</span>
                </div>
            </div>
        );
    }

    if (error || !booking) {
        return (
            <div className="container py-4">
                {backLink}
                <div className="alert alert-danger py-2 mt-3" role="alert">
                    <i className="bi bi-exclamation-circle me-2"></i>{error || "Booking not found."}
                </div>
            </div>
        );
    }

    const start = new Date(booking.showtimeStartTime);
    const cancelled = booking.status === "Cancelled";

    return (
        <div className="container py-4" style={{ maxWidth: 720 }}>
            {backLink}

            <div className={`card nb-panel nb-ticket mt-3 ${cancelled ? "nb-booking-past" : ""}`}>
                <div className="card-body p-4">
                    <div className="d-flex flex-wrap justify-content-between align-items-start gap-2 mb-3">
                        <div>
                            <div className="small text-body-secondary text-uppercase fw-semibold">Booking #{booking.id}</div>
                            <h1 className="h3 fw-bold mb-0">{showtime?.movieTitle ?? "Your booking"}</h1>
                        </div>
                        {cancelled && <span className="badge fs-6 text-bg-secondary">Cancelled</span>}
                    </div>

                    <div className="row g-3 mb-4">
                        <div className="col-sm-4">
                            <div className="small text-body-secondary">Date</div>
                            <div className="fw-semibold">
                                {start.toLocaleDateString("en-GB", { weekday: "short", day: "numeric", month: "long" })}
                            </div>
                        </div>
                        <div className="col-6 col-sm-4">
                            <div className="small text-body-secondary">Time</div>
                            <div className="fw-semibold">
                                {start.toLocaleTimeString("en-GB", { hour: "2-digit", minute: "2-digit" })}
                            </div>
                        </div>
                        <div className="col-6 col-sm-4">
                            <div className="small text-body-secondary">Auditorium</div>
                            <div className="fw-semibold">{showtime?.auditoriumName ?? "–"}</div>
                        </div>
                    </div>
                </div>

                <div className="nb-ticket-divider" aria-hidden="true"></div>

                <div className="card-body p-4">
                    <h2 className="h6 text-uppercase text-body-secondary fw-semibold mb-3">Seats</h2>

                    {booking.seats.length === 0 ? (
                        <p className="text-body-secondary small">No seats found for this booking.</p>
                    ) : (
                        <ul className="list-unstyled mb-3">
                            {booking.seats.map((seat) => (
                                <li key={seat.seatId} className="d-flex align-items-center gap-3 py-2 border-bottom">
                                    <span className="badge nb-badge fs-6">{rowLetter(seat.rowNumber)}{seat.seatNumber}</span>
                                    <span className="flex-grow-1 small text-body-secondary">{seat.seatType}</span>
                                    <span>{seat.price} SEK</span>
                                </li>
                            ))}
                        </ul>
                    )}

                    <div className="d-flex justify-content-between align-items-baseline">
                        <span className="fw-semibold">Total price</span>
                        <span className="fs-4 fw-bold">{booking.totalPrice} SEK</span>
                    </div>

                    <p className="small text-body-secondary mt-3 mb-0">
                        Booked {new Date(booking.bookingDate).toLocaleString("en-GB", { dateStyle: "medium", timeStyle: "short" })}
                    </p>
                </div>
            </div>
        </div>
    );
}
