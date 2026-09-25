import {BrowserRouter, Route, Routes} from "react-router-dom";
import {AuthProvider} from "./context/AuthContext";
import ProtectedRoute from "./components/ProtectedRoute";
import Navbar from "./components/Navbar";
import Login from "./pages/Login";
import Register from "./pages/Register";
import Admin from "./pages/AdminDashboard";
import AdminMovies from "./pages/AdminMovies";
import AdminAuditoriums from "./pages/AdminAuditoriums";
import AdminShowtimes from "./pages/AdminShowtimes";
import AdminPricing from "./pages/AdminPricing";
import BookingPage from "./pages/BookingPage";
import MoviesPage from "./pages/MoviesPage";
import ProfilePage from "./pages/ProfilePage";
import BookingDetailsPage from "./pages/BookingDetailsPage";
import ShowtimesPage from "./pages/ShowtimesPage";
import AdminPersonnel from "./pages/AdminPersonnel";

function App() {
    return (
        <BrowserRouter>
            <AuthProvider>
                <Navbar/>
                <Routes>
                    <Route path="/" element={<MoviesPage/>}/>
                    <Route path="/login" element={<Login/>}/>
                    <Route path="/register" element={<Register/>}/>
                    <Route path="/showtimes" element={<ShowtimesPage/>}/>

                    <Route
                        path="/admin"
                        element={
                            <ProtectedRoute requireRole="Admin">
                                <Admin/>
                            </ProtectedRoute>
                        }
                    />
                    <Route
                        path="/admin/movies"
                        element={
                            <ProtectedRoute requireRole="Admin">
                                <AdminMovies/>
                            </ProtectedRoute>
                        }
                    />
                    <Route
                        path="/admin/auditoriums"
                        element={
                            <ProtectedRoute requireRole="Admin">
                                <AdminAuditoriums/>
                            </ProtectedRoute>
                        }
                    />
                    <Route
                        path="/admin/showtimes"
                        element={
                            <ProtectedRoute requireRole={["Admin", "Staff"]}>
                                <AdminShowtimes/>
                            </ProtectedRoute>
                        }
                    />
                    <Route
                        path="/admin/pricing"
                        element={
                            <ProtectedRoute requireRole="Admin">
                                <AdminPricing/>
                            </ProtectedRoute>
                        }
                    />
                    <Route
                        path="/profile"
                        element={
                            <ProtectedRoute>
                                <ProfilePage/>
                            </ProtectedRoute>
                        }
                    />
                    <Route
                        path="/bookings/:id"
                        element={
                            <ProtectedRoute>
                                <BookingDetailsPage/>
                            </ProtectedRoute>
                        }
                    />
                    <Route
                        path="/booking/:showtimeId"
                        element={
                            <ProtectedRoute>
                                <BookingPage/>
                            </ProtectedRoute>
                        }
                    />
                    <Route
                        path="/admin/personnel"
                        element={
                            <ProtectedRoute requireRole="Admin">
                                <AdminPersonnel/>
                            </ProtectedRoute>
                        }
                    />
                </Routes>
            </AuthProvider>
        </BrowserRouter>
    );
}

export default App;