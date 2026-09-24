import { useState, useEffect } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import Modal from "../components/Modal";
import MovieCard from "../components/MovieCard";
import {
    getMovies,
    createMovie,
    updateMovie,
    deleteMovie,
    searchMovies,
    Movie,
    MovieInput,
    TmdbMovieResult,
} from "../services/movieService";

const emptyForm: MovieInput = {
    title: "",
    description: "",
    durationMinutes: 0,
    genre: "",
    ageRating: 0,
    posterUrl: null,
};

export default function AdminMovies() {
    const { token, handleSessionExpired } = useAuth();

    const [movies, setMovies] = useState<Movie[]>([]);
    const [listError, setListError] = useState("");
    const [successMessage, setSuccessMessage] = useState("");

    // The movie modal is used for both adding and editing.
    // editingId is null while adding a new movie, or the movie's id while editing one.
    const [showMovieModal, setShowMovieModal] = useState(false);
    const [editingId, setEditingId] = useState<number | null>(null);
    const [form, setForm] = useState<MovieInput>(emptyForm);
    const [formError, setFormError] = useState("");
    const [saving, setSaving] = useState(false);

    const [movieToDelete, setMovieToDelete] = useState<Movie | null>(null);
    const [deleting, setDeleting] = useState(false);

    const [searchQuery, setSearchQuery] = useState("");
    const [searchResults, setSearchResults] = useState<TmdbMovieResult[]>([]);
    const [searching, setSearching] = useState(false);
    const [searchError, setSearchError] = useState("");

    const loadMovies = async () => {
        setListError("");
        try {
            const list = await getMovies();
            setMovies(list);
        } catch (err: any) {
            setListError(err.message || "Failed to load movies.");
        }
    };

    useEffect(() => {
        loadMovies();
    }, []);

    const openAdd = () => {
        setEditingId(null);
        setForm(emptyForm);
        setFormError("");
        setSearchQuery("");
        setSearchResults([]);
        setSearchError("");
        setShowMovieModal(true);
    };

    const openEdit = (movie: Movie) => {
        setEditingId(movie.id);
        setForm({
            title: movie.title,
            description: movie.description,
            durationMinutes: movie.durationMinutes,
            genre: movie.genre,
            ageRating: movie.ageRating,
            posterUrl: movie.posterUrl,
        });
        setFormError("");
        setSearchQuery("");
        setSearchResults([]);
        setSearchError("");
        setShowMovieModal(true);
    };

    const closeMovieModal = () => {
        setShowMovieModal(false);
        setEditingId(null);
        setForm(emptyForm);
        setFormError("");
        setSearchQuery("");
        setSearchResults([]);
        setSearchError("");
    };

    const handleSearch = async () => {
        if (!searchQuery.trim()) return;
        setSearching(true);
        setSearchError("");
        try {
            const results = await searchMovies(searchQuery, token, handleSessionExpired);
            setSearchResults(results);
        } catch (err: any) {
            setSearchError(err.message || "Search failed. Please try again.");
        } finally {
            setSearching(false);
        }
    };

// Fills the form with a TMDB result's data (used when adding a movie).
    const handleSelectResult = (result: TmdbMovieResult) => {
        setForm({
            ...form,
            title: result.title,
            description: result.description,
            posterUrl: result.posterUrl,
            genre: result.genre || form.genre,
            durationMinutes: result.durationMinutes || form.durationMinutes,
        });
        setSearchResults([]);
        setSearchQuery("");
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setFormError("");
        setSuccessMessage("");
        setSaving(true);

        try {
            if (editingId === null) {
                await createMovie(form, token, handleSessionExpired);
                setSuccessMessage(`"${form.title}" was added.`);
            } else {
                await updateMovie(editingId, form, token, handleSessionExpired);
                setSuccessMessage(`"${form.title}" was updated.`);
            }
            closeMovieModal();
            loadMovies();
        } catch (err: any) {
            setFormError(err.message || "Failed to save movie. Please try again.");
        } finally {
            setSaving(false);
        }
    };

    const handleDelete = async () => {
        if (!movieToDelete) return;
        setDeleting(true);
        setSuccessMessage("");

        try {
            await deleteMovie(movieToDelete.id, token, handleSessionExpired);
            setSuccessMessage(`"${movieToDelete.title}" was deleted.`);
            loadMovies();
        } catch (err: any) {
            setListError(err.message || "Failed to delete movie.");
        } finally {
            setDeleting(false);
            setMovieToDelete(null);
        }
    };

    return (
        <div className="container py-4">
            <Link to="/admin" className="small text-decoration-none">
                <i className="bi bi-arrow-left me-1"></i>Back to Admin Dashboard</Link>
            <div className="d-flex flex-wrap align-items-center justify-content-between gap-3 mt-2 mb-4">
                <div>
                    <h1 className="h3 fw-bold mb-1">Movie Management</h1>
                    <p className="text-body-secondary mb-0">
                        {movies.length} {movies.length === 1 ? "movie" : "movies"} in the register
                    </p>
                </div>
                <button type="button" className="btn btn-primary" onClick={openAdd}>
                    <i className="bi bi-plus-lg me-2"></i>Add movie
                </button>
            </div>

            {successMessage && (
                <div className="alert alert-success alert-dismissible py-2" role="status">
                    <i className="bi bi-check-circle me-2"></i>{successMessage}
                    <button type="button" className="btn-close" aria-label="Close" onClick={() => setSuccessMessage("")}></button>
                </div>
            )}
            {listError && (
                <div className="alert alert-danger py-2" role="alert">
                    <i className="bi bi-exclamation-circle me-2"></i>{listError}
                </div>
            )}

            <div className="d-flex flex-column gap-3">
                {movies.map((movie) => (
                    <MovieCard
                        key={movie.id}
                        movie={movie}
                        actions={
                            <>
                                <button type="button" className="btn btn-outline-primary btn-sm" onClick={() => openEdit(movie)}>
                                    <i className="bi bi-pencil me-1"></i>Edit
                                </button>
                                <button type="button" className="btn btn-outline-danger btn-sm" onClick={() => setMovieToDelete(movie)}>
                                    <i className="bi bi-trash me-1"></i>Delete
                                </button>
                            </>
                        }
                    />
                ))}

                {movies.length === 0 && !listError && (
                    <p className="text-body-secondary text-center py-5">No movies yet. Add one to get started.</p>
                )}
            </div>

            <Modal
                show={showMovieModal}
                title={editingId === null ? "Add movie" : `Edit "${movies.find((m) => m.id === editingId)?.title}"`}
                onClose={closeMovieModal}
                size="lg"
                footer={
                    <>
                        <button type="button" className="btn btn-outline-secondary" onClick={closeMovieModal}>
                            Cancel
                        </button>
                        <button type="submit" form="movie-form" className="btn btn-primary" disabled={saving}>
                            {saving && <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                            {editingId === null ? "Add movie" : "Save changes"}
                        </button>
                    </>
                }
            >
                <form id="movie-form" onSubmit={handleSubmit}>
                    {editingId === null && (
                        <div className="mb-3 p-3 border rounded bg-body-tertiary">
                            <label htmlFor="tmdbSearch" className="form-label fw-semibold">
                                Search TMDB (optional)
                            </label>
                            <div className="d-flex gap-2">
                                <input
                                    type="text"
                                    id="tmdbSearch"
                                    className="form-control"
                                    placeholder="e.g. Inception"
                                    value={searchQuery}
                                    onChange={(e) => setSearchQuery(e.target.value)}
                                    onKeyDown={(e) => {
                                        if (e.key === "Enter") {
                                            e.preventDefault();
                                            handleSearch();
                                        }
                                    }}
                                />
                                <button
                                    type="button"
                                    className="btn btn-outline-secondary"
                                    onClick={handleSearch}
                                    disabled={searching || !searchQuery.trim()}
                                >
                                    {searching ? (
                                        <span className="spinner-border spinner-border-sm" aria-hidden="true"></span>
                                    ) : (
                                        "Search"
                                    )}
                                </button>
                            </div>

                            {searchError && (
                                <p className="text-danger small mt-2 mb-0">{searchError}</p>
                            )}

                            {searchResults.length > 0 && (
                                <div className="d-flex flex-column gap-2 mt-3" style={{ maxHeight: "240px", overflowY: "auto" }}>
                                    {searchResults.map((result, index) => (
                                        <button
                                            type="button"
                                            key={index}
                                            className="btn btn-outline-secondary d-flex align-items-center gap-2 text-start"
                                            onClick={() => handleSelectResult(result)}
                                        >
                                            <img
                                                src={result.posterUrl || "/no-poster.svg"}
                                                alt=""
                                                style={{ width: "40px", height: "60px", objectFit: "cover" }}
                                            />
                                            <span>{result.title}</span>
                                        </button>
                                    ))}
                                </div>
                            )}
                        </div>
                    )}
                    <div className="mb-3">
                        <label htmlFor="title" className="form-label">Title</label>
                        <input
                            type="text"
                            id="title"
                            className="form-control"
                            value={form.title}
                            onChange={(e) => setForm({ ...form, title: e.target.value })}
                            maxLength={200}
                            required
                            autoFocus
                        />
                    </div>

                    <div className="mb-3">
                        <label htmlFor="description" className="form-label">Description</label>
                        <textarea
                            id="description"
                            className="form-control"
                            rows={4}
                            value={form.description}
                            onChange={(e) => setForm({ ...form, description: e.target.value })}
                            maxLength={2000}
                        />
                    </div>

                    <div className="row g-3">
                        <div className="col-md-6">
                            <label htmlFor="genre" className="form-label">Genre</label>
                            <input
                                type="text"
                                id="genre"
                                className="form-control"
                                value={form.genre}
                                onChange={(e) => setForm({ ...form, genre: e.target.value })}
                                maxLength={100}
                                required
                            />
                        </div>
                        <div className="col-6 col-md-3">
                            <label htmlFor="durationMinutes" className="form-label">Duration (min)</label>
                            <input
                                type="number"
                                id="durationMinutes"
                                className="form-control"
                                value={form.durationMinutes === 0 ? "" : form.durationMinutes}
                                onChange={(e) => setForm({ ...form, durationMinutes: e.target.value === "" ? 0 : Number(e.target.value) })}
                                min={1}
                                max={600}
                                required
                            />
                        </div>
                        <div className="col-6 col-md-3">
                            <label htmlFor="ageRating" className="form-label">Age rating</label>
                            <input
                                type="number"
                                id="ageRating"
                                className="form-control"
                                value={form.ageRating === 0 ? "" : form.ageRating}
                                onChange={(e) => setForm({ ...form, ageRating: e.target.value === "" ? 0 : Number(e.target.value) })}
                                min={0}
                                max={18}
                                required
                            />
                        </div>
                    </div>

                    {formError && (
                        <div className="alert alert-danger py-2 small mt-3 mb-0" role="alert">
                            <i className="bi bi-exclamation-circle me-2"></i>{formError}
                        </div>
                    )}
                </form>
            </Modal>

            <Modal
                show={movieToDelete !== null}
                title="Delete movie"
                onClose={() => setMovieToDelete(null)}
                footer={
                    <>
                        <button type="button" className="btn btn-outline-secondary" onClick={() => setMovieToDelete(null)}>
                            Cancel
                        </button>
                        <button type="button" className="btn btn-danger" onClick={handleDelete} disabled={deleting}>
                            {deleting && <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                            Delete
                        </button>
                    </>
                }
            >
                <p className="mb-0">
                    Are you sure you want to delete <strong>{movieToDelete?.title}</strong>? This cannot be undone.
                </p>
            </Modal>
        </div>
    );
}