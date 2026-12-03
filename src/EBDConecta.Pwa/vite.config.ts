import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'
import { VitePWA } from 'vite-plugin-pwa'

export default defineConfig({
  base: '/ebd-conecta/',
  plugins: [
    react(),
    tailwindcss(),
    VitePWA({
      registerType: 'autoUpdate',
      injectRegister: 'auto',
      includeAssets: ['pwa-icon.svg'],
      manifest: {
        name: 'EBD Conecta',
        short_name: 'EBD Conecta',
        description: 'Escola Bíblica e engajamento da turma.',
        theme_color: '#3154c9',
        background_color: '#f8fafc',
        display: 'standalone',
        start_url: '/ebd-conecta/',
        scope: '/ebd-conecta/',
        icons: [
          {
            src: 'pwa-icon.svg',
            sizes: 'any',
            type: 'image/svg+xml',
            purpose: 'any maskable'
          }
        ]
      }
    })
  ],
})
