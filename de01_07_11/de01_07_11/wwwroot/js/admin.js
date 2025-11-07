// Admin Dashboard Scripts
document.addEventListener('DOMContentLoaded', function () {
    // Initialize tooltips
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });

    // Toggle Sidebar
    const toggleSidebarBtn = document.querySelector('.toggle-sidebar');
    const sidebar = document.querySelector('.sidebar');
    const mainContent = document.querySelector('.main-content');

    if (toggleSidebarBtn) {
        toggleSidebarBtn.addEventListener('click', function () {
            sidebar.classList.toggle('show');
            mainContent.classList.toggle('sidebar-hidden');
        });
    }

    // Close sidebar when clicking outside on mobile
    document.addEventListener('click', function (event) {
        if (window.innerWidth <= 768) {
            if (!sidebar.contains(event.target) &&
                !toggleSidebarBtn.contains(event.target) &&
                sidebar.classList.contains('show')) {
                sidebar.classList.remove('show');
                mainContent.classList.remove('sidebar-hidden');
            }
        }
    });

    // Handle Student Table
    const studentsTable = document.getElementById('studentsTable');
    if (studentsTable) {
        // Add sorting functionality
        const tableHeaders = studentsTable.querySelectorAll('th');
        tableHeaders.forEach(header => {
            if (header.dataset.sortable !== 'false') {
                header.addEventListener('click', () => {
                    const isAscending = header.classList.contains('asc');
                    sortTable(studentsTable, Array.from(tableHeaders).indexOf(header), !isAscending);
                    // Update sort indicators
                    tableHeaders.forEach(h => h.classList.remove('asc', 'desc'));
                    header.classList.add(isAscending ? 'desc' : 'asc');
                });
            }
        });

        // Add search functionality
        const searchInput = document.getElementById('studentSearch');
        if (searchInput) {
            searchInput.addEventListener('input', function () {
                filterTable(studentsTable, this.value);
            });
        }
    }

    // Handle Delete Confirmations
    const deleteButtons = document.querySelectorAll('.delete-student');
    deleteButtons.forEach(button => {
        button.addEventListener('click', function (e) {
            if (!confirm('Are you sure you want to delete this student?')) {
                e.preventDefault();
            }
        });
    });

    // Form Validation
    const studentForm = document.getElementById('studentForm');
    if (studentForm) {
        studentForm.addEventListener('submit', function (e) {
            if (!validateStudentForm(this)) {
                e.preventDefault();
            }
        });
    }
});

// Table Sorting Function
function sortTable(table, column, asc = true) {
    const rows = Array.from(table.querySelectorAll('tbody tr'));
    const dirModifier = asc ? 1 : -1;

    const sortedRows = rows.sort((a, b) => {
        const aColText = a.children[column].textContent.trim();
        const bColText = b.children[column].textContent.trim();

        return aColText > bColText ? (1 * dirModifier) : (-1 * dirModifier);
    });

    // Remove existing rows
    while (table.querySelector('tbody').firstChild) {
        table.querySelector('tbody').firstChild.remove();
    }

    // Add sorted rows
    table.querySelector('tbody').append(...sortedRows);
}

// Table Filter Function
function filterTable(table, query) {
    const rows = table.querySelectorAll('tbody tr');

    rows.forEach(row => {
        const text = row.textContent.toLowerCase();
        const isMatch = text.includes(query.toLowerCase());
        row.style.display = isMatch ? '' : 'none';
    });
}

// Form Validation Function
function validateStudentForm(form) {
    let isValid = true;
    const requiredFields = form.querySelectorAll('[required]');

    requiredFields.forEach(field => {
        if (!field.value.trim()) {
            isValid = false;
            field.classList.add('is-invalid');
        } else {
            field.classList.remove('is-invalid');
        }
    });

    // Email validation
    const emailField = form.querySelector('input[type="email"]');
    if (emailField && emailField.value) {
        const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!emailPattern.test(emailField.value)) {
            isValid = false;
            emailField.classList.add('is-invalid');
        }
    }

    return isValid;
}

// Initialize any Bootstrap components
function initBootstrapComponents() {
    // Initialize dropdowns
    const dropdowns = document.querySelectorAll('.dropdown-toggle');
    dropdowns.forEach(dropdown => {
        new bootstrap.Dropdown(dropdown);
    });

    // Initialize collapse elements
    const collapseElements = document.querySelectorAll('.collapse');
    collapseElements.forEach(collapse => {
        new bootstrap.Collapse(collapse, {
            toggle: false
        });
    });
}