using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using DevExpress.Xpf.Core;

namespace DangKiTaiKhoan
{
    public partial class MainWindow : ThemedWindow
    {
        // Danh sách lưu trữ tài khoản (demo - trong thực tế nên dùng database)
        private List<Employee> employees = new List<Employee>();

        public MainWindow()
        {
            InitializeComponent();

            // Thêm một tài khoản mẫu
            employees.Add(new Employee
            {
                FullName = "Nguyễn Văn A",
                Email = "admin@company.com",
                Username = "admin",
                Password = "123456",
                Department = "Phòng Kỹ thuật"
            });
        }

        private void BtnLoginTab_Click(object sender, RoutedEventArgs e)
        {
            // Chuyển sang tab Đăng nhập
            panelLogin.Visibility = Visibility.Visible;
            panelRegister.Visibility = Visibility.Collapsed;

            btnLoginTab.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3"));
            btnLoginTab.Foreground = Brushes.White;

            btnRegisterTab.Background = Brushes.Transparent;
            btnRegisterTab.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#666"));
        }

        private void BtnRegisterTab_Click(object sender, RoutedEventArgs e)
        {
            // Chuyển sang tab Đăng ký
            panelLogin.Visibility = Visibility.Collapsed;
            panelRegister.Visibility = Visibility.Visible;

            btnRegisterTab.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3"));
            btnRegisterTab.Foreground = Brushes.White;

            btnLoginTab.Background = Brushes.Transparent;
            btnLoginTab.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#666"));
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtLoginUsername.Text.Trim();
            string password = txtLoginPassword.Password;

            // Validate
            if (string.IsNullOrEmpty(username))
            {
                DXMessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                DXMessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kiểm tra đăng nhập
            var employee = employees.Find(e => e.Username == username && e.Password == password);

            if (employee != null)
            {
                DXMessageBox.Show($"Đăng nhập thành công!\nXin chào {employee.FullName}!",
                    "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

                // Có thể mở form chính ở đây
                // MainDashboard dashboard = new MainDashboard(employee);
                // dashboard.Show();
                // this.Close();
            }
            else
            {
                DXMessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!",
                    "Lỗi đăng nhập", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string fullName = txtRegisterFullName.Text.Trim();
            string email = txtRegisterEmail.Text.Trim();
            string username = txtRegisterUsername.Text.Trim();
            string password = txtRegisterPassword.Password;
            string confirmPassword = txtRegisterConfirmPassword.Password;
            string department = cmbDepartment.EditValue?.ToString();

            // Validate
            if (string.IsNullOrEmpty(fullName))
            {
                DXMessageBox.Show("Vui lòng nhập họ và tên!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(email))
            {
                DXMessageBox.Show("Vui lòng nhập email!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(username))
            {
                DXMessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                DXMessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                DXMessageBox.Show("Mật khẩu xác nhận không khớp!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (password.Length < 6)
            {
                DXMessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kiểm tra username đã tồn tại
            if (employees.Exists(e => e.Username == username))
            {
                DXMessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kiểm tra email đã tồn tại
            if (employees.Exists(e => e.Email == email))
            {
                DXMessageBox.Show("Email đã được sử dụng!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Tạo tài khoản mới
            var newEmployee = new Employee
            {
                FullName = fullName,
                Email = email,
                Username = username,
                Password = password,
                Department = department,
                CreatedDate = DateTime.Now
            };

            employees.Add(newEmployee);

            DXMessageBox.Show("Đăng ký tài khoản thành công!", "Thành công",
                MessageBoxButton.OK, MessageBoxImage.Information);

            // Xóa form và chuyển về tab đăng nhập
            ClearRegisterForm();
            BtnLoginTab_Click(null, null);
        }

        private void ClearRegisterForm()
        {
            txtRegisterFullName.Text = string.Empty;
            txtRegisterEmail.Text = string.Empty;
            txtRegisterUsername.Text = string.Empty;
            txtRegisterPassword.Password = string.Empty;
            txtRegisterConfirmPassword.Password = string.Empty;
            cmbDepartment.EditValue = null;
        }
    }

    // Class Employee
    public class Employee
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Department { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}