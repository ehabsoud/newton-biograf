import { useState, useEffect } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { getVipSurcharge, updateVipSurcharge } from "../services/pricingService";

export default function AdminPricing() {
    const { token, handleSessionExpired } = useAuth();

    // The surcharge currently stored in the backend, shown next to the form.
    const [currentSurcharge, setCurrentSurcharge] = useState<number | null>(null);
    // Kept as a string so the field can be empty while typing.
    const [input, setInput] = useState("");
    const [loadError, setLoadError] = useState("");
    const [formError, setFormError] = useState("");
    const [formSuccess, setFormSuccess] = useState("");
    const [saving, setSaving] = useState(false);

    useEffect(() => {
        const load = async () => {
            setLoadError("");
            try {
                const settings = await getVipSurcharge(token, handleSessionExpired);
                setCurrentSurcharge(settings.vipSurcharge);
                setInput(String(settings.vipSurcharge));
            } catch (err: any) {
                setLoadError(err.message || "Failed to load the VIP surcharge.");
            }
        };
        load();
    }, []);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setFormError("");
        setFormSuccess("");

        const value = Number(input);
        if (input.trim() === "" || !Number.isFinite(value) || value < 0) {
            setFormError("VIP surcharge must be zero or greater.");
            return;
        }

        setSaving(true);
        try {
            const updated = await updateVipSurcharge({ vipSurcharge: value }, token, handleSessionExpired);
            setCurrentSurcharge(updated.vipSurcharge);
            setInput(String(updated.vipSurcharge));
            setFormSuccess("VIP surcharge updated successfully!");
        } catch (err: any) {
            setFormError(err.message || "Failed to update the VIP surcharge. Please try again.");
        } finally {
            setSaving(false);
        }
    };

    return (
        <div className="container py-4">
            <Link to="/admin" className="small text-decoration-none">
                <i className="bi bi-arrow-left me-1"></i>Back to Admin Dashboard
            </Link>

            <div className="d-flex flex-wrap align-items-center justify-content-between gap-3 mt-2 mb-4">
                <div>
                    <h1 className="h3 fw-bold mb-1">VIP Surcharge</h1>
                    <p className="text-body-secondary mb-0">
                        The surcharge added to the ticket price for every VIP seat.
                    </p>
                </div>
            </div>

            <div className="card mb-4">
                <div className="card-body">
                    <h2 className="h5 fw-semibold mb-3">Global VIP surcharge</h2>

                    {loadError && (
                        <div className="alert alert-danger py-2" role="alert">
                            <i className="bi bi-exclamation-circle me-2"></i>{loadError}
                        </div>
                    )}

                    {currentSurcharge !== null && (
                        <p className="text-body-secondary">
                            Current surcharge: <strong>{currentSurcharge} SEK</strong>
                        </p>
                    )}

                    {formError && (
                        <div className="alert alert-danger py-2" role="alert">
                            <i className="bi bi-exclamation-circle me-2"></i>{formError}
                        </div>
                    )}
                    {formSuccess && (
                        <div className="alert alert-success d-flex align-items-center justify-content-between py-2" role="status">
                            <span><i className="bi bi-check-circle me-2"></i>{formSuccess}</span>
                            <button type="button" className="btn-close" aria-label="Close" onClick={() => setFormSuccess("")}></button>
                        </div>
                    )}

                    <form onSubmit={handleSubmit}>
                        <div className="row g-3">
                            <div className="col-md-4">
                                <label htmlFor="vipSurcharge" className="form-label">New VIP surcharge (SEK)</label>
                                <input
                                    type="number"
                                    id="vipSurcharge"
                                    className="form-control"
                                    value={input}
                                    onChange={(e) => setInput(e.target.value)}
                                    onFocus={(e) => e.target.select()}
                                    min={0}
                                    step="0.01"
                                    required
                                />
                            </div>
                        </div>

                        <button type="submit" className="btn btn-primary mt-3" disabled={saving || currentSurcharge === null}>
                            {saving && <span className="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>}
                            Save surcharge
                        </button>
                    </form>
                </div>
            </div>
        </div>
    );
}