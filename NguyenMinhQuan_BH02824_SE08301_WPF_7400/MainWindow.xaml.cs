using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Windows.Threading;
using BCrypt.Net;
using System.Security.Cryptography;
namespace NguyenMinhQuan_BH02824_SE08301_WPF_7400

{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DispatcherTimer timer;
        string[] imageFiles;
        Random random = new Random();
        public MainWindow()
        {
            InitializeComponent();
            string imageFolder = System.IO.Path.Combine(
    AppDomain.CurrentDomain.BaseDirectory,
    "Assets"
);

            imageFiles = Directory.GetFiles(imageFolder, "*.jpg");

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(5); // đổi ảnh mỗi 5 giây
            timer.Tick += ChangeBackground;
            timer.Start();

            ChangeBackground(null, null);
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

        private void ChangeBackground(object sender, EventArgs e)
        {
            if (imageFiles.Length == 0) return;

            string imagePath = imageFiles[random.Next(imageFiles.Length)];

            ImageBrush brush = new ImageBrush();
            brush.ImageSource = new BitmapImage(new Uri(imagePath));
            brush.Stretch = Stretch.UniformToFill;

            RootGrid.Background = brush;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            try
            {
                sqlConnection.Open();
                string username = txtUsername.Text;
                string password = txtPassword.Password;
                if (username == "")
                {
                    txtMessage.Text = "Username must be filled!";
                    return;
                }
                if (password == "")
                {
                    txtMessage.Text = "Password must be filled!";
                    return;
                }

                string loginQuery = "select * from Employee where username = @username";

                SqlCommand cmdUsername = new SqlCommand(loginQuery, sqlConnection);
                cmdUsername.Parameters.AddWithValue("@username", username);
                SqlDataReader readerusername = cmdUsername.ExecuteReader();
                if (readerusername.Read() == false)
                {
                    txtMessage.Text = "Username does not exist!";
                    return;
                }
                else
                {
                    string pass = readerusername["account_password"].ToString();
                    //bool isValid = BCrypt.Net.BCrypt.Verify(password, pass);
                    //var hashInput = HASHBYTES('SHA2_256', inputPassword);
                    string hashedInput = ComputeSha256(password);
                    //if(hashedInput != pass)
                    //{
                    //    if (password != pass)
                    //    {
                    //        txtMessage.Text = "Wrong password, please try again!";
                    //        return;
                    //    }
                    //}
                    if (pass.Length == 64)
                    {
                        if (hashedInput.ToLower() != pass.ToLower())
                        {
                            txtMessage.Text = "Wrong password, please try again!";
                            return;
                        }
                    }
                    else // password thường (legacy)
                    {
                        if (password != pass)
                        {
                            txtMessage.Text = "Wrong password, please try again!";
                            return;
                        }
                    }
                    int status = Convert.ToInt32(readerusername["employee_status"]);
                    if (status == 0)
                    {
                        txtMessage.Text = "Your account has been locked!";
                        return;
                    }
                    int role = Convert.ToInt32(readerusername["employee_role"]);
                    string id = Convert.ToString((Guid)readerusername["employee_id"]);
                    if (Convert.ToInt32(readerusername["password_change_status"]) != 1)
                    {
                        ChangePasswordForm change = new ChangePasswordForm(id);
                        change.Visibility = Visibility.Visible;
                        this.Close();
                        return;
                    }
                    txtMessage.Text = "";
                    
                    switch (role)
                    {
                        case 1:
                            MessageBox.Show("Login with admin account successful!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            AdminForm ad = new AdminForm(id);
                            ad.Visibility = Visibility.Visible;
                            this.Close();
                            break;
                        case 2:
                            readerusername.Close();
                            string lockQuery = "select * from systemMaintain where mainTainID = 1";
                            SqlCommand cmmd = new SqlCommand(lockQuery, sqlConnection);
                            SqlDataReader lockReader = cmmd.ExecuteReader();
                            if (lockReader.Read())
                            {
                                if (Convert.ToInt32(lockReader["systemLock"]) == 2)
                                {
                                    MessageBox.Show("System has been locked to maintain!", "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                                    return;
                                }
                            }
                            MessageBox.Show("Login with sales account successful!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            SaleEmployeeForm sale = new SaleEmployeeForm(id);
                            sale.Visibility = Visibility.Visible;
                            this.Close();
                            break;
                        case 3:
                            readerusername.Close();
                            string lockQuery1 = "select * from systemMaintain where mainTainID = 1";
                            SqlCommand cmmd1 = new SqlCommand(lockQuery1, sqlConnection);
                            SqlDataReader lockReader1 = cmmd1.ExecuteReader();
                            if (lockReader1.Read())
                            {
                                if (Convert.ToInt32(lockReader1["systemLock"]) == 2)
                                {
                                    MessageBox.Show("System has been locked to maintain!", "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                                    return;
                                }
                            }
                            MessageBox.Show("Login with warehouse account successful!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            WareHouseEmployeeForm w = new WareHouseEmployeeForm(id);
                            w.Visibility = Visibility.Visible;
                            this.Close();
                            break;
                    }
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            //if (username == "admin" && password == "123")
            //{
            //    MessageBox.Show("Login successful!", "Success",
            //                    MessageBoxButton.OK, MessageBoxImage.Information);
            //}
            //else
            //{
            //    txtMessage.Text = "Invalid username or password";
            //}
        }

        private void txtUsername_TextChanged(object sender, TextChangedEventArgs e)
        {
            lblUsername.Visibility =
        string.IsNullOrEmpty(txtUsername.Text)
        ? Visibility.Visible
        : Visibility.Hidden;
        }

        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            lblPassword.Visibility =
string.IsNullOrEmpty(txtPassword.Password)
? Visibility.Visible
: Visibility.Hidden;
        }
    }
}
