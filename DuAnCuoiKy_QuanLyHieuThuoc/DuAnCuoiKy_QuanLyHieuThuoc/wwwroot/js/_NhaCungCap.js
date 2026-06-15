$(document).ready(function () {
    function layChiTietNCC(maNcc, callback) {
        $.ajax({
            url: '/NhaCungCaps/GetDetail',
            type: 'GET',
            data: { id: maNcc },
            success: function (data) {
                if (!data.success) {
                    alert('Lỗi: ' + data.message);
                    return;
                }
                callback(data);
            },
            error: function () {
                alert('Không thể tải thông tin. Vui lòng thử lại.');
            }
        });
    }

    $(document).on('click', '.btn-xem-ncc', function (e) {
        if ($(e.target).closest('button, form, a').length) return;

        var maNcc = $(this).data('id');
        layChiTietNCC(maNcc, function (data) {
            $('#xem_MaNcc').text('Mã: ' + data.maNcc);
            $('#xem_TenNcc').text(data.tenNcc);
            $('#xem_SoDienThoai').text(data.soDienThoai || '—');
            $('#xem_Email').text(data.email || '—');
            $('#xem_TinhThanh').text(data.tenTinhThanh || '—');
            $('#xem_PhuongXa').text(data.tenPhuongXa || '—');
            $('#xem_DiaChi').text(data.diaChi || '—');

            if (data.trangThai) {
                $('#xem_TrangThai').html('<span class="badge bg-success bg-opacity-10 text-success rounded-pill px-3">Hoạt động</span>');
            } else {
                $('#xem_TrangThai').html('<span class="badge bg-danger bg-opacity-10 text-danger rounded-pill px-3">Tạm ngưng</span>');
            }

            $('#btnChuyenSangSua').data('id', data.maNcc);

            var modal = new bootstrap.Modal(document.getElementById('modalXemNCC'));
            modal.show();
        });
    });

    $('#btnChuyenSangSua').on('click', function () {
        var maNcc = $(this).data('id');
        bootstrap.Modal.getInstance(document.getElementById('modalXemNCC')).hide();
        $('#modalXemNCC').one('hidden.bs.modal', function () {
            moModalSua(maNcc);
        });
    });

    $(document).on('click', '.btn-sua-ncc', function (e) {
        e.stopPropagation();
        var maNcc = $(this).data('id');
        moModalSua(maNcc);
    });

    function moModalSua(maNcc) {
        layChiTietNCC(maNcc, function (data) {
            $('#edit_MaNcc').val(data.maNcc);
            $('#edit_TenNcc').val(data.tenNcc);
            $('#edit_SoDienThoai').val(data.soDienThoai);
            $('#edit_Email').val(data.email);
            $('#edit_DiaChi').val(data.diaChi);
            $('#edit_TrangThai').prop('checked', data.trangThai);
            $('#edit_TinhThanh').val(data.maTinhThanh);

            if (data.maTinhThanh) {
                $.getJSON(`/NhaCungCaps/GetPhuongXa?maTinhThanh=${data.maTinhThanh}`, function (list) {
                    const ddl = $('#edit_PhuongXa');
                    ddl.html('<option value="">Chọn Phường/Xã</option>');
                    list.forEach(p => {
                        ddl.append(`<option value="${p.maPhuongXa}">${p.tenPhuongXa}</option>`);
                    });
                    ddl.prop('disabled', false).val(data.maPhuongXa);
                });
            }

            var modal = new bootstrap.Modal(document.getElementById('modalSuaNCC'));
            modal.show();
        });
    }

    $(document).on('change', '#modalThemNCC select[name="MaTinhThanh"]', function () {
        const maTinh = $(this).val();
        const ddlPX = $('#ddlPhuongXa');
        ddlPX.html('<option value="">Đang tải...</option>').prop('disabled', true);

        if (!maTinh) {
            ddlPX.html('<option value="">-- Chọn Tỉnh/Thành phố trước --</option>');
            return;
        }

        $.getJSON(`/NhaCungCaps/GetPhuongXa?maTinhThanh=${maTinh}`, function (data) {
            ddlPX.html('<option value="">Chọn Phường/Xã</option>');
            data.forEach(p => {
                ddlPX.append(`<option value="${p.maPhuongXa}">${p.tenPhuongXa}</option>`);
            });
            ddlPX.prop('disabled', false);
        });
    });

    $(document).on('change', '#edit_TinhThanh', function () {
        const maTinh = $(this).val();
        const ddl = $('#edit_PhuongXa');
        ddl.html('<option value="">Đang tải...</option>').prop('disabled', true);

        if (!maTinh) {
            ddl.html('<option value="">-- Chọn Tỉnh/Thành phố trước --</option>');
            return;
        }

        $.getJSON(`/NhaCungCaps/GetPhuongXa?maTinhThanh=${maTinh}`, function (data) {
            ddl.html('<option value="">Chọn Phường/Xã</option>');
            data.forEach(p => {
                ddl.append(`<option value="${p.maPhuongXa}">${p.tenPhuongXa}</option>`);
            });
            ddl.prop('disabled', false);
        });
    });
});