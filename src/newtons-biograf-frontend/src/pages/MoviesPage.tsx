import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { getMovies, type Movie } from "../services/movieService";
import { getShowtimes, type Showtime } from "../services/showtimeService";
import MovieCard from "../components/MovieCard";
import Modal from "../components/Modal";

function formatShowtime(startTime: string) {
    const date = new Date(startTime);
    return {
        day: date.toLocaleDateString("en-GB", { weekday: "short", day: "numeric", month: "short" }),
        time: date.toLocaleTimeString("en-GB", { hour: "2-digit", minute: "2-digit" }),
    };
}

export default function MoviesPage() {
    const [movies, setMovies] = useState<Movie[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState("");

    // Filter options, built from the first (unfiltered) load and kept fixed after that.
    const [genres, setGenres] = useState<string[]>([]);
    const [ageRatings, setAgeRatings] = useState<number[]>([]);
    const [optionsLoaded, setOptionsLoaded] = useState(false);

    // Selected filter values, sent to the backend.
    const [selectedGenre, setSelectedGenre] = useState("");
    const [selectedAgeRating, setSelectedAgeRating] = useState("");
    const [searchTerm, setSearchTerm] = useState("");

    // Reloads the movie list from the backend whenever the selected filters change.
    useEffect(() => {
        async function loadMovies() {
            setIsLoading(true);
            try {
                const data = await getMovies(
                    selectedGenre || undefined,
                    selectedAgeRating ? Number(selectedAgeRating) : undefined
                );
                setMovies(data);
                setError("");

                // The first load is unfiltered, so it's used to build the filter dropdown options.
                if (!optionsLoaded) {
                    setGenres([...new Set(data.map((movie) => movie.genre))].sort());
                    setAgeRatings([...new Set(data.map((movie) => movie.ageRating))].sort((a, b) => a - b));
                    setOptionsLoaded(true);
                }
            } catch (err) {
                console.error(err);
                setError("Could not load movies.");
            } finally {
                setIsLoading(false);
            }
        }

        loadMovies();
    }, [selectedGenre, selectedAgeRating]);

    const filteredMovies = movies.filter((movie) => {
        const search = searchTerm.trim().toLowerCase();

        if (!search) {
            return true;
        }

        return (
            movie.title.toLowerCase().includes(search) ||
            movie.genre.toLowerCase().includes(search)
        );
    });

    // Movie the customer is picking a showtime for (null = modal closed).
    const [bookingMovie, setBookingMovie] = useState<Movie | null>(null);
    const [showtimes, setShowtimes] = useState<Showtime[]>([]);
    const [showtimesLoading, setShowtimesLoading] = useState(false);
    const [showtimesError, setShowtimesError] = useState("");

    const openBooking = async (movie: Movie) => {
        setBookingMovie(movie);
        setShowtimes([]);
        setShowtimesError("");
        setShowtimesLoading(true);
        try {
            const all = await getShowtimes();
            const now = new Date();
            // Only upcoming showtimes for the selected movie, earliest first.
            setShowtimes(
                all
                    .filter((s) => s.movieId === movie.id && new Date(s.startTime) > now)
                    .sort((a, b) => new Date(a.startTime).getTime() - new Date(b.startTime).getTime())
            );
        } catch (err) {
            console.error(err);
            setShowtimesError("Could not load showtimes.");
        } finally {
            setShowtimesLoading(false);
        }
    };

    return (
        <div className="container py-4">
            <div className="mb-4">
                <div>
                    <h1 className="h3 fw-bold mb-1">Movies</h1>
                    <p className="text-body-secondary mb-0">Find a movie and book your seats</p>
                </div>

                <div className="d-flex flex-wrap gap-2 mt-3">
                    <select
                        className="form-select w-auto"
                        aria-label="Genre"
                        value={selectedGenre}
                        onChange={(e) => setSelectedGenre(e.target.value)}
                    >
                        <option value="">All genres</option>
                        {genres.map((genre) => (
                            <option key={genre} value={genre}>
                                {genre}
                            </option>
                        ))}
                    </select>

                    <select
                        className="form-select w-auto"
                        aria-label="Age rating"
                        value={selectedAgeRating}
                        onChange={(e) => setSelectedAgeRating(e.target.value)}
                    >
                        <option value="">All age ratings</option>
                        {ageRatings.map((rating) => (
                            <option key={rating} value={rating}>
                                {rating}+
                            </option>
                        ))}
                    </select>
                </div>
                <div className="mt-3 mb-4">
                    <div className="input-group input-group-lg nb-movie-search">
                        <span className="input-group-text">
                            <i className="bi bi-search"></i>
                        </span>
                        <input
                            type="search"
                            className="form-control"
                            placeholder="Search movies or genres"
                            aria-label="Search movies or genres"
                            value={searchTerm}
                            onChange={(e) => setSearchTerm(e.target.value)}
                        />
                    </div>
                </div>
            </div>

            {/* Keep loading and error states separate from the movie list. */}
            {
                isLoading ? (
                    <div className="d-flex align-items-center gap-2 text-body-secondary py-5 justify-content-center">
                        <span className="spinner-border spinner-border-sm" aria-hidden="true"></span>
                        <span>Loading movies...</span>
                    </div>
                ) : error ? (
                    <div className="alert alert-danger py-2" role="alert">
                        <i className="bi bi-exclamation-circle me-2"></i>{error}
                    </div>
                ) : filteredMovies.length === 0 ? (
                    <p className="text-body-secondary text-center py-5">No movies match the selected filters.</p>
                ) : (
                    <div className="d-flex flex-column gap-3">
                        {filteredMovies.map((movie) => (
                            <MovieCard
                                key={movie.id}
                                movie={movie}
                                actions={
                                    <button type="button" className="btn btn-primary btn-sm" onClick={() => openBooking(movie)}>
                                        <i className="bi bi-ticket-perforated me-1"></i>Book tickets
                                    </button>
                                }
                            />
                        ))}
                    </div>
                )
            }

            <Modal
                show={bookingMovie !== null}
                title={`Showtimes – ${bookingMovie?.title ?? ""}`}
                onClose={() => setBookingMovie(null)}
            >
                {showtimesLoading ? (
                    <div className="d-flex align-items-center gap-2 text-body-secondary">
                        <span className="spinner-border spinner-border-sm" aria-hidden="true"></span>
                        <span>Loading showtimes...</span>
                    </div>
                ) : showtimesError ? (
                    <div className="alert alert-danger py-2 mb-0" role="alert">{showtimesError}</div>
                ) : showtimes.length === 0 ? (
                    <p className="text-body-secondary mb-0">There are no upcoming showtimes for this movie.</p>
                ) : (
                    <div className="list-group">
                        {showtimes.map((showtime) => {
                            const { day, time } = formatShowtime(showtime.startTime);
                            return (
                                <div key={showtime.id} className="list-group-item d-flex align-items-center gap-3">
                                    <div className="nb-showtime-time">{time}</div>
                                    <div className="flex-grow-1 small">
                                        <div className="fw-semibold">{day}</div>
                                        <div className="text-body-secondary">
                                            {showtime.auditoriumName ?? `Auditorium ${showtime.auditoriumId}`} · from {showtime.basePrice} SEK
                                        </div>
                                    </div>
                                    <Link to={`/booking/${showtime.id}`} className="btn btn-primary btn-sm">
                                        Book
                                    </Link>
                                </div>
                            );
                        })}
                    </div>
                )}
            </Modal>
        </div >
    );
}
