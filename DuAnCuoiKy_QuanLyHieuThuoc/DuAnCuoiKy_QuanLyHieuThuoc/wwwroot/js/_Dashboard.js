$(document).ready(function () {

    const warningCount = parseInt($('.text-warning.stat-value').text()) || 0;
    const dangerCount = parseInt($('.text-danger.stat-value').text()) || 0;

    if (warningCount > 0) {
        $('.border-warning').addClass('bg-warning bg-opacity-10');
    }
    if (dangerCount > 0) {
        $('.border-danger').addClass('bg-danger bg-opacity-10');
    }
});