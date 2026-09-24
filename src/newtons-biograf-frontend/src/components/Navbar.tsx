import { useEffect, useState } from "react";
import { Link, NavLink, useLocation, useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import AccountModal from "./AccountModal";

function getInitials(name: string) {
    return name
        .split(" ")
        .filter(Boolean)
        .slice(0, 2)
        .map((part) => part[0].toUpperCase())
        .join("");
}

export default function Navbar() {
    const { role, user, isAuthenticated, logout } = useAuth();
    const navigate = useNavigate();
    const location = useLocation();
    const [menuOpen, setMenuOpen] = useState(false);

    // Close the mobile menu after every navigation. location.key changes even when
    // the same link is clicked again, so the menu closes in that case too.
    useEffect(() => {
        setMenuOpen(false);
    }, [location.key]);
    const isStaffOrAdmin = role === "Admin" || role === "Staff";
    const [showAccountModal, setShowAccountModal] = useState(false);

    const handleLogout = () => {
        logout();
        navigate("/");
    };

    return (
        <nav className="navbar navbar-expand-lg nb-navbar sticky-top">
            <div className="container">
                <Link className="navbar-brand" to="/">
                    <i className="bi bi-film me-2"></i>Newtons Biograf
                </Link>

                <button
                    className="navbar-toggler"
                    type="button"
                    onClick={() => setMenuOpen((open) => !open)}
                    aria-controls="mainNavbar"
                    aria-expanded={menuOpen}
                    aria-label="Toggle navigation"
                >
                    <span className="navbar-toggler-icon"></span>
                </button>

                <div className={`collapse navbar-collapse ${menuOpen ? "show" : ""}`} id="mainNavbar">
                    <ul className="navbar-nav me-auto mb-2 mb-lg-0">
                        <li className="nav-item">
                            <NavLink className="nav-link" to="/" end>Movies</NavLink>
                        </li>
                        <li className="nav-item"><NavLink className="nav-link" to="/showtimes">Showtimes</NavLink></li>
                        <li className="nav-item"><NavLink className="nav-link" to="/profile">My bookings</NavLink></li>
                        {isStaffOrAdmin && (
                            <li className="nav-item"><NavLink className="nav-link" to="/admin/showtimes">Manage showtimes</NavLink></li>
                        )}
                        {isStaffOrAdmin && (
                            <li className="nav-item"><NavLink className="nav-link" to="/admin/showtimes-overview">Showtimes overview</NavLink></li>
                        )}
                    </ul>

                    {isAuthenticated ? (
                        <div className="dropdown">
                            <button
                                className="nb-avatar dropdown-toggle"
                                type="button"
                                data-bs-toggle="dropdown"
                                aria-expanded="false"
                                aria-label="Account menu"
                            >
                                {user?.fullName ? getInitials(user.fullName) : <i className="bi bi-person-fill"></i>}
                            </button>
                            <ul className="dropdown-menu dropdown-menu-end shadow">
                                {user && (
                                    <>
                                        <li className="px-3 py-2">
                                            <div className="fw-semibold">{user.fullName}</div>
                                            <div className="small text-body-secondary">{user.email}</div>
                                        </li>
                                        <li><hr className="dropdown-divider" /></li>
                                    </>
                                )}
                                <li>
                                    <button className="dropdown-item" type="button" onClick={() => setShowAccountModal(true)}>
                                        <i className="bi bi-gear me-2"></i>Manage account
                                    </button>
                                </li>
                                <li>
                                    <button className="dropdown-item" type="button" onClick={handleLogout}>
                                        <i className="bi bi-box-arrow-right me-2"></i>Log out
                                    </button>
                                </li>
                            </ul>
                        </div>
                    ) : (
                        <Link className="btn btn-primary px-4" to="/login">
                            <i className="bi bi-person me-2"></i>Log in
                        </Link>
                    )}
                </div>
            </div>

            <AccountModal show={showAccountModal} onClose={() => setShowAccountModal(false)} />
        </nav>
    );
}