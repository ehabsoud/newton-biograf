import { useState} from "react";
import { useNavigate } from "react-router-dom";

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
                throw new Error(errorData.message || "Registration failed" );
                    
                
                
            }
            navigate("/login");
        } catch (err: any) {
            setError(err.message || "Registration failed. Please try again.");
        }
    };

    return (
        <div>
            <h1>Create a account</h1>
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
                <button type="submit">Register</button>
            </form>
        </div>
    );
}