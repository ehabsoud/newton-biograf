import { useState, useEffect } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import Modal from "../components/Modal";
import { getMovies, Movie } from "../services/movieService";
import { getAuditoriums, Auditorium } from "../services/auditoriumService";
import { getShowtimes, createShowtime, updateShowtime, deleteShowtime, Showtime } from "../services/showtimeService";

const DEFAULT_PRICE = 120;

interface ShowtimeForm {
    movieId: string;
    auditoriumId: string;
    date: string;
    time: string;
    basePrice: number;
}

const emptyForm: ShowtimeForm = {
    movieId: "",
    auditoriumId: "",
    date: "",
    time: "",
    basePrice: DEFAULT_PRICE,
};

// Today's date as YYYY-MM-DD in local time, used as the earliest selectable date.
const todayString = () => {
    const now = new Date();
    const month = String(now.getMonth() + 1).padStart(2, "0");
    const day = String(now.getDate()).padStart(2, "0");
    return `${now.getFullYear()}-${month}-${day}`;
};

export default function AdminShowtimes() {
    const { token, role, handleSessionExpired } = useAuth();

    const [movies, setMovies] = useState<Movie[]>([]);
    const [auditoriums, setAuditoriums] = useState<Auditorium[]>([]);
    const [showtimes, setShowtimes] = useState<Showtime[]>([]);
    const [listError, setListError] = useState("");

    const [form, setForm] = useState<ShowtimeForm>(emptyForm);
    const [formError, setFormError] = useState("");
    const [formSuccess, setFormSuccess] = useState("");
    const [saving, setSaving] = useState(false);

    // When set, the form is in "edit" mode for this showtime's id instead of "create" mode.
    const [editingId, setEditingId] = useState<number | null>(null);

    const [showtimeToDelete, setShowtimeToDelete] = useState<Showtime | null>(null);
    const [deleting, setDeleting] = useState(false);

    const loadShowtimes = async () => {
        try {
            setShowtimes(await getShowtimes());
        } catch (err: any) {
            setListError(err.message || "Failed to load showtimes.");
        }
    };

    const loadData = async () => {
        setListError("");
        try {
            const [movieList, auditoriumList] = await Promise.all([getMovies(), getAuditoriums()]);
            setMovies(movieList);
            setAuditoriums(auditoriumList);
        } catch (err: any) {
            setListError(err.message || "Failed to load movies and auditoriums.");
        }
        await loadShowtimes();
    };

    useEffect(() => {
        loadData();
    }, []);

    // Populates the form with an existing showtime's data and switches to edit mode.
    const handleEditClick = (showtime: Showtime) => {
        setFormError("");
        setFormSuccess("");
        setEditingId(showtime.id);
        setForm({
            movieId: String(showtime.movieId),
            auditoriumId: String(showtime.auditoriumId),
            date: showtime.startTime.slice(0, 10),
            time: showtime.startTime.slice(11, 16),
            basePrice: showtime.basePrice,
        });
    };

    const handleCancelEdit = () => {
        setEditingId(null);
        setForm(emptyForm);
        setFormError("");
        setFormSuccess("");
    };
    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setFormError("");
        setFormSuccess("");
        setSaving(true);

        const payload = {
            movieId: Number(form.movieId),
            auditoriumId: Number(form.auditoriumId),
            // Sent without a time zone so the backend stores exactly what was picked.
            startTime: `${form.date}T${form.time}:00`,
            basePrice: form.basePrice,
        };

        try {
            if (editingId !== null) {
                await updateShowtime(editingId, payload, token, handleSessionExpired);
                setFormSuccess("Showtime updated successfully!");
                setEditingId(null);
            } else {
                await createShowtime(payload, token, handleSessionExpired);
                setFormSuccess("Showtime added successfully!");
            }
            setForm(emptyForm);
            loadShowtimes();
        } catch (err: any) {
            setFormError(
                err.message ||
                (editingId !== null
                    ? "Failed to update showtime. Please try again."
                    : "Failed to save showtime. Please try again.")
            );
        } finally {
            setSaving(false);
        }
    };

    const confirmDelete = async () => {
        if (!showtimeToDelete) return;
        setDeleting(true);
        setListError("");

        try {
            await deleteShowtime(showtimeToDelete.id, token, handleSessionExpired);
            setShowtimes((current) =>
                current.filter((showtime) => showtime.id !== showtimeToDelete.id)
            );
            if (editingId === showtimeToDelete.id) {
                handleCancelEdit();
            }
        } catch (err: any) {
            setListError(err.message || "Failed to delete showtime.");
        } finally {
            setDeleting(false);
            setShowtimeToDelete(null);
        }
    };

    const sortedShowtimes = [...showtimes].sort((a, b) => a.startTime.localeCompare(b.startTime));

    return (
        <div className="container py-4">
            {/* Admin Dashboard (/admin) is Admin-only, so Staff would just be redirected. */}
            {role === "Admin" && (
                <Link to="/admin" className="small text-decoration-none">
                    <i className="bi bi-arrow-left me-1"></i>Back to Admin Dashboard
                </Link>
            )}

            <div className="d-flex flex-wrap align-items-center justify-content-between gap-3 mt-2 mb-4">
                <div>
                    <h1 className="h3 fw-bold mb-1">Showtime Management</h1>
                    <p className="text-body-secondary mb-0">
                        {showtimes.length} {showtimes.length === 1 ? "showtime" : "showtimes"} scheduled
                    </p>
                </div>
            </div>

            <div className="card mb-4">
                <div className="card-body">
                    <h2 className="h5 fw-semibold mb-3">{editingId !== null ? "Edit showtime" : "Add new showtime"}</h2>

                    {formError && (
                        <div className="alert alert-danger py-2" role="alert">
                            <i className="bi bi-exclamation-circle me-2"></i>{formError}
                        </div>
                    )}
                    {formSuccess && (
                        <div className="alert alert-success d-flex align-items-center justify-content-between py-2" role="status">
                            <span><i className="bi bi-check-circle me-2"></i>{formSuccess}</span>
                            <button type="button" className="btn-close" aria-label="Close" onClick={() => setFormSuccess("")}></button>
                        </div>
                    )}

                    <form onSubmit={handleSubmit}>
                        <div className="row g-3">
                            <div className="col-md-6">
                                <label htmlFor="movieId" className="form-label">Movie</label>
                                <select
                                    id="movieId"
                                    className="form-select"
                                    value={form.movieId}
                                    onChange={(e) => setForm({ ...form, movieId: e.target.value })}
                                    required
                                >
                                    <option value="">Select a movie</option>
                                    {movies.map((movie) => (
                                        <option key={movie.id} value={movie.id}>
                                            {movie.title} ({movie.durationMinutes} min)
                                        </option>
                                    ))}
                                </select>
                            </div>

                            <div className="col-md-6">
                                <label htmlFor="auditoriumId" className="form-label">Auditorium</label>
                                <select
                                    id="auditoriumId"
                                    className="form-select"
                                    value={form.auditoriumId}
                                    onChange={(e) => setForm({ ...form, auditoriumId: e.target.value })}
                                    required
                                >
                                    <option value="">Select an auditorium</option>
                                    {auditoriums.map((auditorium) => (
                                        <option key={auditorium.id} value={auditorium.id}>
                                            {auditorium.name} ({auditorium.capacity} seats)
                                        </option>
                                    ))}
                                </select>
                            </div>

                            <div className="col-md-4">
                                <label htmlFor="date" className="form-label">Date</label>
                                <input
                                    type="date"
                                    id="date"
                                    className="form-control"
                                    value={form.date}
                                    onChange={(e) => setForm({ ...form, date: e.target.value })}
                                    min={todayString()}
                                    required
                                />
                            </div>

                            <div className="col-md-4">
                                <label htmlFor="time" className="form-label">Time</label>
                                <input
                                    type="time"
                                    id="time"
                                    className="form-control"
                                    value={form.time}
                                    onChange={(e) => setForm({ ...form, time: e.target.value })}
                                    required
                                />
                            </div>

                            <div className="col-md-4">
                                <label htmlFor="basePrice" className="form-label">Ticket price (SEK)</label>
                                <input
                                    type="number"
                                    id="basePrice"
                                    className="form-control"
                                    value={form.basePrice === 0 ? "" : form.basePrice}
                                    onChange={(e) => setForm({ ...form, basePrice: e.target.value === "" ? 0 : Number(e.target.value) })}
                                    min={1}
                                    max={10000}
                                    required
                                />
                            </div>
                        </div>

                        <div className="mt-3 d-flex gap-2">
                            <button type="submit" className="btn btn-primary" disabled={saving}>
                                {saving && <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                                {editingId !== null ? "Save changes" : "Add showtime"}
                            </button>
                            {editingId !== null && (
                                <button type="button" className="btn btn-outline-secondary" onClick={handleCancelEdit}>
                                    Cancel
                                </button>
                            )}
                        </div>
                    </form>
                </div>
            </div>

            <div className="card mb-4">
                <div className="card-body">
                    <h2 className="h5 fw-semibold mb-3">Scheduled showtimes</h2>

                    {listError && (
                        <div className="alert alert-danger py-2" role="alert">
                            <i className="bi bi-exclamation-circle me-2"></i>{listError}
                        </div>
                    )}

                    {sortedShowtimes.length > 0 ? (
                        <div className="table-responsive">
                            <table className="table table-hover align-middle mb-0">
                                <thead>
                                <tr>
                                    <th>Movie</th>
                                    <th>Auditorium</th>
                                    <th>Date</th>
                                    <th>Time</th>
                                    <th>Price</th>
                                    <th>Actions</th>
                                </tr>
                                </thead>
                                <tbody>
                                {sortedShowtimes.map((showtime) => (
                                    <tr key={showtime.id}>
                                        <td>{showtime.movieTitle}</td>
                                        <td>{showtime.auditoriumName}</td>
                                        <td>{showtime.startTime.slice(0, 10)}</td>
                                        <td>{showtime.startTime.slice(11, 16)}</td>
                                        <td>{showtime.basePrice} SEK</td>
                                        <td className="d-flex gap-2">
                                            <button
                                                type="button"
                                                className="btn btn-outline-primary btn-sm"
                                                onClick={() => handleEditClick(showtime)}
                                            >
                                                <i className="bi bi-pencil me-1"></i>Edit
                                            </button>
                                            <button
                                                type="button"
                                                className="btn btn-outline-danger btn-sm"
                                                onClick={() => setShowtimeToDelete(showtime)}
                                            >
                                                <i className="bi bi-trash me-1"></i>Delete
                                            </button>
                                        </td>
                                    </tr>
                                ))}
                                </tbody>
                            </table>
                        </div>
                    ) : (
                        !listError && <p className="text-body-secondary text-center py-4 mb-0">No showtimes scheduled yet.</p>
                    )}
                </div>
            </div>

            <Modal
                show={showtimeToDelete !== null}
                title="Delete showtime"
                onClose={() => setShowtimeToDelete(null)}
                footer={
                    <>
                        <button type="button" className="btn btn-outline-secondary" onClick={() => setShowtimeToDelete(null)}>
                            Cancel
                        </button>
                        <button type="button" className="btn btn-danger" onClick={confirmDelete} disabled={deleting}>
                            {deleting && <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                            Delete
                        </button>
                    </>
                }
            >
                <p className="mb-0">
                    Are you sure you want to delete <strong>{showtimeToDelete?.movieTitle}</strong> at{" "}
                    {showtimeToDelete?.startTime.slice(0, 10)} {showtimeToDelete?.startTime.slice(11, 16)}? This cannot be undone.
                </p>
            </Modal>
        </div>
    );
}