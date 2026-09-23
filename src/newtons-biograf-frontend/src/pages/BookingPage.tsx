import { useState, useEffect } from "react";
import { Link, useParams, useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { getSeatAvailability, createBooking, Seat } from "../services/bookingService";
import { getShowtimes, type Showtime } from "../services/showtimeService";
import SeatPicker, { isVipSeat, seatLabel } from "../components/SeatPicker";

export default function BookingPage() {
    const { showtimeId } = useParams<{ showtimeId: string }>();
    const navigate = useNavigate();
    const { token, handleSessionExpired } = useAuth();

    const [seats, setSeats] = useState<Seat[]>([]);
    const [showtime, setShowtime] = useState<Showtime | null>(null);
    const [selectedSeatIds, setSelectedSeatIds] = useState<number[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [listError, setListError] = useState("");
    const [submitting, setSubmitting] = useState(false);

    const showtimeIdNum = Number(showtimeId);

    useEffect(() => {
        const loadSeats = async () => {
            setListError("");
            setIsLoading(true);
            try {
                const data = await getSeatAvailability(showtimeIdNum, token, handleSessionExpired);
                setSeats(data);
            } catch (err: any) {
                setListError(err.message || "Failed to load seats.");
            } finally {
                setIsLoading(false);
            }
        };

        // Showtime details (movie, time, auditorium) are only used for the page header,
        // so a failure here should not block seat selection.
        const loadShowtime = async () => {
            try {
                const all = await getShowtimes();
                setShowtime(all.find((s) => s.id === showtimeIdNum) ?? null);
            } catch (err) {
                console.error(err);
            }
        };

        loadSeats();
        loadShowtime();
    }, [showtimeIdNum]);

    const handleToggle = (seatId: number) => {
        setSelectedSeatIds((prev) =>
            prev.includes(seatId) ? prev.filter((id) => id !== seatId) : [...prev, seatId]
        );
    };

    const handleBook = async () => {
        setListError("");
        setSubmitting(true);
        try {
            await createBooking(showtimeIdNum, selectedSeatIds, token, handleSessionExpired);
            navigate("/profile");
        } catch (err: any) {
            setListError(err.message || "Failed to create booking.");
        } finally {
            setSubmitting(false);
        }
    };

    const selectedSeats = seats.filter((seat) => selectedSeatIds.includes(seat.id));
    const standardSeats = selectedSeats.filter((seat) => !isVipSeat(seat));
    const vipSeats = selectedSeats.filter((seat) => isVipSeat(seat));
    const standardTotal = standardSeats.reduce((sum, seat) => sum + seat.price, 0);
    const vipTotal = vipSeats.reduce((sum, seat) => sum + seat.price, 0);
    const totalPrice = standardTotal + vipTotal;

    const startTime = showtime ? new Date(showtime.startTime) : null;

    return (
        <div className="container py-4">
            <Link to="/movies" className="small text-decoration-none">
                <i className="bi bi-arrow-left me-1"></i>Back to movies
            </Link>

            <div className="mt-2 mb-4">
                <h1 className="h3 fw-bold mb-1">{showtime?.movieTitle ?? "Book tickets"}</h1>
                {startTime && (
                    <p className="text-body-secondary mb-0">
                        <i className="bi bi-calendar3 me-1"></i>
                        {startTime.toLocaleDateString("en-GB", { weekday: "long", day: "numeric", month: "long" })}
                        <i className="bi bi-clock ms-3 me-1"></i>
                        {startTime.toLocaleTimeString("en-GB", { hour: "2-digit", minute: "2-digit" })}
                        <i className="bi bi-geo-alt ms-3 me-1"></i>
                        {showtime?.auditoriumName ?? `Auditorium ${showtime?.auditoriumId}`}
                    </p>
                )}
            </div>

            {listError && (
                <div className="alert alert-danger py-2" role="alert">
                    <i className="bi bi-exclamation-circle me-2"></i>{listError}
                </div>
            )}

            <div className="row g-4">
                <div className="col-lg-8">
                    <div className="card nb-panel">
                        <div className="card-body p-3 p-sm-4">
                            <h2 className="h6 text-uppercase text-body-secondary fw-semibold mb-3">Choose your seats</h2>
                            {isLoading ? (
                                <div className="d-flex align-items-center justify-content-center gap-2 text-body-secondary py-5">
                                    <span className="spinner-border spinner-border-sm" aria-hidden="true"></span>
                                    <span>Loading seats...</span>
                                </div>
                            ) : (
                                <SeatPicker seats={seats} selectedSeatIds={selectedSeatIds} onToggle={handleToggle} />
                            )}
                        </div>
                    </div>
                </div>

                <div className="col-lg-4">
                    <div className="card nb-panel nb-summary">
                        <div className="card-body p-4">
                            <h2 className="h6 text-uppercase text-body-secondary fw-semibold mb-3">Your booking</h2>

                            {selectedSeats.length === 0 ? (
                                <p className="text-body-secondary small mb-4">
                                    Select one or more seats in the seat map to continue.
                                </p>
                            ) : (
                                <>
                                    <div className="d-flex flex-wrap gap-2 mb-3">
                                        {selectedSeats.map((seat) => (
                                            <span key={seat.id} className="badge nb-badge fs-6">
                                                {seatLabel(seat)}
                                            </span>
                                        ))}
                                    </div>

                                    <ul className="list-unstyled small mb-3">
                                        {standardSeats.length > 0 && (
                                            <li className="d-flex justify-content-between mb-1">
                                                <span>Standard × {standardSeats.length}</span>
                                                <span>{standardTotal} SEK</span>
                                            </li>
                                        )}
                                        {vipSeats.length > 0 && (
                                            <li className="d-flex justify-content-between mb-1">
                                                <span>VIP × {vipSeats.length}</span>
                                                <span>{vipTotal} SEK</span>
                                            </li>
                                        )}
                                    </ul>
                                </>
                            )}

                            <div className="d-flex justify-content-between align-items-baseline border-top pt-3 mb-3">
                                <span className="fw-semibold">Total</span>
                                <span className="fs-4 fw-bold">{totalPrice} SEK</span>
                            </div>

                            <button
                                type="button"
                                className="btn btn-primary btn-lg w-100"
                                onClick={handleBook}
                                disabled={selectedSeatIds.length === 0 || submitting}
                            >
                                {submitting && <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                                {selectedSeats.length > 1 ? `Book ${selectedSeats.length} seats` : "Book"}
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
}
