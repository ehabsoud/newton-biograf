import { useState, useEffect } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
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

  // When set, the form is in "edit" mode for this showtime's id instead of "create" mode.
  const [editingId, setEditingId] = useState<number | null>(null);
  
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
    }
  };

  const handleDelete = async (showtimeId: number) => {
    const confirmed = window.confirm(
      "Are you sure you want to delete this showtime?"
    );

    if (!confirmed) return;

    setListError("");

    try {
      await deleteShowtime(showtimeId, token, handleSessionExpired);
      setShowtimes((current) =>
        current.filter((showtime) => showtime.id !== showtimeId)
      );
      if (editingId === showtimeId) {
        handleCancelEdit();
      }
    } catch (err: any) {
      setListError(err.message || "Failed to delete showtime.");
    }
  };

  const sortedShowtimes = [...showtimes].sort((a, b) => a.startTime.localeCompare(b.startTime));

  return (
    <div>
      <h1>Showtime Management</h1>
      {/* Personnel Management (/admin) is Admin-only, so Staff would just be redirected. */}
      {role === "Admin" && (
        <p>
          <Link to="/admin">&larr; Back to Personnel Management</Link>
        </p>
      )}

      <section>
        <h2>{editingId !== null ? "Edit showtime" : "Add new showtime"}</h2>
        <form onSubmit={handleSubmit}>
          <div>
            <label htmlFor="movieId">Movie:</label>
            <select
              id="movieId"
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

          <div>
            <label htmlFor="auditoriumId">Auditorium:</label>
            <select
              id="auditoriumId"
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

          <div>
            <label htmlFor="date">Date:</label>
            <input
              type="date"
              id="date"
              value={form.date}
              onChange={(e) => setForm({ ...form, date: e.target.value })}
              min={todayString()}
              required
            />
          </div>

          <div>
            <label htmlFor="time">Time:</label>
            <input
              type="time"
              id="time"
              value={form.time}
              onChange={(e) => setForm({ ...form, time: e.target.value })}
              required
            />
          </div>

          <div>
            <label htmlFor="basePrice">Ticket price (SEK):</label>
            <input
              type="number"
              id="basePrice"
              value={form.basePrice}
              onChange={(e) => setForm({ ...form, basePrice: Number(e.target.value) })}
              onFocus={(e) => e.target.select()}
              min={1}
              max={10000}
              required
            />
          </div>

          {formError && <p style={{ color: "red" }}>{formError}</p>}
          {formSuccess && <p style={{ color: "green" }}>{formSuccess}</p>}

          <button type="submit">{editingId !== null ? "Save changes" : "Add showtime"}</button>
          {editingId !== null && (
              <button type="button" onClick={handleCancelEdit}>
                Cancel
              </button>
          )}
        </form>
      </section>

      <section>
        <h2>Scheduled showtimes</h2>
        {listError && <p style={{ color: "red" }}>{listError}</p>}
        <table border={1} cellPadding={8} style={{ borderCollapse: "collapse" }}>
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
                <td>
                  <button type="button" onClick={() => handleEditClick(showtime)}>
                    Edit
                  </button>
                  <button
                      type="button"
                      onClick={() => handleDelete(showtime.id)}
                  >
                    Delete
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>
    </div>
  );
}
