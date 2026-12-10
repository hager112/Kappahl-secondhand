import { useEffect, useState } from "react";
import { api } from "../api";

// US-3.2 Översikt per butik för samordnaren.
// Bara sammanställda siffror visas, aldrig enskilda plagg.
export default function Overview() {
  const [stores, setStores] = useState([]);
  const [error, setError] = useState("");

  useEffect(() => {
    api("/api/stats/stores").then(setStores).catch((err) => setError(err.message));
  }, []);

  return (
    <div>
      <h1>Översikt per butik</h1>
      <p className="muted">Mål: minst 50 % av plaggen ska säljas inom 30 dagar.</p>

      {error && <p className="error">{error}</p>}

      <table>
        <thead>
          <tr>
            <th>Butik</th>
            <th>Registrerade</th>
            <th>Sålda</th>
            <th>Sålda inom 30 dagar</th>
            <th>Snittid till försäljning</th>
            <th>Mål</th>
          </tr>
        </thead>
        <tbody>
          {stores.map((s) => (
            <tr key={s.storeId}>
              <td><strong>{s.store}</strong></td>
              <td>{s.registered}</td>
              <td>{s.sold}</td>
              <td>{s.soldWithin30Days} ({s.soldWithin30DaysPercent} %)</td>
              <td>{s.averageDaysToSale === null ? "–" : `${s.averageDaysToSale} dagar`}</td>
              <td>
                {s.registered === 0 ? (
                  <span className="muted">Inga plagg än</span>
                ) : s.goalReached ? (
                  <span className="ok">Nått</span>
                ) : (
                  <span className="error">Inte nått</span>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
} 