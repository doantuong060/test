document.addEventListener("DOMContentLoaded", function () {
    const btnFilter = document.getElementById("btnFilter");
    const filterDropdown = document.getElementById("filterDropdown");

    if (btnFilter && filterDropdown) {
        btnFilter.addEventListener("click", function (e) {
            e.stopPropagation(); 
            filterDropdown.classList.toggle("open");
        });

        document.addEventListener("click", function (e) {
            if (!filterDropdown.contains(e.target) && !btnFilter.contains(e.target)) {
                filterDropdown.classList.remove("open");
            }
        });
    }

    const searchInput = document.getElementById("searchInput");
    const searchForm = document.getElementById("searchForm");

    if (searchInput && searchForm) {
        searchInput.addEventListener("keypress", function (e) {
            if (e.key === "Enter") {
                e.preventDefault();
                searchForm.submit();
            }
        });
    }
});