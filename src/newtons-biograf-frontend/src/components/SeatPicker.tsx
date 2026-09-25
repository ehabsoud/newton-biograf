import { Seat } from "../services/bookingService";

interface SeatPickerProps {
    seats: Seat[];
    selectedSeatIds: number[];
    onToggle: (seatId: number) => void;
}

// Row 1 (closest to the screen) is shown as "A", row 2 as "B", and so on.
export function rowLetter(rowNumber: number | undefined) {
    return rowNumber ? String.fromCharCode(64 + rowNumber) : "";
}

export function seatLabel(seat: Seat) {
    return `${rowLetter(seat.rowNumber)}${seat.seatNumber}`;
}

export function isVipSeat(seat: Seat) {
    return seat.seatType.toUpperCase() === "VIP";
}

export default function SeatPicker({ seats, selectedSeatIds, onToggle }: SeatPickerProps) {
    // Group seats by row and sort them so the map matches the auditorium layout.
    const rows = new Map<number, Seat[]>();
    for (const seat of seats) {
        rows.set(seat.rowNumber, [...(rows.get(seat.rowNumber) ?? []), seat]);
    }
    const sortedRows = [...rows.entries()]
        .sort(([a], [b]) => a - b)
        .map(([rowNumber, rowSeats]) => ({
            rowNumber,
            seats: rowSeats.sort((a, b) => Number(a.seatNumber) - Number(b.seatNumber)),
        }));

    return (
        <div className="nb-seat-picker">
            <div className="nb-screen" aria-hidden="true">
                <span>Screen</span>
            </div>

            <div className="nb-seat-rows">
                {sortedRows.map(({ rowNumber, seats: rowSeats }) => (
                    <div key={rowNumber} className="nb-seat-row">
                        <span className="nb-row-label">{rowLetter(rowNumber)}</span>
                        {rowSeats.map((seat) => {
                            const selected = selectedSeatIds.includes(seat.id);
                            const classes = [
                                "nb-seat",
                                isVipSeat(seat) && "nb-seat-vip",
                                selected && "nb-seat-selected",
                                !seat.isAvailable && "nb-seat-booked",
                            ].filter(Boolean).join(" ");

                            return (
                                <button
                                    key={seat.id}
                                    type="button"
                                    className={classes}
                                    disabled={!seat.isAvailable}
                                    aria-pressed={selected}
                                    aria-label={`Seat ${seatLabel(seat)}, ${seat.seatType}, ${seat.price} SEK${seat.isAvailable ? "" : ", booked"}`}
                                    title={`${seatLabel(seat)} · ${seat.seatType} · ${seat.price} SEK`}
                                    onClick={() => onToggle(seat.id)}
                                >
                                    {seat.isAvailable ? seat.seatNumber : <i className="bi bi-x-lg"></i>}
                                </button>
                            );
                        })}
                        <span className="nb-row-label">{rowLetter(rowNumber)}</span>
                    </div>
                ))}
            </div>

            <div className="nb-seat-legend">
                <span><span className="nb-seat nb-seat-sample"></span>Available</span>
                <span><span className="nb-seat nb-seat-vip nb-seat-sample"></span>VIP</span>
                <span><span className="nb-seat nb-seat-selected nb-seat-sample"></span>Selected</span>
                <span><span className="nb-seat nb-seat-booked nb-seat-sample"></span>Booked</span>
            </div>
        </div>
    );
}
