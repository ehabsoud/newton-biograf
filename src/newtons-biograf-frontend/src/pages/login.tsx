import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import bgImage from "../images/002.jpg";

export default function Login() {
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");
    const { login } = useAuth();
    const navigate = useNavigate();

    const handeleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError("");
        try {
            const response = await fetch("http://localhost:5158/api/auth/login", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                },
                body: JSON.stringify({ email, password }),
            });
            if (!response.ok) {
                throw new Error("incorret email or password");
            }
            const data = await response.json();
            login(data.token, data.role);
            navigate("/");
        } catch (err) {
            setError("login failed. please check your email and password");
        }
    };
    return (
        <div style={styles.page}>
            <div style={styles.overlay}></div>
            <div style={styles.card}>
            <h1 style={styles.title}>Welcome</h1>
                <p style={styles.subtitle}>Please login to continue</p>

                <form onSubmit={handeleSubmit} style={styles.form}>
                    <div style={styles.field}>
                        <label htmlFor="email" style={styles.label}>Email:</label>
                        <input
                            id="email"
                            type="email"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            required
                            style={styles.input}
                            onFocus={(e) => {
                                e.target.style.borderColor = "#E3B341";
                                e.target.style.boxShadow = "0 0 0 3px rgba(227, 179, 65, 0.15)";
                            }}
                            onBlur={(e) => {
                                e.target.style.borderColor = "#e0e0e0";
                                e.target.style.boxShadow = "none";
                            }}
                        />
                    </div>
                    <div style={styles.field}>
                        <label htmlFor="password" style={styles.label}>Password:</label>
                        <input
                            type="password"
                            id="password"
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                            required
                            style={styles.input}
                        />
                    </div>
                    {error && <p style={{ color: "red" }}>{error}</p>}
                    <button type="submit" style={styles.button}>Sign in</button>
                </form>
            </div>
        </div>
    );
}
const styles: { [key: string]: React.CSSProperties } = {
    page: {
        position: "fixed",
        top: 0,
        left: 0,
        width: "100vw",
        height: "100vh",
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
        backgroundImage: `url(${bgImage})`,
        backgroundSize: "cover",
        backgroundPosition: "center",
        fontFamily: "'Segoe UI', sans-serif",
        overflow: "hidden",
    },
    overlay: {
        position: "fixed",
        top: 0,
        left: 0,
        width: "100vw",
        height: "100vh",
        backgroundColor: "rgba(0,0,0,0.55)",
    },
    card: {
        position: "relative",
        zIndex: 1,
        backgroundColor: "#FFFFFF",
        borderRadius: "12px",
        padding: "2.5rem 2rem",
        width: "100%",
        maxWidth: "380px",
        boxShadow: "0 20px 60px rgba(0,0,0,0.5)",
        margin: "1rem",
    },
    title: {
        fontSize: "1.8rem",
        fontWeight: 700,
        color: "#111",
        textAlign: "center",
        margin: 0,
    },
    subtitle: {
        fontSize: "0.85rem",
        color: "#666",
        textAlign: "center",
        marginTop: "0.4rem",
        marginBottom: "1.8rem",
    },
    form: {
        display: "flex",
        flexDirection: "column",
        gap: "1rem",
    },
    field: {
        display: "flex",
        flexDirection: "column",
        gap: "0.35rem",
    },
    label: {
        fontSize: "0.8rem",
        fontWeight: 600,
        color: "#333",
    },
    input: {
        padding: "0.75rem 1rem",
        borderRadius: "8px",
        border: "1.5px solid #e0e0e0",
        fontSize: "0.95rem",
        outline: "none",
        backgroundColor: "#FAFAFA",
        transition: "border-color 0.2s, box-shadow 0.2s",
    },
    error: {
        color: "#D64545",
        fontSize: "0.85rem",
        margin: 0,
    },
    button: {
        marginTop: "0.5rem",
        padding: "0.75rem",
        borderRadius: "6px",
        border: "none",
        backgroundColor: "#E3B341",
        color: "#111",
        fontWeight: 700,
        fontSize: "1rem",
        cursor: "pointer",
    },
};
