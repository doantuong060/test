$(document).ready(function () {
    $("#searchPhieu").on("keyup", function () {
        var value = $(this).val().toLowerCase();
        $(".table-history tbody tr").filter(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
        });
    });

    $(".btn-view-detail").click(function () {
        $("#modalChiTietPhieu").modal("show");
    });
});