/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ["./src/**/*.{html,ts}"],
  corePlugins: {
    preflight: false, // disable Tailwind base reset — prevents conflict with Angular Material
  },
  theme: {
    extend: {},
  },
  plugins: [],
};
