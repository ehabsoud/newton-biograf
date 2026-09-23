import { useState, useEffect } from "react";
import { useAuth } from "../context/AuthContext";
import { getCustomerBookings, cancelBooking, CustomerBooking } from "../services/bookingService";
import { getShowtimes, type Showtime } from "../services/showtimeService";
import { Link } from "react-router-dom";
import Modal from "../components/Modal";

export default function ProfilePage() {
    const { token, handleSessionExpired, user } = useAuth();

    const [bookings, setBookings] = useState<CustomerBooking[]>([]);
    // Bookings only contain a showtimeId, so showtimes are loaded to show movie, time and auditorium.
    const [showtimes, setShowtimes] = useState<Map<number, Showtime>>(new Map());
    const [listError, setListError] = useState("");
    const [isLoading, setIsLoading] = useState(true);

    const [bookingToCancel, setBookingToCancel] = useState<CustomerBooking | null>(null);
    const [cancelling, setCancelling] = useState(false);
    const [successMessage, setSuccessMessage] = useState("");

    // Loads the customer's booking history and handles API errors.
    const loadBookings = async () => {
        setListError("");
        setIsLoading(true);

        try {
            const [list, allShowtimes] = await Promise.all([
                getCustomerBookings(token, handleSessionExpired),
                getShowtimes().catch(() => [] as Showtime[]),
            ]);
            setBookings(list);
            setShowtimes(new Map(allShowtimes.map((s) => [s.id, s])));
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

    const handleCancel = async () => {
        if (!bookingToCancel) return;
        setCancelling(true);
        setSuccessMessage("");

        try {
            await cancelBooking(bookingToCancel.id, token, handleSessionExpired);
            setSuccessMessage(`Booking #${bookingToCancel.id} was cancelled.`);
            loadBookings();
        } catch (err: any) {
            setListError(err.message || "Failed to cancel booking.");
        } finally {
            setCancelling(false);
            setBookingToCancel(null);
        }
    };

    const now = new Date();
    const startOf = (booking: CustomerBooking) => {
        const showtime = showtimes.get(booking.showtimeId);
        return showtime ? new Date(showtime.startTime) : null;
    };

    // Upcoming = still active and the showtime hasn't started yet. Everything else is history.
    const upcoming = bookings
        .filter((b) => b.status !== "Cancelled" && (startOf(b)?.getTime() ?? Infinity) > now.getTime())
        .sort((a, b) => (startOf(a)?.getTime() ?? 0) - (startOf(b)?.getTime() ?? 0));
    const history = bookings
        .filter((b) => !upcoming.includes(b))
        .sort((a, b) => new Date(b.bookingDate).getTime() - new Date(a.bookingDate).getTime());

    const renderBooking = (booking: CustomerBooking, canCancel: boolean) => {
        const showtime = showtimes.get(booking.showtimeId);
        const start = startOf(booking);
        const cancelled = booking.status === "Cancelled";

        return (
            <div key={booking.id} className={`card nb-movie-card ${canCancel ? "" : "nb-booking-past"}`}>
                <div className="card-body d-flex flex-column flex-sm-row gap-3">
                    <div className="nb-date-tile">
                        {start ? (
                            <>
                                <span className="nb-date-month">{start.toLocaleDateString("en-GB", { month: "short" })}</span>
                                <span className="nb-date-day">{start.getDate()}</span>
                            </>
                        ) : (
                            <i className="bi bi-ticket-perforated fs-4"></i>
                        )}
                    </div>

                    <div className="flex-grow-1 min-w-0">
                        <div className="d-flex flex-wrap align-items-center gap-2 mb-1">
                            <h3 className="h5 fw-semibold mb-0">{showtime?.movieTitle ?? `Showtime #${booking.showtimeId}`}</h3>
                            {cancelled && <span className="badge text-bg-secondary">Cancelled</span>}
                        </div>
                        {start && (
                            <div className="small text-body-secondary mb-1">
                                <i className="bi bi-clock me-1"></i>
                                {start.toLocaleDateString("en-GB", { weekday: "long", day: "numeric", month: "long" })},{" "}
                                {start.toLocaleTimeString("en-GB", { hour: "2-digit", minute: "2-digit" })}
                                {showtime?.auditoriumName && (
                                    <>
                                        <span className="mx-2">·</span>
                                        <i className="bi bi-geo-alt me-1"></i>{showtime.auditoriumName}
                                    </>
                                )}
                            </div>
                        )}
                        <div className="small text-body-secondary">
                            Booking #{booking.id} · booked {new Date(booking.bookingDate).toLocaleDateString("en-GB")}
                        </div>
                    </div>

                    <div className="d-flex flex-sm-column gap-2 align-self-sm-center flex-shrink-0">
                        <Link to={`/bookings/${booking.id}`} className="btn btn-outline-primary btn-sm">
                            <i className="bi bi-receipt me-1"></i>View details
                        </Link>
                        {canCancel && (
                            <button type="button" className="btn btn-outline-danger btn-sm" onClick={() => setBookingToCancel(booking)}>
                                <i className="bi bi-x-circle me-1"></i>Cancel
                            </button>
                        )}
                    </div>
                </div>
            </div>
        );
    };

    return (
        <div className="container py-4">
            <div className="d-flex flex-wrap align-items-end justify-content-between gap-3 mb-4">
                <div>
                    <h1 className="h3 fw-bold mb-1">My Bookings</h1>
                    <p className="text-body-secondary mb-0">
                        {user?.fullName ? `Hi ${user.fullName.split(" ")[0]}! ` : ""}Here are your tickets.
                    </p>
                </div>
                <Link to="/movies" className="btn btn-primary">
                    <i className="bi bi-plus-lg me-2"></i>Book more tickets
                </Link>
            </div>

            {successMessage && (
                <div className="alert alert-success alert-dismissible py-2" role="status">
                    <i className="bi bi-check-circle me-2"></i>{successMessage}
                    <button type="button" className="btn-close" aria-label="Close" onClick={() => setSuccessMessage("")}></button>
                </div>
            )}
            {listError && (
                <div className="alert alert-danger py-2" role="alert">
                    <i className="bi bi-exclamation-circle me-2"></i>{listError}
                </div>
            )}

            {isLoading ? (
                <div className="d-flex align-items-center justify-content-center gap-2 text-body-secondary py-5">
                    <span className="spinner-border spinner-border-sm" aria-hidden="true"></span>
                    <span>Loading bookings...</span>
                </div>
            ) : !listError && bookings.length === 0 ? (
                // Show a clear empty state when the customer has no booking history.
                <div className="text-center py-5">
                    <i className="bi bi-ticket-perforated display-5 text-body-secondary"></i>
                    <p className="text-body-secondary mt-3">You have no bookings yet.</p>
                    <Link to="/movies" className="btn btn-primary">Browse movies</Link>
                </div>
            ) : (
                <>
                    <section className="mb-5">
                        <h2 className="h6 text-uppercase text-body-secondary fw-semibold mb-3">
                            Upcoming ({upcoming.length})
                        </h2>
                        {upcoming.length === 0 ? (
                            <p className="text-body-secondary small">No upcoming bookings.</p>
                        ) : (
                            <div className="d-flex flex-column gap-3">
                                {upcoming.map((b) => renderBooking(b, true))}
                            </div>
                        )}
                    </section>

                    {history.length > 0 && (
                        <section>
                            <h2 className="h6 text-uppercase text-body-secondary fw-semibold mb-3">
                                Past &amp; cancelled ({history.length})
                            </h2>
                            <div className="d-flex flex-column gap-3">
                                {history.map((b) => renderBooking(b, false))}
                            </div>
                        </section>
                    )}
                </>
            )}

            <Modal
                show={bookingToCancel !== null}
                title="Cancel booking"
                onClose={() => setBookingToCancel(null)}
                footer={
                    <>
                        <button type="button" className="btn btn-outline-secondary" onClick={() => setBookingToCancel(null)}>
                            Keep booking
                        </button>
                        <button type="button" className="btn btn-danger" onClick={handleCancel} disabled={cancelling}>
                            {cancelling && <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                            Cancel booking
                        </button>
                    </>
                }
            >
                <p className="mb-0">
                    Are you sure you want to cancel booking <strong>#{bookingToCancel?.id}</strong>
                    {bookingToCancel && showtimes.get(bookingToCancel.showtimeId)?.movieTitle
                        ? <> for <strong>{showtimes.get(bookingToCancel.showtimeId)?.movieTitle}</strong></>
                        : null}
                    ? Your seats will be released.
                </p>
            </Modal>
        </div>
    );
}
