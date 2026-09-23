import { createContext, useContext, useState, ReactNode } from "react";

interface AuthUser {
    fullName: string;
    email: string;
}

interface AuthContextType {
    isAuthenticated: boolean;
    token: string | null;
    role: string | null;
    user: AuthUser | null;
    login: (token: string, role: string) => void;
    logout: () => void;
    handleSessionExpired: () => void;
}

const EMAIL_CLAIM = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress";

// Reads name and email from the JWT payload (claims are set in JwtService on the backend)
function getUserFromToken(token: string | null): AuthUser | null {
    if (!token) return null;
    try {
        const base64 = token.split(".")[1].replace(/-/g, "+").replace(/_/g, "/");
        const bytes = Uint8Array.from(atob(base64), (c) => c.charCodeAt(0));
        const payload = JSON.parse(new TextDecoder().decode(bytes));
        return {
            fullName: payload.FullName ?? "",
            email: payload[EMAIL_CLAIM] ?? payload.email ?? "",
        };
    } catch {
        return null;
    }
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
    const [token, setToken] = useState<string | null>(localStorage.getItem("token"));
    const [role, setRole] = useState<string | null>(localStorage.getItem("role"));

    const login = (newToken: string, newRole: string) => {
        localStorage.setItem("token", newToken);
        localStorage.setItem("role", newRole);
        setToken(newToken);
        setRole(newRole);
    };

    const logout = () => {
        localStorage.removeItem("token");
        localStorage.removeItem("role");
        setToken(null);
        setRole(null);
    };

    const handleSessionExpired = () => {
        logout();
        window.location.href = "/login";
    };

    return (
        <AuthContext.Provider
            value={{ token, role, user: getUserFromToken(token), login, logout, handleSessionExpired, isAuthenticated: !!token }}>
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    const context = useContext(AuthContext);
    if (!context) {
        throw new Error("useAuth must be used within an AuthProvider");
    }
    return context;
}
