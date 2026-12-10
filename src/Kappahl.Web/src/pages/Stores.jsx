import { useEffect, useState } from "react";
import { api } from "../api";

// US-4.3 Skapa butik
export default function Stores() {
  const [stores, setStores] = useState([]);
  const [name, setName] = useState("");
  const [city, setCity] = useState("");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");

  async function load() {
    try {
      setStores(await api("/api/stores"));
    } catch (err) {
      setError(err.message);
    }
  }

  useEffect(() => {
    load();
  }, []);

  async function createStore(e) {
    e.preventDefault();
    setError("");
    setMessage("");
    try {
      await api("/api/stores", {
        method: "POST",
        body: { name: name.trim(), city: city.trim() },
      });
      setMessage(`Butiken ${name} är skapad.`);
      setName("");
      setCity("");
      load();
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <div>
      <h1>Butiker</h1>

      {error && <p className="error">{error}</p>}
      {message && <p className="ok">{message}</p>}

      <table>
        <thead>
          <tr><th>Butik</th><th>Stad</th></tr>
        </thead>
        <tbody>
          {stores.map((s) => (
            <tr key={s.id}>
              <td>{s.name}</td>
              <td>{s.city}</td>
            </tr>
          ))}
        </tbody>
      </table>

      <form className="card" onSubmit={createStore}>
        <h2>Ny butik</h2>
        <div className="row">
          <div>
            <label htmlFor="storeName">Namn</label>
            <input id="storeName" value={name} onChange={(e) => setName(e.target.value)} required minLength={2} />
          </div>
          <div>
            <label htmlFor="city">Stad</label>
            <input id="city" value={city} onChange={(e) => setCity(e.target.value)} required minLength={2} />
          </div>
        </div>
        <p><button type="submit">Skapa butik</button></p>
      </form>
    </div>
  );
} 