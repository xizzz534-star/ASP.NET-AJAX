// Клиент для REST API с автоматическим обновлением токена (доп. задание — сложный уровень).
// Доступен из консоли браузера:
//   await apiLogin('admin@todo.com', 'Admin123!');
//   const r = await apiFetch('/api/tasks'); console.log(await r.json());
//   await apiLogoutAll();
(function () {
    var ACCESS = 'accessToken';
    var REFRESH = 'refreshToken';

    function saveTokens(data) {
        localStorage.setItem(ACCESS, data.accessToken);
        localStorage.setItem(REFRESH, data.refreshToken);
    }

    function clearTokens() {
        localStorage.removeItem(ACCESS);
        localStorage.removeItem(REFRESH);
    }

    async function apiLogin(email, password, twoFactorCode) {
        var resp = await fetch('/api/auth/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email: email, password: password, twoFactorCode: twoFactorCode || null })
        });
        if (!resp.ok) throw new Error('Login failed: ' + resp.status);
        var data = await resp.json();
        saveTokens(data);
        return data;
    }

    async function refreshTokens() {
        var refreshToken = localStorage.getItem(REFRESH);
        if (!refreshToken) return false;

        var resp = await fetch('/api/auth/refresh', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ refreshToken: refreshToken })
        });
        if (!resp.ok) return false;

        saveTokens(await resp.json());
        return true;
    }

    // При 401: пробуем refresh; если не вышло — на страницу входа
    async function apiFetch(url, options) {
        options = options || {};

        function send() {
            var headers = Object.assign({ 'Content-Type': 'application/json' }, options.headers || {});
            headers['Authorization'] = 'Bearer ' + localStorage.getItem(ACCESS);
            return fetch(url, Object.assign({}, options, { headers: headers }));
        }

        var resp = await send();
        if (resp.status === 401) {
            var refreshed = await refreshTokens();
            if (!refreshed) {
                clearTokens();
                window.location.href = '/Login';
                return resp;
            }
            resp = await send();
        }
        return resp;
    }

    async function apiLogout() {
        var refreshToken = localStorage.getItem(REFRESH);
        if (refreshToken) {
            await fetch('/api/auth/logout', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ refreshToken: refreshToken })
            });
        }
        clearTokens();
    }

    // «Выйти на всех устройствах»
    async function apiLogoutAll() {
        await apiFetch('/api/auth/logout-all', { method: 'POST' });
        clearTokens();
    }

    window.apiLogin = apiLogin;
    window.apiFetch = apiFetch;
    window.apiLogout = apiLogout;
    window.apiLogoutAll = apiLogoutAll;
})();
