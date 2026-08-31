const API_BASE_URL = "http://localhost:5158/api";

export async function apiFetch(
  endpoint: string,
  options: RequestInit = {},
  token?: string | null,
  onSessionExpired?: () => void
) {
  const headers: HeadersInit = {
    "Content-Type": "application/json",
    ...(options.headers || {}),
  };

  if (token) {
    (headers as Record<string, string>)["Authorization"] = `Bearer ${token}`;
  }

  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    ...options,
    headers,
  });

  if (response.status === 401 && onSessionExpired) {
    onSessionExpired();
    throw new Error("Session expired. Please log in again.");
  }

  return response;
}
