import { useState } from "react";
import { registerUser } from "../services/authService";
import { Link, useNavigate } from "react-router-dom";
import bgImage from "../images/002.jpg";

export default function Register() {
    const [fullName, setFullName] = useState("");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError("");
        setLoading(true);

        try {
            await registerUser({ fullName, email, password });
            navigate("/login");
        } catch (err: any) {
            setError(err.message || "Registreringen misslyckades. Försök igen.");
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
                            <i className="bi bi-person-plus"></i>
                        </div>
                        <h1 className="h3 fw-bold mb-1">Skapa konto</h1>
                        <p className="text-body-secondary small mb-0">Bli medlem och boka din nästa filmupplevelse</p>
                    </div>

                    <form onSubmit={handleSubmit}>
                        <div className="form-floating mb-3">
                            <input
                                id="fullName"
                                type="text"
                                className="form-control"
                                placeholder="Namn"
                                autoComplete="name"
                                value={fullName}
                                onChange={(e) => setFullName(e.target.value)}
                                required
                            />
                            <label htmlFor="fullName">Namn</label>
                        </div>
                        <div className="form-floating mb-3">
                            <input
                                id="email"
                                type="email"
                                className="form-control"
                                placeholder="namn@exempel.se"
                                autoComplete="email"
                                value={email}
                                onChange={(e) => setEmail(e.target.value)}
                                required
                            />
                            <label htmlFor="email">E-post</label>
                        </div>
                        <div className="form-floating mb-1">
                            <input
                                id="password"
                                type="password"
                                className="form-control"
                                placeholder="Lösenord"
                                autoComplete="new-password"
                                value={password}
                                onChange={(e) => setPassword(e.target.value)}
                                minLength={6}
                                required
                            />
                            <label htmlFor="password">Lösenord</label>
                        </div>
                        <div className="form-text mb-3">Minst 6 tecken.</div>

                        {error && (
                            <div className="alert alert-danger py-2 small" role="alert">
                                <i className="bi bi-exclamation-circle me-2"></i>{error}
                            </div>
                        )}

                        <button type="submit" className="btn btn-primary btn-lg w-100" disabled={loading}>
                            {loading && <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                            Skapa konto
                        </button>
                    </form>

                    <p className="text-center text-body-secondary small mt-4 mb-0">
                        Har du redan ett konto? <Link to="/login" className="fw-semibold">Logga in</Link>
                    </p>
                </div>
            </div>
        </div>
    );
}
