import { Link } from "react-router-dom";
import { useAuth } from "../context/AuthContext";

export default function Navbar() {
    const { role } = useAuth();
    const isStaffOrAdmin = role === "Admin" || role === "Staff";

    return (
        <nav style={{ display: "flex", gap: "1rem", padding: "1rem" }}>
            <Link to="/">Hem</Link>
            <Link to="/movies">Filmer</Link>
            <Link to="/showtimes">Visningar</Link>
            <Link to="/profile">Mina bokningar</Link>
            {isStaffOrAdmin && <Link to="/admin/showtimes">Hantera visningar</Link>}
            {isStaffOrAdmin && <Link to="/admin/showtimes-overview">Visningsöversikt</Link>}
            <Link to="/login">Logga in</Link>
            <Link to="/register">Registrera</Link>
        </nav>
    );
}
