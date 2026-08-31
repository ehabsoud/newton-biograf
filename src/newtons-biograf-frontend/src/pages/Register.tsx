import { useState} from "react";
import { useNavigate } from "react-router-dom";
import bgImage from "../images/002.jpg";

export default function Register() {
    const [fullName, setFullName] = useState("");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");
    const navigate = useNavigate();

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError("");
        try {
            const response = await fetch("http://localhost:5158/api/auth/register" , {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                },
                body: JSON.stringify({ fullName: fullName, email: email, password: password }),
            });
            if (!response.ok) {
                const errorData = await response.json();
                const errorMessage = Array.isArray(errorData)
                  ? errorData.map((err: any) => err.description).join(" ")
                  : errorData.message || "Registration failed";
                throw new Error(errorMessage);
            }
            navigate("/login");
        } catch (err: any) {
            setError(err.message || "Registration failed. Please try again.");
        }
    };

    return (
        <div style={styles.page}>
            <div style={styles.overlay}></div>
          <div style={styles.card}>
            <h1 style={styles.title}>Create Account</h1>
            <p style={styles.subtitle}>Join us and book your next movie experience</p>
    
            <form onSubmit={handleSubmit} style={styles.form}>
              <div style={styles.field}>
                <label htmlFor="fullName" style={styles.label}>Name</label>
                <input
                  type="text"
                  id="fullName"
                  value={fullName}
                  onChange={(e) => setFullName(e.target.value)}
                  required
                  style={styles.input}
                />
              </div>
    
              <div style={styles.field}>
                <label htmlFor="email" style={styles.label}>Email</label>
                <input
                  type="email"
                  id="email"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  required
                  style={styles.input}
                />
              </div>
    
              <div style={styles.field}>
                <label htmlFor="password" style={styles.label}>Password</label>
                <input
                  type="password"
                  id="password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  minLength={6}
                  required
                  style={styles.input}
                />
              </div>
    
              {error && <p style={styles.error}>{error}</p>}
    
              <button type="submit" style={styles.button}>
                Register
              </button>
            </form>
          </div>
        </div>
      );
    }
    
    const styles: { [key: string]: React.CSSProperties } = {
      page: 
      {
        position: "fixed",
        top: 0,
        left: 0,
        width: "100vw",
        height: "100vh",
        display: "flex",
        justifyContent: "center",
        alignItems: "center",
        backgroundImage: `url(${bgImage})`,
        backgroundSize: "cover",
        backgroundPosition: "center",
        fontFamily: "'segoe UI', sans-serif",
        overflow: "hidden",
    
        
      },
      overlay: {
        position: "fixed",
        top: 0,
        left: 0,
        width: "100Vw",
        height: "100Vh",
        backgroundColor: "rgba(0, 0, 0, 0.55)",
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
        margin: " 1rem",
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
        padding: "0.65rem 0.75rem",
        borderRadius: "6px",
        border: "1px solid #ddd",
        fontSize: "0.95rem",
        outline: "none",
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