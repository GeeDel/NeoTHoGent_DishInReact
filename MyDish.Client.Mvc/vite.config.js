import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'
import autoprefixer from 'autoprefixer'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(),  tailwindcss(), autoprefixer()],
  // identity
  server: {
    proxy: {
      // Proxy API requests tijdens development
      '/api': {
        target: 'https://localhost:7298', // Je VoedselVoorraadbeheer API 
        changeOrigin: true,
        secure: false
      },
      '/connect': {
        target: 'https://localhost:5001', // Je IdentityServer URL
        changeOrigin: true,
        secure: false
      }
    }
  }
  
})
