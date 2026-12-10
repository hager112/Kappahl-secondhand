import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../AuthContext";

// Var varje roll hamnar efter inloggningen
const START_PAGE = {
  Butikspersonal: "/inlamning",
  Samordnare: "/oversikt",
  Admin: "/anvandare",
};

// US-1.1 Logga in
export default function Login() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  async function handleSubmit(e) {
    e.preventDefault();
    setError("");
    setLoading(true);
    try {
      const user = await login(email, password);
      navigate(START_PAGE[user.role] ?? "/");
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  return (
    <form className="login" onSubmit={handleSubmit}>
      <h1>KappAhl Second Hand</h1>
      <p className="muted">Logga in med ditt arbetskonto.</p>

      <label htmlFor="email">E-post</label>
      <input
        id="email"
        type="email"
        value={email}
        onChange={(e) => setEmail(e.target.value)}
        autoComplete="username"
        required
      />

      <label htmlFor="password">Lösenord</label>
      <input
        id="password"
        type="password"
        value={password}
        onChange={(e) => setPassword(e.target.value)}
        autoComplete="current-password"
        required
      />

      {error && <p className="error">{error}</p>}

      <p>
        <button type="submit" disabled={loading}>
          {loading ? "Loggar in..." : "Logga in"}
        </button>
      </p>
    </form>
  );
} 