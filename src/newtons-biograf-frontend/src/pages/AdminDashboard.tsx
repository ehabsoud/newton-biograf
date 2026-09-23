import { useState, useEffect } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { createStaff, assignRole, getStaffList, deleteUser, StaffMember } from "../services/authService";

export default function AdminDashboard() {
    const [fullName, setFullName] = useState("");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");
    const { token, handleSessionExpired } = useAuth();

    const [roleEmail, setRoleEmail] = useState("");
    const [role, setRole] = useState("");
    const [roleError, setRoleError] = useState("");
    const [roleSuccess, setRoleSuccess] = useState("");

    const [staffList, setStaffList] = useState<StaffMember[]>([]);
    const [staffListError, setStaffListError] = useState("");
    const [deleteError, setDeleteError] = useState("");
    const [deleteSuccess, setDeleteSuccess] = useState("");

    const [customerEmail, setCustomerEmail] = useState("");
    const [customerDeleteError, setCustomerDeleteError] = useState("");
    const [customerDeleteSuccess, setCustomerDeleteSuccess] = useState("");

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

        try {
            await createStaff({ fullName, email, password }, token, handleSessionExpired);

            setSuccess("User registered successfully!");
            setFullName("");
            setEmail("");
            setPassword("");
            loadStaffList();
        } catch (err: any) {
            setError(err.message || "Registration failed. Please try again.");
        }
    };

    const handleRoleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        clearMessages();

        try {
            await assignRole({ email: roleEmail, role }, token, handleSessionExpired);

            setRoleSuccess(`Role changed to ${role} for ${roleEmail}`);
            setRoleEmail("");
            loadStaffList();
        } catch (err: any) {
            setRoleError(err.message || "Role assignment failed. Please try again.");
        }
    };

    const handleDeleteStaff = async (member: StaffMember) => {
        if (!window.confirm(`Delete account ${member.email}? This cannot be undone.`)) {
            return;
        }
        clearMessages();
        try {
            await deleteUser({ email: member.email }, token, handleSessionExpired);
            setDeleteSuccess(`Account ${member.email} deleted.`);
            loadStaffList();
        } catch (err: any) {
            setDeleteError(err.message || "Failed to delete account.");
        }
    };

    const handleDeleteCustomer = async (e: React.FormEvent) => {
        e.preventDefault();
        clearMessages();

        if (!window.confirm(`Delete customer account ${customerEmail}? This cannot be undone.`)) {
            return;
        }

        try {
            await deleteUser({ email: customerEmail }, token, handleSessionExpired);
            setCustomerDeleteSuccess(`Account ${customerEmail} deleted.`);
            setCustomerEmail("");
        } catch (err: any) {
            setCustomerDeleteError(err.message || "Failed to delete account.");
        }
    };

    return (
        <div>
            <h1>Personnel Management</h1>
            <p>
                <Link to="/admin/movies">Go to Movie Management &rarr;</Link>
            </p>
            <p>
                <Link to="/admin/showtimes">Go to Showtime Management &rarr;</Link>
            </p>
            <p>
                <Link to="/admin/pricing">Go to VIP Surcharge &rarr;</Link>
            </p>
            <p>
                <Link to="/admin/auditoriums">Go to Auditorium Management &rarr;</Link>
            </p>

            <section>
                <h2>Create new staff account</h2>
                <form onSubmit={handleSubmit}>
                    <div>
                        <label htmlFor="fullName">Name:</label>
                        <input
                            type="text"
                            id="fullName"
                            value={fullName}
                            onChange={(e) => setFullName(e.target.value)}
                            required
                        />
                    </div>

                    <div>
                        <label htmlFor="email">Email:</label>
                        <input
                            type="email"
                            id="email"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            required
                        />
                    </div>

                    <div>
                        <label htmlFor="password">Password:</label>
                        <input
                            type="password"
                            id="password"
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                            minLength={6}
                            required
                        />
                    </div>

                    {error && <p style={{ color: "red" }}>{error}</p>}
                    {success && <p style={{ color: "green" }}>{success}</p>}

                    <button type="submit">Create account</button>
                </form>
            </section>

            <section>
                <h2>Staff list</h2>
                {staffListError && <p style={{ color: "red" }}>{staffListError}</p>}
                {deleteError && <p style={{ color: "red" }}>{deleteError}</p>}
                {deleteSuccess && <p style={{ color: "green" }}>{deleteSuccess}</p>}
                <table border={1} cellPadding={8} style={{ borderCollapse: "collapse" }}>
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
                                    <button type="button" onClick={() => handleDeleteStaff(member)}>
                                        Delete
                                    </button>
                                )}
                            </td>
                        </tr>
                    ))}
                    </tbody>
                </table>
            </section>

            <section>
                <h2>Change role for an account</h2>
                <form onSubmit={handleRoleSubmit}>
                    <div>
                        <label htmlFor="roleEmail">Email (the account to be changed):</label>
                        <input
                            type="email"
                            id="roleEmail"
                            value={roleEmail}
                            onChange={(e) => setRoleEmail(e.target.value)}
                            required
                        />
                    </div>

                    <div>
                        <label htmlFor="role">New Role:</label>
                        <select
                            id="role"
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

                    {roleError && <p style={{ color: "red" }}>{roleError}</p>}
                    {roleSuccess && <p style={{ color: "green" }}>{roleSuccess}</p>}

                    <button type="submit">Change Role</button>
                </form>
            </section>

            <section>
                <h2>Delete customer account</h2>
                <form onSubmit={handleDeleteCustomer}>
                    <div>
                        <label htmlFor="customerEmail">Email (customer account to delete):</label>
                        <input
                            type="email"
                            id="customerEmail"
                            value={customerEmail}
                            onChange={(e) => setCustomerEmail(e.target.value)}
                            required
                        />
                    </div>

                    {customerDeleteError && <p style={{ color: "red" }}>{customerDeleteError}</p>}
                    {customerDeleteSuccess && <p style={{ color: "green" }}>{customerDeleteSuccess}</p>}

                    <button type="submit">Delete customer account</button>
                </form>
            </section>
        </div>
    );
}