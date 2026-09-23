import { useState, useEffect } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import {
  getAuditoriums,
  createAuditorium,
  updateAuditorium,
  deleteAuditorium,
  Auditorium,
  AuditoriumInput,
  SeatInput,
} from "../services/auditoriumService";

const emptyForm: AuditoriumInput = {
  name: "",
  capacity: 0,
  seats: [],
};

const emptySeat: SeatInput = {
  rowNumber: 1,
  seatNumber: "",
  type: "Standard",
};

export default function AdminAuditoriums() {
  const { token, handleSessionExpired } = useAuth();
  const [auditoriums, setAuditoriums] = useState<Auditorium[]>([]);
  const [listError, setListError] = useState("");

  // editingId is null while adding a new auditorium, or the auditorium's id while editing one.
  const [editingId, setEditingId] = useState<number | null>(null);
  const [form, setForm] = useState<AuditoriumInput>(emptyForm);
  const [seatDraft, setSeatDraft] = useState<SeatInput>(emptySeat);
  const [formError, setFormError] = useState("");
  const [formSuccess, setFormSuccess] = useState("");

  const loadAuditoriums = async () => {
    setListError("");
    try {
      const list = await getAuditoriums();
      setAuditoriums(list);
    } catch (err: any) {
      setListError(err.message || "Failed to load auditoriums.");
    }
  };

  useEffect(() => {
    loadAuditoriums();
  }, []);

  const startEdit = (auditorium: Auditorium) => {
    setEditingId(auditorium.id);
    setForm({
      name: auditorium.name,
      capacity: auditorium.capacity,
      seats: auditorium.seats.map((s) => ({
        rowNumber: s.rowNumber,
        seatNumber: s.seatNumber,
        type: s.seatType,
      })),
    });
    setFormError("");
    setFormSuccess("");
  };

  const cancelEdit = () => {
    setEditingId(null);
    setForm(emptyForm);
    setSeatDraft(emptySeat);
    setFormError("");
  };

  const addSeat = () => {
    if (!seatDraft.seatNumber.trim()) {
      setFormError("Enter a seat number before adding the seat.");
      return;
    }
    setForm({ ...form, seats: [...form.seats, seatDraft] });
    setSeatDraft({ ...emptySeat, rowNumber: seatDraft.rowNumber });
    setFormError("");
  };

  const removeSeat = (index: number) => {
    setForm({ ...form, seats: form.seats.filter((_, i) => i !== index) });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError("");
    setFormSuccess("");
    try {
      if (editingId === null) {
        await createAuditorium(form, token, handleSessionExpired);
        setFormSuccess("Auditorium added successfully!");
      } else {
        await updateAuditorium(editingId, form, token, handleSessionExpired);
        setFormSuccess("Auditorium updated successfully!");
      }
      setForm(emptyForm);
      setSeatDraft(emptySeat);
      setEditingId(null);
      loadAuditoriums();
    } catch (err: any) {
      setFormError(err.message || "Failed to save auditorium. Please try again.");
    }
  };

  const handleDelete = async (auditorium: Auditorium) => {
    if (!window.confirm(`Delete "${auditorium.name}"? This cannot be undone.`)) {
      return;
    }
    try {
      await deleteAuditorium(auditorium.id, token, handleSessionExpired);
      if (editingId === auditorium.id) {
        cancelEdit();
      }
      loadAuditoriums();
    } catch (err: any) {
      setListError(err.message || "Failed to delete auditorium.");
    }
  };

  return (
    <div>
      <h1>Auditorium Management</h1>
      <p>
        <Link to="/admin">&larr; Back to Personnel Management</Link>
      </p>

      <section>
        <h2>{editingId === null ? "Add new auditorium" : `Edit "${form.name}"`}</h2>
        <form onSubmit={handleSubmit}>
          <div>
            <label htmlFor="name">Name:</label>
            <input
              type="text"
              id="name"
              value={form.name}
              onChange={(e) => setForm({ ...form, name: e.target.value })}
              maxLength={100}
              required
            />
          </div>
          <div>
            <label htmlFor="capacity">Capacity:</label>
            <input
              type="number"
              id="capacity"
              value={form.capacity}
              onChange={(e) =>
                setForm({ ...form, capacity: Number(e.target.value) })
              }
              onFocus={(e) => e.target.select()}
              min={1}
              max={1000}
              required
            />
          </div>

          <fieldset>
            <legend>Seats</legend>
            <table border={1} cellPadding={6} style={{ borderCollapse: "collapse" }}>
              <thead>
                <tr>
                  <th>Row</th>
                  <th>Seat number</th>
                  <th>Type</th>
                  <th></th>
                </tr>
              </thead>
              <tbody>
                {form.seats.map((seat, index) => (
                  <tr key={index}>
                    <td>{seat.rowNumber}</td>
                    <td>{seat.seatNumber}</td>
                    <td>{seat.type}</td>
                    <td>
                      <button type="button" onClick={() => removeSeat(index)}>
                        Remove
                      </button>
                    </td>
                  </tr>
                ))}
                <tr>
                  <td>
                    <input
                      type="number"
                      value={seatDraft.rowNumber}
                      onChange={(e) =>
                        setSeatDraft({ ...seatDraft, rowNumber: Number(e.target.value) })
                      }
                      onFocus={(e) => e.target.select()}
                      min={1}
                      style={{ width: "4rem" }}
                    />
                  </td>
                  <td>
                    <input
                      type="text"
                      value={seatDraft.seatNumber}
                      onChange={(e) =>
                        setSeatDraft({ ...seatDraft, seatNumber: e.target.value })
                      }
                      maxLength={10}
                      style={{ width: "6rem" }}
                    />
                  </td>
                  <td>
                    <select
                       value={seatDraft.type}
                      onChange={(e) =>
                        setSeatDraft({ ...seatDraft, type: e.target.value })
                      }
                    >
                      <option value="Standard">Standard</option>
                      <option value="VIP">VIP</option>
                    </select>
                  </td>
                  <td>
                    <button type="button" onClick={addSeat}>
                      Add seat
                    </button>
                  </td>
                </tr>
              </tbody>
            </table>
          </fieldset>

          {formError && <p style={{ color: "red" }}>{formError}</p>}
          {formSuccess && <p style={{ color: "green" }}>{formSuccess}</p>}
          <button type="submit">
            {editingId === null ? "Add auditorium" : "Save changes"}
          </button>
          {editingId !== null && (
            <button type="button" onClick={cancelEdit}>
              Cancel
            </button>
          )}
        </form>
      </section>

      <section>
        <h2>Auditorium register</h2>
        {listError && <p style={{ color: "red" }}>{listError}</p>}
        <table border={1} cellPadding={8} style={{ borderCollapse: "collapse" }}>
          <thead>
            <tr>
              <th>Name</th>
              <th>Capacity</th>
              <th>Seat types</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {auditoriums.map((auditorium) => {
              const standardCount = auditorium.seats.filter(
                 (s) => s.seatType === "Standard"
              ).length;
              const vipCount = auditorium.seats.filter((s) => s.seatType === "VIP").length;
              return (
                <tr key={auditorium.id}>
                  <td>{auditorium.name}</td>
                  <td>{auditorium.capacity}</td>
                  <td>
                    {standardCount} Standard, {vipCount} VIP
                  </td>
                  <td>
                    <button type="button" onClick={() => startEdit(auditorium)}>
                      Edit
                    </button>
                    <button type="button" onClick={() => handleDelete(auditorium)}>
                      Delete
                    </button>
                  </td>
                </tr>
              );
            })}
          </tbody>
        </table>
      </section>
    </div>
  );
}