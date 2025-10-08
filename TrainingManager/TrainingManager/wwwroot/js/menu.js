// Script para mejorar la interactividad del menú
document.addEventListener('DOMContentLoaded', function () {
    // Marcar el elemento activo del menú basado en la URL actual
    function setActiveMenuItem() {
        const currentPath = window.location.pathname.toLowerCase();
        const menuItems = document.querySelectorAll('.menu li');

        menuItems.forEach(item => {
            const link = item.querySelector('a');
            if (link) {
                const href = link.getAttribute('href').toLowerCase();
                // Verificar si la URL actual coincide con el enlace del menú
                if (currentPath.includes(href) && href !== '/') {
                    item.classList.add('active');
                } else {
                    item.classList.remove('active');
                }
            }
        });
    }

    // Añadir efectos de hover y clic a los elementos del menú
    function addMenuEffects() {
        const menuItems = document.querySelectorAll('.menu li a');

        menuItems.forEach(item => {
            // Efecto de ripple al hacer clic
            item.addEventListener('click', function (e) {
                const rect = this.getBoundingClientRect();
                const x = e.clientX - rect.left;
                const y = e.clientY - rect.top;

                const ripple = document.createElement('span');
                ripple.style.position = 'absolute';
                ripple.style.width = '1px';
                ripple.style.height = '1px';
                ripple.style.background = 'rgba(255, 255, 255, 0.7)';
                ripple.style.borderRadius = '50%';
                ripple.style.transform = 'scale(0)';
                ripple.style.left = x + 'px';
                ripple.style.top = y + 'px';
                ripple.style.animation = 'ripple 0.6s linear';

                this.style.position = 'relative';
                this.style.overflow = 'hidden';
                this.appendChild(ripple);

                setTimeout(() => {
                    ripple.remove();
                }, 600);
            });
        });
    }

    // Inicializar
    setActiveMenuItem();
    addMenuEffects();

    // Actualizar cuando cambia la URL (para aplicaciones SPA)
    window.addEventListener('popstate', setActiveMenuItem);
});
