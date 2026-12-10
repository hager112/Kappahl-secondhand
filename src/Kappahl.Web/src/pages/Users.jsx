import { useEffect, useState } from "react";
import { api } from "../api";
import { useAuth } from "../AuthContext";

// Roller skickas som siffror till API:t
const ROLES = [
  { value: 0, label: "Butikspersonal" },
  { value: 1, label: "Samordnare" },
  { value: 2, label: "Admin" },
];

const EMPTY = { name: "", email: "", password: "", role: 0, storeId: "" };

// US-4.1 Skapa användare och US-4.2 Inaktivera konto
export default function Users() {
  const { user: me } = useAuth();
  const [users, setUsers] = useState([]);
  const [stores, setStores] = useState([]);
  const [form, setForm] = useState(EMPTY);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");

  async function load() {
    try {
      setUsers(await api("/api/users"));
      setStores(await api("/api/stores"));
    } catch (err) {
      setError(err.message);
    }
  }

  useEffect(() => {
    load();
  }, []);

  function update(field, value) {
    setForm({ ...form, [field]: value });
  }

  async function createUser(e) {
    e.preventDefault();
    setError("");
    setMessage("");

    const role = Number(form.role);
    try {
      await api("/api/users", {
        method: "POST",
        body: {
          name: form.name.trim(),
          email: form.email.trim(),
          password: form.password,
          role,
          // Bara butikspersonal kopplas till en butik
          storeId: role === 0 && form.storeId ? Number(form.storeId) : null,
        },
      });
      setMessage(`Kontot för ${form.name} är skapat.`);
      setForm(EMPTY);
      load();
    } catch (err) {
      setError(err.message);
    }
  }

  async function deactivate(user) {
    setError("");
    setMessage("");
    try {
      await api(`/api/users/${user.id}/deactivate`, { method: "POST" });
      setMessage(`${user.name} är inaktiverad och kan inte längre logga in.`);
      load();
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <div>
      <h1>Användare</h1>

      {error && <p className="error">{error}</p>}
      {message && <p className="ok">{message}</p>}

      <table>
        <thead>
          <tr><th>Namn</th><th>E-post</th><th>Roll</th><th>Butik</th><th>Status</th><th></th></tr>
        </thead>
        <tbody>
          {users.map((u) => {
            // Man kan inte inaktivera sitt eget konto, därför visas ingen knapp där
            const isMe = u.email === me?.email;
            return (
              <tr key={u.id}>
                <td>{u.name}</td>
                <td>{u.email}</td>
                <td>{u.role}</td>
                <td>{u.store ?? "–"}</td>
                <td>{u.isActive ? "Aktiv" : <span className="muted">Inaktiv</span>}</td>
                <td>
                  {isMe ? (
                    <span className="muted">Du</span>
                  ) : (
                    u.isActive && (
                      <button className="secondary" onClick={() => deactivate(u)}>Inaktivera</button>
                    )
                  )}
                </td>
              </tr>
            );
          })}
        </tbody>
      </table>

      <form className="card" onSubmit={createUser} autoComplete="off">
        <h2>Ny användare</h2>
        <div className="row">
          <div>
            <label htmlFor="name">Namn</label>
            <input id="name" value={form.name} onChange={(e) => update("name", e.target.value)} autoComplete="off" required />
          </div>
          <div>
            <label htmlFor="email">E-post</label>
            <input id="email" type="email" value={form.email} onChange={(e) => update("email", e.target.value)} autoComplete="off" required />
          </div>
        </div>
        <div className="row">
          <div>
            <label htmlFor="password">Tillfälligt lösenord (minst 8 tecken)</label>
            <input id="password" type="password" minLength={8} value={form.password} onChange={(e) => update("password", e.target.value)} autoComplete="new-password" required />
          </div>
          <div>
            <label htmlFor="role">Roll</label>
            <select id="role" value={form.role} onChange={(e) => update("role", e.target.value)}>
              {ROLES.map((r) => (
                <option key={r.value} value={r.value}>{r.label}</option>
              ))}
            </select>
          </div>
          {Number(form.role) === 0 && (
            <div>
              <label htmlFor="store">Butik</label>
              <select id="store" value={form.storeId} onChange={(e) => update("storeId", e.target.value)} required>
                <option value="">Välj butik</option>
                {stores.map((s) => (
                  <option key={s.id} value={s.id}>{s.name}</option>
                ))}
              </select>
            </div>
          )}
        </div>
        <p><button type="submit">Skapa konto</button></p>
      </form>
    </div>
  );
} 