import {Navigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import type { ReactNode } from "react";

interface ProtectedRouteProps {
    children: ReactNode;
    requireRole?: string;

}
export default function ProtectedRoute({ children, requireRole }: ProtectedRouteProps) {
    const { isAuthenticated, role } = useAuth();
    if (!isAuthenticated) {
        return <Navigate to="/login" replace />;
    }
    if (requireRole && role !== requireRole) {
        return <Navigate to="/" replace />;
    }
    return <>{children}</>;
}
