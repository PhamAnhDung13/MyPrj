using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;

namespace QuizzApp
{
    public class ExcelImportService
    {
        /// <summary>
        /// Import danh sách giáo viên từ file Excel
        /// Format: TeacherCode | FullName | Username | Password | AllowedSubjects | GradeRange
        /// </summary>
        public static (List<Account> imported, List<string> errors) ImportTeachersFromExcel(string filePath)
        {
            var importedTeachers = new List<Account>();
            var errors = new List<string>();
            var existingTeacherCodes = new HashSet<string>();

            try
            {
                if (!File.Exists(filePath))
                {
                    errors.Add("File không tồn tại!");
                    return (importedTeachers, errors);
                }

                using (var workbook = new XLWorkbook(filePath))
                {
                    var worksheet = workbook.Worksheet(1); // Lấy sheet đầu tiên
                    var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Bỏ qua header row

                    int rowNumber = 2; // Bắt đầu từ row 2 (row 1 là header)
                    
                    foreach (var row in rows)
                    {
                        try
                        {
                            var teacherCode = row.Cell(1).GetString().Trim();
                            var fullName = row.Cell(2).GetString().Trim();
                            var username = row.Cell(3).GetString().Trim();
                            var password = row.Cell(4).GetString().Trim();
                            var allowedSubjectsStr = row.Cell(5).GetString().Trim();
                            var gradeRange = row.Cell(6).GetString().Trim();

                            // Validate dữ liệu
                            if (string.IsNullOrEmpty(teacherCode))
                            {
                                errors.Add($"Dòng {rowNumber}: Mã giáo viên không được để trống");
                                rowNumber++;
                                continue;
                            }

                            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                            {
                                errors.Add($"Dòng {rowNumber}: Username hoặc Password không được để trống");
                                rowNumber++;
                                continue;
                            }

                            // Kiểm tra trùng mã giáo viên trong file
                            if (existingTeacherCodes.Contains(teacherCode))
                            {
                                errors.Add($"Dòng {rowNumber}: Mã giáo viên '{teacherCode}' bị trùng, bỏ qua");
                                rowNumber++;
                                continue;
                            }

                            // Parse AllowedSubjects (phân cách bởi dấu phẩy hoặc chấm phẩy)
                            var allowedSubjects = allowedSubjectsStr
                                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(s => s.Trim())
                                .Where(s => !string.IsNullOrEmpty(s))
                                .ToList();

                            // Tạo Account
                            var teacher = new Account
                            {
                                TeacherCode = teacherCode,
                                FullName = fullName,
                                Username = username,
                                Password = password,
                                Role = "Teacher",
                                AllowedSubjects = allowedSubjects,
                                GradeRange = gradeRange
                            };

                            importedTeachers.Add(teacher);
                            existingTeacherCodes.Add(teacherCode);
                        }
                        catch (Exception ex)
                        {
                            errors.Add($"Dòng {rowNumber}: Lỗi đọc dữ liệu - {ex.Message}");
                        }

                        rowNumber++;
                    }
                }
            }
            catch (Exception ex)
            {
                errors.Add($"Lỗi đọc file Excel: {ex.Message}");
            }

            return (importedTeachers, errors);
        }

        /// <summary>
        /// Tạo file Excel mẫu để import giáo viên
        /// </summary>
        public static void CreateSampleExcelTemplate(string filePath)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Teachers");

                // Header
                worksheet.Cell(1, 1).Value = "TeacherCode";
                worksheet.Cell(1, 2).Value = "FullName";
                worksheet.Cell(1, 3).Value = "Username";
                worksheet.Cell(1, 4).Value = "Password";
                worksheet.Cell(1, 5).Value = "AllowedSubjects";
                worksheet.Cell(1, 6).Value = "GradeRange";

                // Format header
                var headerRange = worksheet.Range(1, 1, 1, 6);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Sample data
                worksheet.Cell(2, 1).Value = "GV001";
                worksheet.Cell(2, 2).Value = "Nguyễn Văn A";
                worksheet.Cell(2, 3).Value = "teacher1";
                worksheet.Cell(2, 4).Value = "123456";
                worksheet.Cell(2, 5).Value = "toan,ly,hoa";
                worksheet.Cell(2, 6).Value = "6-9";

                worksheet.Cell(3, 1).Value = "GV002";
                worksheet.Cell(3, 2).Value = "Trần Thị B";
                worksheet.Cell(3, 3).Value = "teacher2";
                worksheet.Cell(3, 4).Value = "123456";
                worksheet.Cell(3, 5).Value = "van,su,dia";
                worksheet.Cell(3, 6).Value = "1-5";

                // Auto-fit columns
                worksheet.Columns().AdjustToContents();

                workbook.SaveAs(filePath);
            }
        }
    }
}
