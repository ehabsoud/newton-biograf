import { useEffect, useState } from "react";
import { getMovies, type Movie } from "../services/movieService";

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

    // Keep loading and error states separate from the movie list.
    if (isLoading) {
        return <p>Loading movies...</p>;
    }

    if (error) {
        return <p>{error}</p>;
    }

    return (
        <div>
            <h1>Movies</h1>

            <div>
                <label>
                    Genre:
                    <select value={selectedGenre} onChange={(e) => setSelectedGenre(e.target.value)}>
                        <option value="">All genres</option>
                        {genres.map((genre) => (
                            <option key={genre} value={genre}>
                                {genre}
                            </option>
                        ))}
                    </select>
                </label>

                <label>
                    Age rating:
                    <select value={selectedAgeRating} onChange={(e) => setSelectedAgeRating(e.target.value)}>
                        <option value="">All age ratings</option>
                        {ageRatings.map((rating) => (
                            <option key={rating} value={rating}>
                                {rating}
                            </option>
                        ))}
                    </select>
                </label>
            </div>

            {/* Show an empty state instead of an empty movie list. */}
            {movies.length === 0 ? (
                <p>No movies match the selected filters.</p>
            ) : (
                <div>
                    {movies.map((movie) => (
                        <article key={movie.id}>
                            <h2>{movie.title}</h2>

                            <p>
                                <strong>Genre:</strong> {movie.genre}
                            </p>

                            <p>
                                <strong>Duration:</strong> {movie.durationMinutes} minutes
                            </p>

                            <p>
                                <strong>Age rating:</strong> {movie.ageRating}
                            </p>

                            <p>{movie.description}</p>
                        </article>
                    ))}
                </div>
            )}
        </div>
    );
}