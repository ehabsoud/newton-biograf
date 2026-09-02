import { useState, useEffect } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import {
  getMovies,
  createMovie,
  updateMovie,
  deleteMovie,
  Movie,
  MovieInput,
} from "../services/movieService";

const emptyForm: MovieInput = {
  title: "",
  description: "",
  durationMinutes: 0,
  genre: "",
  ageRating: 0,
};

export default function AdminMovies() {
  const { token, handleSessionExpired } = useAuth();

  const [movies, setMovies] = useState<Movie[]>([]);
  const [listError, setListError] = useState("");

  // editingId is null while adding a new movie, or the movie's id while editing one.
  const [editingId, setEditingId] = useState<number | null>(null);
  const [form, setForm] = useState<MovieInput>(emptyForm);
  const [formError, setFormError] = useState("");
  const [formSuccess, setFormSuccess] = useState("");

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

  const startEdit = (movie: Movie) => {
    setEditingId(movie.id);
    setForm({
      title: movie.title,
      description: movie.description,
      durationMinutes: movie.durationMinutes,
      genre: movie.genre,
      ageRating: movie.ageRating,
    });
    setFormError("");
    setFormSuccess("");
  };

  const cancelEdit = () => {
    setEditingId(null);
    setForm(emptyForm);
    setFormError("");
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError("");
    setFormSuccess("");

    try {
      if (editingId === null) {
        await createMovie(form, token, handleSessionExpired);
        setFormSuccess("Movie added successfully!");
      } else {
        await updateMovie(editingId, form, token, handleSessionExpired);
        setFormSuccess("Movie updated successfully!");
      }
      setForm(emptyForm);
      setEditingId(null);
      loadMovies();
    } catch (err: any) {
      setFormError(err.message || "Failed to save movie. Please try again.");
    }
  };

  const handleDelete = async (movie: Movie) => {
    if (!window.confirm(`Delete "${movie.title}"? This cannot be undone.`)) {
      return;
    }
    try {
      await deleteMovie(movie.id, token, handleSessionExpired);
      if (editingId === movie.id) {
        cancelEdit();
      }
      loadMovies();
    } catch (err: any) {
      setListError(err.message || "Failed to delete movie.");
    }
  };

  return (
    <div>
      <h1>Movie Management</h1>
      <p>
        <Link to="/admin">&larr; Back to Personnel Management</Link>
      </p>

      <section>
        <h2>{editingId === null ? "Add new movie" : `Edit "${form.title}"`}</h2>
        <form onSubmit={handleSubmit}>
          <div>
            <label htmlFor="title">Title:</label>
            <input
              type="text"
              id="title"
              value={form.title}
              onChange={(e) => setForm({ ...form, title: e.target.value })}
              maxLength={200}
              required
            />
          </div>

          <div>
            <label htmlFor="description">Description:</label>
            <textarea
              id="description"
              value={form.description}
              onChange={(e) => setForm({ ...form, description: e.target.value })}
              maxLength={2000}
            />
          </div>

          <div>
            <label htmlFor="genre">Genre:</label>
            <input
              type="text"
              id="genre"
              value={form.genre}
              onChange={(e) => setForm({ ...form, genre: e.target.value })}
              maxLength={100}
              required
            />
          </div>

          <div>
            <label htmlFor="durationMinutes">Duration (minutes):</label>
            <input
              type="number"
              id="durationMinutes"
              value={form.durationMinutes}
              onChange={(e) =>
                setForm({ ...form, durationMinutes: Number(e.target.value) })
              }
              onFocus={(e) => e.target.select()}
              min={1}
              max={600}
              required
            />
          </div>

          <div>
            <label htmlFor="ageRating">Age rating:</label>
            <input
              type="number"
              id="ageRating"
              value={form.ageRating}
              onChange={(e) =>
                setForm({ ...form, ageRating: Number(e.target.value) })
              }
              onFocus={(e) => e.target.select()}
              min={0}
              max={18}
              required
            />
          </div>

          {formError && <p style={{ color: "red" }}>{formError}</p>}
          {formSuccess && <p style={{ color: "green" }}>{formSuccess}</p>}

          <button type="submit">
            {editingId === null ? "Add movie" : "Save changes"}
          </button>
          {editingId !== null && (
            <button type="button" onClick={cancelEdit}>
              Cancel
            </button>
          )}
        </form>
      </section>

      <section>
        <h2>Movie register</h2>
        {listError && <p style={{ color: "red" }}>{listError}</p>}
        <table border={1} cellPadding={8} style={{ borderCollapse: "collapse" }}>
          <thead>
            <tr>
              <th>Title</th>
              <th>Genre</th>
              <th>Duration</th>
              <th>Age rating</th>
              <th>Description</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {movies.map((movie) => (
              <tr key={movie.id}>
                <td>{movie.title}</td>
                <td>{movie.genre}</td>
                <td>{movie.durationMinutes} min</td>
                <td>{movie.ageRating}</td>
                <td>{movie.description}</td>
                <td>
                  <button type="button" onClick={() => startEdit(movie)}>
                    Edit
                  </button>
                  <button type="button" onClick={() => handleDelete(movie)}>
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
