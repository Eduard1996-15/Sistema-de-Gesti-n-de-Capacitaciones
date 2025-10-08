// site.js - Archivo compartido
document.addEventListener('DOMContentLoaded', function () {
    // Animación para elementos de la tabla
    const tableRows = document.querySelectorAll('.data-table tbody tr');
    tableRows.forEach((row, index) => {
        row.style.animation = `fadeIn 0.3s ease forwards ${index * 0.1}s`;
        row.style.opacity = '0';
    });

    // Mejora de formularios
    const formControls = document.querySelectorAll('.form-control');
    formControls.forEach(control => {
        control.addEventListener('focus', function () {
            this.parentElement.classList.add('focused');
        });

        control.addEventListener('blur', function () {
            if (this.value === '') {
                this.parentElement.classList.remove('focused');
            }
        });
    });

    // Tooltips para botones de acción
    const actionButtons = document.querySelectorAll('[data-tooltip]');
    actionButtons.forEach(button => {
        const tooltip = document.createElement('span');
        tooltip.className = 'tooltip';
        tooltip.textContent = button.getAttribute('data-tooltip');
        button.appendChild(tooltip);
    });
});

// Función para confirmación de eliminación
function confirmDelete(event, name) {
    if (!confirm(`¿Está seguro que desea eliminar esta capacitación "${name}"?`)) {
        event.preventDefault();
        return false;
    }
    return true;
}

// Función para filtrar tabla
function filterTable() {
    const input = document.getElementById('tableSearch');
    const filter = input.value.toUpperCase();
    const table = document.querySelector('.data-table');
    const tr = table.getElementsByTagName('tr');

    for (let i = 1; i < tr.length; i++) {
        let found = false;
        const td = tr[i].getElementsByTagName('td');

        for (let j = 0; j < td.length; j++) {
            if (td[j]) {
                const txtValue = td[j].textContent || td[j].innerText;
                if (txtValue.toUpperCase().indexOf(filter) > -1) {
                    found = true;
                    break;
                }
            }
        }

        tr[i].style.display = found ? '' : 'none';
    }
}
