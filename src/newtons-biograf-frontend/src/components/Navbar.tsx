import { Link } from "react-router-dom";

export default function Navbar() {
    return (
        <nav style={{ display: "flex", gap: "1rem", padding: "1rem" }}>
            <Link to="/">Hem</Link>
            <Link to="/movies">Filmer</Link>
            <Link to="/showtimes">Visningar</Link>
            <Link to="/profile">Mina bokningar</Link>
            <Link to="/login">Logga in</Link>
            <Link to="/register">Registrera</Link>
        </nav>
    );
}