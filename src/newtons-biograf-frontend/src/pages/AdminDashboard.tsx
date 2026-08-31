import { useState } from "react";
import { useAuth } from "../context/AuthContext";
import { apiFetch } from "../services/api";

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

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");
    setSuccess("");

    try {
      const response = await apiFetch(
        "/auth/staff",
        {
          method: "POST",
          body: JSON.stringify({ fullName, email, password }),
        },
        token,
        handleSessionExpired
      );

      if (!response.ok) {
        const text = await response.text();
        throw new Error(text || `Request failed with status ${response.status}`);
      }

      setSuccess("User registered successfully!");
      setFullName("");
      setEmail("");
      setPassword("");
    } catch (err: any) {
      setError(err.message || "Registration failed. Please try again.");
    }
  };

  const handleRoleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setRoleError("");
    setRoleSuccess("");

    try {
      const response = await apiFetch(
        "/auth/role",
        {
          method: "POST",
          body: JSON.stringify({ email: roleEmail, role }),
        },
        token,
        handleSessionExpired
      );

      if (!response.ok) {
        const text = await response.text();
        throw new Error(text || `Request failed with status ${response.status}`);
      }

      setRoleSuccess(`Role changed to ${role} for ${roleEmail}`);
      setRoleEmail("");
    } catch (err: any) {
      setRoleError(err.message || "Role assignment failed. Please try again.");
    }
  };

  return (
    <div>
      <h1>Personnel Management</h1>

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
    </div>
  );
}
