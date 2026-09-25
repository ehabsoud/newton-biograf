import { useState } from "react";
import { loginUser } from "../services/authService";
import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import bgImage from "../images/002.jpg";

export default function Login() {
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");
    const [loading, setLoading] = useState(false);
    const { login } = useAuth();
    const navigate = useNavigate();

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError("");
        setLoading(true);

        try {
            const data = await loginUser({ email, password });
            login(data.token, data.role);
            navigate("/");
        } catch (err: any) {
            setError(err.message || "Login failed. Please try again.");
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="nb-auth-page" style={{ backgroundImage: `url(${bgImage})` }}>
            <div className="card nb-auth-card shadow-lg">
                <div className="card-body p-4 p-sm-5">
                    <div className="text-center mb-4">
                        <div className="nb-auth-icon mb-3">
                            <i className="bi bi-person"></i>
                        </div>
                        <h1 className="h3 fw-bold mb-1">Welcome back</h1>
                        <p className="text-body-secondary small mb-0">Log in to book tickets</p>
                    </div>

                    <form onSubmit={handleSubmit}>
                        <div className="form-floating mb-3">
                            <input
                                id="email"
                                type="email"
                                className="form-control"
                                placeholder="name@example.com"
                                autoComplete="email"
                                value={email}
                                onChange={(e) => setEmail(e.target.value)}
                                required
                            />
                            <label htmlFor="email">Email</label>
                        </div>
                        <div className="form-floating mb-3">
                            <input
                                id="password"
                                type="password"
                                className="form-control"
                                placeholder="Password"
                                autoComplete="current-password"
                                value={password}
                                onChange={(e) => setPassword(e.target.value)}
                                required
                            />
                            <label htmlFor="password">Password</label>
                        </div>

                        {error && (
                            <div className="alert alert-danger py-2 small" role="alert">
                                <i className="bi bi-exclamation-circle me-2"></i>{error}
                            </div>
                        )}

                        <button type="submit" className="btn btn-primary btn-lg w-100" disabled={loading}>
                            {loading && <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                            Log in
                        </button>
                    </form>

                    <p className="text-center text-body-secondary small mt-4 mb-0">
                        Don't have an account? <Link to="/register" className="fw-semibold">Sign up</Link>
                    </p>
                </div>
            </div>
        </div>
    );
}
