import { useEffect, useState } from "react";
import { getMovies, type Movie } from "../services/movieService";

export default function MoviesPage() {
    const [movies, setMovies] = useState<Movie[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState("");

    // Load the public movie list when the page is first opened.
    useEffect(() => {
        async function loadMovies() {
            try {
                const data = await getMovies();
                setMovies(data);
            } catch (err) {
                console.error(err);
                setError("Could not load movies.");
            } finally {
                setIsLoading(false);
            }
        }

        loadMovies();
    }, []);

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

            {/* Show an empty state instead of an empty movie list. */}
            {movies.length === 0 ? (
                <p>No movies are currently available.</p>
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