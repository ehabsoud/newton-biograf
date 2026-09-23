import { Seat } from "../services/bookingService";

interface SeatPickerProps {
    seats: Seat[];
    selectedSeatIds: number[];
    onToggle: (seatId: number) => void;
}

export default function SeatPicker({ seats, selectedSeatIds, onToggle }: SeatPickerProps) {
    return (
        <table border={1} cellPadding={8} style={{ borderCollapse: "collapse" }}>
            <thead>
            <tr>
                <th>Seat</th>
                <th>Type</th>
                <th>Price</th>
                <th>Available</th>
                <th>Select</th>
            </tr>
            </thead>
            <tbody>
            {seats.map((seat) => (
                <tr key={seat.id}>
                    <td>{seat.seatNumber}</td>
                    <td>{seat.seatType}</td>
                    <td>{seat.price} kr</td>
                    <td>{seat.isAvailable ? "Yes" : "No"}</td>
                    <td>
                        <input
                            type="checkbox"
                            checked={selectedSeatIds.includes(seat.id)}
                            disabled={!seat.isAvailable}
                            onChange={() => onToggle(seat.id)}
                        />
                    </td>
                </tr>
            ))}
            </tbody>
        </table>
    );
}