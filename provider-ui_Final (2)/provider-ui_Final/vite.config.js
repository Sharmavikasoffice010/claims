import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import tailwindcss from '@tailwindcss/vite'; // ✅ Tailwind plugin import

export default defineConfig({
  plugins: [
    react(),
    tailwindcss(), // ✅ Add Tailwind plugin here
  ],
  server: {
    proxy: {
      '/api': {
        target: 'https://localhost:7281',
        changeOrigin: true,
        secure: false,
      },
    },
  },
});
