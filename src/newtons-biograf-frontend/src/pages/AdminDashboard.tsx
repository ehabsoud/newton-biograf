import { Link } from "react-router-dom";

interface AdminLink {
    to: string;
    title: string;
    description: string;
    icon: string;
}

const links: AdminLink[] = [
    { to: "/admin/personnel", title: "Personnel Management", description: "Create staff accounts, manage roles, and remove customers.", icon: "bi-people" },
    { to: "/admin/movies", title: "Movie Management", description: "Add, edit, and remove movies from the catalog.", icon: "bi-film" },
    { to: "/admin/showtimes", title: "Showtime Management", description: "Schedule and manage showtimes for auditoriums.", icon: "bi-calendar-event" },
    { to: "/admin/pricing", title: "VIP Surcharge", description: "Set the surcharge applied to VIP seating.", icon: "bi-tag" },
    { to: "/admin/auditoriums", title: "Auditorium Management", description: "Manage auditoriums, rows, and seats.", icon: "bi-grid-3x3-gap" },
];

export default function AdminDashboard() {
    return (
        <div className="container py-4">
            <h1 className="mb-4">Admin Dashboard</h1>
            <div className="row g-3">
                {links.map((link) => (
                    <div className="col-md-6 col-lg-4" key={link.to}>
                        <Link to={link.to} className="text-decoration-none">
                            <div className="card h-100 shadow-sm">
                                <div className="card-body">
                                    <i className={`bi ${link.icon} fs-2 mb-2 d-block`}></i>
                                    <h5 className="card-title">{link.title}</h5>
                                    <p className="card-text text-body-secondary small mb-0">{link.description}</p>
                                </div>
                            </div>
                        </Link>
                    </div>
                ))}
            </div>
        </div>
    );
}