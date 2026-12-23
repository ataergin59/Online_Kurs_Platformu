import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

const API_TARGET = process.env.VITE_API_TARGET ?? 'http://localhost:5096'

// Geliştirmede /api ve /swagger istekleri ASP.NET Core API'ye yönlendirilir.
export default defineConfig({
  // GitHub Pages siteyi alt klasörde yayınlar (/Online_Kurs_Platformu/).
  base: process.env.BASE_PATH ?? '/',
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': { target: API_TARGET, changeOrigin: true },
      '/swagger': { target: API_TARGET, changeOrigin: true },
    },
  },
})
