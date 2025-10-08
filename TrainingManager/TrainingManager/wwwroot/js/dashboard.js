// Script para ajustar el layout del dashboard
document.addEventListener('DOMContentLoaded', function () {
    // Ajustar altura del contenedor principal
    function adjustHeight() {
        const viewContainer = document.getElementById('view-container');
        const mainContent = document.querySelector('.main-content');

        if (viewContainer && mainContent) {
            // Asegurarse de que el contenedor de vista tenga al menos la altura del contenido principal
            viewContainer.style.minHeight = (mainContent.offsetHeight - 40) + 'px'; // 40px para el padding
        }
    }

    // Ejecutar al cargar y al cambiar el tamaño de la ventana
    adjustHeight();
    window.addEventListener('resize', adjustHeight);

    // También ajustar cuando cambia el contenido (por ejemplo, al cargar una nueva vista)
    const observer = new MutationObserver(adjustHeight);
    const viewContainer = document.getElementById('view-container');

    if (viewContainer) {
        observer.observe(viewContainer, { childList: true, subtree: true });
    }
});