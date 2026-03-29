using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace QuizzApp
{
    public class TopStudentDisplay
    {
        public int Rank { get; set; }
        public string Username { get; set; }
        public string StudentCode { get; set; }
        public double AverageScore { get; set; }
        public int TotalExams { get; set; }
    }

    public partial class StatisticsWindow : Window
    {
        public StatisticsWindow()
        {
            InitializeComponent();
            LoadSubjectStatistics();
        }

        private void BtnSubjectStats_Click(object sender, RoutedEventArgs e)
        {
            ResetTabButtons();
            btnSubjectStats.Background = new SolidColorBrush(Color.FromRgb(103, 58, 183));
            
            panelSubjectStats.Visibility = Visibility.Visible;
            panelStudentStats.Visibility = Visibility.Collapsed;
            panelScoreDistribution.Visibility = Visibility.Collapsed;
            panelTopStudents.Visibility = Visibility.Collapsed;
            
            LoadSubjectStatistics();
        }

        private void BtnStudentStats_Click(object sender, RoutedEventArgs e)
        {
            ResetTabButtons();
            btnStudentStats.Background = new SolidColorBrush(Color.FromRgb(103, 58, 183));
            
            panelSubjectStats.Visibility = Visibility.Collapsed;
            panelStudentStats.Visibility = Visibility.Visible;
            panelScoreDistribution.Visibility = Visibility.Collapsed;
            panelTopStudents.Visibility = Visibility.Collapsed;
            
            LoadStudentStatistics();
        }

        private void BtnScoreDistribution_Click(object sender, RoutedEventArgs e)
        {
            ResetTabButtons();
            btnScoreDistribution.Background = new SolidColorBrush(Color.FromRgb(103, 58, 183));
            
            panelSubjectStats.Visibility = Visibility.Collapsed;
            panelStudentStats.Visibility = Visibility.Collapsed;
            panelScoreDistribution.Visibility = Visibility.Visible;
            panelTopStudents.Visibility = Visibility.Collapsed;
            
            LoadScoreDistribution();
        }

        private void BtnTopStudents_Click(object sender, RoutedEventArgs e)
        {
            ResetTabButtons();
            btnTopStudents.Background = new SolidColorBrush(Color.FromRgb(103, 58, 183));
            
            panelSubjectStats.Visibility = Visibility.Collapsed;
            panelStudentStats.Visibility = Visibility.Collapsed;
            panelScoreDistribution.Visibility = Visibility.Collapsed;
            panelTopStudents.Visibility = Visibility.Visible;
            
            LoadTopStudents();
        }

        private void ResetTabButtons()
        {
            var grayBrush = new SolidColorBrush(Color.FromRgb(158, 158, 158));
            btnSubjectStats.Background = grayBrush;
            btnStudentStats.Background = grayBrush;
            btnScoreDistribution.Background = grayBrush;
            btnTopStudents.Background = grayBrush;
        }

        private async void LoadSubjectStatistics()
        {
            try
            {
                var stats = await StatisticsService.GetSubjectStatisticsAsync();
                lvSubjectStats.ItemsSource = stats;

                if (stats.Count > 0)
                {
                    // Tạo biểu đồ cột
                    var series = new ISeries[]
                    {
                        new ColumnSeries<SubjectStatistics>
                        {
                            Values = stats,
                            Mapping = (stat, index) => new(index, stat.AverageScore),
                            Name = "Điểm trung bình",
                            Fill = new SolidColorPaint(SKColors.CornflowerBlue),
                            DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                            DataLabelsSize = 12,
                            DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top
                        }
                    };

                    var xAxis = new Axis[]
                    {
                        new Axis
                        {
                            Labels = stats.Select(s => s.Subject).ToArray(),
                            LabelsRotation = 15
                        }
                    };

                    var yAxis = new Axis[]
                    {
                        new Axis
                        {
                            MinLimit = 0,
                            MaxLimit = 10
                        }
                    };

                    chartSubject.Series = series;
                    chartSubject.XAxes = xAxis;
                    chartSubject.YAxes = yAxis;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thống kê môn học: {ex.Message}", "Lỗi", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void LoadStudentStatistics()
        {
            try
            {
                var stats = await StatisticsService.GetStudentStatisticsAsync();
                var topStats = stats.Take(10).ToList(); // Chỉ hiển thị top 10
                lvStudentStats.ItemsSource = topStats;

                if (topStats.Count > 0)
                {
                    // Tạo biểu đồ cột
                    var series = new ISeries[]
                    {
                        new ColumnSeries<StudentStatistics>
                        {
                            Values = topStats,
                            Mapping = (stat, index) => new(index, stat.AverageScore),
                            Name = "Điểm trung bình",
                            Fill = new SolidColorPaint(SKColors.MediumSeaGreen),
                            DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                            DataLabelsSize = 12,
                            DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top
                        }
                    };

                    var xAxis = new Axis[]
                    {
                        new Axis
                        {
                            Labels = topStats.Select(s => s.Username).ToArray(),
                            LabelsRotation = 45
                        }
                    };

                    var yAxis = new Axis[]
                    {
                        new Axis
                        {
                            MinLimit = 0,
                            MaxLimit = 10
                        }
                    };

                    chartStudent.Series = series;
                    chartStudent.XAxes = xAxis;
                    chartStudent.YAxes = yAxis;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thống kê học sinh: {ex.Message}", "Lỗi", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void LoadScoreDistribution()
        {
            try
            {
                var distribution = await StatisticsService.GetScoreDistributionAsync();
                lvScoreDistribution.ItemsSource = distribution;

                if (distribution.Count > 0)
                {
                    // Tạo biểu đồ tròn
                    var series = distribution.Select(d => new PieSeries<double>
                    {
                        Values = new[] { d.Value },
                        Name = $"{d.Label} ({d.Count})",
                        DataLabelsPaint = new SolidColorPaint(SKColors.White),
                        DataLabelsSize = 14,
                        DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                        DataLabelsFormatter = point => $"{point.Coordinate.PrimaryValue:F1}%"
                    }).ToArray();

                    chartPie.Series = series;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải phân bố điểm: {ex.Message}", "Lỗi", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void LoadTopStudents()
        {
            try
            {
                var stats = await StatisticsService.GetTopStudentsAsync(20);
                var topStudents = stats.Select((s, index) => new TopStudentDisplay
                {
                    Rank = index + 1,
                    Username = s.Username,
                    StudentCode = s.StudentCode,
                    AverageScore = s.AverageScore,
                    TotalExams = s.TotalExams
                }).ToList();

                lvTopStudents.ItemsSource = topStudents;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải top học sinh: {ex.Message}", "Lỗi", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
