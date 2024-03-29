import type { Config } from "tailwindcss";

const config: Config = {
  content: [
    "./src/pages/**/*.{js,ts,jsx,tsx,mdx}",
    "./src/components/**/*.{js,ts,jsx,tsx,mdx}",
    "./src/app/**/*.{js,ts,jsx,tsx,mdx}",
  ],
  theme: {
    extend: {
      backgroundImage: {
        "gradient-radial": "radial-gradient(var(--tw-gradient-stops))",
        "gradient-conic":
          "conic-gradient(from 180deg at 50% 50%, var(--tw-gradient-stops))",
        login: "url(/bgLogin.png)",
      },
      colors: {
        primary: "#79031D",
        secondary: "#EDB518",
        lines: "#CFCFCF",
        dark: "#000407",
        light: "#F5F7F7",
        success: "#14AC51",
        warning: "#EDAD13",
        danger: "#DE2121",
      },
    },
  },
  plugins: [],
};
export default config;
