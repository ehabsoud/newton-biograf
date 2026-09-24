import { useState, useEffect } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import Modal from "../components/Modal";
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

interface RowDraft {
    rowNumber: number;
    seatCount: number;
    type: string;
}

const emptyRowDraft: RowDraft = {
    rowNumber: 1,
    seatCount: 10,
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
    const [rowDraft, setRowDraft] = useState<RowDraft>(emptyRowDraft);
    const [formError, setFormError] = useState("");
    const [formSuccess, setFormSuccess] = useState("");
    const [saving, setSaving] = useState(false);

    const [auditoriumToDelete, setAuditoriumToDelete] = useState<Auditorium | null>(null);
    const [deleting, setDeleting] = useState(false);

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
        setRowDraft(emptyRowDraft);
        setFormError("");
    };

    const addSeat = () => {
        if (!seatDraft.seatNumber.trim()) {
            setFormError("Enter a seat number before adding the seat.");
            return;
        }
        if (form.capacity > 0 && form.seats.length >= form.capacity) {
            setFormError(`Cannot add more seats than the capacity (${form.capacity}).`);
            return;
        }
        setForm({ ...form, seats: [...form.seats, seatDraft] });
        setSeatDraft({ ...emptySeat, rowNumber: seatDraft.rowNumber });
        setFormError("");
    };

    // Adds a whole row of numbered seats (1, 2, 3, ...) at once, skipping any seat
    // numbers that already exist in that row so it can be used to top up a row too.
    const addRow = () => {
        if (rowDraft.seatCount < 1) {
            setFormError("Enter at least 1 seat to add a row.");
            return;
        }
        const existingNumbers = new Set(
            form.seats
                .filter((s) => s.rowNumber === rowDraft.rowNumber)
                .map((s) => s.seatNumber)
        );
        const newSeats: SeatInput[] = [];
        for (let i = 1; i <= rowDraft.seatCount; i++) {
            const seatNumber = String(i);
            if (!existingNumbers.has(seatNumber)) {
                newSeats.push({ rowNumber: rowDraft.rowNumber, seatNumber, type: rowDraft.type });
            }
        }
        if (newSeats.length === 0) {
            setFormError(`Row ${rowDraft.rowNumber} already has ${rowDraft.seatCount} seat(s).`);
            return;
        }
        if (form.capacity > 0 && form.seats.length + newSeats.length > form.capacity) {
            const remaining = Math.max(form.capacity - form.seats.length, 0);
            setFormError(
                `Adding ${newSeats.length} seat(s) would exceed the capacity (${form.capacity}). ` +
                `Only ${remaining} more seat(s) can be added.`
            );
            return;
        }
        setForm({ ...form, seats: [...form.seats, ...newSeats] });
        setRowDraft({ ...rowDraft, rowNumber: rowDraft.rowNumber + 1 });
        setFormError("");
    };

    const removeSeat = (index: number) => {
        setForm({ ...form, seats: form.seats.filter((_, i) => i !== index) });
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setFormError("");
        setFormSuccess("");
        setSaving(true);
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
            setRowDraft(emptyRowDraft);
            setEditingId(null);
            loadAuditoriums();
        } catch (err: any) {
            setFormError(err.message || "Failed to save auditorium. Please try again.");
        } finally {
            setSaving(false);
        }
    };

    const confirmDelete = async () => {
        if (!auditoriumToDelete) return;
        setDeleting(true);
        try {
            await deleteAuditorium(auditoriumToDelete.id, token, handleSessionExpired);
            if (editingId === auditoriumToDelete.id) {
                cancelEdit();
            }
            loadAuditoriums();
        } catch (err: any) {
            setListError(err.message || "Failed to delete auditorium.");
        } finally {
            setDeleting(false);
            setAuditoriumToDelete(null);
        }
    };

    return (
        <div className="container py-4">
            <Link to="/admin" className="small text-decoration-none">
                <i className="bi bi-arrow-left me-1"></i>Back to Admin Dashboard
            </Link>

            <div className="d-flex flex-wrap align-items-center justify-content-between gap-3 mt-2 mb-4">
                <div>
                    <h1 className="h3 fw-bold mb-1">Auditorium Management</h1>
                    <p className="text-body-secondary mb-0">
                        {auditoriums.length} {auditoriums.length === 1 ? "auditorium" : "auditoriums"} registered
                    </p>
                </div>
            </div>

            <div className="card mb-4">
                <div className="card-body">
                    <h2 className="h5 fw-semibold mb-3">
                        {editingId === null ? "Add new auditorium" : `Edit "${form.name}"`}
                    </h2>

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
                        <div className="row g-3 mb-3">
                            <div className="col-md-6">
                                <label htmlFor="name" className="form-label">Name</label>
                                <input
                                    type="text"
                                    id="name"
                                    className="form-control"
                                    value={form.name}
                                    onChange={(e) => setForm({ ...form, name: e.target.value })}
                                    maxLength={100}
                                    required
                                />
                            </div>
                            <div className="col-md-6">
                                <label htmlFor="capacity" className="form-label">Capacity</label>
                                <input
                                    type="number"
                                    id="capacity"
                                    className="form-control"
                                    value={form.capacity === 0 ? "" : form.capacity}
                                    onChange={(e) =>
                                        setForm({ ...form, capacity: e.target.value === "" ? 0 : Number(e.target.value) })
                                    }
                                    min={1}
                                    max={1000}
                                    required
                                />
                            </div>
                        </div>

                        <fieldset className="border rounded p-3 mb-3">
                            <legend className="float-none w-auto px-2 fs-6 fw-semibold mb-2">Seats</legend>

                            <div className="p-2 mb-3 bg-body-tertiary rounded">
                                <p className="small text-body-secondary mb-2">
                                    Add a whole row of numbered seats (1, 2, 3, ...) at once, or add single seats below.
                                    {form.capacity > 0 && (
                                        <> {form.seats.length} of {form.capacity} seats added.</>
                                    )}
                                </p>
                                <div className="d-flex flex-wrap align-items-end gap-2">
                                    <div>
                                        <label htmlFor="rowDraftRow" className="form-label small mb-1">Row</label>
                                        <input
                                            type="number"
                                            id="rowDraftRow"
                                            className="form-control form-control-sm"
                                            value={rowDraft.rowNumber === 0 ? "" : rowDraft.rowNumber}
                                            onChange={(e) =>
                                                setRowDraft({ ...rowDraft, rowNumber: e.target.value === "" ? 0 : Number(e.target.value) })
                                            }
                                            min={1}
                                            style={{ width: "5rem" }}
                                        />
                                    </div>
                                    <div>
                                        <label htmlFor="rowDraftCount" className="form-label small mb-1">Number of seats</label>
                                        <input
                                            type="number"
                                            id="rowDraftCount"
                                            className="form-control form-control-sm"
                                            value={rowDraft.seatCount === 0 ? "" : rowDraft.seatCount}
                                            onChange={(e) =>
                                                setRowDraft({ ...rowDraft, seatCount: e.target.value === "" ? 0 : Number(e.target.value) })
                                            }
                                            min={1}
                                            max={50}
                                            style={{ width: "7rem" }}
                                        />
                                    </div>
                                    <div>
                                        <label htmlFor="rowDraftType" className="form-label small mb-1">Type</label>
                                        <select
                                            id="rowDraftType"
                                            className="form-select form-select-sm"
                                            value={rowDraft.type}
                                            onChange={(e) => setRowDraft({ ...rowDraft, type: e.target.value })}
                                            style={{ width: "8rem" }}
                                        >
                                            <option value="Standard">Standard</option>
                                            <option value="VIP">VIP</option>
                                        </select>
                                    </div>
                                    <button type="button" className="btn btn-outline-primary btn-sm" onClick={addRow}>
                                        <i className="bi bi-layers me-1"></i>Add whole row
                                    </button>
                                </div>
                            </div>

                            <div className="table-responsive">
                                <table className="table table-hover align-middle mb-0">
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
                                                <button
                                                    type="button"
                                                    className="btn btn-outline-danger btn-sm"
                                                    onClick={() => removeSeat(index)}
                                                >
                                                    <i className="bi bi-trash me-1"></i>Remove
                                                </button>
                                            </td>
                                        </tr>
                                    ))}
                                    <tr>
                                        <td>
                                            <input
                                                type="number"
                                                className="form-control form-control-sm"
                                                value={seatDraft.rowNumber === 0 ? "" : seatDraft.rowNumber}
                                                onChange={(e) =>
                                                    setSeatDraft({ ...seatDraft, rowNumber: e.target.value === "" ? 0 : Number(e.target.value) })
                                                }
                                                min={1}
                                                style={{ width: "5rem" }}
                                            />
                                        </td>
                                        <td>
                                            <input
                                                type="text"
                                                className="form-control form-control-sm"
                                                value={seatDraft.seatNumber}
                                                onChange={(e) =>
                                                    setSeatDraft({ ...seatDraft, seatNumber: e.target.value })
                                                }
                                                maxLength={10}
                                                style={{ width: "7rem" }}
                                            />
                                        </td>
                                        <td>
                                            <select
                                                className="form-select form-select-sm"
                                                value={seatDraft.type}
                                                onChange={(e) =>
                                                    setSeatDraft({ ...seatDraft, type: e.target.value })
                                                }
                                                style={{ width: "8rem" }}
                                            >
                                                <option value="Standard">Standard</option>
                                                <option value="VIP">VIP</option>
                                            </select>
                                        </td>
                                        <td>
                                            <button type="button" className="btn btn-outline-primary btn-sm" onClick={addSeat}>
                                                <i className="bi bi-plus-lg me-1"></i>Add seat
                                            </button>
                                        </td>
                                    </tr>
                                    </tbody>
                                </table>
                            </div>
                        </fieldset>

                        <div className="d-flex gap-2">
                            <button type="submit" className="btn btn-primary" disabled={saving}>
                                {saving && <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                                {editingId === null ? "Add auditorium" : "Save changes"}
                            </button>
                            {editingId !== null && (
                                <button type="button" className="btn btn-outline-secondary" onClick={cancelEdit}>
                                    Cancel
                                </button>
                            )}
                        </div>
                    </form>
                </div>
            </div>

            <div className="card mb-4">
                <div className="card-body">
                    <h2 className="h5 fw-semibold mb-3">Auditorium register</h2>

                    {listError && (
                        <div className="alert alert-danger py-2" role="alert">
                            <i className="bi bi-exclamation-circle me-2"></i>{listError}
                        </div>
                    )}

                    {auditoriums.length > 0 ? (
                        <div className="table-responsive">
                            <table className="table table-hover align-middle mb-0">
                                <thead>
                                <tr>
                                    <th>Name</th>
                                    <th>Capacity</th>
                                    <th>Seat types</th>
                                    <th>Actions</th>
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
                                            <td className="d-flex gap-2">
                                                <button
                                                    type="button"
                                                    className="btn btn-outline-primary btn-sm"
                                                    onClick={() => startEdit(auditorium)}
                                                >
                                                    <i className="bi bi-pencil me-1"></i>Edit
                                                </button>
                                                <button
                                                    type="button"
                                                    className="btn btn-outline-danger btn-sm"
                                                    onClick={() => setAuditoriumToDelete(auditorium)}
                                                >
                                                    <i className="bi bi-trash me-1"></i>Delete
                                                </button>
                                            </td>
                                        </tr>
                                    );
                                })}
                                </tbody>
                            </table>
                        </div>
                    ) : (
                        !listError && <p className="text-body-secondary text-center py-4 mb-0">No auditoriums yet.</p>
                    )}
                </div>
            </div>

            <Modal
                show={auditoriumToDelete !== null}
                title="Delete auditorium"
                onClose={() => setAuditoriumToDelete(null)}
                footer={
                    <>
                        <button type="button" className="btn btn-outline-secondary" onClick={() => setAuditoriumToDelete(null)}>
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
                    Are you sure you want to delete <strong>{auditoriumToDelete?.name}</strong>? This cannot be undone.
                </p>
            </Modal>
        </div>
    );
}