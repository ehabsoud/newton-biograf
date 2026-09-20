import { apiFetch } from "./api";

export interface PricingSettings {
  vipSurcharge: number;
}

// Reads validation errors out of ASP.NET Core's ValidationProblemDetails shape
// ({ errors: { Field: ["message"] } }) or a { message } body.
async function parseErrorMessage(response: Response): Promise<string> {
  const text = await response.text();
  try {
    const data = JSON.parse(text);
    const firstError = data?.errors && Object.values(data.errors)[0];
    if (Array.isArray(firstError) && firstError.length > 0) {
      return firstError[0];
    }
    if (data?.message) {
      return data.message;
    }
  } catch {
    // Not JSON - fall through and use the raw text below.
  }
  return text || `Request failed with status ${response.status}`;
}

// ---- Get global VIP surcharge (admin only) ----
export async function getVipSurcharge(
  token: string | null,
  onSessionExpired?: () => void
): Promise<PricingSettings> {
  const response = await apiFetch(
    "/Pricing/vip-surcharge",
    {},
    token,
    onSessionExpired
  );

  if (!response.ok) {
    throw new Error(await parseErrorMessage(response));
  }

  return response.json();
}

// ---- Update global VIP surcharge (admin only) ----
export async function updateVipSurcharge(
  data: PricingSettings,
  token: string | null,
  onSessionExpired?: () => void
): Promise<PricingSettings> {
  const response = await apiFetch(
    "/Pricing/vip-surcharge",
    { method: "PUT", body: JSON.stringify(data) },
    token,
    onSessionExpired
  );

  if (!response.ok) {
    throw new Error(await parseErrorMessage(response));
  }

  return response.json();
}
