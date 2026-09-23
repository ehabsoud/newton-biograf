import { ReactNode } from "react";
import type { Movie } from "../services/movieService";

interface MovieCardProps {
    movie: Movie;
    // Buttons shown on the right side of the card (e.g. edit/delete for admins, book for customers).
    actions?: ReactNode;
}

export default function MovieCard({ movie, actions }: MovieCardProps) {
    return (
        <article className="card nb-movie-card">
            <div className="card-body d-flex flex-column flex-md-row gap-3">
                <div className="nb-movie-icon d-flex overflow-hidden p-0" style={{ width: "90px", height: "135px" }}>
                    {movie.posterUrl ? (
                        <img
                            src={movie.posterUrl}
                            alt=""
                            className="w-100 h-100"
                            style={{ objectFit: "cover" }}
                        />
                    ) : (
                        <i className="bi bi-film fs-2"></i>
                    )}
                </div>

                <div className="flex-grow-1 min-w-0">
                    <h2 className="h5 fw-semibold mb-2">{movie.title}</h2>
                    <div className="d-flex flex-wrap gap-2 mb-2">
                        <span className="badge nb-badge">{movie.genre}</span>
                        <span className="badge nb-badge">
                            <i className="bi bi-clock me-1"></i>{movie.durationMinutes} min
                        </span>
                        <span className="badge nb-badge">{movie.ageRating}+</span>
                    </div>
                    {movie.description && (
                        <p className="text-body-secondary small mb-0">{movie.description}</p>
                    )}
                </div>

                {actions && (
                    <div className="d-flex flex-md-column gap-2 align-self-md-center flex-shrink-0">
                        {actions}
                    </div>
                )}
            </div>
        </article>
    );
}
