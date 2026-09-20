import {Navigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import type { ReactNode } from "react";

interface ProtectedRouteProps {
    children: ReactNode;
    // A single role, or a list of roles of which the user must have one.
    requireRole?: string | string[];

}
export default function ProtectedRoute({ children, requireRole }: ProtectedRouteProps) {
    const { isAuthenticated, role } = useAuth();
    if (!isAuthenticated) {
        return <Navigate to="/login" replace />;
    }
    if (requireRole) {
        const allowedRoles = Array.isArray(requireRole) ? requireRole : [requireRole];
        if (!role || !allowedRoles.includes(role)) {
            return <Navigate to="/" replace />;
        }
    }
    return <>{children}</>;
}
