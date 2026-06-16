using App.Core.Enums;
using App.Core.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.WinForms;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace App.WindowsApp.Views
{
    /// <summary>
    /// LiveCharts2 chart view — satisfies the required Charting Module from the feature spec.
    /// Chart 1: PieChart — Tickets by Status
    /// Chart 2: BarChart — Tickets by Priority
    /// Both update automatically when Refresh is clicked.
    /// </summary>
    public partial class LiveChartView : UserControl
    {
        private readonly TicketService _ticketService = new TicketService();
        private PieChart _pieChart = null!;
        private CartesianChart _barChart = null!;
        private Button _btnRefresh = null!;
        private Label _labelTitle = null!;
        private Label _labelPie = null!;
        private Label _labelBar = null!;

        public LiveChartView()
        {
            InitLayout();
            LoadCharts();
        }

        private void InitLayout()
        {
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.Dock = DockStyle.Fill;

            _labelTitle = new Label
            {
                Text = "LiveCharts2 — Ticket Analytics",
                Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(30, 40, 60),
                Location = new System.Drawing.Point(20, 14),
                Size = new System.Drawing.Size(500, 32),
                AutoSize = false
            };

            _btnRefresh = new Button
            {
                Text = "↻  Refresh Charts",
                Font = new System.Drawing.Font("Segoe UI", 9.5F),
                Location = new System.Drawing.Point(820, 14),
                Size = new System.Drawing.Size(140, 32),
                BackColor = System.Drawing.Color.FromArgb(0, 120, 212),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnRefresh.FlatAppearance.BorderSize = 0;
            _btnRefresh.Click += (s, e) => LoadCharts();

            _labelPie = new Label
            {
                Text = "Tickets by Status",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(40, 50, 70),
                Location = new System.Drawing.Point(20, 60),
                Size = new System.Drawing.Size(460, 24),
                AutoSize = false
            };

            _labelBar = new Label
            {
                Text = "Tickets by Priority",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(40, 50, 70),
                Location = new System.Drawing.Point(500, 60),
                Size = new System.Drawing.Size(460, 24),
                AutoSize = false
            };

            _pieChart = new PieChart
            {
                Location = new System.Drawing.Point(20, 88),
                Size = new System.Drawing.Size(460, 320),
                BackColor = System.Drawing.Color.White,
                LegendPosition = LiveChartsCore.Measure.LegendPosition.Bottom
            };

            _barChart = new CartesianChart
            {
                Location = new System.Drawing.Point(500, 88),
                Size = new System.Drawing.Size(460, 320),
                BackColor = System.Drawing.Color.White
            };

            this.Controls.AddRange(new Control[]
            {
                _labelTitle, _btnRefresh,
                _labelPie, _labelBar,
                _pieChart, _barChart
            });
        }

        private void LoadCharts()
        {
            _btnRefresh.Enabled = false;
            _btnRefresh.Text = "Loading...";
            try
            {
                var tickets = _ticketService.GetAllTickets();

                // --- Pie Chart: Tickets by Status ---
                int open       = tickets.Count(t => t.Status == TicketStatus.Open);
                int inProgress = tickets.Count(t => t.Status == TicketStatus.InProgress);
                int resolved   = tickets.Count(t => t.Status == TicketStatus.Resolved);
                int closed     = tickets.Count(t => t.Status == TicketStatus.Closed);

                _pieChart.Series = new ISeries[]
                {
                    new PieSeries<double> { Values = new double[] { open },       Name = "Open",        Fill = new SolidColorPaint(SKColors.CornflowerBlue) },
                    new PieSeries<double> { Values = new double[] { inProgress }, Name = "In Progress", Fill = new SolidColorPaint(SKColors.Goldenrod) },
                    new PieSeries<double> { Values = new double[] { resolved },   Name = "Resolved",    Fill = new SolidColorPaint(SKColors.SeaGreen) },
                    new PieSeries<double> { Values = new double[] { closed },     Name = "Closed",      Fill = new SolidColorPaint(SKColors.SlateGray) },
                };

                // --- Bar Chart: Tickets by Priority ---
                int low  = tickets.Count(t => t.Priority == TicketPriority.Low);
                int med  = tickets.Count(t => t.Priority == TicketPriority.Medium);
                int high = tickets.Count(t => t.Priority == TicketPriority.High);

                _barChart.Series = new ISeries[]
                {
                    new ColumnSeries<double>
                    {
                        Name   = "Ticket Count",
                        Values = new double[] { low, med, high },
                        Fill   = new SolidColorPaint(SKColor.Parse("#0078D4"))
                    }
                };

                _barChart.XAxes = new[]
                {
                    new Axis
                    {
                        Labels = new[] { "Low", "Medium", "High" },
                        LabelsRotation = 0
                    }
                };

                _barChart.YAxes = new[]
                {
                    new Axis { MinLimit = 0 }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading chart data:\n{ex.Message}", "Chart Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnRefresh.Enabled = true;
                _btnRefresh.Text = "↻  Refresh Charts";
            }
        }
    }
}
