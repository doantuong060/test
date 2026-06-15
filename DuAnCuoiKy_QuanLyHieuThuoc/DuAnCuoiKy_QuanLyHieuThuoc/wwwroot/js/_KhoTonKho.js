$(document).ready(function () {

    $("#inventorySearch").on("keyup", function () {
        var value = $(this).val().toLowerCase();
        $(".table-inventory tbody tr").filter(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);
        });
    });

});

function setLoai(loai) {
    document.getElementById('hidden-loai').value = loai;
    document.getElementById('form-filter').submit();
}

function xuatExcel() {
    const table = document.getElementById('table-tonkho');
    if (!table) return;

    const activeLoai = document.getElementById('hidden-loai')?.value ?? 'all';

    const headers = [
        'Mã', 'Tên sản phẩm', 'Phân loại', 'Nhóm', 'ĐVT',
        'Tồn kho', 'Ngưỡng', 'Lô gần HSD', 'Trạng thái'
    ];

    const data = [];
    table.querySelectorAll('tbody tr').forEach(row => {
        if (row.style.display === 'none') return;

        const cells = row.querySelectorAll('td');
        if (cells.length < 7) return;

        const tonNguong = (cells[5]?.innerText ?? '').replace(/\s+/g, ' ').trim();
        const parts = tonNguong.split('/');
        const ton = parts[0]?.trim() ?? '';
        const nguong = parts[1]?.trim() ?? '';

        data.push([
            cells[0]?.innerText.trim(), 
            cells[1]?.innerText.trim(),
            cells[2]?.innerText.trim(), 
            cells[3]?.innerText.trim(), 
            cells[4]?.innerText.trim(), 
            ton,                        
            nguong,                     
            cells[6]?.innerText.trim(),
            cells[7]?.innerText.trim(), 
        ]);
    });

    if (data.length === 0) {
        alert('Không có dữ liệu để xuất.');
        return;
    }

    const BOM = '\uFEFF'; 
    const sep = ',';
    const escCSV = v => `"${String(v ?? '').replace(/"/g, '""')}"`;

    let csv = BOM + headers.map(escCSV).join(sep) + '\r\n';
    data.forEach(row => {
        csv += row.map(escCSV).join(sep) + '\r\n';
    });

    const now = new Date();
    const datePart = `${now.getFullYear()}${String(now.getMonth() + 1).padStart(2, '0')}${String(now.getDate()).padStart(2, '0')}`;
    const loaiLabel = activeLoai === 'THUOC' ? '_Thuoc'
        : activeLoai === 'VATTU' ? '_VatTu'
            : '';
    const filename = `TonKho${loaiLabel}_${datePart}.csv`;

    const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    URL.revokeObjectURL(url);
}