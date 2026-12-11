// Внешний скрипт (CSP: script-src 'self' — инлайн-скрипты запрещены)
(function () {
    var meta = document.querySelector('meta[name="csrftoken"]');
    var token = meta ? meta.content : '';

    // AJAX «Отметить выполненной»: antiforgery-токен идёт в заголовке X-CSRF-TOKEN
    document.addEventListener('click', async function (e) {
        var btn = e.target.closest('.js-complete');
        if (!btn) return;

        btn.disabled = true;
        try {
            var resp = await fetch('/tasks?handler=Complete&id=' + encodeURIComponent(btn.dataset.id), {
                method: 'POST',
                headers: { 'X-CSRF-TOKEN': token },
                credentials: 'same-origin'
            });

            if (resp.ok) {
                var row = document.getElementById('task-' + btn.dataset.id);
                row.classList.add('done');
                row.querySelector('.status').textContent = 'Выполнена';
                btn.remove();
            } else {
                alert('Не удалось отметить задачу. Код ответа: ' + resp.status);
                btn.disabled = false;
            }
        } catch (err) {
            alert('Ошибка сети');
            btn.disabled = false;
        }
    });

    // Подтверждение удаления без inline onsubmit (запрещён CSP)
    document.addEventListener('submit', function (e) {
        var message = e.target.dataset ? e.target.dataset.confirm : null;
        if (message && !confirm(message)) {
            e.preventDefault();
        }
    });
})();
