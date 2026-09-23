import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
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

    const hasFilters = dateFilter !== "" || auditoriumFilter !== "" || genreInput !== "";
    const now = new Date();

    // Group showtimes by day (earliest first) so the list reads like a cinema programme.
    const days = new Map<string, Showtime[]>();
    [...showtimes]
        .sort((a, b) => new Date(a.startTime).getTime() - new Date(b.startTime).getTime())
        .forEach((showtime) => {
            const day = showtime.startTime.slice(0, 10);
            days.set(day, [...(days.get(day) ?? []), showtime]);
        });

    return (
        <div className="container py-4">
            <div className="mb-4">
                <h1 className="h3 fw-bold mb-1">Showtimes</h1>
                <p className="text-body-secondary mb-0">See what's playing and pick a time that suits you</p>
            </div>

            <div className="card nb-panel mb-4">
                <div className="card-body">
                    <div className="row g-3 align-items-end">
                        <div className="col-sm-6 col-lg-3">
                            <label htmlFor="filter-date" className="form-label small text-body-secondary">Date</label>
                            <input
                                id="filter-date"
                                type="date"
                                className="form-control"
                                value={dateFilter}
                                onChange={(e) => setDateFilter(e.target.value)}
                            />
                        </div>
                        <div className="col-sm-6 col-lg-3">
                            <label htmlFor="filter-auditorium" className="form-label small text-body-secondary">Auditorium</label>
                            <input
                                id="filter-auditorium"
                                type="number"
                                className="form-control"
                                min={1}
                                value={auditoriumFilter}
                                onChange={(e) => setAuditoriumFilter(e.target.value)}
                                placeholder="Any"
                            />
                        </div>
                        <div className="col-sm-6 col-lg-3">
                            <label htmlFor="filter-genre" className="form-label small text-body-secondary">Genre</label>
                            <input
                                id="filter-genre"
                                type="text"
                                className="form-control"
                                value={genreInput}
                                onChange={(e) => setGenreInput(e.target.value)}
                                placeholder="Any"
                            />
                        </div>
                        <div className="col-sm-6 col-lg-3">
                            <button
                                type="button"
                                className="btn btn-outline-secondary w-100"
                                disabled={!hasFilters}
                                onClick={() => {
                                    setDateFilter("");
                                    setAuditoriumFilter("");
                                    setGenreInput("");
                                }}
                            >
                                <i className="bi bi-x-lg me-2"></i>Clear filters
                            </button>
                        </div>
                    </div>
                </div>
            </div>

            {error ? (
                <div className="alert alert-danger py-2" role="alert">
                    <i className="bi bi-exclamation-circle me-2"></i>{error}
                </div>
            ) : isLoading ? (
                <div className="d-flex align-items-center justify-content-center gap-2 text-body-secondary py-5">
                    <span className="spinner-border spinner-border-sm" aria-hidden="true"></span>
                    <span>Loading showtimes...</span>
                </div>
            ) : showtimes.length === 0 ? (
                <p className="text-body-secondary text-center py-5">No showtimes are currently available.</p>
            ) : (
                <div className="d-flex flex-column gap-4">
                    {[...days.entries()].map(([day, dayShowtimes]) => (
                        <section key={day}>
                            <h2 className="h6 text-uppercase text-body-secondary fw-semibold mb-2">
                                {new Date(`${day}T00:00:00`).toLocaleDateString("en-GB", {
                                    weekday: "long",
                                    day: "numeric",
                                    month: "long",
                                })}
                            </h2>
                            <div className="d-flex flex-column gap-2">
                                {dayShowtimes.map((showtime) => {
                                    const startTime = new Date(showtime.startTime);
                                    const hasStarted = startTime <= now;

                                    return (
                                        <div key={showtime.id} className={`card nb-movie-card ${hasStarted ? "opacity-50" : ""}`}>
                                            <div className="card-body d-flex align-items-center gap-3 py-3">
                                                <div className="nb-showtime-time">
                                                    {startTime.toLocaleTimeString("en-GB", { hour: "2-digit", minute: "2-digit" })}
                                                </div>
                                                <div className="flex-grow-1 min-w-0">
                                                    <div className="fw-semibold text-truncate">{showtime.movieTitle}</div>
                                                    <div className="small text-body-secondary">
                                                        <i className="bi bi-geo-alt me-1"></i>
                                                        <span>{showtime.auditoriumName}</span>
                                                        <span className="mx-2">·</span>
                                                        from {showtime.basePrice} SEK
                                                    </div>
                                                </div>
                                                {hasStarted ? (
                                                    <span className="badge text-bg-secondary">Started</span>
                                                ) : (
                                                    <Link to={`/booking/${showtime.id}`} className="btn btn-primary btn-sm flex-shrink-0">
                                                        Book
                                                    </Link>
                                                )}
                                            </div>
                                        </div>
                                    );
                                })}
                            </div>
                        </section>
                    ))}
                </div>
            )}
        </div>
    );
}
