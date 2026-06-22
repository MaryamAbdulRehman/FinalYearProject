// Theme manager for MIND2DECK
class ThemeManager {
    constructor() {
        this.themes = {
            tech: {
                primary: '#00D9FF',
                secondary: '#18FFFF',
                gradient: 'linear-gradient(135deg, #0a0a0a, #1a2a3a)'
            },
            business: {
                primary: '#9D4EDD',
                secondary: '#C77DFF',
                gradient: 'linear-gradient(135deg, #0a0a0a, #2a1a3a)'
            },
            education: {
                primary: '#4CAF50',
                secondary: '#8BC34A',
                gradient: 'linear-gradient(135deg, #0a0a0a, #1a3a1a)'
            },
            health: {
                primary: '#FF6B6B',
                secondary: '#FF8E8E',
                gradient: 'linear-gradient(135deg, #0a0a0a, #3a1a1a)'
            },
            nature: {
                primary: '#4ECDC4',
                secondary: '#A8E6CF',
                gradient: 'linear-gradient(135deg, #0a0a0a, #1a3a3a)'
            },
            creative: {
                primary: '#FFD93D',
                secondary: '#FFE55C',
                gradient: 'linear-gradient(135deg, #0a0a0a, #3a3a1a)'
            },
            default: {
                primary: '#00D9FF',
                secondary: '#9D4EDD',
                gradient: 'linear-gradient(135deg, #050505, #1a1a2e)'
            }
        };
    }
    
    getTheme(themeName) {
        return this.themes[themeName] || this.themes.default;
    }
    
    applyTheme(themeName) {
        const theme = this.getTheme(themeName);
        document.documentElement.style.setProperty('--primary-color', theme.primary);
        document.documentElement.style.setProperty('--secondary-color', theme.secondary);
        document.body.style.background = theme.gradient;
    }
}

// Initialize theme manager
window.themeManager = new ThemeManager();
