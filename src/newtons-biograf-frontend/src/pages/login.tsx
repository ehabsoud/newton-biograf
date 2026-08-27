import{ useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";

export default function Login() {
    const [ email, setEmail ] = useState("");
    const [ password, setPassword ] = useState("");
    const [ error, setError ] = useState("");   
    const { login } = useAuth();
    const navigate = useNavigate();
    
    const handeleSubmit = async (e:React.FormEvent) => {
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
        <div>
            <h1> Login </h1>

            <form onSubmit={handeleSubmit}>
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
                        required
                    />
                </div>
                {error && <p style ={{color: "red"}}>{error}</p>}
                <button type="submit">Login</button>
            </form>
        </div>
    );
}
