import {useState, useEffect} from "react";
import {Link} from "react-router-dom";
import {useAuth} from "../context/AuthContext";
import Modal from "../components/Modal";
import {createStaff, assignRole, getStaffList, deleteUser, StaffMember} from "../services/authService";

export default function AdminPersonnel() {
    const {token, handleSessionExpired} = useAuth();

    const [fullName, setFullName] = useState("");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");
    const [saving, setSaving] = useState(false);

    const [roleEmail, setRoleEmail] = useState("");
    const [role, setRole] = useState("");
    const [roleError, setRoleError] = useState("");
    const [roleSuccess, setRoleSuccess] = useState("");

    const [staffList, setStaffList] = useState<StaffMember[]>([]);
    const [staffListError, setStaffListError] = useState("");
    const [deleteError, setDeleteError] = useState("");
    const [deleteSuccess, setDeleteSuccess] = useState("");
    const [staffToDelete, setStaffToDelete] = useState<StaffMember | null>(null);
    const [deletingStaff, setDeletingStaff] = useState(false);

    const [customerEmail, setCustomerEmail] = useState("");
    const [customerDeleteError, setCustomerDeleteError] = useState("");
    const [customerDeleteSuccess, setCustomerDeleteSuccess] = useState("");
    const [confirmCustomerDelete, setConfirmCustomerDelete] = useState(false);
    const [deletingCustomer, setDeletingCustomer] = useState(false);

    const clearMessages = () => {
        setError("");
        setSuccess("");
        setRoleError("");
        setRoleSuccess("");
        setDeleteError("");
        setDeleteSuccess("");
        setCustomerDeleteError("");
        setCustomerDeleteSuccess("");
    };

    const loadStaffList = async () => {
        setStaffListError("");
        try {
            const list = await getStaffList(token, handleSessionExpired);
            setStaffList(list);
        } catch (err: any) {
            setStaffListError(err.message || "Failed to load staff list.");
        }
    };

    useEffect(() => {
        loadStaffList();
    }, []);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        clearMessages();
        setSaving(true);

        try {
            await createStaff({fullName, email, password}, token, handleSessionExpired);
            setSuccess("User registered successfully!");
            setFullName("");
            setEmail("");
            setPassword("");
            loadStaffList();
        } catch (err: any) {
            setError(err.message || "Registration failed. Please try again.");
        } finally {
            setSaving(false);
        }
    };

    const handleRoleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        clearMessages();

        try {
            await assignRole({email: roleEmail, role}, token, handleSessionExpired);
            setRoleSuccess(`Role changed to ${role} for ${roleEmail}`);
            setRoleEmail("");
            loadStaffList();
        } catch (err: any) {
            setRoleError(err.message || "Role assignment failed. Please try again.");
        }
    };

    const confirmDeleteStaff = async () => {
        if (!staffToDelete) return;
        setDeletingStaff(true);
        clearMessages();
        try {
            await deleteUser({email: staffToDelete.email}, token, handleSessionExpired);
            setDeleteSuccess(`Account ${staffToDelete.email} deleted.`);
            loadStaffList();
        } catch (err: any) {
            setDeleteError(err.message || "Failed to delete account.");
        } finally {
            setDeletingStaff(false);
            setStaffToDelete(null);
        }
    };

    const handleDeleteCustomerSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        clearMessages();
        setConfirmCustomerDelete(true);
    };

    const confirmDeleteCustomer = async () => {
        setDeletingCustomer(true);
        try {
            await deleteUser({email: customerEmail}, token, handleSessionExpired);
            setCustomerDeleteSuccess(`Account ${customerEmail} deleted.`);
            setCustomerEmail("");
        } catch (err: any) {
            setCustomerDeleteError(err.message || "Failed to delete account.");
        } finally {
            setDeletingCustomer(false);
            setConfirmCustomerDelete(false);
        }
    };

    return (
        <div className="container py-4">
            <Link to="/admin" className="small text-decoration-none">
                <i className="bi bi-arrow-left me-1"></i>Back to Admin Dashboard
            </Link>

            <div className="d-flex flex-wrap align-items-center justify-content-between gap-3 mt-2 mb-4">
                <div>
                    <h1 className="h3 fw-bold mb-1">Personnel Management</h1>
                    <p className="text-body-secondary mb-0">
                        {staffList.length} {staffList.length === 1 ? "staff member" : "staff members"} registered
                    </p>
                </div>
            </div>

            <div className="card mb-4">
                <div className="card-body">
                    <h2 className="h5 fw-semibold mb-3">Create new staff account</h2>

                    {success && (
                        <div className="alert alert-success d-flex align-items-center justify-content-between py-2"
                             role="status">
                            <span><i className="bi bi-check-circle me-2"></i>{success}</span>
                            <button type="button" className="btn-close" aria-label="Close"
                                    onClick={() => setSuccess("")}></button>
                        </div>
                    )}
                    {error && (
                        <div className="alert alert-danger py-2" role="alert">
                            <i className="bi bi-exclamation-circle me-2"></i>{error}
                        </div>
                    )}

                    <form onSubmit={handleSubmit}>
                        <div className="row g-3">
                            <div className="col-md-4">
                                <label htmlFor="fullName" className="form-label">Name</label>
                                <input
                                    type="text"
                                    id="fullName"
                                    className="form-control"
                                    value={fullName}
                                    onChange={(e) => setFullName(e.target.value)}
                                    required
                                />
                            </div>
                            <div className="col-md-4">
                                <label htmlFor="email" className="form-label">Email</label>
                                <input
                                    type="email"
                                    id="email"
                                    className="form-control"
                                    value={email}
                                    onChange={(e) => setEmail(e.target.value)}
                                    required
                                />
                            </div>
                            <div className="col-md-4">
                                <label htmlFor="password" className="form-label">Password</label>
                                <input
                                    type="password"
                                    id="password"
                                    className="form-control"
                                    value={password}
                                    onChange={(e) => setPassword(e.target.value)}
                                    minLength={6}
                                    required
                                />
                            </div>
                        </div>

                        <button type="submit" className="btn btn-primary mt-3" disabled={saving}>
                            {saving &&
                                <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                            Create account
                        </button>
                    </form>
                </div>
            </div>

            <div className="card mb-4">
                <div className="card-body">
                    <h2 className="h5 fw-semibold mb-3">Staff list</h2>

                    {staffListError && (
                        <div className="alert alert-danger py-2" role="alert">
                            <i className="bi bi-exclamation-circle me-2"></i>{staffListError}
                        </div>
                    )}
                    {deleteError && (
                        <div className="alert alert-danger py-2" role="alert">
                            <i className="bi bi-exclamation-circle me-2"></i>{deleteError}
                        </div>
                    )}
                    {deleteSuccess && (
                        <div className="alert alert-success d-flex align-items-center justify-content-between py-2"
                             role="status">
                            <span><i className="bi bi-check-circle me-2"></i>{deleteSuccess}</span>
                            <button type="button" className="btn-close" aria-label="Close"
                                    onClick={() => setDeleteSuccess("")}></button>
                        </div>
                    )}

                    {staffList.length > 0 ? (
                        <div className="table-responsive">
                            <table className="table table-hover align-middle mb-0">
                                <thead>
                                <tr>
                                    <th>Name</th>
                                    <th>Email</th>
                                    <th>Role</th>
                                    <th>Actions</th>
                                </tr>
                                </thead>
                                <tbody>
                                {staffList.map((member) => (
                                    <tr key={member.id}>
                                        <td>{member.fullName}</td>
                                        <td>{member.email}</td>
                                        <td>{member.role}</td>
                                        <td>
                                            {member.role !== "Admin" && (
                                                <button
                                                    type="button"
                                                    className="btn btn-outline-danger btn-sm"
                                                    onClick={() => setStaffToDelete(member)}
                                                >
                                                    <i className="bi bi-trash me-1"></i>Delete
                                                </button>
                                            )}
                                        </td>
                                    </tr>
                                ))}
                                </tbody>
                            </table>
                        </div>
                    ) : (
                        !staffListError &&
                        <p className="text-body-secondary text-center py-4 mb-0">No staff members yet.</p>
                    )}
                </div>
            </div>

            <div className="card mb-4">
                <div className="card-body">
                    <h2 className="h5 fw-semibold mb-3">Change role for an account</h2>

                    {roleError && (
                        <div className="alert alert-danger py-2" role="alert">
                            <i className="bi bi-exclamation-circle me-2"></i>{roleError}
                        </div>
                    )}
                    {roleSuccess && (
                        <div className="alert alert-success d-flex align-items-center justify-content-between py-2"
                             role="status">
                            <span><i className="bi bi-check-circle me-2"></i>{roleSuccess}</span>
                            <button type="button" className="btn-close" aria-label="Close"
                                    onClick={() => setRoleSuccess("")}></button>
                        </div>
                    )}

                    <form onSubmit={handleRoleSubmit}>
                        <div className="row g-3">
                            <div className="col-md-6">
                                <label htmlFor="roleEmail" className="form-label">Email (the account to be
                                    changed)</label>
                                <input
                                    type="email"
                                    id="roleEmail"
                                    className="form-control"
                                    value={roleEmail}
                                    onChange={(e) => setRoleEmail(e.target.value)}
                                    required
                                />
                            </div>
                            <div className="col-md-6">
                                <label htmlFor="role" className="form-label">New role</label>
                                <select
                                    id="role"
                                    className="form-select"
                                    value={role}
                                    onChange={(e) => setRole(e.target.value)}
                                    required
                                >
                                    <option value="">Select a role</option>
                                    <option value="Admin">Admin</option>
                                    <option value="Staff">Staff</option>
                                    <option value="Customer">Customer</option>
                                </select>
                            </div>
                        </div>

                        <button type="submit" className="btn btn-primary mt-3">Change role</button>
                    </form>
                </div>
            </div>

            <div className="card mb-4">
                <div className="card-body">
                    <h2 className="h5 fw-semibold mb-3">Delete customer account</h2>

                    {customerDeleteError && (
                        <div className="alert alert-danger py-2" role="alert">
                            <i className="bi bi-exclamation-circle me-2"></i>{customerDeleteError}
                        </div>
                    )}
                    {customerDeleteSuccess && (
                        <div className="alert alert-success d-flex align-items-center justify-content-between py-2"
                             role="status">
                            <span><i className="bi bi-check-circle me-2"></i>{customerDeleteSuccess}</span>
                            <button type="button" className="btn-close" aria-label="Close"
                                    onClick={() => setCustomerDeleteSuccess("")}></button>
                        </div>
                    )}

                    <form onSubmit={handleDeleteCustomerSubmit}>
                        <div className="row g-3">
                            <div className="col-md-6">
                                <label htmlFor="customerEmail" className="form-label">Email (customer account to
                                    delete)</label>
                                <input
                                    type="email"
                                    id="customerEmail"
                                    className="form-control"
                                    value={customerEmail}
                                    onChange={(e) => setCustomerEmail(e.target.value)}
                                    required
                                />
                            </div>
                        </div>

                        <button type="submit" className="btn btn-danger mt-3">Delete customer account</button>
                    </form>
                </div>
            </div>

            <Modal
                show={staffToDelete !== null}
                title="Delete staff account"
                onClose={() => setStaffToDelete(null)}
                footer={
                    <>
                        <button type="button" className="btn btn-outline-secondary"
                                onClick={() => setStaffToDelete(null)}>
                            Cancel
                        </button>
                        <button type="button" className="btn btn-danger" onClick={confirmDeleteStaff}
                                disabled={deletingStaff}>
                            {deletingStaff &&
                                <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                            Delete
                        </button>
                    </>
                }
            >
                <p className="mb-0">
                    Are you sure you want to delete <strong>{staffToDelete?.email}</strong>? This cannot be undone.
                </p>
            </Modal>

            <Modal
                show={confirmCustomerDelete}
                title="Delete customer account"
                onClose={() => setConfirmCustomerDelete(false)}
                footer={
                    <>
                        <button type="button" className="btn btn-outline-secondary"
                                onClick={() => setConfirmCustomerDelete(false)}>
                            Cancel
                        </button>
                        <button type="button" className="btn btn-danger" onClick={confirmDeleteCustomer}
                                disabled={deletingCustomer}>
                            {deletingCustomer &&
                                <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                            Delete
                        </button>
                    </>
                }
            >
                <p className="mb-0">
                    Are you sure you want to delete <strong>{customerEmail}</strong>? This cannot be undone.
                </p>
            </Modal>
        </div>
    );
}