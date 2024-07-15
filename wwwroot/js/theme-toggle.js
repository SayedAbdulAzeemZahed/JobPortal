

document.addEventListener('DOMContentLoaded', (event) => {
    console.log("DOM fully loaded and parsed");
    const themeMenu = document.getElementById('theme-menu');
    if (!themeMenu) {
        console.error("Theme menu not found");
        return;
    }

    const setTheme = (theme) => {
        console.log("Setting theme to:", theme);
        document.documentElement.setAttribute('data-bs-theme', theme);
        localStorage.setItem('theme', theme);
    };

    const toggleTheme = (event) => {
        const theme = event.currentTarget.getAttribute('data-bs-theme-value');
        console.log("Button clicked, toggling theme to:", theme);
        setTheme(theme);
    };

    const storedTheme = localStorage.getItem('theme') || 'light';
    console.log("Stored theme:", storedTheme);
    setTheme(storedTheme);

    themeMenu.querySelectorAll('button').forEach(button => {
        button.addEventListener('click', toggleTheme);
    });
});
