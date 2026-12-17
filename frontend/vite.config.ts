import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'
import path from 'path'

// https://vitejs.dev/config/
export default defineConfig({
  server:{
    proxy:
    {
      // redirect request on /api to target specified
      '/api': {        
        target: 'https://localhost:7085/', // whether you're running your local api with kestrel or behind IIS Express, the port mind change
        secure: false, // Do not verify SSL certificates
      },
    }
  },
  resolve: {    
    alias: {
      '@': path.resolve(import.meta.dirname, 'src'),
    },
  },  
  plugins: [react(), tailwindcss()],
  define: {
    // Expose package.json version (set by npm when running scripts) to the app at build time
    __APP_VERSION__: JSON.stringify(process.env.npm_package_version),
  },
})
