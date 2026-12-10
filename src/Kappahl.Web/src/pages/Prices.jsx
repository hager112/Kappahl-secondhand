import { useEffect, useState } from "react";
import { api } from "../api";

// US-3.1 Sätta grundpris och US-3.3 Senast ändrat av
export default function Prices() {
  const [categories, setCategories] = useState([]);
  const [values, setValues] = useState({});
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");

  async function load() {
    try {
      const list = await api("/api/categories");
      setCategories(list);
      setValues(Object.fromEntries(list.map((c) => [c.id, c.basePrice])));
    } catch (err) {
      setError(err.message);
    }
  }

  useEffect(() => {
    load();
  }, []);

  async function save(category) {
    setError("");
    setMessage("");
    try {
      await api(`/api/categories/${category.id}`, {
        method: "PUT",
        body: { basePrice: Number(values[category.id]) },
      });
      setMessage(`Grundpriset för ${category.name} är sparat. Det gäller nya plagg.`);
      load();
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <div>
      <h1>Grundpriser</h1>
      <p className="muted">
        Prisförslaget räknas ut som grundpris × skickfaktor (A 100 %, B 70 %, C 40 %).
        Plagg som redan är registrerade behåller sitt pris.
      </p>

      {error && <p className="error">{error}</p>}
      {message && <p className="ok">{message}</p>}

      <table>
        <thead>
          <tr><th>Kategori</th><th>Grundpris (kr)</th><th>Senast ändrat av</th><th></th></tr>
        </thead>
        <tbody>
          {categories.map((c) => (
            <tr key={c.id}>
              <td><strong>{c.name}</strong></td>
              <td style={{ maxWidth: 140 }}>
                <input
                  type="number"
                  min="1"
                  value={values[c.id] ?? ""}
                  onChange={(e) => setValues({ ...values, [c.id]: e.target.value })}
                />
              </td>
              <td className="muted">
                {c.updatedBy
                  ? `${c.updatedBy}, ${new Date(c.updatedAt).toLocaleDateString("sv-SE")}`
                  : "Inte ändrat"}
              </td>
              <td>
                <button onClick={() => save(c)} disabled={Number(values[c.id]) === c.basePrice}>
                  Spara
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
} 