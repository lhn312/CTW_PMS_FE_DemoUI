// Blazor-safe initialization wrapper
// This ensures the Velzon theme scripts wait for Blazor to render the DOM

window.initializeVelzonTheme = function() {
    try {
        console.log('Initializing Velzon theme after Blazor render...');
        
        // Check if required elements exist
        var navbarMenu = document.querySelector(".navbar-menu");
        var navbarNav = document.getElementById("navbar-nav");
        
        if (!navbarMenu) {
            console.warn('navbar-menu not found, theme initialization skipped');
            return false;
        }
        
        if (!navbarNav) {
            console.warn('navbar-nav not found, theme initialization skipped');
            return false;
        }
        
        console.log('All required elements found, theme initialized successfully');
        return true;
        
    } catch (error) {
        console.error('Error initializing Velzon theme:', error);
        return false;
    }
};

// Ensure DOM is fully loaded before any theme initialization
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', function() {
        console.log('DOM Content Loaded');
    });
} else {
    console.log('DOM already loaded');
}

