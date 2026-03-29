using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QuizzApp
{
    public class StatisticsData
    {
        public string Label { get; set; } = string.Empty;
        public double Value { get; set; }
        public int Count { get; set; }
    }

    public class SubjectStatistics
    {
        public string Subject { get; set; } = string.Empty;
        public double AverageScore { get; set; }
        public int TotalAttempts { get; set; }
        public int TotalStudents { get; set; }
    }

    public class StudentStatistics
    {
        public string Username { get; set; } = string.Empty;
        public string StudentCode { get; set; } = string.Empty;
        public double AverageScore { get; set; }
        public int TotalExams { get; set; }
        public Dictionary<string, double> SubjectAverages { get; set; } = new Dictionary<string, double>();
    }

    public static class StatisticsService
    {
        // Thống kê trung bình điểm theo môn học
        public static async Task<List<SubjectStatistics>> GetSubjectStatisticsAsync()
        {
            var results = await ExamService.LoadExamResultsAsync();
            
            var stats = results
                .GroupBy(r => r.Subject)
                .Select(g => new SubjectStatistics
                {
                    Subject = g.Key,
                    AverageScore = Math.Round(g.Average(r => r.Score), 2),
                    TotalAttempts = g.Count(),
                    TotalStudents = g.Select(r => r.Username).Distinct().Count()
                })
                .OrderByDescending(s => s.AverageScore)
                .ToList();

            return stats;
        }

        // Thống kê trung bình điểm theo học sinh
        public static async Task<List<StudentStatistics>> GetStudentStatisticsAsync()
        {
            var results = await ExamService.LoadExamResultsAsync();
            
            var stats = results
                .GroupBy(r => r.Username)
                .Select(g => new StudentStatistics
                {
                    Username = g.Key,
                    StudentCode = g.First().StudentCode,
                    AverageScore = Math.Round(g.Average(r => r.Score), 2),
                    TotalExams = g.Count(),
                    SubjectAverages = g.GroupBy(r => r.Subject)
                        .ToDictionary(
                            sg => sg.Key,
                            sg => Math.Round(sg.Average(r => r.Score), 2)
                        )
                })
                .OrderByDescending(s => s.AverageScore)
                .ToList();

            return stats;
        }

        // Thống kê điểm theo khoảng (cho biểu đồ)
        public static async Task<List<StatisticsData>> GetScoreDistributionAsync(string subject = "")
        {
            var results = await ExamService.LoadExamResultsAsync();
            
            if (!string.IsNullOrEmpty(subject))
            {
                results = results.Where(r => r.Subject.Equals(subject, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var distribution = new List<StatisticsData>
            {
                new StatisticsData { Label = "Xuất sắc (9-10)", Value = 0, Count = 0 },
                new StatisticsData { Label = "Giỏi (8-8.9)", Value = 0, Count = 0 },
                new StatisticsData { Label = "Khá (6.5-7.9)", Value = 0, Count = 0 },
                new StatisticsData { Label = "Trung bình (5-6.4)", Value = 0, Count = 0 },
                new StatisticsData { Label = "Yếu (<5)", Value = 0, Count = 0 }
            };

            foreach (var result in results)
            {
                if (result.Score >= 9)
                    distribution[0].Count++;
                else if (result.Score >= 8)
                    distribution[1].Count++;
                else if (result.Score >= 6.5)
                    distribution[2].Count++;
                else if (result.Score >= 5)
                    distribution[3].Count++;
                else
                    distribution[4].Count++;
            }

            // Tính phần trăm
            int total = results.Count;
            if (total > 0)
            {
                foreach (var item in distribution)
                {
                    item.Value = Math.Round((double)item.Count / total * 100, 1);
                }
            }

            return distribution;
        }

        // Thống kê theo chủ đề
        public static async Task<List<StatisticsData>> GetTopicStatisticsAsync(string subject)
        {
            var results = await ExamService.LoadExamResultsAsync();
            
            var stats = results
                .Where(r => r.Subject.Equals(subject, StringComparison.OrdinalIgnoreCase))
                .GroupBy(r => r.Topic)
                .Select(g => new StatisticsData
                {
                    Label = g.Key,
                    Value = Math.Round(g.Average(r => r.Score), 2),
                    Count = g.Count()
                })
                .OrderByDescending(s => s.Value)
                .ToList();

            return stats;
        }

        // Thống kê theo lớp
        public static async Task<List<StatisticsData>> GetGradeStatisticsAsync()
        {
            var results = await ExamService.LoadExamResultsAsync();
            
            var stats = results
                .GroupBy(r => r.Grade)
                .Select(g => new StatisticsData
                {
                    Label = $"Lớp {g.Key}",
                    Value = Math.Round(g.Average(r => r.Score), 2),
                    Count = g.Count()
                })
                .OrderBy(s => s.Label)
                .ToList();

            return stats;
        }

        // Top học sinh xuất sắc
        public static async Task<List<StudentStatistics>> GetTopStudentsAsync(int topCount = 10)
        {
            var stats = await GetStudentStatisticsAsync();
            return stats.Take(topCount).ToList();
        }

        // Thống kê theo thời gian
        public static async Task<List<StatisticsData>> GetTimeBasedStatisticsAsync(DateTime fromDate, DateTime toDate)
        {
            var results = await ExamService.LoadExamResultsAsync();
            
            var stats = results
                .Where(r => r.StartTime >= fromDate && r.StartTime <= toDate)
                .GroupBy(r => r.StartTime.Date)
                .Select(g => new StatisticsData
                {
                    Label = g.Key.ToString("dd/MM/yyyy"),
                    Value = Math.Round(g.Average(r => r.Score), 2),
                    Count = g.Count()
                })
                .OrderBy(s => s.Label)
                .ToList();

            return stats;
        }
    }
}
