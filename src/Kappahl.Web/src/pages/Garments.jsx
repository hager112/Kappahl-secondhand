import { useCallback, useEffect, useState } from "react";
import { api } from "../api";

const STATUS_TEXT = {
  TillSalu: "Till salu",
  Salt: "Såld",
  TillAtervinning: "Till återvinning",
};

// US-2.3, US-2.4, US-2.8, US-2.9 och US-2.10 Butikens plagg
export default function Garments() {
  const [garments, setGarments] = useState([]);
  const [search, setSearch] = useState("");
  const [status, setStatus] = useState("");
  const [history, setHistory] = useState(null);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");

  // US-2.3 och US-2.8 Hämta butikens plagg, med sökning och statusfilter
  const load = useCallback(async () => {
    setError("");
    const params = new URLSearchParams();
    if (search.trim()) params.set("search", search.trim());
    if (status) params.set("status", status);
    try {
      setGarments(await api(`/api/garments?${params}`));
    } catch (err) {
      setError(err.message);
    }
  }, [search, status]);

  useEffect(() => {
    load();
  }, [load]);

  // US-2.4 Markera plagg som sålt
  async function markAsSold(garment) {
    setError("");
    setMessage("");
    try {
      await api(`/api/garments/${garment.id}/sold`, { method: "POST" });
      setMessage(`${garment.number} är markerat som sålt.`);
      load();
    } catch (err) {
      setError(err.message);
    }
  }

  // US-2.10 Visa ändringshistorik
  async function showHistory(garment) {
    setError("");
    try {
      const rows = await api(`/api/garments/${garment.id}/history`);
      setHistory({ number: garment.number, rows });
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <div>
      <h1>Butikens plagg</h1>

      <div className="row">
        <div>
          <label htmlFor="search">Sök</label>
          <input
            id="search"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Plaggnummer, storlek eller kategori"
          />
        </div>
        <div>
          <label htmlFor="status">Status</label>
          <select id="status" value={status} onChange={(e) => setStatus(e.target.value)}>
            <option value="">Alla</option>
            <option value="TillSalu">Till salu</option>
            <option value="Salt">Sålda</option>
            <option value="TillAtervinning">Till återvinning</option>
          </select>
        </div>
      </div>

      {error && <p className="error">{error}</p>}
      {message && <p className="ok">{message}</p>}

      {garments.length === 0 ? (
        <p className="muted">Inga plagg hittades.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th>Nummer</th><th>Kategori</th><th>Storlek</th><th>Skick</th>
              <th>Pris</th><th>Status</th><th>Registrerad</th><th></th>
            </tr>
          </thead>
          <tbody>
            {garments.map((g) => (
              <tr key={g.id}>
                <td><strong>{g.number}</strong></td>
                <td>{g.category}</td>
                <td>{g.size}</td>
                <td>{g.condition}</td>
                <td>{g.price} kr</td>
                <td><span className={`badge ${g.status}`}>{STATUS_TEXT[g.status] ?? g.status}</span></td>
                <td>{new Date(g.registeredAt).toLocaleDateString("sv-SE")}</td>
                <td>
                  {g.status === "Salt" ? (
                    <button className="secondary" onClick={() => showHistory(g)}>Historik</button>
                  ) : (
                    <button onClick={() => markAsSold(g)}>Markera sålt</button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      {history && (
        <div className="card">
          <h2>Historik för {history.number}</h2>
          {history.rows.length === 0 ? (
            <p className="muted">Inga ändringar.</p>
          ) : (
            <ul>
              {history.rows.map((h, i) => (
                <li key={i}>
                  {new Date(h.changedAt).toLocaleString("sv-SE")}: {h.changedBy} ändrade {h.field} från {STATUS_TEXT[h.oldValue] ?? h.oldValue} till {STATUS_TEXT[h.newValue] ?? h.newValue}
                </li>
              ))}
            </ul>
          )}
          <button className="secondary" onClick={() => setHistory(null)}>Stäng</button>
        </div>
      )}
    </div>
  );
} 