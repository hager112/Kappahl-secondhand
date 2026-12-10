import { createContext, useContext, useState } from "react";
import { api, setToken } from "./api";

// Håller reda på vem som är inloggad, så att alla sidor kan använda det
const AuthContext = createContext(null);

const USER_KEY = "kappahl-user";
const ROLES = ["Butikspersonal", "Samordnare", "Admin"];

function loadUser() {
  try {
    return JSON.parse(sessionStorage.getItem(USER_KEY));
  } catch {
    return null;
  }
}

export function AuthProvider({ children }) {
  const [user, setUser] = useState(loadUser);

  // US-1.1 Logga in
  async function login(email, password) {
    const result = await api("/api/auth/login", {
      method: "POST",
      body: { email, password },
    });

    // Rollen kan komma som text eller siffra, därför görs den om till text
    const role = typeof result.role === "number" ? ROLES[result.role] : result.role;
    const loggedIn = {
      name: result.name,
      email: email.trim().toLowerCase(),
      role,
      storeId: result.storeId,
    };

    setToken(result.token);
    sessionStorage.setItem(USER_KEY, JSON.stringify(loggedIn));
    setUser(loggedIn);
    return loggedIn;
  }

  // US-1.2 Logga ut: token och användare tas bort från webbläsaren
  function logout() {
    setToken(null);
    sessionStorage.removeItem(USER_KEY);
    setUser(null);
  }

  return (
    <AuthContext.Provider value={{ user, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

// eslint-disable-next-line react-refresh/only-export-components
export function useAuth() {
  return useContext(AuthContext);
} 