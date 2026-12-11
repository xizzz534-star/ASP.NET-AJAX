// Внешний файл: инлайн-скрипты запрещены политикой CSP
(function () {
    function getCsrfToken() {
        return document
            .querySelector('meta[name="csrf-token"]')
            .getAttribute('content');
    }

    document.addEventListener('click', async function (e) {
        const btn = e.target.closest('.like-btn');
        if (!btn) return;

        const response = await fetch('/Task/Like/' + btn.dataset.taskId, {
            method: 'POST',
            headers: { 'X-CSRF-TOKEN': getCsrfToken() }   // токен в заголовке
        });

        if (response.ok) {
            const data = await response.json();
            btn.querySelector('span').textContent = data.likes;
        } else {
            alert('Не удалось поставить лайк');
        }
    });
})();
