import { useEffect, useState } from "react";
import { api } from "../api";

const BRANDS = [
  { value: 0, label: "KappAhl" },
  { value: 1, label: "Newbie" },
];

// Skicket skickas som siffra till API:t, men visas som A, B och C
const CONDITIONS = [
  { value: 0, label: "A", text: "Som ny" },
  { value: 1, label: "B", text: "Fint skick" },
  { value: 2, label: "C", text: "Synligt använd" },
];

// US-2.1, US-2.2, US-2.6 och US-2.7 Ny inlämning
export default function NewSubmission() {
  const [categories, setCategories] = useState([]);
  const [submission, setSubmission] = useState(null);

  const [brand, setBrand] = useState(0);
  const [categoryId, setCategoryId] = useState("");
  const [size, setSize] = useState("");
  const [condition, setCondition] = useState(null);
  const [suggestion, setSuggestion] = useState(null);
  const [price, setPrice] = useState("");
  const [priceComment, setPriceComment] = useState("");

  const [lastNumber, setLastNumber] = useState(null);
  const [error, setError] = useState("");
  const [saving, setSaving] = useState(false);

  // Kategorierna behövs i rullistan
  useEffect(() => {
    api("/api/categories").then(setCategories).catch((err) => setError(err.message));
  }, []);

  // US-2.2 Hämta prisförslag när kategori och skick är valda
  useEffect(() => {
    setSuggestion(null);
    setPrice("");
    setPriceComment("");
    if (!categoryId || condition === null) return;

    const letter = CONDITIONS[condition].label;
    api(`/api/price-suggestion?categoryId=${categoryId}&condition=${letter}`)
      .then(setSuggestion)
      .catch((err) => setError(err.message));
  }, [categoryId, condition]);

  async function startSubmission() {
    setError("");
    setLastNumber(null);
    try {
      setSubmission(await api("/api/submissions", { method: "POST" }));
    } catch (err) {
      setError(err.message);
    }
  }

  async function saveGarment(e) {
    e.preventDefault();
    setError("");

    if (!categoryId || condition === null || !size.trim()) {
      setError("Välj kategori, storlek och skick.");
      return;
    }

    setSaving(true);
    try {
      const garment = await api(`/api/submissions/${submission.id}/garments`, {
        method: "POST",
        body: {
          brand,
          categoryId: Number(categoryId),
          size: size.trim(),
          condition,
          price: price === "" ? null : Number(price),
          priceComment: priceComment.trim() || null,
        },
      });

      // Designbeslut 4: plaggnumret visas stort så att det kan skrivas på prislappen
      setLastNumber(garment.number);

      // Designbeslut 3: formuläret töms så att nästa plagg kan registreras direkt
      setSize("");
      setCondition(null);
      setPrice("");
      setPriceComment("");

      // US-2.7 Uppdatera listan "Den här inlämningen"
      setSubmission(await api(`/api/submissions/${submission.id}`));
    } catch (err) {
      setError(err.message);
    } finally {
      setSaving(false);
    }
  }

  if (!submission) {
    return (
      <div>
        <h1>Ny inlämning</h1>
        <p>Starta en inlämning när en kund lämnar in kläder. Alla plagg i påsen registreras på samma inlämning.</p>
        {error && <p className="error">{error}</p>}
        <button onClick={startSubmission}>Starta ny inlämning</button>
      </div>
    );
  }

  const min = suggestion ? Math.round(suggestion.suggestedPrice * 0.8) : null;
  const max = suggestion ? Math.round(suggestion.suggestedPrice * 1.2) : null;
  const priceChanged = suggestion && price !== "" && Number(price) !== suggestion.suggestedPrice;

  return (
    <div>
      <h1>Ny inlämning #{submission.id}</h1>

      {lastNumber && (
        <div className="number-box">
          <div>Skriv plaggnumret på prislappen</div>
          <div className="number">{lastNumber}</div>
        </div>
      )}

      <form onSubmit={saveGarment}>
        <label>Märke</label>
        <div className="choices">
          {BRANDS.map((b) => (
            <button
              key={b.value}
              type="button"
              className={brand === b.value ? "selected" : ""}
              onClick={() => setBrand(b.value)}
            >
              {b.label}
            </button>
          ))}
        </div>

        <div className="row">
          <div>
            <label htmlFor="category">Kategori</label>
            <select id="category" value={categoryId} onChange={(e) => setCategoryId(e.target.value)}>
              <option value="">Välj kategori</option>
              {categories.map((c) => (
                <option key={c.id} value={c.id}>{c.name}</option>
              ))}
            </select>
          </div>
          <div>
            <label htmlFor="size">Storlek</label>
            <input id="size" value={size} maxLength={10} onChange={(e) => setSize(e.target.value)} placeholder="t.ex. 110 eller M" />
          </div>
        </div>

        {/* Designbeslut 1: tre stora knappar för skicket */}
        <label>Skick</label>
        <div className="choices">
          {CONDITIONS.map((c) => (
            <button
              key={c.value}
              type="button"
              className={condition === c.value ? "selected" : ""}
              onClick={() => setCondition(c.value)}
              title={c.text}
            >
              {c.label}
            </button>
          ))}
        </div>

        {/* Designbeslut 2: prislappen visar hur priset räknas ut */}
        {suggestion && (
          <div className="price-tag">
            <div className="muted">
              Grundpris {suggestion.basePrice} kr × {Math.round(suggestion.factor * 100)} % för skick {suggestion.condition}
            </div>
            <strong>{suggestion.suggestedPrice} kr</strong>
          </div>
        )}

        {/* US-2.6 Justera pris med motivering */}
        {suggestion && (
          <div className="row">
            <div>
              <label htmlFor="price">Eget pris (valfritt)</label>
              <input
                id="price"
                type="number"
                value={price}
                onChange={(e) => setPrice(e.target.value)}
                placeholder={`${min}–${max} kr`}
              />
            </div>
            <div>
              <label htmlFor="comment">Motivering {priceChanged && "(krävs)"}</label>
              <input id="comment" value={priceComment} maxLength={200} onChange={(e) => setPriceComment(e.target.value)} />
            </div>
          </div>
        )}

        {error && <p className="error">{error}</p>}

        <p>
          <button type="submit" disabled={saving}>
            {saving ? "Sparar..." : "Spara och registrera nästa"}
          </button>{" "}
          <button type="button" className="secondary" onClick={() => { setSubmission(null); setLastNumber(null); }}>
            Avsluta inlämningen
          </button>
        </p>
      </form>

      {/* US-2.7 Den här inlämningen */}
      <h2>Den här inlämningen ({submission.garments.length} plagg)</h2>
      {submission.garments.length === 0 ? (
        <p className="muted">Inga plagg registrerade än.</p>
      ) : (
        <table>
          <thead>
            <tr><th>Nummer</th><th>Märke</th><th>Kategori</th><th>Storlek</th><th>Skick</th><th>Pris</th></tr>
          </thead>
          <tbody>
            {submission.garments.map((g) => (
              <tr key={g.id}>
                <td><strong>{g.number}</strong></td>
                <td>{g.brand}</td>
                <td>{g.category}</td>
                <td>{g.size}</td>
                <td>{g.condition}</td>
                <td>{g.price} kr</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
} 