export default {
    content: [
        "./index.html",
        "./src/**/*.{js,ts,jsx,tsx}",
    ],
    theme: {
        extend: {
            colors: {
                primary: {
                    DEFAULT: 'hsl(42, 95%, 55%)',
                    dark: 'hsl(42, 95%, 45%)',
                },
                secondary: {
                    DEFAULT: 'hsl(85, 45%, 42%)',
                    dark: 'hsl(85, 45%, 35%)',
                },
                background: 'hsl(40, 30%, 97%)',
                surface: 'hsl(40, 30%, 100%)',
                text: {
                    main: 'hsl(40, 10%, 20%)',
                    muted: 'hsl(40, 8%, 45%)',
                    light: 'hsl(40, 20%, 96%)',
                }
            },
            fontFamily: {
                main: ['Outfit', 'sans-serif'],
            },
            keyframes: {
                fadeIn: {
                    '0%': { opacity: '0', transform: 'translateY(-10px)' },
                    '100%': { opacity: '1', transform: 'translateY(0)' },
                }
            },
            animation: {
                fadeIn: 'fadeIn 0.2s ease-in',
            }
        },
    },
    plugins: [],
}