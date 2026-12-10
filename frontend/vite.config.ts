import react from '@vitejs/plugin-react'
import { defineConfig } from 'vitest/config'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  build: {
    // Den byggda webbappen hamnar i API:ts wwwroot, så att API:t kan skicka den.
    outDir: '../src/PolestarArenden.Api/wwwroot',
    emptyOutDir: true,
  },
  server: {
    // Anrop till /api skickas vidare till .NET-API:t. Webbappen och API:t får då samma adress,
    // så webbläsaren behöver ingen CORS.
    proxy: {
      '/api': 'http://localhost:5062',
    },
  },
  test: {
    environment: 'jsdom',
    setupFiles: ['./src/test/setup.ts'],
  },
})
