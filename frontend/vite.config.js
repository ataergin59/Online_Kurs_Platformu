import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Geliştirmede /api istekleri ASP.NET Core API'ye yönlendirilir.
export default defineConfig({
  // GitHub Pages siteyi alt klasörde yayınlar (/Online_Kurs_Platformu/).
  base: process.env.BASE_PATH ?? '/',
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: process.env.VITE_API_TARGET ?? 'http://localhost:5096',
        changeOrigin: true,
      },
    },
  },
})
