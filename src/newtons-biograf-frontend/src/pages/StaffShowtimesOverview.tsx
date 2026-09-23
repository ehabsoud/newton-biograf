import { useEffect, useState } from "react";
import {
    getShowtimes,
    type Showtime,
} from "../services/showtimeService";

// Read-only overview for staff, backed by the same public endpoint the
// visitor-facing ShowtimesPage uses - no auth token needed for the fetch.
export default function StaffShowtimesOverview() {
    const [showtimes, setShowtimes] = useState<Showtime[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState("");

    useEffect(() => {
        async function loadShowtimes() {
            setIsLoading(true);
            setError("");
            try {
                const data = await getShowtimes();
                setShowtimes(data);
            } catch (err) {
                console.error(err);
                setError("Could not load showtimes.");
            } finally {
                setIsLoading(false);
            }
        }

        loadShowtimes();
    }, []);

    const sortedShowtimes = [...showtimes].sort((a, b) =>
        a.startTime.localeCompare(b.startTime)
    );

    return (
        <div>
            <h1>Showtimes overview</h1>

            {error ? (
                <p>{error}</p>
            ) : isLoading ? (
                <p>Loading showtimes...</p>
            ) : sortedShowtimes.length === 0 ? (
                <p>No showtimes are currently available.</p>
            ) : (
                <table border={1} cellPadding={8} style={{ borderCollapse: "collapse" }}>
                    <thead>
                        <tr>
                            <th>Movie</th>
                            <th>Auditorium</th>
                            <th>Date</th>
                            <th>Time</th>
                        </tr>
                    </thead>
                    <tbody>
                        {sortedShowtimes.map((showtime) => {
                            const startTime = new Date(showtime.startTime);

                            return (
                                <tr key={showtime.id}>
                                    <td>{showtime.movieTitle}</td>
                                    <td>{showtime.auditoriumName}</td>
                                    <td>{startTime.toLocaleDateString("sv-SE")}</td>
                                    <td>
                                        {startTime.toLocaleTimeString("sv-SE", {
                                            hour: "2-digit",
                                            minute: "2-digit",
                                        })}
                                    </td>
                                </tr>
                            );
                        })}
                    </tbody>
                </table>
            )}
        </div>
    );
}
