using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;

namespace QuizzApp.Services
{
    /// <summary>
    /// Service xử lý Import/Export câu hỏi từ/ra file Excel
    /// </summary>
    public static class ExcelService
    {
        /// <summary>
        /// Import câu hỏi từ file Excel
        /// Format: Text | QuestionType | Options (phân cách bởi |) | CorrectAnswers (phân cách bởi ,)
        /// </summary>
        public static async Task<List<Question>> ImportQuestionsFromExcelAsync(string filePath)
        {
            return await Task.Run(() =>
            {
                var questions = new List<Question>();

                // Kiểm tra file có tồn tại không
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"Không tìm thấy file: {filePath}");
                }

                // Tạo bản sao tạm thời để tránh lỗi file đang được sử dụng
                string tempFilePath = Path.Combine(Path.GetTempPath(), $"temp_{Guid.NewGuid()}.xlsx");
                try
                {
                    File.Copy(filePath, tempFilePath, true);
                }
                catch (IOException ex)
                {
                    throw new IOException($"Không thể đọc file. Vui lòng đóng file Excel nếu đang mở: {ex.Message}", ex);
                }

                try
                {
                    using (var workbook = new XLWorkbook(tempFilePath))
                    {
                        var worksheet = workbook.Worksheet(1); // Lấy sheet đầu tiên
                        var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Skip header row

                        foreach (var row in rows)
                        {
                            try
                            {
                                var question = new Question();

                                // Cột 1: Câu hỏi
                                question.Text = row.Cell(1).GetString().Trim();
                                if (string.IsNullOrWhiteSpace(question.Text))
                                    continue;

                                // Cột 2: Loại câu hỏi (multiple_choice, multiple_select, fill_blank, true_false)
                                question.QuestionType = row.Cell(2).GetString().Trim().ToLower();
                                if (string.IsNullOrWhiteSpace(question.QuestionType))
                                    question.QuestionType = "multiple_choice";

                                // Cột 3: Các đáp án (phân cách bởi |)
                                var optionsText = row.Cell(3).GetString().Trim();
                                if (!string.IsNullOrWhiteSpace(optionsText))
                                {
                                    question.Options = optionsText.Split('|')
                                        .Select(o => o.Trim())
                                        .Where(o => !string.IsNullOrWhiteSpace(o))
                                        .ToList();
                                }
                                else
                                {
                                    question.Options = new List<string>();
                                }

                                // Cột 4: Đáp án đúng (index, phân cách bởi dấu phẩy cho multiple_select)
                                var correctAnswersText = row.Cell(4).GetString().Trim();
                                if (!string.IsNullOrWhiteSpace(correctAnswersText))
                                {
                                    question.CorrectAnswers = correctAnswersText.Split(',')
                                        .Select(a => a.Trim())
                                        .Where(a => int.TryParse(a, out _))
                                        .Select(a => int.Parse(a))
                                        .ToList();
                                }
                                else
                                {
                                    question.CorrectAnswers = new List<int>();
                                }

                                // Validate
                                if (question.CorrectAnswers.Count > 0)
                                {
                                    questions.Add(question);
                                }
                            }
                            catch (Exception)
                            {
                                // Skip invalid rows
                                continue;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Lỗi khi đọc file Excel: {ex.Message}", ex);
                }
                finally
                {
                    // Xóa file tạm
                    try
                    {
                        if (File.Exists(tempFilePath))
                        {
                            File.Delete(tempFilePath);
                        }
                    }
                    catch
                    {
                        // Ignore cleanup errors
                    }
                }

                return questions;
            });
        }

        /// <summary>
        /// Export câu hỏi ra file Excel
        /// </summary>
        public static async Task ExportQuestionsToExcelAsync(List<Question> questions, string filePath)
        {
            await Task.Run(() =>
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Câu hỏi");

                        // Header
                        worksheet.Cell(1, 1).Value = "Câu hỏi";
                        worksheet.Cell(1, 2).Value = "Loại câu hỏi";
                        worksheet.Cell(1, 3).Value = "Các đáp án (phân cách bởi |)";
                        worksheet.Cell(1, 4).Value = "Đáp án đúng (index, phân cách bởi ,)";

                        // Style header
                        var headerRange = worksheet.Range(1, 1, 1, 4);
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        // Data
                        int row = 2;
                        foreach (var question in questions)
                        {
                            worksheet.Cell(row, 1).Value = question.Text;
                            worksheet.Cell(row, 2).Value = question.QuestionType;
                            worksheet.Cell(row, 3).Value = string.Join(" | ", question.Options);
                            worksheet.Cell(row, 4).Value = string.Join(", ", question.CorrectAnswers);
                            row++;
                        }

                        // Auto-fit columns
                        worksheet.Columns().AdjustToContents();

                        // Save
                        workbook.SaveAs(filePath);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Lỗi khi ghi file Excel: {ex.Message}", ex);
                }
            });
        }

        /// <summary>
        /// Tạo file Excel mẫu để người dùng tham khảo
        /// </summary>
        public static async Task CreateSampleExcelAsync(string filePath)
        {
            var sampleQuestions = new List<Question>
            {
                new Question
                {
                    Text = "Số nào lớn hơn 5?",
                    QuestionType = "multiple_choice",
                    Options = new List<string> { "3", "7", "4", "2" },
                    CorrectAnswers = new List<int> { 1 }
                },
                new Question
                {
                    Text = "Chọn tất cả số chẵn",
                    QuestionType = "multiple_select",
                    Options = new List<string> { "2", "3", "4", "5", "6" },
                    CorrectAnswers = new List<int> { 0, 2, 4 }
                },
                new Question
                {
                    Text = "Điền số còn thiếu: 1, 2, 3, __, 5",
                    QuestionType = "fill_blank",
                    Options = new List<string> { "4" },
                    CorrectAnswers = new List<int> { 0 }
                },
                new Question
                {
                    Text = "10 là số chẵn. Đúng hay sai?",
                    QuestionType = "true_false",
                    Options = new List<string> { "Đúng", "Sai" },
                    CorrectAnswers = new List<int> { 0 }
                }
            };

            await ExportQuestionsToExcelAsync(sampleQuestions, filePath);
        }
    }
}
