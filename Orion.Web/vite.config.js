import { defineConfig } from "vite";

export default defineConfig({
  root: "wwwroot",
  publicDir: false,
  build: {
    outDir: "../dist",
    emptyOutDir: true
  }
});
