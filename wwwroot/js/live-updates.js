// Живые обновления справочника: сервер рассылает событие RegulatorsChanged после
// создания/редактирования/удаления стабилизатора, а открытые страницы сами
// подтягивают актуальные данные — без ручной перезагрузки.
(function () {
    'use strict';

    if (!window.signalR) {
        return;
    }

    const changedEvent = 'regulators:changed';

    const catalog = document.getElementById('regulatorsResults');
    const details = document.getElementById('regulatorDetails');
    const editAlert = document.getElementById('remoteChangeAlert');
    const statusBadge = document.getElementById('liveStatus');

    function setStatus(state) {
        if (!statusBadge) {
            return;
        }

        if (state === 'online') {
            statusBadge.className = 'badge text-bg-success fw-normal';
            statusBadge.innerHTML = '<i class="bi bi-broadcast"></i> Автообновление';
        } else if (state === 'offline') {
            statusBadge.className = 'badge text-bg-warning fw-normal';
            statusBadge.innerHTML = '<i class="bi bi-exclamation-triangle"></i> Нет связи';
        } else {
            statusBadge.className = 'badge text-bg-secondary fw-normal';
            statusBadge.innerHTML = '<i class="bi bi-broadcast"></i> Подключение…';
        }
    }

    async function fetchLivePartial(url) {
        if (!url) {
            return null;
        }

        const response = await fetch(url, {
            headers: { 'X-Requested-With': 'XMLHttpRequest' },
            credentials: 'same-origin',
            cache: 'no-store'
        });

        if (response.status === 404) {
            return { notFound: true };
        }

        if (!response.ok || response.redirected || response.headers.get('X-Live-Partial') !== '1') {
            return null;
        }

        return { html: await response.text() };
    }

    // ---------- Каталог ----------
    let catalogTimer = null;
    let catalogRefreshing = false;
    let catalogQueued = false;
    let lastChange = null;

    function flashChangedRow() {
        if (!catalog || !lastChange || !lastChange.id) {
            return;
        }

        const row = catalog.querySelector('tr[data-regulator-id="' + Number(lastChange.id) + '"]');
        if (!row) {
            return;
        }

        row.classList.add('live-updated');
        setTimeout(function () {
            row.classList.remove('live-updated');
        }, 2200);
    }

    async function refreshCatalog() {
        if (!catalog) {
            return;
        }

        if (catalogRefreshing) {
            catalogQueued = true;
            return;
        }

        catalogRefreshing = true;
        try {
            const result = await fetchLivePartial(window.location.href);
            if (result && result.html) {
                catalog.innerHTML = result.html;
                flashChangedRow();
            }
        } catch (error) {
            // Сеть недоступна — данные обновятся при следующем событии или переподключении.
        } finally {
            catalogRefreshing = false;
            if (catalogQueued) {
                catalogQueued = false;
                refreshCatalog();
            }
        }
    }

    function scheduleCatalogRefresh(change) {
        lastChange = change;
        clearTimeout(catalogTimer);
        catalogTimer = setTimeout(refreshCatalog, 250);
    }

    // ---------- Детали ----------
    async function refreshDetails() {
        if (!details) {
            return;
        }

        try {
            const result = await fetchLivePartial(details.dataset.liveUrl);
            if (result && result.html) {
                details.innerHTML = result.html;
            } else if (result && result.notFound && details.dataset.indexUrl) {
                details.innerHTML =
                    '<div class="alert alert-warning">' +
                    '<i class="bi bi-exclamation-triangle-fill"></i> ' +
                    'Этот стабилизатор был удалён на другом устройстве. ' +
                    '<a class="alert-link" href="' + details.dataset.indexUrl + '">Вернуться в каталог</a>.' +
                    '</div>';
            }
        } catch (error) {
            // Игнорируем сетевые ошибки — попробуем при следующем событии.
        }
    }

    // ---------- Форма редактирования ----------
    function showRemoteChangeWarning(deleted) {
        if (!editAlert) {
            return;
        }

        editAlert.classList.remove('d-none');
        if (!deleted) {
            return;
        }

        const indexUrl = editAlert.dataset.indexUrl || '/Regulators';
        editAlert.innerHTML =
            '<i class="bi bi-exclamation-triangle-fill"></i> ' +
            '<strong>Эту запись удалили на другом устройстве.</strong> ' +
            'Сохранить изменения не получится. ' +
            '<a class="alert-link" href="' + indexUrl + '">Вернуться в каталог</a>.';
    }

    function handleChange(change) {
        const action = change && change.action;
        const id = change ? Number(change.id) : null;

        if (catalog) {
            scheduleCatalogRefresh(change || {});
        }

        if (details && (!id || Number(details.dataset.regulatorId) === id)) {
            refreshDetails();
        }

        if (editAlert && id && Number(editAlert.dataset.regulatorId) === id) {
            showRemoteChangeWarning(action === 'deleted');
        }
    }

    // ---------- Подключение ----------
    const connection = new signalR.HubConnectionBuilder()
        .withUrl('/regulatorsHub')
        .withAutomaticReconnect([0, 1000, 3000, 5000, 10000])
        .build();

    connection.on('RegulatorsChanged', function (change) {
        window.dispatchEvent(new CustomEvent(changedEvent, { detail: change || {} }));
        handleChange(change);
    });

    connection.onreconnecting(function () {
        setStatus('offline');
    });

    connection.onreconnected(function () {
        setStatus('online');
        // Пока связи не было, могли прийти чужие изменения — синхронизируем всё.
        window.dispatchEvent(new CustomEvent(changedEvent, { detail: { action: 'sync' } }));
        handleChange({ action: 'sync' });
        if (editAlert) {
            showRemoteChangeWarning(false);
        }
    });

    connection.onclose(function () {
        setStatus('offline');
    });

    setStatus('connecting');

    async function start() {
        try {
            await connection.start();
            setStatus('online');
            // Закрываем окно между рендером страницы и установкой соединения.
            window.dispatchEvent(new CustomEvent(changedEvent, { detail: { action: 'sync' } }));
            handleChange({ action: 'sync' });
        } catch (error) {
            setStatus('offline');
            setTimeout(start, 3000);
        }
    }

    start();
})();
