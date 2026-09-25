import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import Modal from "./Modal";
import { changePassword, deleteAccount } from "../services/authService";

interface AccountModalProps {
    show: boolean;
    onClose: () => void;
}

export default function AccountModal({ show, onClose }: AccountModalProps) {
    const { token, role, logout, handleSessionExpired } = useAuth();
    const navigate = useNavigate();

    const [currentPassword, setCurrentPassword] = useState("");
    const [newPassword, setNewPassword] = useState("");
    const [passwordError, setPasswordError] = useState("");
    const [passwordSuccess, setPasswordSuccess] = useState("");
    const [savingPassword, setSavingPassword] = useState(false);

    const [deleteError, setDeleteError] = useState("");
    const [deleting, setDeleting] = useState(false);

    const handleClose = () => {
        setCurrentPassword("");
        setNewPassword("");
        setPasswordError("");
        setPasswordSuccess("");
        setDeleteError("");
        onClose();
    };

    const handleChangePassword = async (e: React.FormEvent) => {
        e.preventDefault();
        setPasswordError("");
        setPasswordSuccess("");
        setSavingPassword(true);

        try {
            await changePassword({ currentPassword, newPassword }, token, handleSessionExpired);
            setPasswordSuccess("Password changed successfully!");
            setCurrentPassword("");
            setNewPassword("");
        } catch (err: any) {
            setPasswordError(err.message || "Failed to change password.");
        } finally {
            setSavingPassword(false);
        }
    };

    const handleDeleteAccount = async () => {
        if (!window.confirm("Are you sure you want to delete your account? This cannot be undone.")) {
            return;
        }

        setDeleteError("");
        setDeleting(true);

        try {
            await deleteAccount(token, handleSessionExpired);
            handleClose();
            logout();
            navigate("/");
        } catch (err: any) {
            setDeleteError(err.message || "Failed to delete account.");
            setDeleting(false);
        }
    };

    return (
        <Modal show={show} title="Manage account" onClose={handleClose}>
            <form onSubmit={handleChangePassword}>
                <h2 className="h6 text-uppercase text-body-secondary fw-semibold mb-3">Change password</h2>

                <div className="mb-3">
                    <label htmlFor="currentPassword" className="form-label">Current password</label>
                    <input
                        type="password"
                        id="currentPassword"
                        className="form-control"
                        value={currentPassword}
                        onChange={(e) => setCurrentPassword(e.target.value)}
                        autoComplete="current-password"
                        required
                    />
                </div>

                <div className="mb-3">
                    <label htmlFor="newPassword" className="form-label">New password</label>
                    <input
                        type="password"
                        id="newPassword"
                        className="form-control"
                        value={newPassword}
                        onChange={(e) => setNewPassword(e.target.value)}
                        autoComplete="new-password"
                        minLength={6}
                        required
                    />
                </div>

                {passwordError && (
                    <div className="alert alert-danger py-2 small" role="alert">
                        <i className="bi bi-exclamation-circle me-2"></i>{passwordError}
                    </div>
                )}
                {passwordSuccess && (
                    <div className="alert alert-success py-2 small" role="status">
                        <i className="bi bi-check-circle me-2"></i>{passwordSuccess}
                    </div>
                )}

                <button type="submit" className="btn btn-primary" disabled={savingPassword}>
                    {savingPassword && <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                    Save new password
                </button>
            </form>

            {role === "Customer" && (
                <>
                    <hr className="my-4" />
                    <h2 className="h6 text-uppercase text-body-secondary fw-semibold mb-3">Delete account</h2>
                    <p className="text-body-secondary small">
                        Permanently deletes your account and booking history. This cannot be undone.
                    </p>

                    {deleteError && (
                        <div className="alert alert-danger py-2 small" role="alert">
                            <i className="bi bi-exclamation-circle me-2"></i>{deleteError}
                        </div>
                    )}

                    <button type="button" className="btn btn-outline-danger" onClick={handleDeleteAccount} disabled={deleting}>
                        {deleting && <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                        Delete my account
                    </button>
                </>
            )}
        </Modal>
    );
}