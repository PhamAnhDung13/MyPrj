using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace QuizzApp
{
    public class ExamService
    {
        private static readonly string ExamsFilePath = "exams.json";
        private static readonly string ExamResultsFilePath = "exam_results.json";

        // Lưu đề thi
        public static async Task SaveExamAsync(Exam exam)
        {
            var exams = await LoadExamsAsync();
            
            // Kiểm tra nếu đã tồn tại thì cập nhật, không thì thêm mới
            var existingIndex = exams.FindIndex(e => e.ExamId == exam.ExamId);
            if (existingIndex >= 0)
            {
                exams[existingIndex] = exam;
            }
            else
            {
                exams.Add(exam);
            }

            var json = JsonSerializer.Serialize(exams, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(ExamsFilePath, json);
        }

        // Load tất cả đề thi
        public static async Task<List<Exam>> LoadExamsAsync()
        {
            if (!File.Exists(ExamsFilePath))
                return new List<Exam>();

            try
            {
                var json = await File.ReadAllTextAsync(ExamsFilePath);
                return JsonSerializer.Deserialize<List<Exam>>(json) ?? new List<Exam>();
            }
            catch
            {
                return new List<Exam>();
            }
        }

        // Load đề thi theo ID
        public static async Task<Exam?> LoadExamByIdAsync(string examId)
        {
            var exams = await LoadExamsAsync();
            return exams.FirstOrDefault(e => e.ExamId == examId);
        }

        // Load đề thi của Teacher
        public static async Task<List<Exam>> LoadExamsByTeacherAsync(string teacherUsername)
        {
            var exams = await LoadExamsAsync();
            return exams.Where(e => e.CreatedBy == teacherUsername).ToList();
        }

        // Load đề thi có thể làm (cho Student)
        public static async Task<List<Exam>> LoadAvailableExamsAsync(string grade = "")
        {
            var exams = await LoadExamsAsync();
            var now = DateTime.Now;

            return exams.Where(e => 
                e.IsActive &&
                (string.IsNullOrEmpty(grade) || e.Grade == grade) &&
                (!e.StartDate.HasValue || e.StartDate.Value <= now) &&
                (!e.EndDate.HasValue || e.EndDate.Value >= now)
            ).ToList();
        }

        // Xóa đề thi
        public static async Task DeleteExamAsync(string examId)
        {
            var exams = await LoadExamsAsync();
            exams.RemoveAll(e => e.ExamId == examId);

            var json = JsonSerializer.Serialize(exams, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(ExamsFilePath, json);
        }

        // Lưu kết quả thi
        public static async Task SaveExamResultAsync(ExamResult result)
        {
            var results = await LoadExamResultsAsync();
            results.Add(result);

            var json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(ExamResultsFilePath, json);
        }

        // Load tất cả kết quả thi
        public static async Task<List<ExamResult>> LoadExamResultsAsync()
        {
            if (!File.Exists(ExamResultsFilePath))
                return new List<ExamResult>();

            try
            {
                var json = await File.ReadAllTextAsync(ExamResultsFilePath);
                return JsonSerializer.Deserialize<List<ExamResult>>(json) ?? new List<ExamResult>();
            }
            catch
            {
                return new List<ExamResult>();
            }
        }

        // Load kết quả thi của Student
        public static async Task<List<ExamResult>> LoadExamResultsByStudentAsync(string username)
        {
            var results = await LoadExamResultsAsync();
            return results.Where(r => r.Username == username).OrderByDescending(r => r.StartTime).ToList();
        }

        // Load kết quả thi theo ExamId
        public static async Task<List<ExamResult>> LoadExamResultsByExamIdAsync(string examId)
        {
            var results = await LoadExamResultsAsync();
            return results.Where(r => r.ExamId == examId).OrderByDescending(r => r.StartTime).ToList();
        }

        // Kiểm tra Student đã thi chưa (cho OneTime mode)
        public static async Task<bool> HasStudentTakenExamAsync(string username, string examId)
        {
            var results = await LoadExamResultsAsync();
            return results.Any(r => r.Username == username && r.ExamId == examId);
        }

        // Tính điểm
        public static double CalculateScore(int correctAnswers, int totalQuestions, double maxScore = 10)
        {
            if (totalQuestions == 0) return 0;
            return Math.Round((double)correctAnswers / totalQuestions * maxScore, 2);
        }

        // Xếp loại
        public static string GetGradeClassification(double score, double maxScore = 10)
        {
            double percentage = (score / maxScore) * 100;
            
            if (percentage >= 90) return "Xuất sắc";
            if (percentage >= 80) return "Giỏi";
            if (percentage >= 65) return "Khá";
            if (percentage >= 50) return "Trung bình";
            return "Yếu";
        }
    }
}
