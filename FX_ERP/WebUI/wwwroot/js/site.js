/* ========================================
   PROFESSIONAL ERP - JAVASCRIPT
   ======================================== */

// ===== SIDEBAR TOGGLE =====
document.addEventListener('DOMContentLoaded', function () {
    const sidebarToggle = document.getElementById('sidebarToggle');
    const sidebarToggleTop = document.getElementById('sidebarToggleTop');
    const sidebar = document.getElementById('accordionSidebar');
    const body = document.body;

    // Function to toggle sidebar
    function toggleSidebar() {
        console.log('Sidebar toggle clicked! Window width:', window.innerWidth);

        // For mobile: toggle show class
        if (window.innerWidth <= 768) {
            sidebar.classList.toggle('show');
            console.log('Mobile mode - toggled show class');
        } else {
            // For desktop: toggle collapsed state
            body.classList.toggle('sidebar-toggled');
            console.log('Desktop mode - toggled sidebar-toggled class. Is toggled:', body.classList.contains('sidebar-toggled'));

            // Save preference to localStorage
            const isToggled = body.classList.contains('sidebar-toggled');
            localStorage.setItem('sidebarToggled', isToggled);
        }
    }

    // Attach event listeners to both toggle buttons
    if (sidebarToggle) {
        console.log('Sidebar toggle (in sidebar) initialized');
        sidebarToggle.addEventListener('click', function (e) {
            e.preventDefault();
            toggleSidebar();
        });
    }

    if (sidebarToggleTop) {
        console.log('Sidebar toggle (in topbar) initialized');
        sidebarToggleTop.addEventListener('click', function (e) {
            e.preventDefault();
            toggleSidebar();
        });
    }

    if (!sidebarToggle && !sidebarToggleTop) {
        console.error('No sidebar toggle buttons found!');
    }

    // Restore sidebar state from localStorage on page load
    const savedState = localStorage.getItem('sidebarToggled');
    if (savedState === 'true' && window.innerWidth > 768) {
        body.classList.add('sidebar-toggled');
        console.log('Restored sidebar-toggled state from localStorage');
    }

    // Close sidebar on mobile when clicking outside
    if (sidebar) {
        document.addEventListener('click', function (event) {
            if (window.innerWidth <= 768) {
                const isClickInside = sidebar.contains(event.target) ||
                    (sidebarToggle && sidebarToggle.contains(event.target)) ||
                    (sidebarToggleTop && sidebarToggleTop.contains(event.target));
                if (!isClickInside && sidebar.classList.contains('show')) {
                    sidebar.classList.remove('show');
                }
            }
        });

        // Handle window resize
        window.addEventListener('resize', function () {
            if (window.innerWidth > 768) {
                sidebar.classList.remove('show');
            }
        });
    }
});

// ===== DATETIME DISPLAY =====
function updateDateTime() {
    const dateTimeElement = document.getElementById('currentDateTime');
    if (dateTimeElement) {
        const now = new Date();

        const options = {
            weekday: 'short',
            year: 'numeric',
            month: 'short',
            day: 'numeric',
            hour: '2-digit',
            minute: '2-digit',
            second: '2-digit',
            hour12: true
        };

        const formattedDateTime = now.toLocaleString('en-US', options);
        dateTimeElement.textContent = formattedDateTime;
    }
}

// Update datetime immediately and then every second
updateDateTime();
setInterval(updateDateTime, 1000);

// ===== ACTIVE MENU HIGHLIGHTING =====
document.addEventListener('DOMContentLoaded', function () {
    const currentPath = window.location.pathname;
    const navLinks = document.querySelectorAll('.sidebar .nav-link');

    navLinks.forEach(link => {
        const href = link.getAttribute('href');
        if (href && currentPath.includes(href) && href !== '/') {
            link.classList.add('active');

            // If it's a submenu item, expand the parent menu
            const parentCollapse = link.closest('.collapse');
            if (parentCollapse) {
                parentCollapse.classList.add('show');
                const parentLink = document.querySelector(`[href="#${parentCollapse.id}"]`);
                if (parentLink) {
                    parentLink.setAttribute('aria-expanded', 'true');
                    parentLink.classList.remove('collapsed');
                }
            }
        } else if (href === '/' && currentPath === '/') {
            link.classList.add('active');
        }
    });
});

// ===== SMOOTH SCROLL =====
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        const href = this.getAttribute('href');
        
        // Skip if this is a Bootstrap collapse/toggle element
        if (this.hasAttribute('data-bs-toggle') || this.hasAttribute('data-bs-target')) {
            return; // Let Bootstrap handle it
        }
        
        if (href !== '#' && href !== '#!') {
            e.preventDefault();
            const target = document.querySelector(href);
            if (target) {
                target.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        }
    });
});

// ===== TOOLTIP INITIALIZATION (if using Bootstrap tooltips) =====
document.addEventListener('DOMContentLoaded', function () {
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    if (typeof bootstrap !== 'undefined' && bootstrap.Tooltip) {
        tooltipTriggerList.map(function (tooltipTriggerEl) {
            return new bootstrap.Tooltip(tooltipTriggerEl);
        });
    }
});

// ===== FORM VALIDATION ENHANCEMENT =====
document.addEventListener('DOMContentLoaded', function () {
    const forms = document.querySelectorAll('.needs-validation');
    Array.from(forms).forEach(form => {
        form.addEventListener('submit', event => {
            if (!form.checkValidity()) {
                event.preventDefault();
                event.stopPropagation();
            }
            form.classList.add('was-validated');
        }, false);
    });
});

// ===== NOTIFICATION BADGE ANIMATION =====
document.addEventListener('DOMContentLoaded', function () {
    const notificationBadge = document.querySelector('.notification-badge');
    if (notificationBadge) {
        // Add pulse animation class
        notificationBadge.style.animation = 'pulse 2s infinite';
    }
});

// Add pulse animation to CSS dynamically
const style = document.createElement('style');
style.textContent = `
    @keyframes pulse {
        0%, 100% {
            transform: scale(1);
        }
        50% {
            transform: scale(1.1);
        }
    }
`;
document.head.appendChild(style);
