// Gentelella 2026 v4 — DataTables integration
import { showToast } from './toast.js';

/**
 * Initialize DataTables on every `<table data-datatable>` on the page.
 * @returns {Promise<void>}
 */
export async function initTables() {
    const tables = document.querySelectorAll('table[data-datatable]');
    if (!tables.length) { return; }

    // Import named export DataTable đúng chuẩn DataTables v2 ESM
    const { default: DataTable } = await import('datatables.net');

    tables.forEach((table) => {
        const columnDefs = [];
        table.querySelectorAll('thead th').forEach((th, i) => {
            if (th.dataset.orderable === 'false') {
                columnDefs.push({ targets: i, orderable: false });
            }
        });

        const dt = new DataTable(table, {
            pageLength: parseInt(table.dataset.pageLength || '10', 10),
            lengthChange: false,
            order: [],
            columnDefs,
            language: {
                search: '',
                searchPlaceholder: 'Search…',
                info: 'Showing _START_–_END_ of _TOTAL_',
                infoEmpty: 'No matching records',
                infoFiltered: '(of _MAX_ total)',
                zeroRecords: 'No matches found',
                paginate: { previous: '←', next: '→' }
            }
        });

        if (table.hasAttribute('data-selectable') || hasRowCheckboxes(table)) {
            wireRowSelection(table);
        }
        if (table.hasAttribute('data-export')) {
            wireCsvExport(table, dt);
        }

        const searchInput = table.closest('.dt-container')?.querySelector('.dt-search input');
        if (searchInput && !searchInput.hasAttribute('aria-label')) {
            searchInput.setAttribute('aria-label', 'Search table');
        }
    });
}

function hasRowCheckboxes(table) {
    return !!table.querySelector('thead input[type="checkbox"]');
}

function wireRowSelection(table) {
    const headerCb = table.querySelector('thead input[type="checkbox"]');

    const updateHeader = () => {
        if (!headerCb) { return; }
        const rowCbs = table.querySelectorAll('tbody input[type="checkbox"]');
        const checked = [...rowCbs].filter((c) => c.checked).length;
        headerCb.checked = checked > 0 && checked === rowCbs.length;
        headerCb.indeterminate = checked > 0 && checked < rowCbs.length;
        table.classList.toggle('has-selection', checked > 0);
        const counter = table.closest('.card')?.querySelector('.bulk-selection-count');
        if (counter) { counter.textContent = checked ? `${checked} selected` : ''; }
    };

    if (headerCb) {
        headerCb.addEventListener('change', () => {
            const rowCbs = table.querySelectorAll('tbody input[type="checkbox"]');
            rowCbs.forEach((c) => { c.checked = headerCb.checked; });
            updateHeader();
        });
    }
    table.addEventListener('change', (e) => {
        const cb = e.target.closest('tbody input[type="checkbox"]');
        if (!cb) { return; }
        updateHeader();
    });
}

function wireCsvExport(table, dt) {
    const filename = (table.dataset.export || 'export') + '.csv';
    let btn = table.closest('.card')?.querySelector('[data-export-btn]');
    if (!btn) {
        const header = table.closest('.card')?.querySelector('.card-header');
        if (!header) { return; }
        btn = document.createElement('button');
        btn.type = 'button';
        btn.className = 'btn btn-outline btn-sm';
        btn.setAttribute('data-export-btn', '');
        btn.textContent = 'Export CSV';
        let actions = header.querySelector('.card-actions');
        if (!actions) {
            actions = document.createElement('div');
            actions.className = 'card-actions';
            actions.style.marginLeft = 'auto';
            header.appendChild(actions);
        }
        actions.appendChild(btn);
    }

    btn.addEventListener('click', () => {
        const rows = [];
        const headers = [];
        const validColIndexes = [];

        // Lấy tiêu đề cột và lọc bỏ cột thao tác/checkbox
        dt.columns().every(function (index) {
            const th = this.header();
            if (th && th.dataset.orderable === 'false' && !th.textContent.trim()) {
                // Bỏ qua cột checkbox hoặc nút thao tác trống
            } else {
                headers.push(th ? th.textContent.trim() : '');
                validColIndexes.push(index);
            }
        });
        rows.push(headers.map(csvEscape).join(','));

        // Lấy dữ liệu toàn bộ dòng đã được filter/sort từ API của DataTables
        const rowData = dt.rows({ search: 'applied', order: 'applied' }).data();

        rowData.each((row) => {
            const cells = [];
            validColIndexes.forEach((colIdx) => {
                let val = row[colIdx] ?? '';
                // Loại bỏ HTML tag nếu dữ liệu row chứa thẻ markup
                if (typeof val === 'string' && val.includes('<')) {
                    const temp = document.createElement('div');
                    temp.innerHTML = val;
                    val = temp.textContent || temp.innerText || '';
                }
                cells.push(csvEscape(String(val).trim().replace(/\s+/g, ' ')));
            });
            rows.push(cells.join(','));
        });

        downloadFile(filename, rows.join('\n'), 'text/csv;charset=utf-8;');
        showToast(`Exported ${filename}`, { variant: 'success' });
    });
}

function csvEscape(v) {
    const s = String(v ?? '');
    if (/[",\n]/.test(s)) { return `"${s.replace(/"/g, '""')}"`; }
    return s;
}

function downloadFile(filename, content, type) {
    const blob = new Blob([content], { type });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    document.body.appendChild(a);
    a.click();
    a.remove();
    setTimeout(() => URL.revokeObjectURL(url), 0);
}