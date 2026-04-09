using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Reflection;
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
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace NguyenMinhQuan_BH02824_SE08301_WPF_7400
{
    /// <summary>
    /// Interaction logic for AdminForm.xaml
    /// </summary>
    public partial class AdminForm : Window
    {
        string id = "";
        public static string idPublic = "";
        public AdminForm(string id)
        {
            InitializeComponent();
            txtId.IsEnabled = false;
            cmbRole.ItemsSource = new List<string>
            {
                "Admin",
                "Sale employee",
                "Warehouse employee"
            };
            cmbRole.SelectedIndex = 0;
            cmbRole.IsEditable = false;
            cmbPosition.ItemsSource = new List<string> { "Leader", "Vice leader", "None" };
            cmbPosition.SelectedIndex = 0;
            cmbPosition.IsEditable = false;
            cmbStatus.ItemsSource = new string[] { "Locked", "Unlocked" };
            cmbStatus.SelectedIndex = 0;
            cmbStatus.IsEditable = false;
            cmbSearchEmployee.ItemsSource = new string[] { "Full name", "ID", "Username" };
            cmbSearchEmployee.SelectedIndex = 0;
            cmbSearchEmployee.IsEditable = false;
            txtIdCus.IsEnabled = false;
            cmbType.ItemsSource = new string[] { "Vip", "Member" };
            cmbType.SelectedIndex = 0;
            cmbType.IsEditable = false;
            cmbSortCus.ItemsSource = new string[] { "ID", "Full name", "Type" };
            cmbSortCus.SelectedIndex = 0;
            cmbSortCus.IsEditable = false;
            showCategoryCmb();
            cmbCategoryPro.SelectedIndex = 0;
            cmbCategoryPro.IsEditable = false;
            cmbStatusPro.ItemsSource = new string[] { "On stock", "Out of stock", "Not available" };
            cmbStatusPro.SelectedIndex = 0;
            cmbStatusPro.IsEditable = false;
            txtIdPro.IsEnabled = false;
            cmbSortPro.ItemsSource = new string[] { "ID", "Product's name", "Price range" };
            cmbSortPro.SelectedIndex = 0;
            cmbSortPro.IsEditable = false;
            txtMaxPro.Visibility = Visibility.Collapsed;
            txtMinPro.Visibility = Visibility.Collapsed;
            lblMaxPro.Visibility = Visibility.Collapsed;
            lblMinPro.Visibility = Visibility.Collapsed;
            txtIdBill.IsEnabled = false;
            txtTotalPointBill.IsEnabled = false;
            txtTotalPriceBill.IsEnabled = false;
            cmbPaymentType.ItemsSource = new string[] { "Credit card", "Bank transfer", "Cash" };
            cmbPaymentType.SelectedIndex = 0;
            cmbPaymentType.IsEditable = false;
            txtTotalPointBill.Text = "0";
            txtTotalPriceBill.Text = "0";
            cmbSortBill.ItemsSource = new string[] { "ID", "Price range", "Payment type" };
            cmbSortBill.SelectedIndex = 0;
            cmbSortBill.IsEditable = false;
            txtMaxBill.Visibility = Visibility.Collapsed;
            txtMinBill.Visibility = Visibility.Collapsed;
            lblMaxBill.Visibility = Visibility.Collapsed;
            lblMinBill.Visibility = Visibility.Collapsed;
            txtDisId.IsEnabled = false;
            cmbDisStatus.ItemsSource = new string[] { "Available", "Not available" };
            cmbDisStatus.SelectedIndex = 0;
            cmbDisStatus.IsEditable = false;
            cmbSortDis.ItemsSource = new string[] { "ID", "Full name", "Status" };
            cmbSortDis.SelectedIndex = 0;
            cmbSortDis.IsEditable = false;
            txtBilldetailId.IsEnabled = false;
            cmbSortBillDe.ItemsSource = new string[] { "ID", "Price range", "Point range" };
            cmbSortBillDe.SelectedIndex = 0;
            cmbSortBillDe.IsEditable = false;
            txtMaxBillDetail.Visibility = Visibility.Collapsed;
            txtMinBillDetail.Visibility = Visibility.Collapsed;
            lblMaxBillDetail.Visibility = Visibility.Collapsed;
            lblMinBillDetail.Visibility = Visibility.Collapsed;
            txtCategoryId.IsEnabled = false;
            cmbSortCategory.ItemsSource = new string[] { "ID", "Category's name" };
            cmbSortCategory.SelectedIndex = 0;
            cmbSortCategory.IsEditable = false;
            txtSellId.IsEnabled = false;
            txtSellBenefit.IsEnabled = false;
            this.id = id;
            idPublic = id;
            lblMaxImport.Visibility = Visibility.Collapsed;
            lblMinImport.Visibility = Visibility.Collapsed;
            txtMaxImport.Visibility = Visibility.Collapsed;
            txtMinImport.Visibility = Visibility.Collapsed;
            cmbSortImport.ItemsSource = new string[] { "ID", "Price range" };
            cmbSortImport.SelectedIndex = 0;
            cmbSortImport.IsEditable = false;
            lblMaxImportDetail.Visibility = Visibility.Collapsed;
            lblMinImportDetail_.Visibility = Visibility.Collapsed;
            txtMaxImportDetail.Visibility = Visibility.Collapsed;
            txtMinImportDetail.Visibility = Visibility.Collapsed;
            cmbSortImportDetail.ItemsSource = new string[] { "ID", "Price range" };
            cmbSortImportDetail.SelectedIndex = 0;
            cmbSortImportDetail.IsEditable = false;
            txtSellId.IsEnabled = false;
            txtSellBenefit.IsEnabled = false;
            cmbSortSell.ItemsSource = new string[] { "ID", "Employee ID", "Bill ID"};
            cmbSortSell.SelectedIndex = 0;
            cmbSortSell.IsEditable = false;
            loadForm();
            loadList();
            loadLock();
            loadCusList();
            loadProduct();
            loadBill();
            loadHistory();
            loadDistributor();
            loadBillDetail();
            loadCategory();
            loadImport();
            loadImportDetail();
        }

        string connectionString = @"Server=localhost\SQLEXPRESS;Database=BH02824_NguyenMinhQuan_SE08301_DatabaseDesignDevelopment_ASM;Trusted_Connection=True;TrustServerCertificate=True;";
        int checkAvt = 0;
        string saveUrl = "";
        private void loadForm()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string getInfor = "select * from Employee where employee_id = @id";
                SqlCommand cmd = new SqlCommand(getInfor, conn);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtUsername.Text = reader["username"].ToString();
                    txtPassword.Text = reader["account_password"].ToString();
                    txtFullName.Text = reader["full_name"].ToString();
                    txtId.Text = id;
                    txtAddress.Text = reader["employee_adress"].ToString();
                    txtEmail.Text = reader["email"].ToString();
                    txtPhone.Text = reader["phone_number"].ToString();
                    txtIdCard.Text = reader["IDcard"].ToString();
                    if (reader["employee_id"].ToString() == id)
                    {
                        cmbStatus.IsEnabled = false;
                    }
                    else
                    {
                        cmbStatus.IsEnabled = true;
                    }
                    if (!reader.IsDBNull(reader.GetOrdinal("DoB")))
                    {
                        dpDoB.SelectedDate = reader.GetDateTime(reader.GetOrdinal("DoB"));
                    }
                    else
                    {
                        dpDoB.SelectedDate = null;
                    }
                    int role = Convert.ToInt32(reader["employee_role"]);
                    switch (role)
                    {
                        case 1:
                            cmbRole.SelectedIndex = 0;
                            break;
                        case 2:
                            cmbRole.SelectedIndex = 1;
                            break;
                        case 3:
                            cmbRole.SelectedIndex = 2;
                            break;
                    }
                    int position = Convert.ToInt32(reader["position"]);
                    switch (position)
                    {
                        case 1:
                            cmbPosition.SelectedIndex = 0;
                            break;
                        case 2:
                            cmbPosition.SelectedIndex = 1;
                            break;
                        case 3:
                            cmbPosition.SelectedIndex = 2;
                            break;
                    }
                    if (reader["avatar"].ToString() == "")
                    {
                        imgAvatar.Source = null;
                    }
                    else
                    {
                        if (!reader.IsDBNull(reader.GetOrdinal("avatar")))
                        {
                            saveUrl = reader["avatar"].ToString();
                            imgAvatar.Source = new BitmapImage(new Uri($"{reader["avatar"].ToString()}", UriKind.Absolute));
                        }
                        else
                        {
                            imgAvatar.Source = null;
                        }
                    }
                    int status = Convert.ToInt32(reader["employee_status"]);
                    switch (status)
                    {
                        case 0:
                            cmbStatus.SelectedIndex = 0;
                            break;
                        case 1:
                            cmbStatus.SelectedIndex = 1;
                            break;
                    }
                }

            }
            catch (Exception ex)
            {
                throw;
            }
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

        private void loadList()
        {
            List<Employee> list = new List<Employee>();
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string getAllQuery = "select * from Employee";
                SqlCommand cmd = new SqlCommand(getAllQuery, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Employee emp = new Employee(reader.GetGuid(reader.GetOrdinal("employee_id")), reader["full_name"].ToString());
                    list.Add(emp);
                }
                lvUser.ItemsSource = list;
                lvSellEmployee.ItemsSource = list;
                lvEmployeeIm.ItemsSource = list;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void lvUser_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvUser.SelectedItems.Count == 0)
            {
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (lvUser.SelectedItem is Employee de)
                {
                    txtId.Text = de.Idd.ToString();
                }

                conn.Open();
                string getAllQuery = "select * from Employee where employee_id = @id";

                SqlCommand cmd = new SqlCommand(getAllQuery, conn);
                cmd.Parameters.AddWithValue("@id", txtId.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtUsername.Text = reader["username"].ToString();
                    txtPassword.Text = reader["account_password"].ToString();
                    txtFullName.Text = reader["full_name"].ToString();
                    txtId.Text = reader["employee_id"].ToString();
                    txtAddress.Text = reader["employee_adress"].ToString();
                    txtEmail.Text = reader["email"].ToString();
                    txtPhone.Text = reader["phone_number"].ToString();
                    txtIdCard.Text = reader["IDcard"].ToString();
                    if (!reader.IsDBNull(reader.GetOrdinal("DoB")))
                    {
                        dpDoB.SelectedDate = reader.GetDateTime(reader.GetOrdinal("DoB"));
                    }
                    else
                    {
                        dpDoB.SelectedDate = null;
                    }
                    int role = Convert.ToInt32(reader["employee_role"]);
                    switch (role)
                    {
                        case 1:
                            cmbRole.SelectedIndex = 0;
                            break;
                        case 2:
                            cmbRole.SelectedIndex = 1;
                            break;
                        case 3:
                            cmbRole.SelectedIndex = 2;
                            break;
                    }
                    int position = Convert.ToInt32(reader["position"]);
                    switch (position)
                    {
                        case 1:
                            cmbPosition.SelectedIndex = 0;
                            break;
                        case 2:
                            cmbPosition.SelectedIndex = 1;
                            break;
                        case 3:
                            cmbPosition.SelectedIndex = 2;
                            break;
                    }
                    if (reader["avatar"].ToString() == "")
                    {
                        imgAvatar.Source = null;
                    }
                    else
                    {
                        if (!reader.IsDBNull(reader.GetOrdinal("avatar")))
                        {
                            saveUrl = reader["avatar"].ToString();
                            imgAvatar.Source = new BitmapImage(new Uri($"{reader["avatar"].ToString()}", UriKind.Absolute));
                        }
                        else
                        {
                            imgAvatar.Source = null;
                        }
                    }
                    int status = Convert.ToInt32(reader["employee_status"]);
                    switch (status)
                    {
                        case 0:
                            cmbStatus.SelectedIndex = 0;
                            break;
                        case 1:
                            cmbStatus.SelectedIndex = 1;
                            break;
                    }
                    if (reader["employee_id"].ToString() == id)
                    {
                        cmbStatus.IsEnabled = false;
                    }
                    else
                    {
                        cmbStatus.IsEnabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string name = txtFullName.Text;
            string dob = dpDoB.ToString();
            string address = txtAddress.Text;
            string email = txtEmail.Text;
            string phone = txtPhone.Text;
            string idCard = txtIdCard.Text;
            int role = 2;
            if (cmbRole.SelectedItem == "Admin")
            {
                role = 1;
            }
            else if (cmbRole.SelectedItem == "Sale employee")
            {
                role = 2;
            }
            else
            {
                role = 3;
            }
            int position = 3;
            if (cmbPosition.SelectedItem == "Leader")
            {
                position = 1;
            }
            else if (cmbPosition.SelectedItem == "Vice leader")
            {
                position = 2;
            }
            else
            {
                position = 3;
            }
            int status = 1;
            if (cmbStatus.SelectedItem == "Locked")
            {
                status = 0;
            }
            string avatar = saveUrl;
            if (checkAvt != 0)
            {
                avatar = saveUrl;
            }
            if (username == "")
            {
                MessageBox.Show("Username must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (password == "")
            {
                MessageBox.Show("Password must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (name == "")
            {
                MessageBox.Show("Full name must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (dob == "")
            {
                MessageBox.Show("Date of birth must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (address == "")
            {
                MessageBox.Show("Address must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (email == "")
            {
                MessageBox.Show("Email must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (phone == "")
            {
                MessageBox.Show("Phone number must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (idCard == "")
            {
                MessageBox.Show("ID card must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (phone.Length != 10)
            {
                MessageBox.Show("Phone number can not smaller or bigger than 10!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (idCard.Length != 11)
            {
                MessageBox.Show("Id card can not smaller or bigger than 11!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            bool onlyLetters = txtPhone.Text.All(c => !char.IsDigit(c));

            if (onlyLetters)
            {
                MessageBox.Show("Phone number can not contains letters!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!email.Contains("@") && !email.Contains("."))
            {
                MessageBox.Show("Email is wrong format!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string checkQuery = "select * from Employee";
                SqlCommand cmd = new SqlCommand(checkQuery, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (username == reader["username"].ToString())
                    {
                        MessageBox.Show("Username has already existed!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (phone == reader["phone_number"].ToString())
                    {
                        MessageBox.Show("Phone number has been used!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (idCard == reader["IDcard"].ToString())
                    {
                        MessageBox.Show("ID card has been used!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                reader.Close();

                string addQuery = "insert into Employee(full_name, DoB, IDcard, phone_number, email, position, " +
                    "employee_role, username, account_password, password_change_status, avatar, employee_adress, employee_status) " +
                    "values (@name, @dob, @IDcard, @phone, @email, @position, @role, @username, @password, 0, @ava, @add, @status)";
                SqlCommand cmdAdd = new SqlCommand(addQuery, conn);
                cmdAdd.Parameters.AddWithValue("@name", name);
                cmdAdd.Parameters.AddWithValue("@dob", dob);
                cmdAdd.Parameters.AddWithValue("@IDcard", idCard);
                cmdAdd.Parameters.AddWithValue("@phone", phone);
                cmdAdd.Parameters.AddWithValue("@email", email);
                cmdAdd.Parameters.AddWithValue("@position", position);
                cmdAdd.Parameters.AddWithValue("@role", role);
                cmdAdd.Parameters.AddWithValue("@username", username);
                cmdAdd.Parameters.AddWithValue("@password", ComputeSha256(password));
                cmdAdd.Parameters.AddWithValue("@ava", avatar);
                cmdAdd.Parameters.AddWithValue("@add", address);
                cmdAdd.Parameters.AddWithValue("@status", status);
                int row = cmdAdd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadList();
                    loadForm();
                    MessageBox.Show("Add a new employee successful!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnChange_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn ảnh";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            if (ofd.ShowDialog() == true)
            {
                string imagePath = ofd.FileName;
                saveUrl = imagePath;
                imgAvatar.Source = new BitmapImage(new Uri($"{imagePath}", UriKind.Absolute));
                checkAvt = 1;
            }
            else
            {
                saveUrl = "";
                imgAvatar.Source = null;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show($"Are you sure that you wanna logout?",
                    "Confirmation",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Question);
            if (confirm == MessageBoxResult.OK)
            {
                MainWindow main = new MainWindow();
                main.Visibility = Visibility.Visible;
                this.Close();
            }
        }

        private void loadLock()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string query = "select * from systemMaintain where mainTainID = 1 and systemLock = 1";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    btnLockSystem.Content = "Lock system: OFF";
                    btnLockSystem.Background = Brushes.Green;
                }
                else
                {
                    btnLockSystem.Content = "Lock system: ON";
                    btnLockSystem.Background = Brushes.Red;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        private void btnLockSystem_Click(object sender, RoutedEventArgs e)
        {
            if (btnLockSystem.Content.ToString() == "Lock system: OFF")
            {
                btnLockSystem.Content = "Lock system: ON";
                btnLockSystem.Background = Brushes.Red;
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    string query = "update systemMaintain set systemLock = 2 where mainTainID = 1";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        MessageBox.Show("System maintain mode has been activated!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            else
            {
                btnLockSystem.Content = "Lock system: OFF";
                btnLockSystem.Background = Brushes.Green;
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    string query = "update systemMaintain set systemLock = 1 where mainTainID = 1";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        MessageBox.Show("System maintain mode has been deactivated!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string name = txtFullName.Text;
            string dob = dpDoB.ToString();
            string address = txtAddress.Text;
            string email = txtEmail.Text;
            string phone = txtPhone.Text;
            string idCard = txtIdCard.Text;
            int role = 2;
            if (cmbRole.SelectedItem == "Admin")
            {
                role = 1;
            }
            else if (cmbRole.SelectedItem == "Sale employee")
            {
                role = 2;
            }
            else
            {
                role = 3;
            }
            int position = 3;
            if (cmbPosition.SelectedItem == "Leader")
            {
                position = 1;
            }
            else if (cmbPosition.SelectedItem == "Vice leader")
            {
                position = 2;
            }
            else
            {
                position = 3;
            }
            int status = 1;
            if (cmbStatus.SelectedItem == "Locked")
            {
                status = 0;
            }
            string avatar = saveUrl;
            if (checkAvt != 0)
            {
                avatar = saveUrl;
            }
            if (txtId.Text == "")
            {
                MessageBox.Show("Please choose an employee to update!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (username == "")
            {
                MessageBox.Show("Username must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (password == "")
            {
                MessageBox.Show("Password must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (name == "")
            {
                MessageBox.Show("Full name must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (dob == "")
            {
                MessageBox.Show("Date of birth must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (address == "")
            {
                MessageBox.Show("Address must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (email == "")
            {
                MessageBox.Show("Email must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (phone == "")
            {
                MessageBox.Show("Phone number must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (idCard == "")
            {
                MessageBox.Show("ID card must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (phone.Length != 10)
            {
                MessageBox.Show("Phone number can not smaller or bigger than 10!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!phone.All(char.IsDigit))
            {
                MessageBox.Show("Phone number cannot contain letters!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!email.Contains("@") && !email.Contains("."))
            {
                MessageBox.Show("Email is wrong format!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string checkQuery = @"SELECT * FROM Employee
                      WHERE (username=@username 
                      OR phone_number=@phone 
                      OR IDcard=@idcard)
                      AND employee_id != @id";

                SqlCommand cmd = new SqlCommand(checkQuery, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@idcard", idCard);
                cmd.Parameters.AddWithValue("@id", txtId.Text);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (username == reader["username"].ToString())
                    {
                        MessageBox.Show("Username has already existed!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (phone == reader["phone_number"].ToString())
                    {
                        MessageBox.Show("Phone number has been used!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (idCard == reader["IDcard"].ToString())
                    {
                        MessageBox.Show("ID card has been used!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                reader.Close();
                string updateQuery = "update Employee set full_name = @fullname, DoB = @dob, IDcard = @idcard, phone_number = @phone, email = @email, position = @posi, employee_role = @role, username = @username, account_password = @pass, avatar = @ava, employee_adress = @add, employee_status = @status where employee_id = @id";
                SqlCommand UpdateCmd = new SqlCommand(updateQuery, conn);
                UpdateCmd.Parameters.Add("@fullname", name);
                UpdateCmd.Parameters.Add("@dob", dob);
                UpdateCmd.Parameters.Add("@idcard", idCard);
                UpdateCmd.Parameters.Add("@phone", phone);
                UpdateCmd.Parameters.Add("@email", email);
                UpdateCmd.Parameters.Add("@posi", position);
                UpdateCmd.Parameters.Add("@role", role);
                UpdateCmd.Parameters.Add("@username", username);
                UpdateCmd.Parameters.Add("@pass", ComputeSha256(password));
                UpdateCmd.Parameters.Add("@ava", avatar);
                UpdateCmd.Parameters.Add("@add", address);
                UpdateCmd.Parameters.Add("@status", status);
                UpdateCmd.Parameters.Add("@id", txtId.Text);
                int row = UpdateCmd.ExecuteNonQuery();
                if (row > 0)
                {
                    MessageBox.Show($"Update employee {txtId.Text} successful!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnDeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Please choose an employee to delete!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var confirm = MessageBox.Show($"Are you sure that you wanna delete this employee?",
                    "Confirmation",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Question);
            if (confirm == MessageBoxResult.OK)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    if (txtId.Text == id)
                    {
                        MessageBox.Show("Cannot delete your own account!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    string q1 = "update Import set employee_id = null where employee_id = @id";
                    SqlCommand cmd1 = new SqlCommand(q1, conn);
                    cmd1.Parameters.AddWithValue("@id", txtId.Text);
                    cmd1.ExecuteNonQuery();

                    string q2 = "update SellingHistory set employee_id = null where employee_id = @id";
                    SqlCommand cmd2 = new SqlCommand(q2, conn);
                    cmd2.Parameters.AddWithValue("@id", txtId.Text);
                    cmd2.ExecuteNonQuery();

                    string deleteQuery = "delete Employee where employee_id = @id";
                    SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                    cmd.Parameters.Add("@id", txtId.Text);
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        loadList();
                        loadForm();
                        loadHistory();
                        MessageBox.Show($"Delete employee successful!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        private void btnEmployeeSearch_Click(object sender, RoutedEventArgs e)
        {
            string sort = cmbSearchEmployee.SelectedItem.ToString();
            switch (cmbSearchEmployee.SelectedItem.ToString())
            {
                case "Full name":
                    string name = txtSearchEmployee.Text;
                    if (name == "")
                    {
                        MessageBox.Show("Must fill full name to search text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    SqlConnection connection = new SqlConnection(connectionString);
                    try
                    {
                        connection.Open();
                        string searchQuery = "select * from Employee where full_name like @name";
                        SqlCommand cmd = new SqlCommand(searchQuery, connection);
                        cmd.Parameters.Add("@name", "%" + name + "%");
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<Employee> list = new List<Employee>();
                        while (reader.Read())
                        {
                            Employee emp = new Employee(reader.GetGuid(reader.GetOrdinal("employee_id")), reader["full_name"].ToString());
                            list.Add(emp);
                        }
                        lvUser.ItemsSource = list;
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                    break;
                case "ID":
                    string id = txtSearchEmployee.Text;
                    if (id == "")
                    {
                        MessageBox.Show("Must fill id to search text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    SqlConnection connection2 = new SqlConnection(connectionString);
                    try
                    {
                        connection2.Open();
                        string searchQuery = "select * from Employee where CAST(employee_id as varchar(36)) like @id";
                        SqlCommand cmd = new SqlCommand(searchQuery, connection2);
                        cmd.Parameters.Add("@id", "%" + id + "%");
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<Employee> list = new List<Employee>();
                        while (reader.Read())
                        {
                            Employee emp = new Employee(reader.GetGuid(reader.GetOrdinal("employee_id")), reader["full_name"].ToString());
                            list.Add(emp);
                        }
                        lvUser.ItemsSource = list;
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                    break;
                case "Username":
                    string username = txtSearchEmployee.Text;
                    if (username == "")
                    {
                        MessageBox.Show("Must fill username to search text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    SqlConnection connection3 = new SqlConnection(connectionString);
                    try
                    {
                        connection3.Open();
                        string searchQuery = "select * from Employee where username like @username";
                        SqlCommand cmd = new SqlCommand(searchQuery, connection3);
                        cmd.Parameters.Add("@username", "%" + username + "%");
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<Employee> list = new List<Employee>();
                        while (reader.Read())
                        {
                            Employee emp = new Employee(reader.GetGuid(reader.GetOrdinal("employee_id")), reader["full_name"].ToString());
                            list.Add(emp);
                        }
                        lvUser.ItemsSource = list;
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                    break;
            }
        }

        private void btbClearEmployee_Click(object sender, RoutedEventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtId.Text = "";
            txtFullName.Text = "";
            dpDoB.Text = "";
            txtAddress.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtIdCard.Text = "";
            cmbRole.SelectedIndex = 0;
            cmbPosition.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            cmbSearchEmployee.SelectedIndex = 0;
            txtSearchEmployee.Text = "";
            cmbStatus.IsEnabled = true;
            loadList();
            imgAvatar.Source = null;
        }

        //Customer
        string urlCus = "";

        private void loadCusList()
        {
            List<Customer> customer = new List<Customer>();
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string loadQuery = "select * from Customer";
                SqlCommand cmd = new SqlCommand(loadQuery, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Customer cus = new Customer();
                    cus.cusFullName = reader["customer_name"].ToString();
                    cus.cusId = reader.GetGuid(reader.GetOrdinal("customer_id"));
                    customer.Add(cus);
                }
                lvCus.ItemsSource = customer;
                lvBillCus.ItemsSource = customer;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnAddCustomer_Click(object sender, RoutedEventArgs e)
        {
            string name = txtNameCus.Text;
            int type = 0;
            switch (cmbType.SelectedItem.ToString())
            {
                case "Vip":
                    type = 1;
                    break;
                case "Member":
                    type = 2;
                    break;
            }
            string dob = dpDoBCus.Text;
            string point = txtPointCus.Text;
            string email = txtEmailCus.Text;
            string phone = txtPhoneCus.Text;
            if (name == "")
            {
                MessageBox.Show("Customer's full name must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (dob == "")
            {
                MessageBox.Show("Customer's date of birth name must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string checkQuery = "select * from Customer";
                SqlCommand sqlCommand = new SqlCommand(checkQuery, conn);
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    if (sqlDataReader["phone_number"] == phone)
                    {
                        MessageBox.Show("Customer's phone number has been used!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                sqlDataReader.Close();
                string addQuery = "insert into Customer (customer_name, customer_type, phone_number, email, customer_image, customer_point, DoB) values (@name, @type, @phone, @email, @image, @point, @dob)";
                SqlCommand cmd = new SqlCommand(addQuery, conn);
                cmd.Parameters.Add("@name", name);
                cmd.Parameters.Add("@type", type);
                if (phone == "")
                {
                    cmd.Parameters.Add("@phone", DBNull.Value);
                }
                else
                {
                    if (phone.Length != 10)
                    {
                        MessageBox.Show("Phone number can not smaller or bigger than 10!", "Failed",
                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (!phone.All(char.IsDigit))
                    {
                        MessageBox.Show("Phone number cannot contain letters!", "Failed",
                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    cmd.Parameters.Add("@phone", phone);
                }
                if (point == "")
                {
                    cmd.Parameters.Add("@point", 0);
                }
                else
                {
                    try
                    {
                        int pointNum = Convert.ToInt32(point);
                        if (pointNum < 0)
                        {
                            MessageBox.Show("Point must bigger or equal 0", "Failed",
                                                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Point must be interger!", "Failed",
                                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    cmd.Parameters.Add("@point", point);
                }
                if (email == "")
                {
                    cmd.Parameters.Add("@email", DBNull.Value);
                }
                else
                {
                    if (!email.Contains("@") && !email.Contains("."))
                    {
                        MessageBox.Show("Email is wrong format!", "Failed",
                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    cmd.Parameters.Add("@email", email);
                }
                cmd.Parameters.Add("image", urlCus);
                cmd.Parameters.Add("@dob", dob);
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadCusList();
                    MessageBox.Show($"Add new customer successful!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnChangeImageCus_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn ảnh";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            if (ofd.ShowDialog() == true)
            {
                string imagePath = ofd.FileName;
                urlCus = imagePath;
                imgImageCus.Source = new BitmapImage(new Uri($"{imagePath}", UriKind.Absolute));
            }
            else
            {
                urlCus = "";
                imgImageCus.Source = null;
            }
        }

        private void lvCus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvCus.SelectedItems.Count == 0)
            {
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (lvCus.SelectedItem is Customer de)
                {
                    txtIdCus.Text = de.cusId.ToString();
                }
                conn.Open();
                string fillQuery = "select * from Customer where customer_id = @id";
                SqlCommand cmd = new SqlCommand(fillQuery, conn);
                cmd.Parameters.Add("@id", txtIdCus.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtNameCus.Text = reader["customer_name"].ToString();
                    switch (Convert.ToInt32(reader["customer_type"]))
                    {
                        case 1:
                            cmbType.SelectedIndex = 0;
                            break;
                        case 2:
                            cmbType.SelectedIndex = 1;
                            break;
                    }
                    dpDoBCus.Text = reader["DoB"].ToString();
                    txtPointCus.Text = reader["customer_point"].ToString();
                    txtEmailCus.Text = reader["email"].ToString();
                    txtPhoneCus.Text = reader["phone_number"].ToString();
                    if (reader["customer_image"].ToString() == "")
                    {
                        imgImageCus.Source = null;
                    }
                    else
                    {
                        if (!reader.IsDBNull(reader.GetOrdinal("customer_image")))
                        {
                            urlCus = reader["customer_image"].ToString();
                            imgImageCus.Source = new BitmapImage(new Uri($"{reader["customer_image"].ToString()}", UriKind.Absolute));
                        }
                        else
                        {
                            imgImageCus.Source = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnUpdateCus_Click(object sender, RoutedEventArgs e)
        {
            string name = txtNameCus.Text;
            int type = 0;
            switch (cmbType.SelectedItem.ToString())
            {
                case "Vip":
                    type = 1;
                    break;
                case "Member":
                    type = 2;
                    break;
            }
            string dob = dpDoBCus.Text;
            string point = txtPointCus.Text;
            string email = txtEmailCus.Text;
            string phone = txtPhoneCus.Text;
            if (txtIdCus.Text == "")
            {
                MessageBox.Show("Please choose a customer to update!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (name == "")
            {
                MessageBox.Show("Customer's full name must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (dob == "")
            {
                MessageBox.Show("Customer's date of birth name must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string checkQuery = "select * from Customer where phone_number = @phone and customer_id != @id";
                SqlCommand sqlCommand = new SqlCommand(checkQuery, conn);
                sqlCommand.Parameters.Add("@phone", phone);
                sqlCommand.Parameters.Add("@id", txtIdCus.Text);
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    if (sqlDataReader["phone_number"] == phone)
                    {
                        MessageBox.Show("Customer's phone number has been used!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                sqlDataReader.Close();
                string addQuery = "update Customer set customer_name = @name, customer_type = @type, phone_number = @phone, " +
                    "email = @email, customer_image = @image, customer_point = @point, DoB = @dob where customer_id = @id";
                SqlCommand cmd = new SqlCommand(addQuery, conn);
                cmd.Parameters.Add("@name", name);
                cmd.Parameters.Add("@type", type);
                if (phone == "")
                {
                    cmd.Parameters.Add("@phone", DBNull.Value);
                }
                else
                {
                    if (phone.Length != 10)
                    {
                        MessageBox.Show("Phone number can not smaller or bigger than 10!", "Failed",
                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (!phone.All(char.IsDigit))
                    {
                        MessageBox.Show("Phone number cannot contain letters!", "Failed",
                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    cmd.Parameters.Add("@phone", phone);
                }
                if (point == "")
                {
                    cmd.Parameters.Add("@point", 0);
                }
                else
                {
                    try
                    {
                        int pointNum = Convert.ToInt32(point);
                        if (pointNum < 0)
                        {
                            MessageBox.Show("Point must bigger or equal 0!", "Failed",
                                                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Point must be interger!", "Failed",
                                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    cmd.Parameters.Add("@point", point);
                }
                if (email == "")
                {
                    cmd.Parameters.Add("@email", DBNull.Value);
                }
                else
                {
                    if (!email.Contains("@") && !email.Contains("."))
                    {
                        MessageBox.Show("Email is wrong format!", "Failed",
                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    cmd.Parameters.Add("@email", email);
                }
                cmd.Parameters.Add("image", urlCus);
                cmd.Parameters.Add("@dob", dob);
                cmd.Parameters.Add("@id", txtIdCus.Text);
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadCusList();
                    MessageBox.Show($"Update customer successful!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnDeleteCus_Click(object sender, RoutedEventArgs e)
        {
            if (txtIdCus.Text == "")
            {
                MessageBox.Show("Please choose a customer to delete!", "Failed",
                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var confirm = MessageBox.Show($"Are you sure that you wanna delete this customer?",
                    "Confirmation",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Question);
            if (confirm == MessageBoxResult.OK)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    string q1 = "update Bill set customer_id = null where customer_id = @id";
                    SqlCommand cmd1 = new SqlCommand(q1, conn);
                    cmd1.Parameters.AddWithValue("@id", txtIdCus.Text);
                    cmd1.ExecuteNonQuery();

                    string deleteQuery = "delete Customer where customer_id = @id";
                    SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                    cmd.Parameters.Add("@id", txtIdCus.Text);
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        loadCusList();
                        loadBill();
                        txtIdCus.Text = "";
                        MessageBox.Show($"Delete customer successful!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        private void btnSearchCus_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                switch (cmbSortCus.SelectedItem.ToString())
                {
                    case "ID":
                        if (txtSearchCus.Text == "")
                        {
                            MessageBox.Show("Customer's id must be filled to search tect box!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        string searchQueryID = "select * from Customer where CAST(customer_id as varchar(36)) like @id";
                        SqlCommand cmd = new SqlCommand(searchQueryID, conn);
                        cmd.Parameters.Add("@id", "%" + txtSearchCus.Text + "%");
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<Customer> list = new List<Customer>();
                        while (reader.Read())
                        {
                            Customer cus = new Customer();
                            cus.cusFullName = reader["customer_name"].ToString();
                            cus.cusId = reader.GetGuid(reader.GetOrdinal("customer_id"));
                            list.Add(cus);
                        }
                        lvCus.ItemsSource = list;
                        break;
                    case "Full name":
                        if (txtSearchCus.Text == "")
                        {
                            MessageBox.Show("Customer's full name must be filled to search tect box!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        string searchQueryName = "select * from Customer where customer_name like @name";
                        SqlCommand cmdName = new SqlCommand(searchQueryName, conn);
                        cmdName.Parameters.Add("@name", "%" + txtSearchCus.Text + "%");
                        SqlDataReader readerName = cmdName.ExecuteReader();
                        List<Customer> listName = new List<Customer>();
                        while (readerName.Read())
                        {
                            Customer cus = new Customer();
                            cus.cusFullName = readerName["customer_name"].ToString();
                            cus.cusId = readerName.GetGuid(readerName.GetOrdinal("customer_id"));
                            listName.Add(cus);
                        }
                        lvCus.ItemsSource = listName;
                        break;
                    case "Type":
                        switch (cmbType.SelectedIndex)
                        {
                            case 0:
                                string Type1Query = "select * from Customer where customer_type = 1";
                                SqlCommand cmdType1 = new SqlCommand(Type1Query, conn);
                                SqlDataReader reder1 = cmdType1.ExecuteReader();
                                List<Customer> type1 = new List<Customer>();
                                while (reder1.Read())
                                {
                                    Customer cusType1 = new Customer();
                                    cusType1.cusFullName = reder1["customer_name"].ToString();
                                    cusType1.cusId = reder1.GetGuid(reder1.GetOrdinal("customer_id"));
                                    type1.Add(cusType1);
                                }
                                lvCus.ItemsSource = type1;
                                break;
                            case 1:
                                string Type2Query = "select * from Customer where customer_type = 2";
                                SqlCommand cmdType2 = new SqlCommand(Type2Query, conn);
                                SqlDataReader reder2 = cmdType2.ExecuteReader();
                                List<Customer> type2 = new List<Customer>();
                                while (reder2.Read())
                                {
                                    Customer cusType2 = new Customer();
                                    cusType2.cusFullName = reder2["customer_name"].ToString();
                                    cusType2.cusId = reder2.GetGuid(reder2.GetOrdinal("customer_id"));
                                    type2.Add(cusType2);
                                }
                                lvCus.ItemsSource = type2;
                                break;
                        }
                        break;
                }

            }
            catch (Exception ex)
            {
                throw;
            }

        }

        private void btnClearCus_Click(object sender, RoutedEventArgs e)
        {
            txtIdCus.Text = "";
            txtNameCus.Text = "";
            cmbType.SelectedIndex = 0;
            dpDoBCus.Text = "";
            txtPointCus.Text = "";
            txtPhoneCus.Text = "";
            imgImageCus.Source = null;
            txtSearchCus.Text = "";
            cmbSortCus.SelectedIndex = 0;
            txtEmailCus.Text = "";
            loadCusList();
        }

        //Product

        string proUrl = "";
        private void showCategoryCmb()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string getCateQuery = "select * from Category";
                SqlCommand cmd = new SqlCommand(getCateQuery, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                List<Category> categories = new List<Category>();
                while (reader.Read())
                {
                    Category cata = new Category();
                    cata.categoryName = reader["category_name"].ToString();
                    cata.categoryID = reader.GetGuid(reader.GetOrdinal("category_id"));
                    categories.Add(cata);
                }
                categories.Insert(0, new Category { categoryName = "None category" });
                cmbCategoryPro.ItemsSource = categories;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private Guid returnID(string name)
        {
            Guid id = Guid.Empty;
            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();
                string getQuery = "select category_id from Category where category_name = @name";
                SqlCommand cmd = new SqlCommand(getQuery, connection);
                cmd.Parameters.Add("@name", name);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    id = reader.GetGuid(reader.GetOrdinal("category_id"));
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw;
            }
            return id;
        }

        private string returnName(Guid id)
        {
            string name = "";
            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();
                string getQuery = "select category_name from Category where category_id = @id";
                SqlCommand cmd = new SqlCommand(getQuery, connection);
                cmd.Parameters.Add("@id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    name = reader["category_name"].ToString();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return name;
        }
        private void btnAddPro_Click(object sender, RoutedEventArgs e)
        {
            string name = txtNamePro.Text;
            string price = txtPricePro.Text;
            string quantity = txtQuantityPro.Text;
            string point = txtPointPro.Text;
            string category = cmbCategoryPro.SelectedItem.ToString();
            int status = 0;
            switch (cmbStatusPro.SelectedItem.ToString())
            {
                case "On stock":
                    status = 1;
                    break;
                case "Out of stock":
                    status = 2;
                    break;
                case "Not available":
                    status = 0;
                    break;
            }
            TextRange rich = new TextRange(rtxtDescription.Document.ContentStart, rtxtDescription.Document.ContentEnd);
            string description = rich.Text;
            if (name == "")
            {
                MessageBox.Show("Product's name must be filled!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (price == "")
            {
                MessageBox.Show("Product's name must be filled!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (quantity == "")
            {
                MessageBox.Show("Product's quantity must be filled!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                int price1 = Convert.ToInt32(txtPricePro.Text);
                if (price1 <= 0)
                {
                    MessageBox.Show("Product's price must bigger than 0!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            catch
            {
                MessageBox.Show("Product's price must be interger!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                int quantity1 = Convert.ToInt32(quantity);
                if (quantity1 < 0)
                {
                    MessageBox.Show("Product's quantity must bigger or equal 0!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Product's quantity must be interger!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                int point1 = Convert.ToInt32(txtPointPro.Text);
                if (point1 < 0)
                {
                    MessageBox.Show("Product's point must bigger or equal 0!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Product's point must be interger!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string addQuery = "insert into StoreProduct (category_id, product_name, product_status, price, product_description, quantity, product_image, point) values (@id, @name, @status, @price, @des, @quantity, @image, @point)";
                SqlCommand cmd = new SqlCommand(addQuery, conn);
                if(cmbCategoryPro.SelectedIndex == 0)
                {
                    cmd.Parameters.Add("@id", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.Add("@id", returnID(cmbCategoryPro.Text));
                }
                    cmd.Parameters.Add("@name", name);
                cmd.Parameters.Add("@status", status);
                cmd.Parameters.Add("@price", Convert.ToInt32(price));
                if (description == "")
                {
                    cmd.Parameters.Add("@des", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.Add("@des", description);
                }
                cmd.Parameters.Add("@quantity", quantity);
                if (proUrl == "")
                {
                    cmd.Parameters.Add("@image", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.Add("@image", proUrl);
                }
                cmd.Parameters.Add("@point", point);
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    {
                        loadProduct();
                        MessageBox.Show($"Add new product successfully!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }


        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn ảnh";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            if (ofd.ShowDialog() == true)
            {
                string imagePath = ofd.FileName;
                proUrl = imagePath;
                imgImagePro.Source = new BitmapImage(new Uri($"{imagePath}", UriKind.Absolute));
            }
            else
            {
                proUrl = "";
                imgImagePro.Source = null;
            }
        }

        private void cmbCategoryPro_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void cmbStatusPro_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (cmbStatusPro.SelectedItem.ToString())
            {
                case "Out of stock":
                    txtQuantityPro.Text = "0";
                    txtQuantityPro.IsEnabled = false;
                    break;
                case "On stock":
                case "Not available":
                    txtQuantityPro.Text = "";
                    txtQuantityPro.IsEnabled = true;
                    break;
            }
        }

        private void txtQuantityPro_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (txtQuantityPro.Text == "0" && cmbStatusPro.SelectedItem != "Out of stock")
            {
                txtQuantityPro.Text = "";
                MessageBox.Show("Product's quantity must be out of stock to equal to 0!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }

        private void loadProduct()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string showQuery = "select * from StoreProduct";
                SqlCommand cmd = new SqlCommand(showQuery, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                List<Product> products = new List<Product>();
                while (reader.Read())
                {
                    Product pro = new Product();
                    pro.productName = reader["product_name"].ToString();
                    pro.productId = reader.GetGuid(reader.GetOrdinal("product_id"));
                    products.Add(pro);
                }
                lvPro.ItemsSource = products;
                lvCusDetail.ItemsSource = products; 
                lvProIm.ItemsSource = products;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void lvPro_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvPro.SelectedItems.Count == 0)
            {
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                if (lvPro.SelectedItem is Product de)
                {
                    txtIdPro.Text = de.productId.ToString();
                }
                string fillQuery = "select * from StoreProduct where product_id = @id";
                SqlCommand cmd = new SqlCommand(fillQuery, conn);
                cmd.Parameters.Add("@id", txtIdPro.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtNamePro.Text = reader["product_name"].ToString();
                    txtPricePro.Text = Convert.ToInt32(reader["price"]) + "";
                    txtQuantityPro.Text = reader["quantity"].ToString();
                    txtPointPro.Text = reader["point"].ToString();
                    if(reader.IsDBNull(reader.GetOrdinal("category_id")))
                    {
                        cmbCategoryPro.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbCategoryPro.Text = returnName(reader.GetGuid(reader.GetOrdinal("category_id")));
                    }
                    switch (reader["product_status"])
                    {
                        case 1:
                            cmbStatusPro.SelectedIndex = 0;
                            break;
                        case 2:
                            cmbStatusPro.SelectedIndex = 1;
                            break;
                        case 0:
                            cmbStatusPro.SelectedIndex = 2;
                            break;
                    }
                    TextRange text = new TextRange(rtxtDescription.Document.ContentStart, rtxtDescription.Document.ContentEnd);
                    text.Text = reader["product_description"].ToString();
                    if (reader["product_image"].ToString() == "")
                    {
                        imgImagePro.Source = null;
                    }
                    else
                    {
                        if (!reader.IsDBNull(reader.GetOrdinal("product_image")))
                        {
                            proUrl = reader["product_image"].ToString();
                            imgImagePro.Source = new BitmapImage(new Uri($"{reader["product_image"].ToString()}", UriKind.Absolute));
                        }
                        else
                        {
                            imgImagePro.Source = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            string name = txtNamePro.Text;
            string price = txtPricePro.Text;
            string quantity = txtQuantityPro.Text;
            string point = txtPointPro.Text;
            string category = cmbCategoryPro.SelectedItem.ToString();
            int status = 0;
            switch (cmbStatusPro.SelectedItem.ToString())
            {
                case "On stock":
                    status = 1;
                    break;
                case "Out of stock":
                    status = 2;
                    break;
                case "Not available":
                    status = 0;
                    break;
            }
            TextRange rich = new TextRange(rtxtDescription.Document.ContentStart, rtxtDescription.Document.ContentEnd);
            string description = rich.Text;
            if (txtIdPro.Text == "")
            {
                MessageBox.Show("Please choose a product to update!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (name == "")
            {
                MessageBox.Show("Product's name must be filled!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (price == "")
            {
                MessageBox.Show("Product's name must be filled!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (quantity == "")
            {
                MessageBox.Show("Product's quantity must be filled!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                int price1 = Convert.ToInt32(txtPricePro.Text);
                if (price1 <= 0)
                {
                    MessageBox.Show("Product's price must bigger than 0!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            catch
            {
                MessageBox.Show("Product's price must be interger!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                int quantity1 = Convert.ToInt32(quantity);
                if (quantity1 < 0)
                {
                    MessageBox.Show("Product's quantity must bigger or equal 0!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Product's quantity must be interger!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                int point1 = Convert.ToInt32(txtPointPro.Text);
                if (point1 < 0)
                {
                    MessageBox.Show("Product's point must bigger or equal 0!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Product's point must be interger!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string addQuery = "update StoreProduct set category_id = @category, product_name = @name, product_status = @status, price = @price, product_description = @des, quantity = @quantity, product_image = @image, point = @point where product_id = @id";
                SqlCommand cmd = new SqlCommand(addQuery, conn);
                if (cmbCategoryPro.SelectedIndex == 0)
                {
                    cmd.Parameters.Add("@id", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.Add("@id", returnID(cmbCategoryPro.Text));
                }
                cmd.Parameters.Add("@name", name);
                cmd.Parameters.Add("@status", status);
                double priceTemp = Convert.ToDouble(price);
                int price1 = (int)priceTemp;
                cmd.Parameters.Add("@price", Convert.ToInt32(price1));
                if (description == "")
                {
                    cmd.Parameters.Add("@des", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.Add("@des", description);
                }
                cmd.Parameters.Add("@quantity", quantity);
                if (proUrl == "")
                {
                    cmd.Parameters.Add("@image", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.Add("@image", proUrl);
                }
                cmd.Parameters.Add("@point", point);
                cmd.Parameters.Add("@id", txtIdPro.Text);
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    {
                        loadProduct();
                        MessageBox.Show($"Update product successfully!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnDeletePro_Click(object sender, RoutedEventArgs e)
        {
            if (txtIdPro.Text == "")
            {
                MessageBox.Show("Please choose a product to delete!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var confirm = MessageBox.Show($"Are you sure that you wanna delete this product?",
                    "Confirmation",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Question);
            if (confirm == MessageBoxResult.OK)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    string deleteConstraint = "update Billdetail set product_id = null where product_id = @id";
                    SqlCommand cmdd = new SqlCommand(deleteConstraint, conn);
                    cmdd.Parameters.AddWithValue("@id", txtIdPro.Text);
                    cmdd.ExecuteNonQuery();

                    string deleteConstraint2 = "update ImportDetail set product_id = null where product_id = @id";
                    SqlCommand cmdd2 = new SqlCommand(deleteConstraint2, conn);
                    cmdd2.Parameters.AddWithValue("@id", txtIdPro.Text);
                    cmdd2.ExecuteNonQuery();

                    string deleteQuery = "delete StoreProduct where product_id = @id";
                    SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                    cmd.Parameters.Add("@id", txtIdPro.Text);
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        txtIdPro.Text = "";
                        loadProduct();
                        MessageBox.Show($"Delete product successfully!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        private void btnSearchPro_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                switch (cmbSortPro.SelectedItem.ToString())
                {
                    case "ID":
                        if (txtSearchPro.Text == "")
                        {
                            MessageBox.Show("Product's id must be filled to search text box!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        string idQuery = "select * from StoreProduct where CAST(product_id as varchar(36)) like LOWER(@id)";
                        SqlCommand cmd = new SqlCommand(idQuery, conn);
                        cmd.Parameters.Add("@id", "%" + txtSearchPro.Text.Trim().ToLower() + "%");
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<Product> list = new List<Product>();
                        while (reader.Read())
                        {
                            Product product = new Product();
                            product.productName = reader["product_name"].ToString();
                            product.productId = reader.GetGuid(reader.GetOrdinal("product_id"));
                            list.Add(product);
                        }
                        lvPro.ItemsSource = list;
                        break;
                    case "Product's name":
                        if (txtSearchPro.Text == "")
                        {
                            MessageBox.Show("Product's name must be filled to search text box!", "Failed",
                                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        string nameQuery = "select * from StoreProduct where CAST(product_name as varchar(36)) like LOWER(@name)";
                        SqlCommand cmdName = new SqlCommand(nameQuery, conn);
                        cmdName.Parameters.Add("@name", "%" + txtSearchPro.Text.Trim().ToLower() + "%");
                        SqlDataReader readerName = cmdName.ExecuteReader();
                        List<Product> listName = new List<Product>();
                        while (readerName.Read())
                        {
                            Product product = new Product();
                            product.productName = readerName["product_name"].ToString();
                            product.productId = readerName.GetGuid(readerName.GetOrdinal("product_id"));
                            listName.Add(product);
                        }
                        lvPro.ItemsSource = listName;
                        break;
                    case "Price range":
                        if (txtMaxPro.Text == "")
                        {
                            MessageBox.Show("Max value must be filled to max text box!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        int max;
                        int min;

                        if (!int.TryParse(txtMaxPro.Text, out max))
                        {
                            MessageBox.Show("Max value must be integer!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        if (!int.TryParse(txtMinPro.Text, out min))
                        {
                            MessageBox.Show("Min value must be integer!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        if (max < 0)
                        {
                            MessageBox.Show("Max value must >= 0!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        if (min < 0)
                        {
                            MessageBox.Show("Min value must >= 0!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        if (max < min)
                        {
                            MessageBox.Show("Max value must bigger than min value!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        string priceQuery = "select * from StoreProduct where price <= @max and price >= @min";
                        SqlCommand priceCmd = new SqlCommand(priceQuery, conn);
                        priceCmd.Parameters.Add("@max", txtMaxPro.Text);
                        priceCmd.Parameters.Add("@min", txtMinPro.Text);
                        SqlDataReader priceReader = priceCmd.ExecuteReader();
                        List<Product> priceList = new List<Product>();
                        while (priceReader.Read())
                        {
                            Product product = new Product();
                            product.productName = priceReader["product_name"].ToString();
                            product.productId = priceReader.GetGuid(priceReader.GetOrdinal("product_id"));
                            priceList.Add(product);
                        }
                        lvPro.ItemsSource = priceList;
                        break;

                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void cmbSearchEmployee_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void cmbSortPro_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbSortPro.SelectedIndex == 2)
            {
                txtSearchPro.Visibility = Visibility.Collapsed;

                txtMinPro.Visibility = Visibility.Visible;
                txtMaxPro.Visibility = Visibility.Visible;
                lblMinPro.Visibility = Visibility.Visible;
                lblMaxPro.Visibility = Visibility.Visible;
            }
            else
            {
                txtSearchPro.Visibility = Visibility.Visible;

                txtMinPro.Visibility = Visibility.Collapsed;
                txtMaxPro.Visibility = Visibility.Collapsed;
                lblMinPro.Visibility = Visibility.Collapsed;
                lblMaxPro.Visibility = Visibility.Collapsed;
            }
        }

        private void btnClearProduct_Click(object sender, RoutedEventArgs e)
        {
            txtIdPro.Text = "";
            txtNamePro.Text = "";
            txtPricePro.Text = "";
            txtQuantityPro.Text = "";
            txtPointPro.Text = "";
            cmbCategoryPro.SelectedIndex = 0;
            cmbStatusPro.SelectedIndex = 0;
            TextRange text = new TextRange(rtxtDescription.Document.ContentStart, rtxtDescription.Document.ContentEnd);
            text.Text = "";
            imgImagePro.Source = null;
            proUrl = "";
            loadProduct();
            cmbSortPro.SelectedIndex = 0;
            txtSearchPro.Text = "";
            txtMaxPro.Text = "";
            txtMinPro.Text = "";
        }

        //Bill
        private void loadBill()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string getQuery = "select * from Bill";
                SqlCommand cmd = new SqlCommand(getQuery, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                List<Bill> list = new List<Bill>();
                while (reader.Read())
                {
                    Bill bill = new Bill();
                    bill.totalPrice = Convert.ToInt32(reader["total_price"]);
                    bill.billId = reader.GetGuid(reader.GetOrdinal("bill_id"));
                    bill.date = reader.GetDateTime(reader.GetOrdinal("bill_date"));
                    list.Add(bill);
                }
                lvBill.ItemsSource = list;
                lvBillBillDetail.ItemsSource = list;
                lvSellBill.ItemsSource = list;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void loadHistory()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string getQuery = "select * from SellingHistory";
                SqlCommand cmd = new SqlCommand(getQuery, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                List<sellingHistory> list = new List<sellingHistory>();
                while (reader.Read())
                {
                    sellingHistory sellingHistory = new sellingHistory();
                    if (!reader.IsDBNull(reader.GetOrdinal("sell_id")))
                    {
                        sellingHistory.sellId = reader.GetGuid(reader.GetOrdinal("sell_id"));
                    }
                    else
                    {
                        sellingHistory.sellId = Guid.Empty;
                    }
                    if (!reader.IsDBNull(reader.GetOrdinal("bill_id")))
                    {
                        sellingHistory.sellBillId = reader.GetGuid(reader.GetOrdinal("bill_id"));
                    }
                    else
                    {
                        sellingHistory.sellBillId = Guid.Empty;
                    }
                    if (!reader.IsDBNull(reader.GetOrdinal("employee_id")))
                    {
                        sellingHistory.sellEmployeeId = reader.GetGuid(reader.GetOrdinal("employee_id"));
                    }
                    else
                    {
                        sellingHistory.sellEmployeeId = Guid.Empty;
                    }
                    list.Add(sellingHistory);
                }
                lvSellingHistory.ItemsSource = list;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            string idCus = txtBillCus.Text;
            int payType = 0;
            switch (cmbPaymentType.SelectedIndex)
            {
                case 0:
                    payType = 0;
                    break;
                case 1:
                    payType = 1;
                    break;
                case 2:
                    payType = 2;
                    break;
            }
            string date = dpBillDate.Text;
            if (idCus == "")
            {
                MessageBox.Show("Customer's id must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (date == "")
            {
                MessageBox.Show("Created date of bill must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            SqlConnection sqlConn = new SqlConnection(connectionString);
            try
            {
                sqlConn.Open();
                string checkId = "select * from Customer where CAST(customer_id as varchar(36)) like @id";
                SqlCommand idCmd = new SqlCommand(checkId, sqlConn);
                idCmd.Parameters.Add("@id", "%" + idCus + "%");
                SqlDataReader read = idCmd.ExecuteReader();
                Guid idCustom = Guid.Empty;
                int count = 0;
                while (read.Read())
                {
                    count++;
                    idCustom = read.GetGuid(read.GetOrdinal("customer_id"));
                }

                if (count == 0)
                {
                    MessageBox.Show("Customer's id does not exist!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (count > 1)
                {
                    MessageBox.Show("There are multiple IDs matched, type more detail!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                read.Close();
                string addQuery = "insert into Bill (customer_id, total_price, payment_type, total_point, bill_date) OUTPUT INSERTED.bill_id values (@id, @price, @pay, @point, @date)";
                SqlCommand addCmd = new SqlCommand(addQuery, sqlConn);
                addCmd.Parameters.Add("@id", idCustom);
                addCmd.Parameters.AddWithValue("@price", 0);
                addCmd.Parameters.Add("@pay", payType);
                addCmd.Parameters.AddWithValue("@point", 0);
                addCmd.Parameters.Add("@date", date);
                Guid newId = (Guid)addCmd.ExecuteScalar();
                loadBill();
                MessageBox.Show($"Add new bill successfully!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                string historyQuery = "insert into SellingHistory (employee_id, bill_id, total_benefit) values (@em, @bil, @benefit)";
                SqlCommand cmd = new SqlCommand(historyQuery, sqlConn);
                cmd.Parameters.Add("@em", id);
                cmd.Parameters.Add("@bil", newId);
                cmd.Parameters.AddWithValue("@benefit", 0);
                int historyRow = cmd.ExecuteNonQuery();
                if (historyRow > 0)
                {
                    loadHistory();
                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        private void lvBillCus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvBillCus.SelectedItems.Count == 0)
            {
                return;
            }
            if (lvBillCus.SelectedItem is Customer de)
            {
                txtBillCus.Text = de.cusId.ToString();
            }
        }

        private void txtBillCus_SelectionChanged(object sender, RoutedEventArgs e)
        {

        }

        private void lvBill_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvBill.SelectedItems.Count == 0)
            {
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (lvBill.SelectedItem is Bill de)
                {
                    txtIdBill.Text = de.billId.ToString();
                }
                conn.Open();
                string fillQuery = @"
                    select b.customer_id, c.customer_name, b.total_price, b.total_point, b.payment_type, b.bill_date
                    from Bill b
                    inner join Customer c on b.customer_id = c.customer_id
                    where bill_id = @id";
                SqlCommand cmd = new SqlCommand(fillQuery, conn);
                cmd.Parameters.AddWithValue("@id", txtIdBill.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtBillCus.Text = reader["customer_id"].ToString();
                    txtBillCusName.Text = reader["customer_name"].ToString();
                    txtTotalPriceBill.Text = reader["total_price"].ToString();
                    txtTotalPointBill.Text = reader["total_point"].ToString();
                    switch (reader["payment_type"])
                    {
                        case 1:
                            cmbPaymentType.SelectedIndex = 1;
                            break;
                        case 2:
                            cmbPaymentType.SelectedIndex = 2;
                            break;
                        case 0:
                            cmbPaymentType.SelectedIndex = 0;
                            break;
                    }
                    dpBillDate.Text = reader["bill_date"].ToString();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            string idCus = txtBillCus.Text;
            int payType = 0;
            switch (cmbPaymentType.SelectedIndex)
            {
                case 0:
                    payType = 0;
                    break;
                case 1:
                    payType = 1;
                    break;
                case 2:
                    payType = 2;
                    break;
            }
            string date = dpBillDate.Text;
            if (txtIdBill.Text == "")
            {
                MessageBox.Show("Please choose a bill to update!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (idCus == "")
            {
                MessageBox.Show("Customer's id must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (date == "")
            {
                MessageBox.Show("Created date of bill must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            SqlConnection sqlConn = new SqlConnection(connectionString);
            try
            {
                sqlConn.Open();
                string checkId = "select * from Customer where customer_id like @id";
                SqlCommand idCmd = new SqlCommand(checkId, sqlConn);
                idCmd.Parameters.Add("@id", "%" + idCus + "%");
                SqlDataReader read = idCmd.ExecuteReader();
                Guid idCustom = Guid.Empty;
                if (read.Read())
                {
                    idCustom = read.GetGuid(read.GetOrdinal("customer_id"));
                }
                else if (!read.Read())
                {
                    MessageBox.Show("Customer's id does not exist!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                read.Close();
                string addQuery = "update Bill set customer_id = @id, payment_type = @pay, bill_date = @date where bill_id = @bill";
                SqlCommand addCmd = new SqlCommand(addQuery, sqlConn);
                addCmd.Parameters.Add("@id", idCustom);
                addCmd.Parameters.Add("@pay", payType);
                addCmd.Parameters.Add("@date", date);
                addCmd.Parameters.AddWithValue("@bill", txtIdBill.Text);
                int row = addCmd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadBill();
                    MessageBox.Show($"Update bill successfully!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnDeleteBill_Click(object sender, RoutedEventArgs e)
        {
            if (txtIdBill.Text == "")
            {
                MessageBox.Show("Please choose a bill to delete!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;

            }
            var confirm = MessageBox.Show($"Are you sure that you wanna delete this bill?",
                    "Confirmation",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Question);
            if (confirm == MessageBoxResult.OK)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    string q1 = "update BillDetail set bill_id = null where bill_id = @id";
                    SqlCommand cmd1 = new SqlCommand(q1, conn);
                    cmd1.Parameters.AddWithValue("@id", txtIdBill.Text);
                    cmd1.ExecuteNonQuery();

                    string q2 = "update SellingHistory set bill_id = null where bill_id = @id";
                    SqlCommand cmd2 = new SqlCommand(q2, conn);
                    cmd2.Parameters.AddWithValue("@id", txtIdBill.Text);
                    cmd2.ExecuteNonQuery();

                    string deleteQuery = "delete Bill where bill_id = @id";
                    SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                    cmd.Parameters.AddWithValue("@id", txtIdBill.Text);
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        loadBill();
                        loadHistory();
                        MessageBox.Show($"Delete bill successfully!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
                conn.Close();
            }
        }

        private void btnSearchBill_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();
                switch (cmbSortBill.SelectedIndex)
                {
                    case 0:
                        if(txtSearchBill.Text == "")
                        {
                            MessageBox.Show("Bill's id must be filled to search text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        string getIdQuery = "Select * from Bill where CAST(bill_id as varchar(36)) like @id";
                        SqlCommand cmd = new SqlCommand(getIdQuery, connection);
                        cmd.Parameters.AddWithValue("@id", "%"+txtSearchBill.Text+"%");
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<Bill> list = new List<Bill>();
                        while (reader.Read())
                        {
                            Bill bill = new Bill();
                            bill.billId = reader.GetGuid(reader.GetOrdinal("bill_id"));
                            bill.totalPrice = Convert.ToInt32(reader["total_price"]);
                            bill.date = Convert.ToDateTime(reader["bill_date"]);
                            list.Add(bill);
                        }
                        lvBill.ItemsSource = list;
                        break;
                    case 1:
                        if(txtMaxBill.Text == "")
                        {
                            MessageBox.Show("Max value must be filled to max value text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (txtMinBill.Text == "")
                        {
                            MessageBox.Show("Min value must be filled to min value text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if(Convert.ToInt32(txtMaxBill.Text) < Convert.ToInt32(txtMinBill.Text))
                        {
                            MessageBox.Show("Max value must be bigger than min value!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        string rangeQuery = "select * from Bill where total_price <= @max and total_price >= @min";
                        SqlCommand cmd2 = new SqlCommand(rangeQuery,connection);
                        cmd2.Parameters.AddWithValue("@max", txtMaxBill.Text);
                        cmd2.Parameters.AddWithValue("@min", txtMinBill.Text);
                        SqlDataReader re = cmd2.ExecuteReader();
                        List<Bill> li = new List<Bill>();
                        while (re.Read())
                        {
                            Bill bill = new Bill();
                            bill.billId = re.GetGuid(re.GetOrdinal("bill_id"));
                            bill.totalPrice = Convert.ToInt32(re["total_price"]);
                            bill.date = Convert.ToDateTime(re["bill_date"]);
                            li.Add(bill);
                        }
                        lvBill.ItemsSource = li;
                        break;
                    case 2:
                        int payType = 0;
                        switch (cmbPaymentType.SelectedIndex)
                        {
                            case 0:
                                payType = 0;
                                break;
                            case 1:
                                payType = 1;
                                break;
                            case 2:
                                payType = 2;
                                break;
                        }
                        string getTypeQuery = "Select * from Bill where payment_type = @type";
                        SqlCommand cmd1 = new SqlCommand(getTypeQuery, connection);
                        cmd1.Parameters.AddWithValue("@type", payType);
                        SqlDataReader reader1 = cmd1.ExecuteReader();
                        List<Bill> list1 = new List<Bill>();
                        while (reader1.Read())
                        {
                            Bill bill = new Bill();
                            bill.billId = reader1.GetGuid(reader1.GetOrdinal("bill_id"));
                            bill.totalPrice = Convert.ToInt32(reader1["total_price"]);
                            bill.date = Convert.ToDateTime(reader1["bill_date"]);
                            list1.Add(bill);
                        }
                        lvBill.ItemsSource = list1;
                        break;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void cmbSortBill_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(cmbSortBill.SelectedIndex == 1)
            {
                txtSearchBill.IsEnabled = false;
                txtMaxBill.Visibility = Visibility.Visible;
                txtMinBill.Visibility = Visibility.Visible;
                lblMaxBill.Visibility = Visibility.Visible;
                lblMinBill.Visibility = Visibility.Visible;
            }
            else
            {
                txtSearchBill.IsEnabled = true;
                txtMaxBill.Visibility = Visibility.Collapsed;
                txtMinBill.Visibility = Visibility.Collapsed;
                lblMaxBill.Visibility = Visibility.Collapsed;
                lblMinBill.Visibility = Visibility.Collapsed;
            }
        }

        private void txtMaxBill_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if(txtMaxBill.Text != "")
            {
                try
                {
                    int max = Convert.ToInt32(txtMaxBill.Text);

                    if(Convert.ToInt32(txtMaxBill.Text) < 0)
                    {
                        txtMaxBill.Text = "";
                    }
                }
                catch (Exception ex)
                {
                    txtMaxBill.Text = "";
                }
            }
        }

        private void txtMinBill_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (txtMinBill.Text != "")
            {
                try
                {
                    int min = Convert.ToInt32(txtMinBill.Text);

                    if (Convert.ToInt32(txtMinBill.Text) < 0)
                    {
                        txtMinBill.Text = "";
                    }
                }
                catch (Exception ex)
                {
                    txtMinBill.Text = "";
                }
            }
        }

        //Distribute
        private void btnDisAdd_Click(object sender, RoutedEventArgs e)
        {
            string name = txtDisName.Text;
            string address = txtDisAddress.Text;
            int status = 0;
            switch (cmbDisStatus.SelectedIndex)
            {
                case 0:
                    status = 1;
                    break;
                case 1:
                    status = 0;
                    break;

            }
            string date = dpDisRe.Text;
            if(name == "")
            {
                MessageBox.Show("Distributor's name must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (address == "")
            {
                MessageBox.Show("Distributor's address must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (date == "")
            {
                MessageBox.Show("Distributor's release time must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string addQuery = "insert into Distributor (distributor_name, distributor_address, distributor_status, release_time) " +
                    "values (@name, @add, @status, @re)";
                SqlCommand cmd = new SqlCommand(addQuery, conn);
                cmd.Parameters.AddWithValue("@name",name);
                cmd.Parameters.AddWithValue("@add", address);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@re", date);
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadDistributor();
                    MessageBox.Show($"Add new distributor successfully!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void loadDistributor()
        {
            SqlConnection con = new SqlConnection(connectionString);
            try
            {
                con.Open();
                string loadQuery = "select * from Distributor";
                SqlCommand cmd= new SqlCommand(loadQuery, con);
                SqlDataReader reader = cmd.ExecuteReader();
                List<Distributor> list = new List<Distributor>();
                while (reader.Read())
                {
                    Distributor distributor = new Distributor();
                    distributor.disId = reader.GetGuid(reader.GetOrdinal("distributor_id"));
                    distributor.disName = reader["distributor_name"].ToString();
                    switch (Convert.ToInt32(reader["distributor_status"]))
                    {
                        case 1:
                            distributor.disStatus = "Available";
                            break;
                        case 0:
                            distributor.disStatus = "Not available";
                            break;
                    }
                    list.Add(distributor);
                }
                lvDis.ItemsSource = list;
                lvDisIm1.ItemsSource = list;
                con.Close();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void lvDis_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvDis.SelectedItems.Count == 0)
            {
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                if (lvDis.SelectedItem is Distributor distributor)
                {
                    txtDisId.Text = distributor.disId.ToString();
                }
                string detQuery = "select * from Distributor where distributor_id = @id";
                SqlCommand cmd = new SqlCommand(detQuery, conn);
                cmd.Parameters.AddWithValue("@id", txtDisId.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtDisName.Text = reader["distributor_name"].ToString();
                    txtDisAddress.Text = reader["distributor_address"].ToString();
                    switch (Convert.ToInt32(reader["distributor_status"]))
                    {
                        case 0:
                            cmbDisStatus.SelectedIndex = 1;
                            break;
                        case 1:
                            cmbDisStatus.SelectedIndex = 0;
                            break;
                    }
                    dpDisRe.Text = reader["release_time"].ToString();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                throw;      
            }
        }

        private void btnUpdateDis_Click(object sender, RoutedEventArgs e)
        {
            string name = txtDisName.Text;
            string address = txtDisAddress.Text;
            int status = 0;
            switch (cmbDisStatus.SelectedIndex)
            {
                case 0:
                    status = 1;
                    break;
                case 1:
                    status = 0;
                    break;

            }
            string date = dpDisRe.Text;
            if(txtDisId.Text == null|| txtDisId.Text == string.Empty)
            {
                MessageBox.Show("Please choose a distributor to update!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (name == "")
            {
                MessageBox.Show("Distributor's name must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (address == "")
            {
                MessageBox.Show("Distributor's address must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (date == "")
            {
                MessageBox.Show("Distributor's release time must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string updateQuery = "update Distributor set distributor_name = @name, distributor_address = @add, distributor_status = @status, release_time = @re where distributor_id = @id";
                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@add", address);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@re", date);
                cmd.Parameters.AddWithValue("@id", txtDisId.Text);
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadDistributor();
                    MessageBox.Show($"Update distributor successfully!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnDeleteDis_Click(object sender, RoutedEventArgs e)
        {
            if (txtDisId.Text == null || txtDisId.Text == string.Empty)
            {
                MessageBox.Show("Please choose a distributor to delete!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var confirm = MessageBox.Show($"Are you sure that you wanna delete this distributor?",
                    "Confirmation",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Question);
            if (confirm == MessageBoxResult.OK)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    string deleteCons = "update Import set distributor_id = null where distributor_id = @id";
                    SqlCommand sqlCommand = new SqlCommand(deleteCons, conn);
                    sqlCommand.Parameters.AddWithValue("@id", txtDisId.Text);
                    int delete = sqlCommand.ExecuteNonQuery();
                        string deleteQuery = "delete Distributor where distributor_id = @id";
                        SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                        cmd.Parameters.AddWithValue("@id", txtDisId.Text);
                        int row = cmd.ExecuteNonQuery();
                        if (row > 0)
                        {
                            loadDistributor();
                            MessageBox.Show($"Delete distributor successfully!", "Success",
                                        MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    conn.Close();
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        private void btnSearchDis_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();
                switch (cmbSortDis.SelectedItem.ToString())
                {
                    case "ID":
                        if(txtSearchDis.Text == null||txtSearchDis.Text == string.Empty)
                        {
                            MessageBox.Show("Distributor's id must be filled to search text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtSearchDis.Focus();
                            return;
                        }
                        string searchQuery = "select * from distributor where distributor_id like @id";
                        SqlCommand cmd = new SqlCommand(searchQuery, connection);
                        cmd.Parameters.AddWithValue("@id","%" + txtSearchDis.Text + "%");
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<Distributor> list = new List<Distributor>();
                        while (reader.Read())
                        {
                            Distributor distributor = new Distributor();
                            distributor.disId = reader.GetGuid(reader.GetOrdinal("distributor_id"));
                            distributor.disName = reader["distributor_name"].ToString();
                            distributor.disStatus = "Available";
                            switch (Convert.ToInt32(reader["distributor_status"]))
                            {
                                case 0:
                                    distributor.disStatus = "Not available";
                                    break;
                                case 1:
                                    distributor.disStatus = "Available";
                                    break;
                            }
                            list.Add(distributor);
                        }
                        lvDis.ItemsSource = list;
                        reader.Close();
                        break;
                    case "Full name":
                        if (txtSearchDis.Text == null || txtSearchDis.Text == string.Empty)
                        {
                            MessageBox.Show("Distributor's full name must be filled to search text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtSearchDis.Focus();
                            return;
                        }
                        string searchQuery2 = "select * from distributor where distributor_name like @name";
                        SqlCommand cmd2 = new SqlCommand(searchQuery2, connection);
                        cmd2.Parameters.AddWithValue("@name", "%" + txtSearchDis.Text + "%");
                        SqlDataReader reader2 = cmd2.ExecuteReader();
                        List<Distributor> list2 = new List<Distributor>();
                        while (reader2.Read())
                        {
                            Distributor distributor = new Distributor();
                            distributor.disId = reader2.GetGuid(reader2.GetOrdinal("distributor_id"));
                            distributor.disName = reader2["distributor_name"].ToString();
                            distributor.disStatus = "Available";
                            switch (Convert.ToInt32(reader2["distributor_status"]))
                            {
                                case 0:
                                    distributor.disStatus = "Not available";
                                    break;
                                case 1:
                                    distributor.disStatus = "Available";
                                    break;
                            }
                            list2.Add(distributor);
                        }
                        lvDis.ItemsSource = list2;
                        reader2.Close();
                        break;
                    case "Status":
                        string searchQuery3 = "select * from distributor where distributor_status = @status";
                        SqlCommand cmd3 = new SqlCommand(searchQuery3, connection);
                        int status = 0;
                        switch (cmbDisStatus.SelectedIndex)
                        {
                            case 0:
                                status = 1;
                                break;
                            case 1:
                                status = 0;
                                break;
                        }
                        cmd3.Parameters.AddWithValue("@status", status);
                        SqlDataReader reader3 = cmd3.ExecuteReader();
                        List<Distributor> list3 = new List<Distributor>();
                        while (reader3.Read())
                        {
                            Distributor distributor = new Distributor();
                            distributor.disId = reader3.GetGuid(reader3.GetOrdinal("distributor_id"));
                            distributor.disName = reader3["distributor_name"].ToString();
                            distributor.disStatus = "Available";
                            switch (Convert.ToInt32(reader3["distributor_status"]))
                            {
                                case 0:
                                    distributor.disStatus = "Not available";
                                    break;
                                case 1:
                                    distributor.disStatus = "Available";
                                    break;
                            }
                            list3.Add(distributor);
                        }
                        lvDis.ItemsSource = list3;
                        reader3.Close();
                        break;
                }
            }
            catch (Exception ex)
            {
                throw;

            }
        }

        //Bill detail
        private void lvCusDetail_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(lvCusDetail.SelectedItems.Count == 0)
            {
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                if (lvCusDetail.SelectedItem is Product pro)
                {
                    txtProductDetailId.Text = pro.productId.ToString();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void lvBillBillDetail_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvBillBillDetail.SelectedItems.Count == 0)
            {
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                if (lvBillBillDetail.SelectedItem is Bill bill)
                {
                    txtBillDetailBillId.Text = bill.billId.ToString();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void loadBillDetail()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string getQuery = "select * from BillDetail";
                SqlCommand cmd = new SqlCommand(getQuery, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                List<BillDetail> list = new List<BillDetail>();
                while (reader.Read())
                {
                    BillDetail billDetail = new BillDetail();
                    billDetail.totalPriceDetail = Convert.ToInt32(reader["total_price"]);
                    billDetail.billDetailId = reader.GetGuid(reader.GetOrdinal("bill_detail_id"));
                    billDetail.quantityDetail = Convert.ToInt32(reader["quantity"]);
                    list.Add(billDetail);
                }
                lvBilldetail.ItemsSource = list;
            }
            catch (SqlException ex)
            {
                throw;
            }
        }

        private void lvBilldetail_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvBilldetail.SelectedItems.Count == 0)
            {
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                if (lvBilldetail.SelectedItem is BillDetail bill)
                {
                    txtBilldetailId.Text = bill.billDetailId.ToString();
                }
                string loadQuery = "select * from BillDetail where bill_detail_id = @id";
                SqlCommand cmd = new SqlCommand(loadQuery, conn);
                cmd.Parameters.AddWithValue("@id", txtBilldetailId.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    if (!reader.IsDBNull(reader.GetOrdinal("product_id")))
                    {
                        txtProductDetailId.Text = reader.GetGuid(reader.GetOrdinal("product_id")).ToString();
                    }
                    else
                    {
                        txtProductDetailId.Text = Guid.Empty.ToString();
                    }
                    if (!reader.IsDBNull(reader.GetOrdinal("bill_id")))
                    {
                        txtBillDetailBillId.Text = txtBillDetailBillId.Text = reader.GetGuid(reader.GetOrdinal("bill_id")).ToString();
                    }
                    else
                    {
                        txtBillDetailBillId.Text = Guid.Empty.ToString();
                    }
                    txtBillDetailQuantity.Text = reader["quantity"].ToString();
                    txtBillDetailTotalPrice.Text = Convert.ToInt32(reader["total_price"])+"";
                    txtBillDetailTotalPoint.Text = reader["total_point"].ToString();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnAddBillDetail_Click(object sender, RoutedEventArgs e)
        {
            if(txtProductDetailId.Text == null|| txtProductDetailId.Text == string.Empty)
            {
                MessageBox.Show("Please select or type an ID of product into product's ID text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtProductDetailId.Focus();
                return;
            }
            if (txtBillDetailBillId.Text == null || txtBillDetailBillId.Text == string.Empty)
            {
                MessageBox.Show("Please select or type an ID of bill into bill's ID text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailBillId.Focus();
                return;
            }
            if(txtBillDetailQuantity.Text == null|| txtBillDetailQuantity.Text == string.Empty)
            {
                MessageBox.Show("Bill detail's quantity must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailQuantity.Focus();
                return;
            }
            if (txtBillDetailTotalPrice.Text == null || txtBillDetailTotalPrice.Text == string.Empty)
            {
                MessageBox.Show("Bill detail's price must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailTotalPrice.Focus();
                return;
            }
            if (txtBillDetailTotalPoint.Text == null || txtBillDetailTotalPoint.Text == string.Empty)
            {
                MessageBox.Show("Bill detail's point must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailTotalPoint.Focus();
                return;
            }
            try
            {
                int quantity = Convert.ToInt32(txtBillDetailQuantity.Text);
                if (quantity <= 0)
                {
                    MessageBox.Show("Bill detail's quantity must be bigger than 0!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtBillDetailQuantity.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bill detail's quantity must be interger!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailQuantity.Focus();
                return;
            }
            try
            {
                int price = Convert.ToInt32(txtBillDetailTotalPrice.Text);
                if (price <= 0)
                {
                    MessageBox.Show("Bill detail's price must be bigger than 0!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtBillDetailTotalPrice.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bill detail's price must be interger!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailTotalPrice.Focus();
                return;
            }
            try
            {
                int point = Convert.ToInt32(txtBillDetailTotalPoint.Text);
                if (point < 0)
                {
                    MessageBox.Show("Bill detail's point must be bigger or equal to 0!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtBillDetailTotalPoint.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bill detail's point must be interger!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailTotalPoint.Focus();
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string checkId1 = "select * from StoreProduct where CAST(product_id as varchar(36)) like @id";
                SqlCommand cmd1 = new SqlCommand(checkId1, conn);
                cmd1.Parameters.AddWithValue("@id", "%"+txtProductDetailId.Text+"%");
                SqlDataReader reader1 = cmd1.ExecuteReader();
                int count = 0;
                Guid idProduct = Guid.Empty;
                while (reader1.Read())
                {
                    count++;
                    idProduct = reader1.GetGuid(reader1.GetOrdinal("product_id"));
                }

                if (count == 0)
                {
                    MessageBox.Show("Product's id does not exist!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtProductDetailId.Focus();
                    return;
                }

                if (count > 1)
                {
                    MessageBox.Show("There are multiple IDs of product matched, type more detail!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtProductDetailId.Focus();
                    return;
                }
                reader1.Close();

                string checkId2 = "select * from Bill where CAST(bill_id as varchar(36)) like @id";
                SqlCommand cmd2 = new SqlCommand(checkId2, conn);
                cmd2.Parameters.AddWithValue("@id", "%" + txtBillDetailBillId.Text + "%");
                SqlDataReader reader2 = cmd2.ExecuteReader();
                int count2 = 0;
                Guid idBill = Guid.Empty;
                while (reader2.Read())
                {
                    count2++;
                    idBill = reader2.GetGuid(reader2.GetOrdinal("bill_id"));
                }

                if (count2 == 0)
                {
                    MessageBox.Show("Bill's id does not exist!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtBillDetailBillId.Focus();
                    return;
                }

                if (count2 > 1)
                {
                    MessageBox.Show("There are multiple IDs of bill matched, type more detail!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtBillDetailBillId.Focus();
                    return;
                }
                reader2.Close();

                string addQuery = "insert into BillDetail (bill_id, product_id, quantity, total_price, total_point) values (@bill, @product, @quantity, @price, @point)";
                SqlCommand cmdAdd = new SqlCommand(addQuery, conn);
                cmdAdd.Parameters.AddWithValue("@bill",idBill);
                cmdAdd.Parameters.AddWithValue("@product", idProduct);
                cmdAdd.Parameters.AddWithValue("@quantity", Convert.ToInt32(txtBillDetailQuantity.Text));
                cmdAdd.Parameters.AddWithValue("@price", Convert.ToInt32(txtBillDetailTotalPrice.Text));
                cmdAdd.Parameters.AddWithValue("@point", Convert.ToInt32(txtBillDetailTotalPoint.Text));
                int row = cmdAdd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadBillDetail();
                    MessageBox.Show($"Add new bill detail successfully!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                    string getPricePoint = "select total_price, total_point from Bill where bill_id = @id";
                    SqlCommand getCmd = new SqlCommand(getPricePoint, conn);
                    getCmd.Parameters.AddWithValue("@id", idBill);
                    SqlDataReader getReader = getCmd.ExecuteReader();
                    int totalPrice = 0;
                    int totalPoint = 0;
                    if (getReader.Read())
                    {
                        totalPrice = Convert.ToInt32(getReader["total_price"]) + Convert.ToInt32(txtBillDetailTotalPrice.Text);
                        totalPoint = Convert.ToInt32(getReader["total_point"]) + Convert.ToInt32(txtBillDetailTotalPoint.Text);
                    }
                    getReader.Close();

                    string updatePricePoint = "update Bill set total_price = @price, total_point = @point where bill_id = @id";
                    SqlCommand updateCmd = new SqlCommand(updatePricePoint, conn);
                    updateCmd.Parameters.AddWithValue("@price", totalPrice);
                    updateCmd.Parameters.AddWithValue("@point", totalPoint);
                    updateCmd.Parameters.AddWithValue("@id", idBill);
                    updateCmd.ExecuteNonQuery();
                    loadBill();

                    string updateSellingHistory = "update SellingHistory set total_benefit = @benefit where bill_id = @id";
                    SqlCommand sellCmd = new SqlCommand(updateSellingHistory, conn);
                    sellCmd.Parameters.AddWithValue("@benefit", totalPrice);
                    sellCmd.Parameters.AddWithValue("@id", idBill);
                    sellCmd.ExecuteNonQuery();
                    loadHistory();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            if (txtBilldetailId.Text == null || txtBilldetailId.Text == string.Empty)
            {
                MessageBox.Show("Please select a bill detail to update!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBilldetailId.Focus();
                return;
            }
            if (txtProductDetailId.Text == null || txtProductDetailId.Text == string.Empty)
            {
                MessageBox.Show("Please select or type an ID of product into product's ID text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtProductDetailId.Focus();
                return;
            }
            if (txtBillDetailBillId.Text == null || txtBillDetailBillId.Text == string.Empty)
            {
                MessageBox.Show("Please select or type an ID of bill into bill's ID text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailBillId.Focus();
                return;
            }
            if (txtBillDetailQuantity.Text == null || txtBillDetailQuantity.Text == string.Empty)
            {
                MessageBox.Show("Bill detail's quantity must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailQuantity.Focus();
                return;
            }
            if (txtBillDetailTotalPrice.Text == null || txtBillDetailTotalPrice.Text == string.Empty)
            {
                MessageBox.Show("Bill detail's price must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailTotalPrice.Focus();
                return;
            }
            if (txtBillDetailTotalPoint.Text == null || txtBillDetailTotalPoint.Text == string.Empty)
            {
                MessageBox.Show("Bill detail's point must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailTotalPoint.Focus();
                return;
            }
            try
            {
                int quantity = Convert.ToInt32(txtBillDetailQuantity.Text);
                if (quantity <= 0)
                {
                    MessageBox.Show("Bill detail's quantity must be bigger than 0!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtBillDetailQuantity.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bill detail's quantity must be interger!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailQuantity.Focus();
                return;
            }
            try
            {
                int price = Convert.ToInt32(txtBillDetailTotalPrice.Text);
                if (price <= 0)
                {
                    MessageBox.Show("Bill detail's price must be bigger than 0!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtBillDetailTotalPrice.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bill detail's price must be interger!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailTotalPrice.Focus();
                return;
            }
            try
            {
                int point = Convert.ToInt32(txtBillDetailTotalPoint.Text);
                if (point < 0)
                {
                    MessageBox.Show("Bill detail's point must be bigger or equal to 0!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtBillDetailTotalPoint.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bill detail's point must be interger!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBillDetailTotalPoint.Focus();
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string checkId1 = "select * from StoreProduct where CAST(product_id as varchar(36)) like @id";
                SqlCommand cmd1 = new SqlCommand(checkId1, conn);
                cmd1.Parameters.AddWithValue("@id", "%" + txtProductDetailId.Text + "%");
                SqlDataReader reader1 = cmd1.ExecuteReader();
                int count = 0;
                Guid idProduct = Guid.Empty;
                while (reader1.Read())
                {
                    count++;
                    idProduct = reader1.GetGuid(reader1.GetOrdinal("product_id"));
                }

                if (count == 0)
                {
                    MessageBox.Show("Product's id does not exist!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtProductDetailId.Focus();
                    return;
                }

                if (count > 1)
                {
                    MessageBox.Show("There are multiple IDs of product matched, type more detail!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtProductDetailId.Focus();
                    return;
                }
                reader1.Close();

                string checkId2 = "select * from Bill where CAST(bill_id as varchar(36)) like @id";
                SqlCommand cmd2 = new SqlCommand(checkId2, conn);
                cmd2.Parameters.AddWithValue("@id", "%" + txtBillDetailBillId.Text + "%");
                SqlDataReader reader2 = cmd2.ExecuteReader();
                int count2 = 0;
                Guid idBill = Guid.Empty;
                while (reader2.Read())
                {
                    count2++;
                    idBill = reader2.GetGuid(reader2.GetOrdinal("bill_id"));
                }

                if (count2 == 0)
                {
                    MessageBox.Show("Bill's id does not exist!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtBillDetailBillId.Focus();
                    return;
                }

                if (count2 > 1)
                {
                    MessageBox.Show("There are multiple IDs of bill matched, type more detail!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtBillDetailBillId.Focus();
                    return;
                }
                reader2.Close();
                string getQuery = "select * from BillDetail where bill_detail_id = @id";
                SqlCommand sqlCommand = new SqlCommand(getQuery, conn);
                sqlCommand.Parameters.AddWithValue("@id", Guid.Parse(txtBilldetailId.Text));
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                int minusPrice = 0;
                int minusPoint = 0;
                Guid getBill = Guid.Empty;
                if (sqlDataReader.Read())
                {
                    minusPrice = Convert.ToInt32(sqlDataReader["total_price"]);
                    minusPoint = Convert.ToInt32(sqlDataReader["total_point"]);
                    getBill = sqlDataReader.GetGuid(sqlDataReader.GetOrdinal("bill_id"));
                }
                sqlDataReader.Close();

                string updateQuery = "update BillDetail set bill_id = @bill, product_id = @product, quantity = @quantity, total_price = @price, total_point = @point where bill_detail_id = @id";
                SqlCommand cmdAdd = new SqlCommand(updateQuery, conn);
                cmdAdd.Parameters.AddWithValue("@bill", idBill);
                cmdAdd.Parameters.AddWithValue("@product", idProduct);
                cmdAdd.Parameters.AddWithValue("@quantity", Convert.ToInt32(txtBillDetailQuantity.Text));
                cmdAdd.Parameters.AddWithValue("@price", Convert.ToInt32(txtBillDetailTotalPrice.Text));
                cmdAdd.Parameters.AddWithValue("@point", Convert.ToInt32(txtBillDetailTotalPoint.Text));
                cmdAdd.Parameters.AddWithValue("@id", Guid.Parse(txtBilldetailId.Text));
                int row = cmdAdd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadBillDetail();
                    MessageBox.Show($"Update bill detail successfully!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                    string getPricePoint = "select total_price, total_point from Bill where bill_id = @id";
                    SqlCommand getCmd = new SqlCommand(getPricePoint, conn);
                    getCmd.Parameters.AddWithValue("@id", idBill);
                    SqlDataReader getReader = getCmd.ExecuteReader();
                    int totalPrice = 0;
                    int totalPoint = 0;
                    if (getReader.Read())
                    {
                        totalPrice = Convert.ToInt32(getReader["total_price"]) + Convert.ToInt32(txtBillDetailTotalPrice.Text);
                        totalPoint = Convert.ToInt32(getReader["total_point"]) + Convert.ToInt32(txtBillDetailTotalPoint.Text);
                    }
                    getReader.Close();

                    string updatePricePoint = "update Bill set total_price = @price, total_point = @point where bill_id = @id";
                    SqlCommand updateCmd = new SqlCommand(updatePricePoint, conn);
                    updateCmd.Parameters.AddWithValue("@price", totalPrice);
                    updateCmd.Parameters.AddWithValue("@point", totalPoint);
                    updateCmd.Parameters.AddWithValue("@id", idBill);
                    updateCmd.ExecuteNonQuery();

                    string updatePricePoint2 = "update Bill set total_price = total_price - @price, total_point = total_point - @point where bill_id = @id";
                    SqlCommand updateCmd2 = new SqlCommand(updatePricePoint2, conn);
                    updateCmd2.Parameters.AddWithValue("@price", minusPrice);
                    updateCmd2.Parameters.AddWithValue("@point", minusPoint);
                    updateCmd2.Parameters.AddWithValue("@id", getBill);
                    updateCmd2.ExecuteNonQuery();
                    loadBill();

                    string updateHistory = "update SellingHistory set total_benefit = @benefit where bill_id = @id";
                    SqlCommand hisCmd = new SqlCommand(updateHistory, conn);
                    hisCmd.Parameters.AddWithValue("@benefit", totalPrice);
                    hisCmd.Parameters.AddWithValue("@id", getBill);
                    hisCmd.ExecuteNonQuery();

                    string updateHistory2 = "update SellingHistory set total_benefit = total_benefit - @benefit where bill_id = @id";
                    SqlCommand hisCmd2 = new SqlCommand(updateHistory2, conn);
                    hisCmd2.Parameters.AddWithValue("@benefit", minusPrice);
                    hisCmd2.Parameters.AddWithValue("@id", getBill);
                    hisCmd2.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnDeleteBillDetail_Click(object sender, RoutedEventArgs e)
        {
            if (txtBilldetailId.Text == null || txtBilldetailId.Text == string.Empty)
            {
                MessageBox.Show("Please select a bill detail to delete!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBilldetailId.Focus();
                return;
            }
            var confirm = MessageBox.Show($"Are you sure that you wanna delete this bill detail?",
                    "Confirmation",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Question);
            if (confirm == MessageBoxResult.OK)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    string getQuery = "select * from BillDetail where bill_detail_id = @id";
                    SqlCommand sqlCommand = new SqlCommand(getQuery, conn);
                    sqlCommand.Parameters.AddWithValue("@id", Guid.Parse(txtBilldetailId.Text));
                    SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                    int minusPrice = 0;
                    int minusPoint = 0;
                    Guid getBill = Guid.Empty;
                    if (sqlDataReader.Read())
                    {
                        minusPrice = Convert.ToInt32(sqlDataReader["total_price"]);
                        minusPoint = Convert.ToInt32(sqlDataReader["total_point"]);
                        getBill = sqlDataReader.GetGuid(sqlDataReader.GetOrdinal("bill_id"));
                    }
                    sqlDataReader.Close();

                    string deleteQuery = "delete BillDetail where bill_detail_id = @id";
                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                    deleteCmd.Parameters.AddWithValue("@id", Guid.Parse(txtBilldetailId.Text));
                    int row = deleteCmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        loadBillDetail();
                        MessageBox.Show($"Delete bill detail successfully!", "Success",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                        string updateBill = "update Bill set total_price = total_price - @price, total_point = total_point - @point where bill_id = @id";
                        SqlCommand upCmd = new SqlCommand(updateBill, conn);
                        upCmd.Parameters.AddWithValue("@price", minusPrice);
                        upCmd.Parameters.AddWithValue("@point", minusPoint);
                        upCmd.Parameters.AddWithValue("@id", getBill);
                        upCmd.ExecuteNonQuery();
                        loadBill();
                    }
                    conn.Close();
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        private void cmbSortBillDe_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(cmbSortBillDe.SelectedIndex == 1|| cmbSortBillDe.SelectedIndex ==2)
            {
                txtSearchBillDe.IsEnabled = false;
                txtMaxBillDetail.Visibility = Visibility.Visible;
                txtMinBillDetail.Visibility = Visibility.Visible;
                lblMaxBillDetail.Visibility= Visibility.Visible;
                lblMinBillDetail.Visibility= Visibility.Visible;
            }
            else
            {
                txtSearchBillDe.IsEnabled = true;
                txtMaxBillDetail.Visibility = Visibility.Collapsed;
                txtMinBillDetail.Visibility = Visibility.Collapsed;
                lblMaxBillDetail.Visibility = Visibility.Collapsed;
                lblMinBillDetail.Visibility = Visibility.Collapsed;
            }
        }

        private void btnSearchBillDetail_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                switch (cmbSortBillDe.SelectedIndex)
                {
                    case 0:
                        if(txtSearchBillDe.Text == null||txtSearchBillDe.Text == string.Empty)
                        {
                            MessageBox.Show("Bill detail's id must be filled into search text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtSearchBillDe.Focus();
                            return;
                        }
                        string idQuery = "select * from BillDetail where cast(bill_detail_id as varchar(36)) like @id";
                        SqlCommand cmd = new SqlCommand(idQuery, conn);
                        cmd.Parameters.AddWithValue("@id", "%" + txtSearchBillDe.Text + "%");
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<BillDetail> list = new List<BillDetail>();
                        while (reader.Read())
                        {
                            BillDetail billDetail = new BillDetail();
                            billDetail.billDetailId = reader.GetGuid(reader.GetOrdinal("bill_detail_id"));
                            billDetail.totalPriceDetail = Convert.ToInt32(reader["total_price"]);
                            billDetail.quantityDetail = Convert.ToInt32(reader["quantity"]);
                            list.Add(billDetail);
                        }
                        lvBilldetail.ItemsSource = list;
                        reader.Close();
                        conn.Close();
                        break;
                    case 1:
                        if (txtMinBillDetail.Text == null || txtMinBillDetail.Text == string.Empty)
                        {
                            MessageBox.Show("Min bill detail value must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtMinBillDetail.Focus();
                            return;
                        }
                        if (txtMaxBillDetail.Text == null || txtMaxBillDetail.Text == string.Empty)
                        {
                            MessageBox.Show("Max bill detail value must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtMaxBillDetail.Focus();
                            return;
                        }
                        if(Convert.ToInt32(txtMinBillDetail.Text) > Convert.ToInt32(txtMaxBillDetail.Text))
                        {
                            MessageBox.Show("Min value mus be smaller or equal to max value!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtMinBillDetail.Focus();
                            return;
                        }
                        string minMaxQuery = "select * from BillDetail where total_price <= @max and total_price >= @min";
                        SqlCommand cmd2 = new SqlCommand(minMaxQuery, conn);
                        cmd2.Parameters.AddWithValue("@max", txtMaxBillDetail.Text);
                        cmd2.Parameters.AddWithValue("@min", txtMinBillDetail.Text);
                        SqlDataReader reader2 = cmd2.ExecuteReader();
                        List<BillDetail> list2 = new List<BillDetail>();
                        while (reader2.Read())
                        {
                            BillDetail billDetail = new BillDetail();
                            billDetail.billDetailId = reader2.GetGuid(reader2.GetOrdinal("bill_detail_id"));
                            billDetail.totalPriceDetail = Convert.ToInt32(reader2["total_price"]);
                            billDetail.quantityDetail = Convert.ToInt32(reader2["quantity"]);
                            list2.Add(billDetail);
                        }
                        lvBilldetail.ItemsSource = list2;
                        reader2.Close();
                        conn.Close();
                        break;
                    case 2:
                        if (txtMinBillDetail.Text == null || txtMinBillDetail.Text == string.Empty)
                        {
                            MessageBox.Show("Min bill detail value must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtMinBillDetail.Focus();
                            return;
                        }
                        if (txtMaxBillDetail.Text == null || txtMaxBillDetail.Text == string.Empty)
                        {
                            MessageBox.Show("Max bill detail value must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtMaxBillDetail.Focus();
                            return;
                        }
                        if (Convert.ToInt32(txtMinBillDetail.Text) > Convert.ToInt32(txtMaxBillDetail.Text))
                        {
                            MessageBox.Show("Min value mus be smaller or equal to max value!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtMinBillDetail.Focus();
                            return;
                        }
                        string minMaxQuery2 = "select * from BillDetail where total_point <= @max and total_point >= @min";
                        SqlCommand cmd3 = new SqlCommand(minMaxQuery2, conn);
                        cmd3.Parameters.AddWithValue("@max", txtMaxBillDetail.Text);
                        cmd3.Parameters.AddWithValue("@min", txtMinBillDetail.Text);
                        SqlDataReader reader3 = cmd3.ExecuteReader();
                        List<BillDetail> list3 = new List<BillDetail>();
                        while (reader3.Read())
                        {
                            BillDetail billDetail = new BillDetail();
                            billDetail.billDetailId = reader3.GetGuid(reader3.GetOrdinal("bill_detail_id"));
                            billDetail.totalPriceDetail = Convert.ToInt32(reader3["total_price"]);
                            billDetail.quantityDetail = Convert.ToInt32(reader3["quantity"]);
                            list3.Add(billDetail);
                        }
                        lvBilldetail.ItemsSource = list3;
                        reader3.Close();
                        conn.Close();
                        break;
                }
            }
            catch (SqlException ex)
            {
                throw;
            }
        }

        private void txtMinBillDetail_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (txtMinBillDetail.Text != "")
            {
                try
                {
                    int min = Convert.ToInt32(txtMinBillDetail.Text);

                    if (Convert.ToInt32(txtMinBillDetail.Text) < 0)
                    {
                        txtMinBillDetail.Text = "";
                    }
                }
                catch (Exception ex)
                {
                    txtMinBillDetail.Text = "";
                }
            }
        }

        private void txtMaxBillDetail_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (txtMaxBillDetail.Text != "")
            {
                try
                {
                    int min = Convert.ToInt32(txtMaxBillDetail.Text);

                    if (Convert.ToInt32(txtMaxBillDetail.Text) < 0)
                    {
                        txtMaxBillDetail.Text = "";
                    }
                }
                catch (Exception ex)
                {
                    txtMaxBillDetail.Text = "";
                }
            }
        }

        private void txtClearBillDetail_Click(object sender, RoutedEventArgs e)
        {
            loadBillDetail();
            txtProductDetailId.Text = "";
            txtBillDetailBillId.Text = "";
            txtBilldetailId.Text = "";
            txtBillDetailQuantity.Text = "";
            txtBillDetailTotalPrice.Text = "";
            txtBillDetailTotalPoint.Text = "";
            txtSearchBillDe.Text = "";
            txtMaxBillDetail.Text = "";
            txtMinBillDetail.Text = "";
            cmbSortBillDe.SelectedIndex = 0;

        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            txtBillCus.Text = "";
            cmbPaymentType.SelectedIndex = 0;
            txtIdBill.Text = "";
            txtTotalPriceBill.Text = "";
            txtTotalPointBill.Text = "";
            dpBillDate.Text = "";
            loadBill();
            cmbSortBill.SelectedIndex = 0;
            txtMaxBill.Text = "";
            txtMinBill.Text = "";
            txtSearchBill.Text = "";
        }

        private void btnClearDis_Click(object sender, RoutedEventArgs e)
        {
            txtDisId.Text = "";
            txtDisName.Text = "";
            txtDisAddress.Text = "";
            cmbDisStatus.SelectedIndex = 0;
            dpDisRe.Text = "";
            loadDistributor();
            cmbSortDis.SelectedIndex = 0;
            txtSearchDis.Text = "";
        }

        //Category
        public void loadCategory()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string loadQuery = "select * from Category";
                //SqlDataAdapter adapter = new SqlDataAdapter(loadQuery,conn);
                //DataSet ds = new DataSet();
                //adapter.Fill(ds, "Category");
                //lvCategory.ItemsSource = ds.Tables["Category"].DefaultView;

                SqlCommand cmd = new SqlCommand(loadQuery, conn);
                SqlDataReader dr = cmd.ExecuteReader();
                List<Category> list = new List<Category>();
                while (dr.Read())
                {
                    Category category = new Category();
                    category.categoryID = dr.GetGuid(dr.GetOrdinal("category_id"));
                    category.categoryName = dr["category_name"].ToString();
                    list.Add(category);
                }
                lvCategory.ItemsSource = list;
                dr.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        private void lvCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(lvCategory.SelectedItems.Count == 0)
            {
                return;
            }
            SqlConnection conn = new SqlConnection (connectionString);
            try
            {
                conn.Open();
                if(lvCategory.SelectedItem is Category cate)
                {
                    txtCategoryId.Text = cate.categoryID.ToString();
                }
                string selectQuery = "select * from Category where category_id = @id";
                SqlCommand cmd = new SqlCommand(selectQuery, conn);
                cmd.Parameters.AddWithValue("@id", Guid.Parse(txtCategoryId.Text));
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtCategoryId.Text = reader.GetGuid(reader.GetOrdinal("category_id"))+"";
                    txtCategoryName.Text = reader["category_name"].ToString() ;
                }
                reader.Close();
                conn.Close ();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnAI_Click(object sender, RoutedEventArgs e)
        {
            AIAgent ai = new AIAgent();
            ai.Visibility = Visibility.Visible;
        }

        private void btnAddCategory_Click(object sender, RoutedEventArgs e)
        {
            if(txtCategoryName.Text == string.Empty)
            {
                MessageBox.Show("Category name must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtCategoryName.Focus();
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string checkQuery = "select * from Category where category_name = @name";
                SqlCommand sqlCommand = new SqlCommand(checkQuery, conn);
                sqlCommand.Parameters.AddWithValue("@name",txtCategoryName.Text);
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    var confirm = MessageBox.Show($"Are you sure that you wanna add category {txtCategoryName.Text}?" +
                        $"There already have category name like that!",
                    "Confirmation",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Question);
                    if (confirm != MessageBoxResult.OK)
                    {
                        txtCategoryName.Focus ();
                        return;
                    }
                }
                reader.Close();
                string addQuery = "insert into Category (category_name) values (@name)";
                SqlCommand cmd = new SqlCommand(addQuery, conn);
                cmd.Parameters.AddWithValue("@name", txtCategoryName.Text);
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadCategory();
                    showCategoryCmb();
                    cmbCategoryPro.SelectedIndex = 0;
                    MessageBox.Show($"Add new category successfully!", "Success",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    txtCategoryName.Focus();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            if (txtCategoryId.Text == string.Empty)
            {
                MessageBox.Show("Please choose a category to update!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtCategoryName.Focus();
                return;
            }
            if (txtCategoryName.Text == string.Empty)
            {
                MessageBox.Show("Category name must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtCategoryName.Focus();
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string checkQuery = "select * from Category where category_name = @name";
                SqlCommand sqlCommand = new SqlCommand(checkQuery, conn);
                sqlCommand.Parameters.AddWithValue("@name", txtCategoryName.Text);
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    var confirm = MessageBox.Show($"Are you sure that you wanna add category {txtCategoryName.Text}?" +
                        $"There already have category name like that!",
                    "Confirmation",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Question);
                    if (confirm != MessageBoxResult.OK)
                    {
                        txtCategoryName.Focus();
                        return;
                    }
                }
                reader.Close();
                string addQuery = "update Category set category_name = @name where category_id = @id";
                SqlCommand cmd = new SqlCommand(addQuery, conn);
                cmd.Parameters.AddWithValue("@name", txtCategoryName.Text);
                cmd.Parameters.AddWithValue("@id", Guid.Parse(txtCategoryId.Text));
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadCategory();
                    showCategoryCmb();
                    cmbCategoryPro.SelectedIndex = 0;
                    MessageBox.Show($"Update category successfully!", "Success",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    txtCategoryName.Focus();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCategoryDelete_Click(object sender, RoutedEventArgs e)
        {
            if (txtCategoryId.Text == string.Empty)
            {
                MessageBox.Show("Please choose a category to delete!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtCategoryName.Focus();
                return;
            }
            var confirm = MessageBox.Show($"Are you sure that you wanna delete this category?",
                    "Confirmation",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Question);
            if (confirm == MessageBoxResult.OK)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    string deleteConstraint = "update StoreProduct set category_id = null where category_id = @id";
                    SqlCommand Updatecmd = new SqlCommand(deleteConstraint, conn);
                    Updatecmd.Parameters.AddWithValue("@id", Guid.Parse(txtCategoryId.Text));
                    Updatecmd.ExecuteNonQuery();

                    string deleteQuery = "delete Category where category_id = @id";
                    SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                    cmd.Parameters.AddWithValue("@id", Guid.Parse(txtCategoryId.Text));
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        loadCategory();
                        showCategoryCmb();
                        cmbCategoryPro.SelectedIndex = 0;
                        MessageBox.Show($"Delete category successfully!", "Success",
                                        MessageBoxButton.OK, MessageBoxImage.Information);
                        txtCategoryName.Focus();
                    }
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnSearchCategory_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                if (txtSearchCategory.Text == string.Empty)
                {
                    MessageBox.Show("Category search text box must be filled!", "Failed",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtSearchCategory.Focus();
                    return;
                }
                switch (cmbSortCategory.SelectedIndex)
                {
                    case 0:
                        string IdQuery = "select * from Category where cast(category_id as varchar(36)) like @id";
                        SqlCommand cmd = new SqlCommand(IdQuery, conn);
                        cmd.Parameters.AddWithValue("@id","%"+txtSearchCategory.Text+"%");
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<Category> list = new List<Category>();
                        while (reader.Read())
                        {
                            Category category = new Category();
                            category.categoryID = reader.GetGuid(reader.GetOrdinal("category_id"));
                            category.categoryName = reader["category_name"].ToString();
                            list.Add(category);
                        }
                        lvCategory.ItemsSource = list;
                        reader.Close();
                        conn.Close();
                        break;
                    case 1:
                        string nameQuery = "select * from Category where category_name like @name";
                        SqlCommand cmd1 = new SqlCommand(nameQuery, conn);
                        cmd1.Parameters.AddWithValue("@name", "%" + txtSearchCategory.Text + "%");
                        SqlDataReader reader1 = cmd1.ExecuteReader();
                        List<Category> list1 = new List<Category>();
                        while (reader1.Read())
                        {
                            Category category = new Category();
                            category.categoryID = reader1.GetGuid(reader1.GetOrdinal("category_id"));
                            category.categoryName = reader1["category_name"].ToString();
                            list1.Add(category);
                        }
                        lvCategory.ItemsSource = list1;
                        reader1.Close();
                        conn.Close();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show (ex.Message);
            }
        }

        private void Button_Click_8(object sender, RoutedEventArgs e)
        {
            txtSearchCategory.Text = "";
            txtCategoryId.Text = "";
            txtCategoryName.Text = "";
            cmbSortCategory.SelectedIndex = 0;
            loadCategory();
        }

        //Selling history
        private void btnSellAdd_Click(object sender, RoutedEventArgs e)
        {
            if (txtSellEmployee.Text == string.Empty)
            {
                MessageBox.Show("Please choose an employee!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtSellEmployee.Focus();
                return;
            }
            if (txtSellBill.Text == string.Empty)
            {
                MessageBox.Show("Please choose a bill!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtSellBill.Focus();
                return;
            }

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();

                // Validate Employee
                string checkEmp = "select * from Employee where CAST(employee_id as varchar(36)) like @id";
                SqlCommand cmdEmp = new SqlCommand(checkEmp, conn);
                cmdEmp.Parameters.AddWithValue("@id", "%" + txtSellEmployee.Text + "%");
                SqlDataReader rEmp = cmdEmp.ExecuteReader();
                int countEmp = 0;
                Guid idEmployee = Guid.Empty;
                while (rEmp.Read())
                {
                    countEmp++;
                    idEmployee = rEmp.GetGuid(rEmp.GetOrdinal("employee_id"));
                }
                if (countEmp == 0)
                {
                    MessageBox.Show("Employee's id does not exist!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtSellEmployee.Focus(); return;
                }
                if (countEmp > 1)
                {
                    MessageBox.Show("There are multiple IDs of employee matched, type more detail!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtSellEmployee.Focus(); return;
                }
                rEmp.Close();

                // Validate Bill
                string checkBill = "select * from Bill where CAST(bill_id as varchar(36)) like @id";
                SqlCommand cmdBill = new SqlCommand(checkBill, conn);
                cmdBill.Parameters.AddWithValue("@id", "%" + txtSellBill.Text + "%");
                SqlDataReader rBill = cmdBill.ExecuteReader();
                int countBill = 0;
                Guid idBill = Guid.Empty;
                int totalBenefit = 0;
                while (rBill.Read())
                {
                    countBill++;
                    idBill = rBill.GetGuid(rBill.GetOrdinal("bill_id"));
                    totalBenefit = Convert.ToInt32(rBill["total_price"]);
                }
                if (countBill == 0)
                {
                    MessageBox.Show("Bill's id does not exist!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtSellBill.Focus(); return;
                }
                if (countBill > 1)
                {
                    MessageBox.Show("There are multiple IDs of bill matched, type more detail!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtSellBill.Focus(); return;
                }
                rBill.Close();

                // Kiểm tra bill đã có trong SellingHistory chưa
                string checkExist = "select count(*) from SellingHistory where bill_id = @id";
                SqlCommand cmdExist = new SqlCommand(checkExist, conn);
                cmdExist.Parameters.AddWithValue("@id", idBill);
                int existCount = Convert.ToInt32(cmdExist.ExecuteScalar());
                if (existCount > 0)
                {
                    MessageBox.Show("This bill already exists in selling history!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtSellBill.Focus(); return;
                }

                // total_benefit = total_price của bill (theo logic sẵn có)
                string addQuery = "insert into SellingHistory (employee_id, bill_id, total_benefit) values (@emp, @bill, @benefit)";
                SqlCommand cmd = new SqlCommand(addQuery, conn);
                cmd.Parameters.AddWithValue("@emp", idEmployee);
                cmd.Parameters.AddWithValue("@bill", idBill);
                cmd.Parameters.AddWithValue("@benefit", totalBenefit);
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadHistory();
                    MessageBox.Show("Add selling history successfully!", "Success",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lvSellEmployee_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvSellEmployee.SelectedItems.Count == 0)
            {
                return;
            }
            if(lvSellEmployee.SelectedItem is Employee em)
            {
                txtSellEmployee.Text = em.Idd.ToString();
            }
        }

        private void lvSellBill_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvSellBill.SelectedItems.Count == 0)
            {
                return;
            }
            if (lvSellBill.SelectedItem is Bill bill)
            {
                txtSellBill.Text = bill.billId.ToString();
            }
        }

        private void lvSellingHistory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvSellingHistory.SelectedItems.Count == 0)
            {
                return;
            }
            if (lvSellingHistory.SelectedItem is sellingHistory sell)
            {
                txtSellId.Text = sell.sellId.ToString();
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string fillQuery = "select * from SellingHistory where sell_id = @id";
                SqlCommand cmd = new SqlCommand(fillQuery, conn);
                cmd.Parameters.AddWithValue("@id", txtSellId.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    if (!reader.IsDBNull(reader.GetOrdinal("employee_id")))
                    {
                        txtSellEmployee.Text = reader.GetGuid(reader.GetOrdinal("employee_id")) + "";
                    }
                    else
                    {
                        txtSellEmployee.Text = Guid.Empty + "";
                    }
                    if (!reader.IsDBNull(reader.GetOrdinal("bill_id")))
                    {
                        txtSellBill.Text = reader.GetGuid(reader.GetOrdinal("bill_id")) + "";
                    }
                    else
                    {
                        txtSellBill.Text = Guid.Empty + "";
                    }
                    txtSellBenefit.Text = Convert.ToInt32(reader["total_benefit"]) + "";
                }
                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //Import

        private void loadImport()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string loadQuery = "select * from Import";
                SqlCommand cmd = new SqlCommand(loadQuery, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                List<Import> list = new List<Import>();
                while (reader.Read())
                {
                    Import import = new Import();
                    import.importId = reader.GetGuid(reader.GetOrdinal("import_id"));
                    import.totalImportPrice = Convert.ToInt32(reader["total_import_price"]);
                    import.importDate = Convert.ToDateTime(reader["import_date"]);
                    list.Add(import);
                }
                lvImport.ItemsSource = list;
                lvImportIm.ItemsSource = list; // listview phụ trong tab ImportDetail
                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lvImport_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvImport.SelectedItems.Count == 0) return;

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                if (lvImport.SelectedItem is Import im)
                {
                    txtImportId.Text = im.importId.ToString();
                }
                string fillQuery = "select * from Import where import_id = @id";
                SqlCommand cmd = new SqlCommand(fillQuery, conn);
                cmd.Parameters.AddWithValue("@id", txtImportId.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    // Distributor
                    if (!reader.IsDBNull(reader.GetOrdinal("distributor_id")))
                        txtImportDistributor.Text = reader.GetGuid(reader.GetOrdinal("distributor_id")).ToString();
                    else
                        txtImportDistributor.Text = Guid.Empty.ToString();

                    // Employee
                    if (!reader.IsDBNull(reader.GetOrdinal("employee_id")))
                        txtImportEmployee.Text = reader.GetGuid(reader.GetOrdinal("employee_id")).ToString();
                    else
                        txtImportEmployee.Text = Guid.Empty.ToString();

                    // Import date
                    if (!reader.IsDBNull(reader.GetOrdinal("import_date")))
                        dpImportDate.SelectedDate = reader.GetDateTime(reader.GetOrdinal("import_date"));
                    else
                        dpImportDate.SelectedDate = null;

                    // Total import price (readonly, tính từ import details)
                    txtImportTotalPrice.Text = Convert.ToInt32(reader["total_import_price"]) + "";
                }
                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lvDisIm1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvDisIm1.SelectedItems.Count == 0) return;
            if (lvDisIm1.SelectedItem is Distributor dis)
            {
                txtImportDistributor.Text = dis.disId.ToString();
            }
        }

        private void lvEmployeeIm_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvEmployeeIm.SelectedItems.Count == 0) return;
            if (lvEmployeeIm.SelectedItem is Employee em)
            {
                txtImportEmployee.Text = em.Idd.ToString();
            }
        }

        private void btnImportAdd_Click(object sender, RoutedEventArgs e)
        {
            if (txtImportDistributor.Text == string.Empty)
            {
                MessageBox.Show("Please choose a distributor!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtImportDistributor.Focus();
                return;
            }
            if (txtImportEmployee.Text == string.Empty)
            {
                MessageBox.Show("Please choose an employee!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtImportEmployee.Focus();
                return;
            }
            if (dpImportDate.SelectedDate == null)
            {
                MessageBox.Show("Import date must be selected!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                dpImportDate.Focus();
                return;
            }

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();

                // Validate distributor
                string checkDis = "select * from Distributor where CAST(distributor_id as varchar(36)) like @id";
                SqlCommand cmdDis = new SqlCommand(checkDis, conn);
                cmdDis.Parameters.AddWithValue("@id", "%" + txtImportDistributor.Text + "%");
                SqlDataReader rDis = cmdDis.ExecuteReader();
                int countDis = 0;
                Guid idDis = Guid.Empty;
                while (rDis.Read()) { countDis++; idDis = rDis.GetGuid(rDis.GetOrdinal("distributor_id")); }
                if (countDis == 0)
                {
                    MessageBox.Show("Distributor's id does not exist!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtImportDistributor.Focus(); return;
                }
                if (countDis > 1)
                {
                    MessageBox.Show("There are multiple distributor IDs matched, type more detail!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtImportDistributor.Focus(); return;
                }
                rDis.Close();

                // Validate employee
                string checkEmp = "select * from Employee where CAST(employee_id as varchar(36)) like @id";
                SqlCommand cmdEmp = new SqlCommand(checkEmp, conn);
                cmdEmp.Parameters.AddWithValue("@id", "%" + txtImportEmployee.Text + "%");
                SqlDataReader rEmp = cmdEmp.ExecuteReader();
                int countEmp = 0;
                Guid idEmp = Guid.Empty;
                while (rEmp.Read()) { countEmp++; idEmp = rEmp.GetGuid(rEmp.GetOrdinal("employee_id")); }
                if (countEmp == 0)
                {
                    MessageBox.Show("Employee's id does not exist!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtImportEmployee.Focus(); return;
                }
                if (countEmp > 1)
                {
                    MessageBox.Show("There are multiple employee IDs matched, type more detail!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtImportEmployee.Focus(); return;
                }
                rEmp.Close();

                string addQuery = "insert into Import (distributor_id, employee_id, import_date, total_import_price) values (@dis, @emp, @date, 0)";
                SqlCommand cmd = new SqlCommand(addQuery, conn);
                cmd.Parameters.AddWithValue("@dis", idDis);
                cmd.Parameters.AddWithValue("@emp", idEmp);
                cmd.Parameters.AddWithValue("@date", dpImportDate.SelectedDate.Value);
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadImport();
                    MessageBox.Show("Add new import successfully!", "Success",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnImportUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (txtImportId.Text == null || txtImportId.Text == string.Empty)
            {
                MessageBox.Show("Please choose an import to update!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (txtImportDistributor.Text == string.Empty)
            {
                MessageBox.Show("Please choose a distributor!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtImportDistributor.Focus(); return;
            }
            if (txtImportEmployee.Text == string.Empty)
            {
                MessageBox.Show("Please choose an employee!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtImportEmployee.Focus(); return;
            }
            if (dpImportDate.SelectedDate == null)
            {
                MessageBox.Show("Import date must be selected!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                dpImportDate.Focus(); return;
            }

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();

                // Validate distributor
                string checkDis = "select * from Distributor where CAST(distributor_id as varchar(36)) like @id";
                SqlCommand cmdDis = new SqlCommand(checkDis, conn);
                cmdDis.Parameters.AddWithValue("@id", "%" + txtImportDistributor.Text + "%");
                SqlDataReader rDis = cmdDis.ExecuteReader();
                int countDis = 0; Guid idDis = Guid.Empty;
                while (rDis.Read()) { countDis++; idDis = rDis.GetGuid(rDis.GetOrdinal("distributor_id")); }
                if (countDis == 0) { MessageBox.Show("Distributor's id does not exist!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDistributor.Focus(); return; }
                if (countDis > 1) { MessageBox.Show("Multiple distributor IDs matched!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDistributor.Focus(); return; }
                rDis.Close();

                // Validate employee
                string checkEmp = "select * from Employee where CAST(employee_id as varchar(36)) like @id";
                SqlCommand cmdEmp = new SqlCommand(checkEmp, conn);
                cmdEmp.Parameters.AddWithValue("@id", "%" + txtImportEmployee.Text + "%");
                SqlDataReader rEmp = cmdEmp.ExecuteReader();
                int countEmp = 0; Guid idEmp = Guid.Empty;
                while (rEmp.Read()) { countEmp++; idEmp = rEmp.GetGuid(rEmp.GetOrdinal("employee_id")); }
                if (countEmp == 0) { MessageBox.Show("Employee's id does not exist!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportEmployee.Focus(); return; }
                if (countEmp > 1) { MessageBox.Show("Multiple employee IDs matched!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportEmployee.Focus(); return; }
                rEmp.Close();

                string updateQuery = "update Import set distributor_id = @dis, employee_id = @emp, import_date = @date where import_id = @id";
                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@dis", idDis);
                cmd.Parameters.AddWithValue("@emp", idEmp);
                cmd.Parameters.AddWithValue("@date", dpImportDate.SelectedDate.Value);
                cmd.Parameters.AddWithValue("@id", Guid.Parse(txtImportId.Text));
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadImport();
                    MessageBox.Show("Update import successfully!", "Success",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnImportDelete_Click(object sender, RoutedEventArgs e)
        {
            if (txtImportId.Text == null || txtImportId.Text == string.Empty)
            {
                MessageBox.Show("Please choose an import to delete!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var confirm = MessageBox.Show("Are you sure that you wanna delete this import?",
                    "Confirmation", MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (confirm == MessageBoxResult.OK)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    // Xóa import details trước (cascade hoặc set null tùy schema)
                    string deleteDetails = "delete ImportDetail where import_id = @id";
                    SqlCommand cmdDet = new SqlCommand(deleteDetails, conn);
                    cmdDet.Parameters.AddWithValue("@id", Guid.Parse(txtImportId.Text));
                    cmdDet.ExecuteNonQuery();

                    string deleteQuery = "delete Import where import_id = @id";
                    SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                    cmd.Parameters.AddWithValue("@id", Guid.Parse(txtImportId.Text));
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        loadImport();
                        //loadImportDetail();
                        MessageBox.Show("Delete import successfully!", "Success",
                                        MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnImportClear_Click(object sender, RoutedEventArgs e)
        {
            txtImportId.Text = "";
            txtImportDistributor.Text = "";
            txtImportEmployee.Text = "";
            txtImportTotalPrice.Text = "";
            dpImportDate.SelectedDate = null;
            cmbSortImport.SelectedIndex = 0;
            txtSearchImport.Text = "";
            txtMaxImport.Text = "";
            txtMinImport.Text = "";
            loadImport();
        }

        private void cmbSortImport_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbSortImport.SelectedIndex == 1)
            {
                txtSearchImport.Visibility = Visibility.Collapsed;
                txtMaxImport.Visibility = Visibility.Visible;
                txtMinImport.Visibility = Visibility.Visible;
                lblMaxImport.Visibility = Visibility.Visible;
                lblMinImport.Visibility = Visibility.Visible;
            }
            else
            {
                txtSearchImport.Visibility= Visibility.Visible;
                txtMaxImport.Visibility = Visibility.Collapsed;
                txtMinImport.Visibility = Visibility.Collapsed;
                lblMaxImport.Visibility = Visibility.Collapsed;
                lblMinImport.Visibility = Visibility.Collapsed;
            }
        }

        private void btnImportSearch_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                switch (cmbSortImport.SelectedIndex)
                {
                    case 0: // Search by ID
                        if (txtSearchImport.Text == null || txtSearchImport.Text == string.Empty)
                        {
                            MessageBox.Show("Import's id must be filled into search text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtSearchImport.Focus(); return;
                        }
                        string idQuery = "select * from Import where CAST(import_id as varchar(36)) like @id";
                        SqlCommand cmd = new SqlCommand(idQuery, conn);
                        cmd.Parameters.AddWithValue("@id", "%" + txtSearchImport.Text + "%");
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<Import> list = new List<Import>();
                        while (reader.Read())
                        {
                            Import im = new Import();
                            im.importId = reader.GetGuid(reader.GetOrdinal("import_id"));
                            im.totalImportPrice = Convert.ToInt32(reader["total_import_price"]);
                            im.importDate = Convert.ToDateTime(reader["import_date"]);
                            list.Add(im);
                        }
                        lvImport.ItemsSource = list;
                        reader.Close();
                        break;

                    case 1: // Search by price range
                        if (txtMinImport.Text == null || txtMinImport.Text == string.Empty)
                        {
                            MessageBox.Show("Min value must be filled!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtMinImport.Focus(); return;
                        }
                        if (txtMaxImport.Text == null || txtMaxImport.Text == string.Empty)
                        {
                            MessageBox.Show("Max value must be filled!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtMaxImport.Focus(); return;
                        }
                        if (Convert.ToInt32(txtMinImport.Text) > Convert.ToInt32(txtMaxImport.Text))
                        {
                            MessageBox.Show("Min value must be smaller or equal to max value!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtMinImport.Focus(); return;
                        }
                        string rangeQuery = "select * from Import where total_import_price >= @min and total_import_price <= @max";
                        SqlCommand cmd2 = new SqlCommand(rangeQuery, conn);
                        cmd2.Parameters.AddWithValue("@min", txtMinImport.Text);
                        cmd2.Parameters.AddWithValue("@max", txtMaxImport.Text);
                        SqlDataReader reader2 = cmd2.ExecuteReader();
                        List<Import> list2 = new List<Import>();
                        while (reader2.Read())
                        {
                            Import im = new Import();
                            im.importId = reader2.GetGuid(reader2.GetOrdinal("import_id"));
                            im.totalImportPrice = Convert.ToInt32(reader2["total_import_price"]);
                            im.importDate = Convert.ToDateTime(reader2["import_date"]);
                            list2.Add(im);
                        }
                        lvImport.ItemsSource = list2;
                        reader2.Close();
                        break;
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //ImportDetail

        private void loadImportDetail()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string loadQuery = "select * from ImportDetail";
                SqlCommand cmd = new SqlCommand(loadQuery, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                List<ImportDetail> list = new List<ImportDetail>();
                while (reader.Read())
                {
                    ImportDetail detail = new ImportDetail();
                    detail.importDetailId = reader.GetGuid(reader.GetOrdinal("import_detail_id"));
                    detail.importPrice = Convert.ToInt32(reader["import_price"]);
                    detail.quantity = Convert.ToInt32(reader["quantity"]);
                    list.Add(detail);
                }
                lvImportDetail.ItemsSource = list;
                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lvImportDetail_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvImportDetail.SelectedItems.Count == 0) return;

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                if (lvImportDetail.SelectedItem is ImportDetail det)
                {
                    txtImportDetailId.Text = det.importDetailId.ToString();
                }
                string loadQuery = "select * from ImportDetail where import_detail_id = @id";
                SqlCommand cmd = new SqlCommand(loadQuery, conn);
                cmd.Parameters.AddWithValue("@id", txtImportDetailId.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    // Product
                    if (!reader.IsDBNull(reader.GetOrdinal("product_id")))
                        txtImportDetailProduct.Text = reader.GetGuid(reader.GetOrdinal("product_id")).ToString();
                    else
                        txtImportDetailProduct.Text = Guid.Empty.ToString();

                    // Import
                    if (!reader.IsDBNull(reader.GetOrdinal("import_id")))
                        txtImportDetailImportId.Text = reader.GetGuid(reader.GetOrdinal("import_id")).ToString();
                    else
                        txtImportDetailImportId.Text = Guid.Empty.ToString();

                    txtImportDetailQuantity.Text = reader["quantity"].ToString();
                    txtImportDetailPrice.Text = Convert.ToInt32(reader["import_price"]) + "";
                }
                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lvProIm_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvProIm.SelectedItems.Count == 0) return;
            if (lvProIm.SelectedItem is Product pro)
            {
                txtImportDetailProduct.Text = pro.productId.ToString();
            }
        }

        private void lvImportIm_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvImportIm.SelectedItems.Count == 0) return;
            if (lvImportIm.SelectedItem is Import im)
            {
                txtImportDetailImportId.Text = im.importId.ToString();
            }
        }

        private void btnImportDetailAdd_Click(object sender, RoutedEventArgs e)
        {
            if (txtImportDetailProduct.Text == null || txtImportDetailProduct.Text == string.Empty)
            {
                MessageBox.Show("Please select or type a product ID!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtImportDetailProduct.Focus(); return;
            }
            if (txtImportDetailImportId.Text == null || txtImportDetailImportId.Text == string.Empty)
            {
                MessageBox.Show("Please select or type an import ID!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtImportDetailImportId.Focus(); return;
            }
            if (txtImportDetailQuantity.Text == null || txtImportDetailQuantity.Text == string.Empty)
            {
                MessageBox.Show("Quantity must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtImportDetailQuantity.Focus(); return;
            }
            if (txtImportDetailPrice.Text == null || txtImportDetailPrice.Text == string.Empty)
            {
                MessageBox.Show("Import price must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtImportDetailPrice.Focus(); return;
            }

            try
            {
                int qty = Convert.ToInt32(txtImportDetailQuantity.Text);
                if (qty <= 0) { MessageBox.Show("Quantity must be bigger than 0!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailQuantity.Focus(); return; }
            }
            catch { MessageBox.Show("Quantity must be an integer!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailQuantity.Focus(); return; }

            try
            {
                int price = Convert.ToInt32(txtImportDetailPrice.Text);
                if (price <= 0) { MessageBox.Show("Import price must be bigger than 0!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailPrice.Focus(); return; }
            }
            catch { MessageBox.Show("Import price must be an integer!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailPrice.Focus(); return; }

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();

                // Validate product
                string checkPro = "select * from StoreProduct where CAST(product_id as varchar(36)) like @id";
                SqlCommand cmdPro = new SqlCommand(checkPro, conn);
                cmdPro.Parameters.AddWithValue("@id", "%" + txtImportDetailProduct.Text + "%");
                SqlDataReader rPro = cmdPro.ExecuteReader();
                int countPro = 0; Guid idPro = Guid.Empty;
                while (rPro.Read()) { countPro++; idPro = rPro.GetGuid(rPro.GetOrdinal("product_id")); }
                if (countPro == 0) { MessageBox.Show("Product's id does not exist!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailProduct.Focus(); return; }
                if (countPro > 1) { MessageBox.Show("There are multiple product IDs matched, type more detail!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailProduct.Focus(); return; }
                rPro.Close();

                // Validate import
                string checkIm = "select * from Import where CAST(import_id as varchar(36)) like @id";
                SqlCommand cmdIm = new SqlCommand(checkIm, conn);
                cmdIm.Parameters.AddWithValue("@id", "%" + txtImportDetailImportId.Text + "%");
                SqlDataReader rIm = cmdIm.ExecuteReader();
                int countIm = 0; Guid idIm = Guid.Empty;
                while (rIm.Read()) { countIm++; idIm = rIm.GetGuid(rIm.GetOrdinal("import_id")); }
                if (countIm == 0) { MessageBox.Show("Import's id does not exist!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailImportId.Focus(); return; }
                if (countIm > 1) { MessageBox.Show("There are multiple import IDs matched, type more detail!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailImportId.Focus(); return; }
                rIm.Close();

                int inputQty = Convert.ToInt32(txtImportDetailQuantity.Text);
                int inputPrice = Convert.ToInt32(txtImportDetailPrice.Text);

                string addQuery = "insert into ImportDetail (import_id, product_id, quantity, import_price) values (@import, @product, @quantity, @price)";
                SqlCommand cmd = new SqlCommand(addQuery, conn);
                cmd.Parameters.AddWithValue("@import", idIm);
                cmd.Parameters.AddWithValue("@product", idPro);
                cmd.Parameters.AddWithValue("@quantity", inputQty);
                cmd.Parameters.AddWithValue("@price", inputPrice);
                int row = cmd.ExecuteNonQuery();

                if (row > 0)
                {
                    loadImportDetail();
                    MessageBox.Show("Add new import detail successfully!", "Success",
                                    MessageBoxButton.OK, MessageBoxImage.Information);

                    // Cập nhật total_import_price trong Import (giống BillDetail cộng vào Bill)
                    string getTotalQuery = "select total_import_price from Import where import_id = @id";
                    SqlCommand getCmd = new SqlCommand(getTotalQuery, conn);
                    getCmd.Parameters.AddWithValue("@id", idIm);
                    SqlDataReader getReader = getCmd.ExecuteReader();
                    int currentTotal = 0;
                    if (getReader.Read())
                    {
                        currentTotal = Convert.ToInt32(getReader["total_import_price"]);
                    }
                    getReader.Close();

                    int newTotal = currentTotal + inputPrice;
                    string updateTotal = "update Import set total_import_price = @total where import_id = @id";
                    SqlCommand updateCmd = new SqlCommand(updateTotal, conn);
                    updateCmd.Parameters.AddWithValue("@total", newTotal);
                    updateCmd.Parameters.AddWithValue("@id", idIm);
                    updateCmd.ExecuteNonQuery();

                    // Cập nhật số lượng sản phẩm trong kho (nhập hàng => cộng quantity)
                    string updateStock = "update StoreProduct set quantity = quantity + @qty where product_id = @id";
                    SqlCommand stockCmd = new SqlCommand(updateStock, conn);
                    stockCmd.Parameters.AddWithValue("@qty", inputQty);
                    stockCmd.Parameters.AddWithValue("@id", idPro);
                    stockCmd.ExecuteNonQuery();

                    loadImport();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnImportDetailUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (txtImportDetailId.Text == null || txtImportDetailId.Text == string.Empty)
            {
                MessageBox.Show("Please select an import detail to update!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (txtImportDetailProduct.Text == null || txtImportDetailProduct.Text == string.Empty)
            {
                MessageBox.Show("Please select or type a product ID!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtImportDetailProduct.Focus(); return;
            }
            if (txtImportDetailImportId.Text == null || txtImportDetailImportId.Text == string.Empty)
            {
                MessageBox.Show("Please select or type an import ID!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtImportDetailImportId.Focus(); return;
            }
            if (txtImportDetailQuantity.Text == null || txtImportDetailQuantity.Text == string.Empty)
            {
                MessageBox.Show("Quantity must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtImportDetailQuantity.Focus(); return;
            }
            if (txtImportDetailPrice.Text == null || txtImportDetailPrice.Text == string.Empty)
            {
                MessageBox.Show("Import price must be filled!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtImportDetailPrice.Focus(); return;
            }

            try
            {
                int qty = Convert.ToInt32(txtImportDetailQuantity.Text);
                if (qty <= 0) { MessageBox.Show("Quantity must be bigger than 0!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailQuantity.Focus(); return; }
            }
            catch { MessageBox.Show("Quantity must be an integer!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailQuantity.Focus(); return; }

            try
            {
                int price = Convert.ToInt32(txtImportDetailPrice.Text);
                if (price <= 0) { MessageBox.Show("Import price must be bigger than 0!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailPrice.Focus(); return; }
            }
            catch { MessageBox.Show("Import price must be an integer!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailPrice.Focus(); return; }

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();

                // Lấy giá trị cũ trước khi update (để trừ vào tổng - giống BillDetail Update)
                string getOldQuery = "select * from ImportDetail where import_detail_id = @id";
                SqlCommand getOldCmd = new SqlCommand(getOldQuery, conn);
                getOldCmd.Parameters.AddWithValue("@id", Guid.Parse(txtImportDetailId.Text));
                SqlDataReader oldReader = getOldCmd.ExecuteReader();
                int oldPrice = 0;
                int oldQty = 0;
                Guid oldImportId = Guid.Empty;
                Guid oldProductId = Guid.Empty;
                if (oldReader.Read())
                {
                    oldPrice = Convert.ToInt32(oldReader["import_price"]);
                    oldQty = Convert.ToInt32(oldReader["quantity"]);
                    oldImportId = oldReader.GetGuid(oldReader.GetOrdinal("import_id"));
                    oldProductId = oldReader.GetGuid(oldReader.GetOrdinal("product_id"));
                }
                oldReader.Close();

                // Validate product
                string checkPro = "select * from StoreProduct where CAST(product_id as varchar(36)) like @id";
                SqlCommand cmdPro = new SqlCommand(checkPro, conn);
                cmdPro.Parameters.AddWithValue("@id", "%" + txtImportDetailProduct.Text + "%");
                SqlDataReader rPro = cmdPro.ExecuteReader();
                int countPro = 0; Guid idPro = Guid.Empty;
                while (rPro.Read()) { countPro++; idPro = rPro.GetGuid(rPro.GetOrdinal("product_id")); }
                if (countPro == 0) { MessageBox.Show("Product's id does not exist!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailProduct.Focus(); return; }
                if (countPro > 1) { MessageBox.Show("Multiple product IDs matched!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailProduct.Focus(); return; }
                rPro.Close();

                // Validate import
                string checkIm = "select * from Import where CAST(import_id as varchar(36)) like @id";
                SqlCommand cmdIm = new SqlCommand(checkIm, conn);
                cmdIm.Parameters.AddWithValue("@id", "%" + txtImportDetailImportId.Text + "%");
                SqlDataReader rIm = cmdIm.ExecuteReader();
                int countIm = 0; Guid idIm = Guid.Empty;
                while (rIm.Read()) { countIm++; idIm = rIm.GetGuid(rIm.GetOrdinal("import_id")); }
                if (countIm == 0) { MessageBox.Show("Import's id does not exist!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailImportId.Focus(); return; }
                if (countIm > 1) { MessageBox.Show("Multiple import IDs matched!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportDetailImportId.Focus(); return; }
                rIm.Close();

                int inputQty = Convert.ToInt32(txtImportDetailQuantity.Text);
                int inputPrice = Convert.ToInt32(txtImportDetailPrice.Text);

                string updateQuery = "update ImportDetail set import_id = @import, product_id = @product, quantity = @quantity, import_price = @price where import_detail_id = @id";
                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@import", idIm);
                cmd.Parameters.AddWithValue("@product", idPro);
                cmd.Parameters.AddWithValue("@quantity", inputQty);
                cmd.Parameters.AddWithValue("@price", inputPrice);
                cmd.Parameters.AddWithValue("@id", Guid.Parse(txtImportDetailId.Text));
                int row = cmd.ExecuteNonQuery();

                if (row > 0)
                {
                    loadImportDetail();
                    MessageBox.Show("Update import detail successfully!", "Success",
                                    MessageBoxButton.OK, MessageBoxImage.Information);

                    // Trừ giá trị cũ khỏi import cũ, cộng giá trị mới vào import mới
                    string minusOld = "update Import set total_import_price = total_import_price - @price where import_id = @id";
                    SqlCommand minusCmd = new SqlCommand(minusOld, conn);
                    minusCmd.Parameters.AddWithValue("@price", oldPrice);
                    minusCmd.Parameters.AddWithValue("@id", oldImportId);
                    minusCmd.ExecuteNonQuery();

                    string addNew = "update Import set total_import_price = total_import_price + @price where import_id = @id";
                    SqlCommand addCmd = new SqlCommand(addNew, conn);
                    addCmd.Parameters.AddWithValue("@price", inputPrice);
                    addCmd.Parameters.AddWithValue("@id", idIm);
                    addCmd.ExecuteNonQuery();

                    // Cập nhật quantity trong kho: trừ qty cũ của product cũ, cộng qty mới vào product mới
                    string minusStock = "update StoreProduct set quantity = quantity - @qty where product_id = @id";
                    SqlCommand minusStock1 = new SqlCommand(minusStock, conn);
                    minusStock1.Parameters.AddWithValue("@qty", oldQty);
                    minusStock1.Parameters.AddWithValue("@id", oldProductId);
                    minusStock1.ExecuteNonQuery();

                    string addStock = "update StoreProduct set quantity = quantity + @qty where product_id = @id";
                    SqlCommand addStock1 = new SqlCommand(addStock, conn);
                    addStock1.Parameters.AddWithValue("@qty", inputQty);
                    addStock1.Parameters.AddWithValue("@id", idPro);
                    addStock1.ExecuteNonQuery();

                    loadImport();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnImportDetailDelete_Click(object sender, RoutedEventArgs e)
        {
            if (txtImportDetailId.Text == null || txtImportDetailId.Text == string.Empty)
            {
                MessageBox.Show("Please select an import detail to delete!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var confirm = MessageBox.Show("Are you sure that you wanna delete this import detail?",
                    "Confirmation", MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (confirm == MessageBoxResult.OK)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    // Lấy giá trị cũ trước khi xóa (giống BillDetail Delete)
                    string getOldQuery = "select * from ImportDetail where import_detail_id = @id";
                    SqlCommand getOldCmd = new SqlCommand(getOldQuery, conn);
                    getOldCmd.Parameters.AddWithValue("@id", Guid.Parse(txtImportDetailId.Text));
                    SqlDataReader oldReader = getOldCmd.ExecuteReader();
                    int oldPrice = 0;
                    int oldQty = 0;
                    Guid oldImportId = Guid.Empty;
                    Guid oldProductId = Guid.Empty;
                    if (oldReader.Read())
                    {
                        oldPrice = Convert.ToInt32(oldReader["import_price"]);
                        oldQty = Convert.ToInt32(oldReader["quantity"]);
                        oldImportId = oldReader.GetGuid(oldReader.GetOrdinal("import_id"));
                        oldProductId = oldReader.GetGuid(oldReader.GetOrdinal("product_id"));
                    }
                    oldReader.Close();

                    string deleteQuery = "delete ImportDetail where import_detail_id = @id";
                    SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                    cmd.Parameters.AddWithValue("@id", Guid.Parse(txtImportDetailId.Text));
                    int row = cmd.ExecuteNonQuery();

                    if (row > 0)
                    {
                        loadImportDetail();
                        MessageBox.Show("Delete import detail successfully!", "Success",
                                        MessageBoxButton.OK, MessageBoxImage.Information);

                        // Trừ giá trị cũ khỏi total_import_price của import cha (giống Bill update khi delete BillDetail)
                        string updateTotal = "update Import set total_import_price = total_import_price - @price where import_id = @id";
                        SqlCommand updateCmd = new SqlCommand(updateTotal, conn);
                        updateCmd.Parameters.AddWithValue("@price", oldPrice);
                        updateCmd.Parameters.AddWithValue("@id", oldImportId);
                        updateCmd.ExecuteNonQuery();

                        // Trừ quantity trong kho (xóa import detail => hàng bị lấy lại)
                        string updateStock = "update StoreProduct set quantity = quantity - @qty where product_id = @id";
                        SqlCommand stockCmd = new SqlCommand(updateStock, conn);
                        stockCmd.Parameters.AddWithValue("@qty", oldQty);
                        stockCmd.Parameters.AddWithValue("@id", oldProductId);
                        stockCmd.ExecuteNonQuery();

                        loadImport();
                    }
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnImportDetailClear_Click(object sender, RoutedEventArgs e)
        {
            txtImportDetailId.Text = "";
            txtImportDetailProduct.Text = "";
            txtImportDetailImportId.Text = "";
            txtImportDetailQuantity.Text = "";
            txtImportDetailPrice.Text = "";
            cmbSortImportDetail.SelectedIndex = 0;
            txtSearchImportDetail.Text = "";
            txtMaxImportDetail.Text = "";
            txtMinImportDetail.Text = "";
            loadImportDetail();
        }

        private void cmbSortImportDetail_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbSortImportDetail.SelectedIndex == 1)
            {
                txtSearchImportDetail.Visibility = Visibility.Collapsed;
                txtMaxImportDetail.Visibility = Visibility.Visible;
                txtMinImportDetail.Visibility = Visibility.Visible;
                lblMaxImportDetail.Visibility = Visibility.Visible;
                lblMinImportDetail_.Visibility = Visibility.Visible;
            }
            else
            {
                txtSearchImportDetail.Visibility = Visibility.Visible;
                txtMaxImportDetail.Visibility = Visibility.Collapsed;
                txtMinImportDetail.Visibility = Visibility.Collapsed;
                lblMaxImportDetail.Visibility = Visibility.Collapsed;
                lblMinImportDetail_.Visibility = Visibility.Collapsed;
            }
        }

        private void btnImportDetailSearch_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                switch (cmbSortImportDetail.SelectedIndex)
                {
                    case 0: // Search by ID
                        if (txtSearchImportDetail.Text == null || txtSearchImportDetail.Text == string.Empty)
                        {
                            MessageBox.Show("Import detail's id must be filled into search text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtSearchImportDetail.Focus(); return;
                        }
                        string idQuery = "select * from ImportDetail where CAST(import_detail_id as varchar(36)) like @id";
                        SqlCommand cmd = new SqlCommand(idQuery, conn);
                        cmd.Parameters.AddWithValue("@id", "%" + txtSearchImportDetail.Text + "%");
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<ImportDetail> list = new List<ImportDetail>();
                        while (reader.Read())
                        {
                            ImportDetail det = new ImportDetail();
                            det.importDetailId = reader.GetGuid(reader.GetOrdinal("import_detail_id"));
                            det.importPrice = Convert.ToInt32(reader["import_price"]);
                            det.quantity = Convert.ToInt32(reader["quantity"]);
                            list.Add(det);
                        }
                        lvImportDetail.ItemsSource = list;
                        reader.Close();
                        break;

                    case 1: // Search by price range
                        if (txtMinImportDetail.Text == null || txtMinImportDetail.Text == string.Empty)
                        {
                            MessageBox.Show("Min value must be filled!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtMinImportDetail.Focus(); return;
                        }
                        if (txtMaxImportDetail.Text == null || txtMaxImportDetail.Text == string.Empty)
                        {
                            MessageBox.Show("Max value must be filled!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtMaxImportDetail.Focus(); return;
                        }
                        if (Convert.ToInt32(txtMinImportDetail.Text) > Convert.ToInt32(txtMaxImportDetail.Text))
                        {
                            MessageBox.Show("Min value must be smaller or equal to max value!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtMinImportDetail.Focus(); return;
                        }
                        string rangeQuery = "select * from ImportDetail where import_price >= @min and import_price <= @max";
                        SqlCommand cmd2 = new SqlCommand(rangeQuery, conn);
                        cmd2.Parameters.AddWithValue("@min", txtMinImportDetail.Text);
                        cmd2.Parameters.AddWithValue("@max", txtMaxImportDetail.Text);
                        SqlDataReader reader2 = cmd2.ExecuteReader();
                        List<ImportDetail> list2 = new List<ImportDetail>();
                        while (reader2.Read())
                        {
                            ImportDetail det = new ImportDetail();
                            det.importDetailId = reader2.GetGuid(reader2.GetOrdinal("import_detail_id"));
                            det.importPrice = Convert.ToInt32(reader2["import_price"]);
                            det.quantity = Convert.ToInt32(reader2["quantity"]);
                            list2.Add(det);
                        }
                        lvImportDetail.ItemsSource = list2;
                        reader2.Close();
                        break;
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSellUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (txtSellId.Text == null || txtSellId.Text == string.Empty)
            {
                MessageBox.Show("Please choose a selling history record to update!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (txtSellEmployee.Text == string.Empty)
            {
                MessageBox.Show("Please choose an employee!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtSellEmployee.Focus(); return;
            }
            if (txtSellBill.Text == string.Empty)
            {
                MessageBox.Show("Please choose a bill!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtSellBill.Focus(); return;
            }

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();

                // Validate Employee
                string checkEmp = "select * from Employee where CAST(employee_id as varchar(36)) like @id";
                SqlCommand cmdEmp = new SqlCommand(checkEmp, conn);
                cmdEmp.Parameters.AddWithValue("@id", "%" + txtSellEmployee.Text + "%");
                SqlDataReader rEmp = cmdEmp.ExecuteReader();
                int countEmp = 0;
                Guid idEmployee = Guid.Empty;
                while (rEmp.Read()) { countEmp++; idEmployee = rEmp.GetGuid(rEmp.GetOrdinal("employee_id")); }
                if (countEmp == 0) { MessageBox.Show("Employee's id does not exist!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtSellEmployee.Focus(); return; }
                if (countEmp > 1) { MessageBox.Show("Multiple employee IDs matched, type more detail!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtSellEmployee.Focus(); return; }
                rEmp.Close();

                // Validate Bill
                string checkBill = "select * from Bill where CAST(bill_id as varchar(36)) like @id";
                SqlCommand cmdBill = new SqlCommand(checkBill, conn);
                cmdBill.Parameters.AddWithValue("@id", "%" + txtSellBill.Text + "%");
                SqlDataReader rBill = cmdBill.ExecuteReader();
                int countBill = 0;
                Guid idBill = Guid.Empty;
                int totalBenefit = 0;
                while (rBill.Read())
                {
                    countBill++;
                    idBill = rBill.GetGuid(rBill.GetOrdinal("bill_id"));
                    totalBenefit = Convert.ToInt32(rBill["total_price"]);
                }
                if (countBill == 0) { MessageBox.Show("Bill's id does not exist!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtSellBill.Focus(); return; }
                if (countBill > 1) { MessageBox.Show("Multiple bill IDs matched, type more detail!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtSellBill.Focus(); return; }
                rBill.Close();

                // Nếu đổi bill sang bill khác → kiểm tra bill đó chưa được dùng ở record khác
                string checkExist = "select count(*) from SellingHistory where bill_id = @bid and sell_id <> @sid";
                SqlCommand cmdEx = new SqlCommand(checkExist, conn);
                cmdEx.Parameters.AddWithValue("@bid", idBill);
                cmdEx.Parameters.AddWithValue("@sid", Guid.Parse(txtSellId.Text));
                int existCount = Convert.ToInt32(cmdEx.ExecuteScalar());
                if (existCount > 0)
                {
                    MessageBox.Show("This bill is already assigned to another selling history record!", "Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtSellBill.Focus(); return;
                }

                // Update - total_benefit = total_price của bill
                string updateQuery = "update SellingHistory set employee_id = @emp, bill_id = @bill, total_benefit = @benefit where sell_id = @id";
                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@emp", idEmployee);
                cmd.Parameters.AddWithValue("@bill", idBill);
                cmd.Parameters.AddWithValue("@benefit", totalBenefit);
                cmd.Parameters.AddWithValue("@id", Guid.Parse(txtSellId.Text));
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    loadHistory();
                    MessageBox.Show("Update selling history successfully!", "Success",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSellDelete_Click(object sender, RoutedEventArgs e)
        {
            if (txtSellId.Text == null || txtSellId.Text == string.Empty)
            {
                MessageBox.Show("Please choose a selling history record to delete!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var confirm = MessageBox.Show("Are you sure that you wanna delete this selling history record?",
                    "Confirmation", MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (confirm == MessageBoxResult.OK)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    string deleteQuery = "delete SellingHistory where sell_id = @id";
                    SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                    cmd.Parameters.AddWithValue("@id", Guid.Parse(txtSellId.Text));
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        loadHistory();
                        MessageBox.Show("Delete selling history successfully!", "Success",
                                        MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnSellClear_Click(object sender, RoutedEventArgs e)
        {
            txtSellId.Text = "";
            txtSellEmployee.Text = "";
            txtSellBill.Text = "";
            txtSellBenefit.Text = "";
            cmbSortSell.SelectedIndex = 0;
            loadHistory();
        }

        private void btnSellSearch_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                switch (cmbSortSell.SelectedIndex)
                {
                    case 0: // Search by Selling ID
                        if (txtSearchSell.Text == null || txtSearchSell.Text == string.Empty)
                        {
                            MessageBox.Show("Selling ID must be filled into search text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtSearchSell.Focus(); return;
                        }
                        string idQuery = "select * from SellingHistory where CAST(sell_id as varchar(36)) like @id";
                        SqlCommand cmdId = new SqlCommand(idQuery, conn);
                        cmdId.Parameters.AddWithValue("@id", "%" + txtSearchSell.Text + "%");
                        SqlDataReader readerID = cmdId.ExecuteReader();
                        List<sellingHistory> listId = new List<sellingHistory>();
                        while (readerID.Read())
                        {
                            sellingHistory sh = new sellingHistory();
                            sh.sellId = readerID.GetGuid(readerID.GetOrdinal("sell_id"));
                            sh.sellBillId = !readerID.IsDBNull(readerID.GetOrdinal("bill_id"))
                                ? readerID.GetGuid(readerID.GetOrdinal("bill_id")) : Guid.Empty;
                            sh.sellEmployeeId = !readerID.IsDBNull(readerID.GetOrdinal("employee_id"))
                                ? readerID.GetGuid(readerID.GetOrdinal("employee_id")) : Guid.Empty;
                            listId.Add(sh);
                        }
                        lvSellingHistory.ItemsSource = listId;
                        readerID.Close();
                        break;

                    case 1: // Search by Employee ID
                        if (txtSearchSell.Text == null || txtSearchSell.Text == string.Empty)
                        {
                            MessageBox.Show("Employee ID must be filled into search text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtSearchSell.Focus(); return;
                        }
                        string empQuery = "select * from SellingHistory where CAST(employee_id as varchar(36)) like @id";
                        SqlCommand cmdEmpS = new SqlCommand(empQuery, conn);
                        cmdEmpS.Parameters.AddWithValue("@id", "%" + txtSearchSell.Text + "%");
                        SqlDataReader readerEmp = cmdEmpS.ExecuteReader();
                        List<sellingHistory> listEmp = new List<sellingHistory>();
                        while (readerEmp.Read())
                        {
                            sellingHistory sh = new sellingHistory();
                            sh.sellId = readerEmp.GetGuid(readerEmp.GetOrdinal("sell_id"));
                            sh.sellBillId = !readerEmp.IsDBNull(readerEmp.GetOrdinal("bill_id"))
                                ? readerEmp.GetGuid(readerEmp.GetOrdinal("bill_id")) : Guid.Empty;
                            sh.sellEmployeeId = !readerEmp.IsDBNull(readerEmp.GetOrdinal("employee_id"))
                                ? readerEmp.GetGuid(readerEmp.GetOrdinal("employee_id")) : Guid.Empty;
                            listEmp.Add(sh);
                        }
                        lvSellingHistory.ItemsSource = listEmp;
                        readerEmp.Close();
                        break;

                    case 2: // Search by Bill ID
                        if (txtSearchSell.Text == null || txtSearchSell.Text == string.Empty)
                        {
                            MessageBox.Show("Bill ID must be filled into search text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtSearchSell.Focus(); return;
                        }
                        string billQuery = "select * from SellingHistory where CAST(bill_id as varchar(36)) like @id";
                        SqlCommand cmdBillS = new SqlCommand(billQuery, conn);
                        cmdBillS.Parameters.AddWithValue("@id", "%" + txtSearchSell.Text + "%");
                        SqlDataReader readerBill = cmdBillS.ExecuteReader();
                        List<sellingHistory> listBill = new List<sellingHistory>();
                        while (readerBill.Read())
                        {
                            sellingHistory sh = new sellingHistory();
                            sh.sellId = readerBill.GetGuid(readerBill.GetOrdinal("sell_id"));
                            sh.sellBillId = !readerBill.IsDBNull(readerBill.GetOrdinal("bill_id"))
                                ? readerBill.GetGuid(readerBill.GetOrdinal("bill_id")) : Guid.Empty;
                            sh.sellEmployeeId = !readerBill.IsDBNull(readerBill.GetOrdinal("employee_id"))
                                ? readerBill.GetGuid(readerBill.GetOrdinal("employee_id")) : Guid.Empty;
                            listBill.Add(sh);
                        }
                        lvSellingHistory.ItemsSource = listBill;
                        readerBill.Close();
                        break;
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

    }
}
