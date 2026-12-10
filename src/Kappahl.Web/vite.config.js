import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// Lokalt skickar Vite alla anrop till /api vidare till API:t på port 5028.
// Då behövs ingen adress i koden när appen körs på datorn.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      "/api": "http://localhost:5028",
    },
  },
}); 