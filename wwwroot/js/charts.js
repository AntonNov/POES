document.addEventListener('DOMContentLoaded', function () {
    let chartData = null;
    let charts = [];

    function themeColors() {
        const light = document.documentElement.getAttribute('data-bs-theme') === 'light';
        return {
            text: light ? '#212529' : '#e9ecef',
            grid: light ? 'rgba(0, 0, 0, 0.15)' : 'rgba(255, 255, 255, 0.18)',
            border: light ? '#ffffff' : '#212529'
        };
    }

    function renderCharts(data) {
        charts.forEach(chart => chart.destroy());
        charts = [];

        const C = themeColors();
        const tickFont = { size: 12 };
        const titleFont = { size: 13, weight: '600' };
        const legendFont = { size: 13, weight: '600' };
        const tipTitle = { size: 12, weight: '600' };
        const tipBody = { size: 12 };

        // ============ Группировка моделей по семействам ============
        const families = {};
        data.forEach(d => {
            const fam = getFamily(d.regulatorName);
            if (!families[fam]) families[fam] = [];
            families[fam].push(d);
        });
        const famLabels = Object.keys(families);
        const famCounts = famLabels.map(f => families[f].length);
        const avg = arr => arr.reduce((s, v) => s + v, 0) / arr.length;

        // ============ Chart 1: Доля моделей по семействам (дырчатая) ============
        const palette = [
            'rgba(54, 162, 235, 0.85)', 'rgba(75, 192, 192, 0.85)', 'rgba(255, 159, 64, 0.85)',
            'rgba(153, 102, 255, 0.85)', 'rgba(255, 99, 132, 0.85)', 'rgba(255, 205, 86, 0.85)',
            'rgba(201, 203, 207, 0.85)'
        ];

        charts.push(new Chart(document.getElementById('chart1'), {
            type: 'doughnut',
            data: {
                labels: famLabels,
                datasets: [{
                    data: famCounts,
                    backgroundColor: palette.slice(0, famLabels.length),
                    borderColor: C.border,
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: { color: C.text, boxWidth: 14, font: legendFont }
                    },
                    tooltip: {
                        titleFont: tipTitle,
                        bodyFont: tipBody,
                        callbacks: {
                            label: function (ctx) {
                                const fam = famLabels[ctx.dataIndex];
                                const names = families[fam].map(d => d.regulatorName).join(', ');
                                return fam + ': ' + ctx.raw + ' шт. — ' + names;
                            }
                        }
                    }
                }
            }
        }));

        // ============ Chart 2: Распределение по выходному напряжению ============
        const bins = [
            { label: '1–3 В', min: 1.0, max: 3.0 },
            { label: '3–6 В', min: 3.0, max: 6.0 },
            { label: '6–9 В', min: 6.0, max: 9.0 },
            { label: '9–12 В', min: 9.0, max: 12.0 },
            { label: '12–15 В', min: 12.0, max: 15.0 },
            { label: '15–18 В', min: 15.0, max: 18.0 },
            { label: '18+ В', min: 18.0, max: Infinity }
        ];

        const counts = bins.map(bin =>
            data.filter(d => d.outputVoltage >= bin.min && d.outputVoltage < bin.max).length
        );

        charts.push(new Chart(document.getElementById('chart2'), {
            type: 'bar',
            data: {
                labels: bins.map(b => b.label),
                datasets: [{
                    label: 'Количество моделей',
                    data: counts,
                    backgroundColor: 'rgba(75, 192, 192, 0.7)',
                    borderColor: 'rgba(75, 192, 192, 1)',
                    borderWidth: 1,
                    borderRadius: 4
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        titleFont: tipTitle,
                        bodyFont: tipBody,
                        callbacks: {
                            label: function (ctx) {
                                const bin = bins[ctx.dataIndex];
                                const names = data
                                    .filter(d => d.outputVoltage >= bin.min && d.outputVoltage < bin.max)
                                    .map(d => d.regulatorName);
                                return ctx.raw + ' моделей: ' + names.join(', ');
                            }
                        }
                    }
                },
                scales: {
                    x: {
                        title: { display: true, text: 'Диапазон выходного напряжения, В', color: C.text, font: titleFont },
                        grid: { color: C.grid },
                        ticks: { color: C.text, font: tickFont }
                    },
                    y: {
                        title: { display: true, text: 'Количество моделей', color: C.text, font: titleFont },
                        grid: { color: C.grid },
                        ticks: { color: C.text, stepSize: 1, font: tickFont },
                        beginAtZero: true,
                        suggestedMax: 10
                    }
                }
            }
        }));

        // ============ Chart 3: Средний максимальный выходной ток по семействам ============
        const famCur = famLabels.map(f => avg(families[f].map(d => d.maxOutputCurrent)));
        const famCurRanked = famLabels
            .map((f, i) => ({ f, v: famCur[i] }))
            .sort((a, b) => b.v - a.v);

        charts.push(new Chart(document.getElementById('chart3'), {
            type: 'bar',
            data: {
                labels: famCurRanked.map(o => o.f),
                datasets: [{
                    label: 'Средний макс. выходной ток, А',
                    data: famCurRanked.map(o => o.v),
                    backgroundColor: famCurRanked.map(o =>
                        o.v >= 1 ? 'rgba(54, 162, 235, 0.8)' :
                            o.v >= 0.7 ? 'rgba(255, 205, 86, 0.8)' :
                                'rgba(201, 203, 207, 0.8)'
                    ),
                    borderColor: famCurRanked.map(o =>
                        o.v >= 1 ? 'rgba(54, 162, 235, 1)' :
                            o.v >= 0.7 ? 'rgba(255, 205, 86, 1)' :
                                'rgba(201, 203, 207, 1)'
                    ),
                    borderWidth: 1,
                    borderRadius: 4
                }]
            },
            options: {
                responsive: true,
                indexAxis: 'y',
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        titleFont: tipTitle,
                        bodyFont: tipBody,
                        callbacks: {
                            label: function (ctx) {
                                const fam = famCurRanked[ctx.dataIndex].f;
                                const vals = families[fam].map(d => d.maxOutputCurrent).join(', ');
                                return ctx.raw.toFixed(2) + ' А (модели: ' + vals + ')';
                            }
                        }
                    }
                },
                scales: {
                    x: {
                        title: { display: true, text: 'Средний максимальный выходной ток, А', color: C.text, font: titleFont },
                        grid: { color: C.grid },
                        ticks: { color: C.text, font: tickFont },
                        beginAtZero: true
                    },
                    y: {
                        title: { display: true, text: 'Семейство', color: C.text, font: titleFont },
                        grid: { display: false },
                        ticks: { color: C.text, font: tickFont }
                    }
                }
            }
        }));

        // ============ Chart 4: КПД vs Выходное напряжение (точки + линия) ============
        const pts4 = data.map(d => ({ x: d.outputVoltage, y: d.efficiency, name: d.regulatorName }));
        const sorted4 = [...pts4].sort((a, b) => a.x - b.x);

        charts.push(new Chart(document.getElementById('chart4'), {
            type: 'line',
            data: {
                datasets: [{
                    label: 'КПД, %',
                    data: sorted4,
                    backgroundColor: 'rgba(54, 162, 235, 0.7)',
                    borderColor: 'rgba(54, 162, 235, 1)',
                    borderWidth: 2,
                    pointBackgroundColor: 'rgba(54, 162, 235, 1)',
                    pointBorderColor: C.border,
                    pointRadius: 5,
                    pointHoverRadius: 8,
                    fill: false,
                    tension: 0
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        titleFont: tipTitle,
                        bodyFont: tipBody,
                        callbacks: {
                            label: function (ctx) {
                                const d = sorted4[ctx.dataIndex];
                                return d.name + ': Vout=' + d.x + ' В, КПД=' + d.y.toFixed(1) + '%';
                            }
                        }
                    }
                },
                scales: {
                    x: {
                        type: 'linear',
                        title: { display: true, text: 'Выходное напряжение, В', color: C.text, font: titleFont },
                        grid: { color: C.grid },
                        ticks: { color: C.text, font: tickFont },
                        min: 0
                    },
                    y: {
                        title: { display: true, text: 'КПД, %', color: C.text, font: titleFont },
                        grid: { color: C.grid },
                        ticks: { color: C.text, font: tickFont },
                        beginAtZero: true
                    }
                }
            }
        }));
    }

    function loadChartData() {
        fetch('/Charts/GetChartData')
            .then(response => response.json())
            .then(data => {
                chartData = data;
                renderCharts(data);
            })
            .catch(error => console.error('Error loading chart data:', error));
    }

    window.addEventListener('themechange', function () {
        if (chartData) {
            renderCharts(chartData);
        }
    });

    // Справочник изменили (в том числе с другого устройства) — перестраиваем графики.
    window.addEventListener('regulators:changed', loadChartData);

    loadChartData();
});

// Семейство по имени модели: LM317 -> LM, KA7805 -> 78xx, L78L05 -> 78xx
function getFamily(name) {
    const p = name.replace(/-.*$/, '');
    const m = p.match(/^[A-Z]+/);
    if (!m) return /^\d/.test(p) ? '78xx' : 'Прочие';
    const letters = m[0];
    if (['L', 'KA', 'UA', 'NCP', 'MC', 'SG'].includes(letters)) return '78xx';
    return letters;
}
