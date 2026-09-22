import { useEffect, useState } from "react";
import {
    getShowtimes,
    type Showtime,
} from "../services/showtimeService";

export default function ShowtimesPage() {
    const [showtimes, setShowtimes] = useState<Showtime[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState("");

    // Filter state - all optional, an empty value means "no restriction".
    const [dateFilter, setDateFilter] = useState("");
    const [auditoriumFilter, setAuditoriumFilter] = useState("");
    const [genreInput, setGenreInput] = useState("");
    const [genreFilter, setGenreFilter] = useState("");

    useEffect(() => {
        const timeout = setTimeout(() => setGenreFilter(genreInput), 300);
        return () => clearTimeout(timeout);
    }, [genreInput]);

    // Load the public showtime list when the page is first opened.
    useEffect(() => {
        async function loadShowtimes() {
            setIsLoading(true);
            setError("");
            try {
                const data = await getShowtimes({
                    date: dateFilter || undefined,
                    auditoriumId: auditoriumFilter ? Number(auditoriumFilter) : undefined,
                    genre: genreFilter || undefined,
                });
                setShowtimes(data);
            } catch (err) {
                console.error(err);
                setError("Could not load showtimes.");
            } finally {
                setIsLoading(false);
            }
        }

        loadShowtimes();
    }, [dateFilter, auditoriumFilter, genreFilter]);

    return (
        <div>
            <h1>Showtimes</h1>

            <div style={{ display: "flex", gap: "1rem", marginBottom: "1rem" }}>
                <label>
                    Date:{" "}
                    <input
                        type="date"
                        value={dateFilter}
                        onChange={(e) => setDateFilter(e.target.value)}
                    />
                </label>

                <label>
                    Auditorium:{" "}
                    <input
                        type="number"
                        min={1}
                        value={auditoriumFilter}
                        onChange={(e) => setAuditoriumFilter(e.target.value)}
                        placeholder="Any"
                    />
                </label>

                <label>
                    Genre:{" "}
                    <input
                        type="text"
                        value={genreInput}
                        onChange={(e) => setGenreInput(e.target.value)}
                        placeholder="Any"
                    />
                </label>

                <button
                    onClick={() => {
                        setDateFilter("");
                        setAuditoriumFilter("");
                        setGenreInput("");
                    }}
                >
                    Clear filters
                </button>
            </div>

            {error ? (
                <p>{error}</p>
            ) : isLoading ? (
                <p>Loading showtimes...</p>
            ) : showtimes.length === 0 ? (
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