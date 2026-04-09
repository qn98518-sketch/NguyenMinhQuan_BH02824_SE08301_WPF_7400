using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace NguyenMinhQuan_BH02824_SE08301_WPF_7400
{
    /// <summary>
    /// Interaction logic for ChangePasswordForm.xaml
    /// </summary>
    public partial class ChangePasswordForm : Window
    {
        string id = "";
        public ChangePasswordForm(string id)
        {
            InitializeComponent();
            this.id = id;
        }

        public static string ComputeSha256(string rawData)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2")); // hex
                }
                return builder.ToString();
            }
        }

        string connectionString = @"Server=localhost\SQLEXPRESS;Database=BH02824_NguyenMinhQuan_SE08301_DatabaseDesignDevelopment_ASM;Trusted_Connection=True;TrustServerCertificate=True;";
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string oldPass = txtPasswordOld.Password;
            string newPass = txtPasswordNew.Password;

            if (oldPass == "")
            {
                txtMessage.Text = "Current password must be filled!";
                return;
            }
            if (newPass == "")
            {
                txtMessage.Text = "New password must be filled!";
                return;
            }

            // ✅ Hash cả 2 password trước
            string hashedOldPass = MainWindow.ComputeSha256(oldPass);
            string hashedNewPass = MainWindow.ComputeSha256(newPass);

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();

                // ✅ So sánh với hash
                string checkQuery = "SELECT * FROM Employee WHERE employee_id = @id AND LOWER(account_password) = @password";
                string changePassQuery = "UPDATE Employee SET account_password = @password, password_change_status = 1 WHERE employee_id = @id";

                SqlCommand cmd = new SqlCommand(checkQuery, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@password", hashedOldPass); // ✅ truyền hash

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    // ✅ So sánh hash với hash
                    if (hashedNewPass == hashedOldPass)
                    {
                        txtMessage.Text = "Your new password can not be the same as your current password!";
                        return;
                    }
                    else
                    {
                        txtMessage.Text = "";
                        reader.Close();

                        SqlCommand changeCmd = new SqlCommand(changePassQuery, conn);
                        changeCmd.Parameters.AddWithValue("@password", hashedNewPass); // ✅ lưu hash
                        changeCmd.Parameters.AddWithValue("@id", id);

                        int row = changeCmd.ExecuteNonQuery();
                        if (row > 0)
                        {
                            MessageBox.Show("Your password has been changed!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            MainWindow main = new MainWindow();
                            main.Visibility = Visibility.Visible;
                            this.Close();
                        }
                    }
                }
                else
                {
                    txtMessage.Text = "Your current password is wrong!";
                    return;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void txtPasswordOld_PasswordChanged(object sender, RoutedEventArgs e)
        {
            lblOldPassword.Visibility =
        string.IsNullOrEmpty(txtPasswordOld.Password)
        ? Visibility.Visible
        : Visibility.Hidden;
        }

        private void txtPasswordNew_PasswordChanged(object sender, RoutedEventArgs e)
        {
            lblNewPassword.Visibility =
        string.IsNullOrEmpty(txtPasswordNew.Password)
        ? Visibility.Visible
        : Visibility.Hidden;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Visibility = Visibility.Visible;
            this.Close();
        }
    }
}
