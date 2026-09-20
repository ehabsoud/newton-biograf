import { useEffect, useState } from "react";
import {
    getShowtimes,
    type Showtime,
} from "../services/showtimeService";

export default function ShowtimesPage() {
    const [showtimes, setShowtimes] = useState<Showtime[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState("");

    // Load the public showtime list when the page is first opened.
    useEffect(() => {
        async function loadShowtimes() {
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

    if (isLoading) {
        return <p>Loading showtimes...</p>;
    }

    if (error) {
        return <p>{error}</p>;
    }

    return (
        <div>
            <h1>Showtimes</h1>

            {showtimes.length === 0 ? (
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
                        {showtimes.map((showtime) => {
                            const startTime = new Date(showtime.startTime);

                            return (
                                <tr key={showtime.id}>
                                    <td>{showtime.movieTitle}</td>
                                    <td>{showtime.auditoriumName}</td>
                                    <td>{startTime.toLocaleDateString()}</td>
                                    <td>
                                        {startTime.toLocaleTimeString([], {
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