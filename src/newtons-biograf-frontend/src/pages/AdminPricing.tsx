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
    <div>
      <h1>VIP Surcharge</h1>
      <p>
        <Link to="/admin">&larr; Back to Personnel Management</Link>
      </p>

      <section>
        <h2>Global VIP surcharge</h2>
        <p>
          The surcharge added to the ticket price for every VIP seat.
        </p>
        {loadError && <p style={{ color: "red" }}>{loadError}</p>}
        {currentSurcharge !== null && (
          <p>
            Current surcharge: <strong>{currentSurcharge} SEK</strong>
          </p>
        )}

        <form onSubmit={handleSubmit}>
          <div>
            <label htmlFor="vipSurcharge">New VIP surcharge (SEK):</label>
            <input
              type="number"
              id="vipSurcharge"
              value={input}
              onChange={(e) => setInput(e.target.value)}
              onFocus={(e) => e.target.select()}
              min={0}
              step="0.01"
              required
            />
          </div>

          {formError && <p style={{ color: "red" }}>{formError}</p>}
          {formSuccess && <p style={{ color: "green" }}>{formSuccess}</p>}

          <button type="submit" disabled={saving || currentSurcharge === null}>
            {saving ? "Saving..." : "Save surcharge"}
          </button>
        </form>
      </section>
    </div>
  );
}
