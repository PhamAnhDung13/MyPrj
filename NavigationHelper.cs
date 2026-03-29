using System.Windows;

namespace QuizzApp
{
    public static class NavigationHelper
    {
        /// <summary>
        /// Mở window kế tiếp và giữ nguyên vị trí/kích thước/trạng thái của window hiện tại.
        /// </summary>
        public static void OpenNext(Window? current, Window next)
        {
            if (current != null)
            {
                // Lấy khung kích thước gốc (khi chưa maximize) của current
                var bounds = current.RestoreBounds;

                if (current.WindowState == WindowState.Maximized)
                {
                    // Nếu đang maximize → cứ maximize thẳng
                    next.WindowState = WindowState.Maximized;
                }
                else
                {
                    // Nếu đang Normal → copy vị trí & kích thước
                    next.WindowStartupLocation = WindowStartupLocation.Manual;
                    next.Left = bounds.Left;
                    next.Top = bounds.Top;
                    next.Width = bounds.Width;
                    next.Height = bounds.Height;
                }

                // (tuỳ chọn) giữ kiểu resize như cũ
                next.ResizeMode = current.ResizeMode;
                current.Close(); // Đóng cửa sổ hiện tại chỉ khi nó tồn tại
            }

            next.Show();
        }
    }
}
