import { defineConfig } from "vite";

export default defineConfig({
  root: "wwwroot",
  publicDir: "public",
  build: {
    outDir: "../dist",
    emptyOutDir: true
  }
});
