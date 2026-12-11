document.addEventListener('DOMContentLoaded', function () {
    // Автоскрытие alert (через Bootstrap JS)
    document.querySelectorAll('[data-autohide]').forEach(function (el) {
        var delay = parseInt(el.getAttribute('data-autohide'), 10) || 5000;
        setTimeout(function () {
            if (window.bootstrap && document.body.contains(el)) {
                bootstrap.Alert.getOrCreateInstance(el).close();
            }
        }, delay);
    });

    // Подсветка активного тега-фильтра (без перезагрузки);
    // реальная фильтрация выполняется на сервере
    var filters = document.querySelectorAll('.tag-filter');
    filters.forEach(function (btn) {
        btn.addEventListener('click', function () {
            filters.forEach(function (b) {
                b.classList.remove('active', 'btn-primary');
                b.classList.add('btn-outline-secondary');
            });
            btn.classList.remove('btn-outline-secondary');
            btn.classList.add('active', 'btn-primary');
        });
    });
});
