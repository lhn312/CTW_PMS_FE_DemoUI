// Dashboard Charts using ApexCharts

function renderSourceTypeChart(data, labels) {
    try {
        const parsedData = JSON.parse(data);
        const parsedLabels = JSON.parse(labels);

        if (!parsedData || parsedData.length === 0) return;

        const chartElement = document.querySelector("#sourceTypeChart");
        if (!chartElement) return;

        // Clear existing chart
        chartElement.innerHTML = '';

        const options = {
            series: parsedData,
            chart: {
                type: 'donut',
                height: 350
            },
            labels: parsedLabels,
            colors: ['#405189', '#0ab39c', '#f06548', '#f7b84b', '#299cdb', '#e83e8c', '#6c757d'],
            legend: {
                position: 'bottom'
            },
            plotOptions: {
                pie: {
                    donut: {
                        size: '65%'
                    }
                }
            },
            dataLabels: {
                enabled: true,
                formatter: function (val) {
                    return val.toFixed(1) + "%";
                }
            },
            responsive: [{
                breakpoint: 480,
                options: {
                    chart: {
                        height: 300
                    },
                    legend: {
                        position: 'bottom'
                    }
                }
            }]
        };

        const chart = new ApexCharts(chartElement, options);
        chart.render();
    } catch (error) {
        console.error('Error rendering source type chart:', error);
    }
}

function renderRegionChart(data, labels) {
    try {
        const parsedData = JSON.parse(data);
        const parsedLabels = JSON.parse(labels);

        if (!parsedData || parsedData.length === 0) return;

        const chartElement = document.querySelector("#regionChart");
        if (!chartElement) return;

        // Clear existing chart
        chartElement.innerHTML = '';

        const options = {
            series: [{
                name: 'Số lượng',
                data: parsedData
            }],
            chart: {
                type: 'bar',
                height: 350,
                toolbar: {
                    show: false
                }
            },
            plotOptions: {
                bar: {
                    borderRadius: 4,
                    horizontal: true,
                    distributed: true,
                    dataLabels: {
                        position: 'top'
                    }
                }
            },
            colors: ['#405189', '#0ab39c', '#f06548', '#f7b84b', '#299cdb', '#e83e8c', '#6c757d', '#20c997', '#fd7e14', '#6f42c1'],
            dataLabels: {
                enabled: true,
                offsetX: -6,
                style: {
                    fontSize: '12px',
                    colors: ['#fff']
                }
            },
            xaxis: {
                categories: parsedLabels,
                title: {
                    text: 'Số lượng'
                }
            },
            yaxis: {
                title: {
                    text: 'Khu vực'
                }
            },
            legend: {
                show: false
            },
            tooltip: {
                enabled: true,
                y: {
                    formatter: function (val) {
                        return val;
                    },
                },
                title: {
                    formatter: function (seriesName) {
                        return '';
                    }
                }
            },
            x: {
                formatter: function (val, opts) {
                    // val là category (label khu vực)
                    return val;
                }
            },
            custom: function ({ series, seriesIndex, dataPointIndex, w }) {
                const value = series[seriesIndex][dataPointIndex];
                const label = w.globals.labels[dataPointIndex];
                return '<div class="apexcharts-tooltip-custom">' +
                    '<div class="apexcharts-tooltip-title">' + label + '</div>' +
                    '<div class="apexcharts-tooltip-series-group">' +
                    '<span class="apexcharts-tooltip-text-y-value">' + value + ' sự cố</span>' +
                    '</div>' +
                    '</div>';
            }
        };

        const chart = new ApexCharts(chartElement, options);
        chart.render();
    } catch (error) {
        console.error('Error rendering region chart:', error);
    }
}

function renderEmployeeHoursChart(data) {
    try {
        const parsedData = JSON.parse(data);

        if (!parsedData || Object.keys(parsedData).length === 0) return;

        const chartElement = document.querySelector("#employeeHoursChart");
        if (!chartElement) return;

        // Clear existing chart
        chartElement.innerHTML = '';

        // Prepare series data
        const series = Object.keys(parsedData).map(employeeName => ({
            name: employeeName,
            data: parsedData[employeeName]
        }));

        const hours = Array.from({ length: 24 }, (_, i) => i + 'h');

        const options = {
            series: series,
            chart: {
                type: 'line',
                height: 400,
                toolbar: {
                    show: true
                },
                zoom: {
                    enabled: true
                }
            },
            stroke: {
                width: 2,
                curve: 'smooth'
            },
            xaxis: {
                categories: hours,
                title: {
                    text: 'Giờ trong ngày'
                }
            },
            yaxis: {
                title: {
                    text: 'Số giờ'
                },
                labels: {
                    formatter: function (val) {
                        return val.toFixed(1) + 'h';
                    }
                }
            },
            legend: {
                position: 'top',
                horizontalAlign: 'left'
            },
            dataLabels: {
                enabled: false
            },
            tooltip: {
                shared: true,
                intersect: false,
                y: {
                    formatter: function (val) {
                        return val.toFixed(2) + ' giờ';
                    }
                }
            },
            colors: ['#405189', '#0ab39c', '#f06548', '#f7b84b', '#299cdb', '#e83e8c', '#6c757d', '#20c997', '#fd7e14', '#6f42c1']
        };

        const chart = new ApexCharts(chartElement, options);
        chart.render();
    } catch (error) {
        console.error('Error rendering employee hours chart:', error);
    }
}

function renderEquipmentUsageChart(data) {
    try {
        const parsedData = JSON.parse(data);

        if (!parsedData || Object.keys(parsedData).length === 0) return;

        const chartElement = document.querySelector("#equipmentUsageChart");
        if (!chartElement) return;

        // Clear existing chart
        chartElement.innerHTML = '';

        // Prepare series data
        const series = Object.keys(parsedData).map(equipmentName => ({
            name: equipmentName,
            data: parsedData[equipmentName]
        }));

        const hours = Array.from({ length: 24 }, (_, i) => i + 'h');

        const options = {
            series: series,
            chart: {
                type: 'area',
                height: 400,
                toolbar: {
                    show: true
                },
                zoom: {
                    enabled: true
                }
            },
            stroke: {
                width: 2,
                curve: 'smooth'
            },
            fill: {
                type: 'gradient',
                gradient: {
                    shadeIntensity: 1,
                    opacityFrom: 0.7,
                    opacityTo: 0.3,
                    stops: [0, 90, 100]
                }
            },
            xaxis: {
                categories: hours,
                title: {
                    text: 'Giờ trong ngày'
                }
            },
            yaxis: {
                title: {
                    text: 'Số giờ'
                },
                labels: {
                    formatter: function (val) {
                        return val.toFixed(1) + 'h';
                    }
                }
            },
            legend: {
                position: 'top',
                horizontalAlign: 'left'
            },
            dataLabels: {
                enabled: false
            },
            tooltip: {
                shared: true,
                intersect: false,
                y: {
                    formatter: function (val) {
                        return val.toFixed(2) + ' giờ';
                    }
                }
            },
            colors: ['#405189', '#0ab39c', '#f06548', '#f7b84b', '#299cdb', '#e83e8c', '#6c757d', '#20c997', '#fd7e14', '#6f42c1']
        };

        const chart = new ApexCharts(chartElement, options);
        chart.render();
    } catch (error) {
        console.error('Error rendering equipment usage chart:', error);
    }
}

function renderCauseTypeChart(data, labels) {
    try {
        const parsedData = JSON.parse(data);
        const parsedLabels = JSON.parse(labels);

        if (!parsedData || parsedData.length === 0) return;

        const chartElement = document.querySelector("#causeTypeChart");
        if (!chartElement) return;

        // Clear existing chart
        chartElement.innerHTML = '';

        const options = {
            series: parsedData,
            chart: {
                type: 'donut',
                height: 350
            },
            labels: parsedLabels,
            colors: ['#405189', '#0ab39c', '#f06548', '#f7b84b', '#299cdb', '#e83e8c', '#6c757d'],
            legend: {
                position: 'bottom'
            },
            plotOptions: {
                pie: {
                    donut: {
                        size: '65%'
                    }
                }
            },
            dataLabels: {
                enabled: true,
                formatter: function (val) {
                    return val.toFixed(1) + "%";
                }
            },
            responsive: [{
                breakpoint: 480,
                options: {
                    chart: {
                        height: 300
                    },
                    legend: {
                        position: 'bottom'
                    }
                }
            }]
        };

        const chart = new ApexCharts(chartElement, options);
        chart.render();
    } catch (error) {
        console.error('Error rendering cause type chart:', error);
    }
}

function renderReportDonutChart(chartId, data, labels) {
    try {
        const parsedData = JSON.parse(data);
        const parsedLabels = JSON.parse(labels);

        if (!parsedData || parsedData.length === 0) return;

        const chartElement = document.querySelector(`#${chartId}`);
        if (!chartElement) return;

        chartElement.innerHTML = '';

        const options = {
            series: parsedData,
            chart: {
                type: 'donut',
                height: 300
            },
            labels: parsedLabels,
            colors: ['#405189', '#0ab39c', '#f06548', '#f7b84b', '#299cdb', '#e83e8c', '#6c757d', '#20c997', '#fd7e14', '#6f42c1'],
            legend: {
                position: 'bottom'
            },
            plotOptions: {
                pie: {
                    donut: {
                        size: '65%'
                    }
                }
            },
            dataLabels: {
                enabled: true,
                formatter: function (val) {
                    return val.toFixed(1) + "%";
                }
            },
            responsive: [{
                breakpoint: 480,
                options: {
                    chart: {
                        height: 260
                    },
                    legend: {
                        position: 'bottom'
                    }
                }
            }]
        };

        const chart = new ApexCharts(chartElement, options);
        chart.render();
    } catch (error) {
        console.error(`Error rendering ${chartId} chart:`, error);
    }
}

function renderRepairTimeChart(data, labels) {
    renderReportDonutChart("repairTimeChart", data, labels);
}

function renderDamagedMaterialChart(data, labels) {
    renderReportDonutChart("damagedMaterialChart", data, labels);
}

function renderDiameterChart(data, labels) {
    renderReportDonutChart("diameterChart", data, labels);
}

function renderDamagedMaterialTypeChart(data, labels) {
    renderReportDonutChart("damagedMaterialTypeChart", data, labels);
}