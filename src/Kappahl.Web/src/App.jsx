import { NavLink, Navigate, Route, Routes } from "react-router-dom";
import { useAuth } from "./AuthContext";
import Login from "./pages/Login";
import NewSubmission from "./pages/NewSubmission";
import Garments from "./pages/Garments";
import Overview from "./pages/Overview";
import Prices from "./pages/Prices";
import Users from "./pages/Users";
import Stores from "./pages/Stores";

// Vilka sidor varje roll ser i menyn, och vilken sida de hamnar på först
const MENU = {
  Butikspersonal: [
    { to: "/inlamning", label: "Ny inlämning" },
    { to: "/plagg", label: "Butikens plagg" },
  ],
  Samordnare: [
    { to: "/oversikt", label: "Översikt" },
    { to: "/grundpriser", label: "Grundpriser" },
  ],
  Admin: [
    { to: "/anvandare", label: "Användare" },
    { to: "/butiker", label: "Butiker" },
  ],
};

// Sidan visas bara för rätt roll, annars skickas man till sin startsida
function RequireRole({ role, children }) {
  const { user } = useAuth();
  if (!user) return <Navigate to="/" replace />;
  if (user.role !== role) return <Navigate to={MENU[user.role][0].to} replace />;
  return children;
}

export default function App() {
  const { user, logout } = useAuth();

  if (!user) {
    return (
      <Routes>
        <Route path="*" element={<Login />} />
      </Routes>
    );
  }

  const menu = MENU[user.role] ?? [];

  return (
    <div className="app">
      <header className="topbar">
        <span className="brand">KappAhl Second Hand</span>
        <nav>
          {menu.map((item) => (
            <NavLink key={item.to} to={item.to}>
              {item.label}
            </NavLink>
          ))}
        </nav>
        <span className="who">
          {user.name} ({user.role})
        </span>
        {/* US-1.2 Logga ut, finns i alla vyer efter inloggning */}
        <button className="secondary" onClick={logout}>
          Logga ut
        </button>
      </header>

      <main>
        <Routes>
          <Route path="/inlamning" element={<RequireRole role="Butikspersonal"><NewSubmission /></RequireRole>} />
          <Route path="/plagg" element={<RequireRole role="Butikspersonal"><Garments /></RequireRole>} />
          <Route path="/oversikt" element={<RequireRole role="Samordnare"><Overview /></RequireRole>} />
          <Route path="/grundpriser" element={<RequireRole role="Samordnare"><Prices /></RequireRole>} />
          <Route path="/anvandare" element={<RequireRole role="Admin"><Users /></RequireRole>} />
          <Route path="/butiker" element={<RequireRole role="Admin"><Stores /></RequireRole>} />
          <Route path="*" element={<Navigate to={menu[0]?.to ?? "/"} replace />} />
        </Routes>
      </main>
    </div>
  );
} 