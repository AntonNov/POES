document.addEventListener('DOMContentLoaded', function () {
    const select = document.getElementById('regulatorSelect');
    const badge = document.getElementById('connectionBadge');
    const alertArea = document.getElementById('alertArea');
    const historyBody = document.getElementById('historyBody');
    const MAX_POINTS = 30;
    const MAX_HISTORY = 12;

    let chart = null;
    const labels = [];
    const outputSeries = [];
    const currentSeries = [];

    function themeColors() {
        const light = document.documentElement.getAttribute('data-bs-theme') === 'light';
        return {
            text: light ? '#212529' : '#e9ecef',
            grid: light ? 'rgba(0, 0, 0, 0.15)' : 'rgba(255, 255, 255, 0.18)'
        };
    }

    function buildChart() {
        const C = themeColors();
        chart = new Chart(document.getElementById('liveChart'), {
            type: 'line',
            data: {
                labels: labels,
                datasets: [
                    {
                        label: 'Uвых, В',
                        data: outputSeries,
                        yAxisID: 'y',
                        borderColor: '#0d6efd',
                        backgroundColor: 'rgba(13, 110, 253, 0.12)',
                        borderWidth: 2,
                        pointRadius: 0,
                        tension: 0.25,
                        fill: true
                    },
                    {
                        label: 'Ток, А',
                        data: currentSeries,
                        yAxisID: 'y1',
                        borderColor: '#fd7e14',
                        backgroundColor: 'transparent',
                        borderWidth: 2,
                        pointRadius: 0,
                        tension: 0.25,
                        fill: false
                    }
                ]
            },
            options: {
                responsive: true,
                animation: { duration: 200 },
                interaction: { intersect: false, mode: 'index' },
                plugins: {
                    legend: { labels: { color: C.text, font: { size: 12, weight: '600' } } },
                    tooltip: { titleFont: { size: 12, weight: '600' }, bodyFont: { size: 12 } }
                },
                scales: {
                    x: { ticks: { color: C.text, font: { size: 11 }, maxTicksLimit: 8 }, grid: { color: C.grid } },
                    y: {
                        position: 'left',
                        title: { display: true, text: 'Uвых, В', color: C.text, font: { size: 12, weight: '600' } },
                        ticks: { color: C.text, font: { size: 11 } },
                        grid: { color: C.grid }
                    },
                    y1: {
                        position: 'right',
                        title: { display: true, text: 'Ток, А', color: C.text, font: { size: 12, weight: '600' } },
                        ticks: { color: C.text, font: { size: 11 } },
                        grid: { drawOnChartArea: false },
                        beginAtZero: true
                    }
                }
            }
        });
    }

    function setBadge(connected) {
        if (connected) {
            badge.className = 'badge text-bg-success';
            badge.innerHTML = '<i class="bi bi-plug-fill"></i> Онлайн';
        } else {
            badge.className = 'badge text-bg-secondary';
            badge.innerHTML = '<i class="bi bi-plug"></i> Офлайн';
        }
    }

    function escapeHtml(value) {
        return String(value)
            .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;').replace(/'/g, '&#39;');
    }

    function refreshAlert(warning, message) {
        if (warning) {
            alertArea.innerHTML =
                '<div class="alert alert-danger d-flex align-items-center gap-2">' +
                '<i class="bi bi-exclamation-triangle-fill fs-4"></i>' +
                '<div><strong>Отклонение от нормы.</strong> ' + escapeHtml(message) + '</div></div>';
        } else {
            alertArea.innerHTML = '';
        }
    }

    function updateKpis(r) {
        const warning = r.status !== 'Normal';
        document.getElementById('kpiInput').textContent = r.inputVoltage.toFixed(2) + ' В';
        document.getElementById('kpiOutput').textContent = r.outputVoltage.toFixed(3) + ' В';
        document.getElementById('kpiOutputNominal').textContent = 'номинал ' + r.nominalOutputVoltage.toFixed(2) + ' В';
        document.getElementById('kpiCurrent').textContent = r.loadCurrent.toFixed(3) + ' А';
        document.getElementById('kpiCurrentMax').textContent = 'макс. ' + r.maxOutputCurrent.toFixed(2) + ' А';
        document.getElementById('kpiTemp').textContent = r.temperature.toFixed(1) + ' °C';

        const statusEl = document.getElementById('kpiStatus');
        statusEl.textContent = warning ? 'Отклонение' : 'Норма';
        statusEl.className = 'fs-4 fw-bold ' + (warning ? 'text-danger' : 'text-success');

        document.getElementById('kpiOutput').classList.toggle('text-danger', warning);
        document.getElementById('kpiTemp').classList.toggle('text-danger', r.temperature > 80);

        refreshAlert(warning, r.message);
    }

    function appendHistory(r) {
        const row = document.createElement('tr');
        const warning = r.status !== 'Normal';
        row.innerHTML =
            '<td>' + new Date(r.timestamp).toLocaleTimeString() + '</td>' +
            '<td>' + r.inputVoltage.toFixed(2) + '</td>' +
            '<td>' + r.outputVoltage.toFixed(3) + '</td>' +
            '<td>' + r.loadCurrent.toFixed(3) + '</td>' +
            '<td>' + r.temperature.toFixed(1) + '</td>' +
            '<td><span class="badge ' + (warning ? 'text-bg-danger' : 'text-bg-success') + '">' +
            (warning ? 'Отклонение' : 'Норма') + '</span></td>';

        if (historyBody.firstElementChild && historyBody.firstElementChild.children.length === 1) {
            historyBody.innerHTML = '';
        }
        historyBody.prepend(row);
        while (historyBody.children.length > MAX_HISTORY) {
            historyBody.removeChild(historyBody.lastElementChild);
        }
    }

    function onReading(r) {
        labels.push(new Date(r.timestamp).toLocaleTimeString());
        outputSeries.push(r.outputVoltage);
        currentSeries.push(r.loadCurrent);
        if (labels.length > MAX_POINTS) {
            labels.shift();
            outputSeries.shift();
            currentSeries.shift();
        }
        chart.update();
        updateKpis(r);
        appendHistory(r);
    }

    buildChart();

    const connection = new signalR.HubConnectionBuilder()
        .withUrl('/monitoringHub')
        .withAutomaticReconnect([0, 1000, 3000, 5000])
        .build();

    connection.on('ReceiveReading', onReading);
    connection.onreconnecting(() => setBadge(false));
    connection.onclose(() => setBadge(false));
    connection.onreconnected(async () => {
        setBadge(true);
        await selectRegulator();
    });

    async function selectRegulator() {
        if (connection.state === signalR.HubConnectionState.Connected && select.value) {
            await connection.invoke('Select', select.value);
        }
    }

    async function start() {
        try {
            await connection.start();
            setBadge(true);
            await selectRegulator();
        } catch (err) {
            setBadge(false);
            setTimeout(start, 2000);
        }
    }

    select.addEventListener('change', function () {
        labels.length = 0;
        outputSeries.length = 0;
        currentSeries.length = 0;
        chart.update();
        selectRegulator();
    });

    window.addEventListener('themechange', function () {
        chart.destroy();
        buildChart();
        chart.update();
    });

    start();
});
