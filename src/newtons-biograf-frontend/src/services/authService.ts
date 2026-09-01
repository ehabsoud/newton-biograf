import { apiFetch } from "./api";

const API_URL = "http://localhost:5158/api/Auth";

// ---- Login ----
export interface LoginResponse {
  token: string;
  email: string;
  fullName: string;
  role: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export async function loginUser(
  credentials: LoginRequest
): Promise<LoginResponse> {
  const response = await fetch(`${API_URL}/login`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(credentials),
  });

  if (!response.ok) {
    const errorData = await response.json().catch(() => null);
    throw new Error(errorData?.message ?? "Login failed.");
  }

  return response.json();
}

// ---- Register ----
export interface RegisterRequest {
  fullName: string;
  email: string;
  password: string;
}

export async function registerUser(data: RegisterRequest): Promise<void> {
  const response = await fetch(`${API_URL}/register`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(data),
  });

  if (!response.ok) {
    const errorData = await response.json().catch(() => null);
    const errorMessage = Array.isArray(errorData)
      ? errorData.map((err: any) => err.description).join(" ")
      : errorData?.message || "Registration failed";
    throw new Error(errorMessage);
  }
}

// ---- Create staff (admin only) ----
export interface CreateStaffRequest {
  fullName: string;
  email: string;
  password: string;
}

export async function createStaff(
  data: CreateStaffRequest,
  token: string | null,
  onSessionExpired?: () => void
): Promise<void> {
  const response = await apiFetch(
    "/auth/staff",
    {
      method: "POST",
      body: JSON.stringify(data),
    },
    token,
    onSessionExpired
  );

  if (!response.ok) {
    const text = await response.text();
    throw new Error(text || `Request failed with status ${response.status}`);
  }
}

// ---- Assign role (admin only) ----
export interface AssignRoleRequest {
  email: string;
  role: string;
}

export async function assignRole(
  data: AssignRoleRequest,
  token: string | null,
  onSessionExpired?: () => void
): Promise<void> {
  const response = await apiFetch(
    "/auth/role",
    {
      method: "POST",
      body: JSON.stringify(data),
    },
    token,
    onSessionExpired
  );

  if (!response.ok) {
    const text = await response.text();
    throw new Error(text || `Request failed with status ${response.status}`);
  }
}
// ---- Get staff list (admin only) ----
export interface StaffMember {
    id: string;
    fullName: string;
    email: string;
    role: string;
  }
  
  export async function getStaffList(
    token: string | null,
    onSessionExpired?: () => void
  ): Promise<StaffMember[]> {
    const response = await apiFetch(
      "/auth/staff",
      { method: "GET" },
      token,
      onSessionExpired
    );
  
    if (!response.ok) {
      const text = await response.text();
      throw new Error(text || `Request failed with status ${response.status}`);
    }
  
    return response.json();
  }