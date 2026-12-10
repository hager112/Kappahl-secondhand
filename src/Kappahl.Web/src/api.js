// Alla anrop till API:t går via den här filen.
// Adressen till API:t sätts i .env-filen (VITE_API_URL).
const API_URL = import.meta.env.VITE_API_URL ?? "";

const TOKEN_KEY = "kappahl-token";

export function getToken() {
  return sessionStorage.getItem(TOKEN_KEY);
}

export function setToken(token) {
  if (token) sessionStorage.setItem(TOKEN_KEY, token);
  else sessionStorage.removeItem(TOKEN_KEY);
}

// Gör om API:ts felsvar (ProblemDetails) till en läsbar text
async function readError(response) {
  try {
    const body = await response.json();
    if (body.errors) {
      return Object.values(body.errors).flat().join(" ");
    }
    return body.title ?? "Något gick fel";
  } catch {
    return "Något gick fel";
  }
}

export async function api(path, { method = "GET", body } = {}) {
  const headers = { "Content-Type": "application/json" };
  const token = getToken();
  if (token) headers.Authorization = `Bearer ${token}`;

  const response = await fetch(`${API_URL}${path}`, {
    method,
    headers,
    body: body ? JSON.stringify(body) : undefined,
  });

  // Utgången eller ogiltig inloggning: logga ut och gå till inloggningen
  if (response.status === 401 && !path.startsWith("/api/auth/login")) {
    setToken(null);
    window.location.href = "/";
    throw new Error("Du har loggats ut");
  }

  if (!response.ok) {
    if (response.status === 403) throw new Error("Du har inte behörighet till det här");
    if (response.status === 429) throw new Error("För många försök. Vänta 15 minuter och försök igen.");
    throw new Error(await readError(response));
  }

  if (response.status === 204) return null;
  return response.json();
} 