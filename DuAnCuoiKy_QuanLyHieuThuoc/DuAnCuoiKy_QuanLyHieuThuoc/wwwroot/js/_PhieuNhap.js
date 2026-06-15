let chiTietIndex = 0;

document.addEventListener('DOMContentLoaded', function () {
    chiTietIndex = document.querySelectorAll('#chiTietBody tr').length;

    const btnThem = document.getElementById('btnThemDong');
    if (btnThem) {
        btnThem.addEventListener('click', addRow);
    }

    document.addEventListener('click', function (e) {
        if (e.target.closest('.btn-remove')) {
            removeRow(e.target.closest('.btn-remove'));
        }
    });

    calcTotal();

    document.getElementById('chiTietBody').addEventListener('input', function (e) {
        if (
            e.target.matches('[name$=".SoLuongNhap"]') ||
            e.target.matches('[name$=".GiaNhap"]')
        ) {
            calcTotal();
        }
    });
});

function removeRow(btn) {
    const row = btn.closest('tr');
    if (!row) return;

    const tbody = document.getElementById('chiTietBody');
    if (tbody && tbody.querySelectorAll('tr').length <= 1) {
        alert('Phiếu nhập phải có ít nhất một mặt hàng.');
        return;
    }

    row.remove();
    calcTotal();
    reindexRows();  
}

function addRow() {
    const tbody = document.getElementById('chiTietBody');
    if (!tbody) return;

    const idx = chiTietIndex;
    const tr = document.createElement('tr');

    tr.innerHTML = `
        <td>
            <select name="DanhSachLoHang[${idx}].MaSp" class="form-select">
                <option value="">Chọn thuốc</option>
                ${buildOptions()}
            </select>
        </td>
        <td>
            <input name="DanhSachLoHang[${idx}].SoLuongNhap"
                   type="number" min="1" value="1"
                   class="form-control" />
        </td>
        <td>
            <input name="DanhSachLoHang[${idx}].GiaNhap"
                   type="number" min="0" value="0"
                   class="form-control" />
        </td>
        <td>
            <input name="DanhSachLoHang[${idx}].SoLo"
                   class="form-control" />
        </td>
        <td>
            <input name="DanhSachLoHang[${idx}].HanSuDung"
                   type="date"
                   class="form-control" />
        </td>
        <td class="text-center">
            <button type="button" class="btn btn-danger btn-sm btn-remove">X</button>
        </td>
    `;

    tbody.appendChild(tr);
    chiTietIndex++;
    calcTotal();
}

function calcTotal() {
    const rows = document.querySelectorAll('#chiTietBody tr');
    let subtotal = 0;

    rows.forEach(row => {
        const qtyInput = row.querySelector('[name$=".SoLuongNhap"]');
        const priceInput = row.querySelector('[name$=".GiaNhap"]');

        const qty = parseFloat(qtyInput?.value || 0);
        const price = parseFloat(priceInput?.value?.replace(/,/g, '') || 0);
        const line = qty * price;

        subtotal += line;

        const thanhTienEl = row.querySelector('.thanh-tien');
        if (thanhTienEl) {
            thanhTienEl.textContent = formatVND(line);
        }
    });

    const vat = subtotal * 0.05;
    const total = subtotal + vat;

    setElText('subtotal', formatVND(subtotal));
    setElText('vat', formatVND(vat));
    setElText('total', formatVND(total));
}

function formatVND(n) {
    return n.toLocaleString('vi-VN') + ' đ';
}

function setElText(id, text) {
    const el = document.getElementById(id);
    if (el) el.textContent = text;
}

function buildOptions() {
    const ds = window.__dsSanPham || [];
    return ds.map(item =>
        `<option value="${escHtml(item.value)}">${escHtml(item.text)}</option>`
    ).join('');
}
function escHtml(str) {
    return String(str)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;');
}

function reindexRows() {
    const rows = document.querySelectorAll('#chiTietBody tr');
    rows.forEach((row, i) => {
        row.querySelectorAll('[name]').forEach(el => {
            el.name = el.name.replace(/\[\d+\]/, `[${i}]`);
        });
    });
    chiTietIndex = rows.length;
}