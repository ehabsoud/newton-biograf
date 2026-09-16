import { useState, useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { getSeatAvailability, createBooking, Seat } from "../services/bookingService";
import SeatPicker from "../components/SeatPicker";

export default function BookingPage() {
    const { showtimeId } = useParams<{ showtimeId: string }>();
    const navigate = useNavigate();
    const { token, handleSessionExpired } = useAuth();

    const [seats, setSeats] = useState<Seat[]>([]);
    const [selectedSeatIds, setSelectedSeatIds] = useState<number[]>([]);
    const [listError, setListError] = useState("");
    const [submitting, setSubmitting] = useState(false);

    const showtimeIdNum = Number(showtimeId);

    useEffect(() => {
        const loadSeats = async () => {
            setListError("");
            try {
                const data = await getSeatAvailability(showtimeIdNum, token, handleSessionExpired);
                setSeats(data);
            } catch (err: any) {
                setListError(err.message || "Failed to load seats.");
            }
        };

        loadSeats();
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

    return (
        <div>
            <h1>BookingPage</h1>
            {listError && <p style={{ color: "red" }}>{listError}</p>}
            <SeatPicker seats={seats} selectedSeatIds={selectedSeatIds} onToggle={handleToggle} />
            <button type="button" onClick={handleBook} disabled={selectedSeatIds.length === 0 || submitting}>
                Boka
            </button>
        </div>
    );
}