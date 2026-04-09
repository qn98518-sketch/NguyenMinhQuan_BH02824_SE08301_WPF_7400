using Microsoft.Win32;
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
    /// Interaction logic for SaleEmployeeForm.xaml
    /// </summary>
    public partial class SaleEmployeeForm : Window
    {
        string id = "";
        public SaleEmployeeForm(string id)
        {
            InitializeComponent();
            this.id = id;
            txtId.IsEnabled = false;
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
            txtBilldetailId.IsEnabled = false;
            cmbSortBillDe.ItemsSource = new string[] { "ID", "Price range", "Point range" };
            cmbSortBillDe.SelectedIndex = 0;
            cmbSortBillDe.IsEditable = false;
            txtMaxBillDetail.Visibility = Visibility.Collapsed;
            txtMinBillDetail.Visibility = Visibility.Collapsed;
            lblMaxBillDetail.Visibility = Visibility.Collapsed;
            lblMinBillDetail.Visibility = Visibility.Collapsed;
            loadForm();
            loadCusList();
            loadProduct();
            loadBill();
            loadBillDetail();
            //loadList();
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
                    
                    if (!reader.IsDBNull(reader.GetOrdinal("DoB")))
                    {
                        dpDoB.SelectedDate = reader.GetDateTime(reader.GetOrdinal("DoB"));
                    }
                    else
                    {
                        dpDoB.SelectedDate = null;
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

        private void btnChangeAvt_Click(object sender, RoutedEventArgs e)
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

        private void btnUpdateAccount_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string passwordInput = txtPassword.Text;
            string hashedPass;

            // Nếu độ dài = 64 → người dùng không sửa, đang hiển thị hash cũ → giữ nguyên
            if (passwordInput.Length == 64 && passwordInput.All(c => "0123456789abcdef".Contains(c)))
            {
                hashedPass = passwordInput; // giữ nguyên hash cũ
            }
            else
            {
                hashedPass = ComputeSha256(passwordInput); // hash mới
            }
            string name = txtFullName.Text;
            string dob = dpDoB.ToString();
            string address = txtAddress.Text;
            string email = txtEmail.Text;
            string phone = txtPhone.Text;
            string idCard = txtIdCard.Text;
           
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
            if (passwordInput == "")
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
                string updateQuery = "update Employee set full_name = @fullname, DoB = @dob, IDcard = @idcard, phone_number = @phone, email = @email, username = @username, account_password = @pass, avatar = @ava, employee_adress = @add where employee_id = @id";
                SqlCommand UpdateCmd = new SqlCommand(updateQuery, conn);
                UpdateCmd.Parameters.Add("@fullname", name);
                UpdateCmd.Parameters.Add("@dob", dob);
                UpdateCmd.Parameters.Add("@idcard", idCard);
                UpdateCmd.Parameters.Add("@phone", phone);
                UpdateCmd.Parameters.Add("@email", email);
                UpdateCmd.Parameters.Add("@username", username);
                UpdateCmd.Parameters.Add("@pass", hashedPass);
                UpdateCmd.Parameters.Add("@ava", avatar);
                UpdateCmd.Parameters.Add("@add", address);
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

        private void btnClearAccount_Click(object sender, RoutedEventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            //txtId.Text = "";
            txtFullName.Text = "";
            dpDoB.Text = "";
            txtAddress.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtIdCard.Text = "";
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
                        //loadBill();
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
                //lvProIm.ItemsSource = products;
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
                    if (reader.IsDBNull(reader.GetOrdinal("category_id")))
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
                //lvSellBill.ItemsSource = list;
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
                        if (txtSearchBill.Text == "")
                        {
                            MessageBox.Show("Bill's id must be filled to search text box!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        string getIdQuery = "Select * from Bill where CAST(bill_id as varchar(36)) like @id";
                        SqlCommand cmd = new SqlCommand(getIdQuery, connection);
                        cmd.Parameters.AddWithValue("@id", "%" + txtSearchBill.Text + "%");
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
                        if (txtMaxBill.Text == "")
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
                        if (Convert.ToInt32(txtMaxBill.Text) < Convert.ToInt32(txtMinBill.Text))
                        {
                            MessageBox.Show("Max value must be bigger than min value!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        string rangeQuery = "select * from Bill where total_price <= @max and total_price >= @min";
                        SqlCommand cmd2 = new SqlCommand(rangeQuery, connection);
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
            if (cmbSortBill.SelectedIndex == 1)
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
            if (txtMaxBill.Text != "")
            {
                try
                {
                    int max = Convert.ToInt32(txtMaxBill.Text);

                    if (Convert.ToInt32(txtMaxBill.Text) < 0)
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
                lvBillCus.ItemsSource = list;
                //lvSellEmployee.ItemsSource = list;
                //lvEmployeeIm.ItemsSource = list;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //Bill detail
        private void lvCusDetail_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvCusDetail.SelectedItems.Count == 0)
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
                    txtBillDetailTotalPrice.Text = Convert.ToInt32(reader["total_price"]) + "";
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

                string addQuery = "insert into BillDetail (bill_id, product_id, quantity, total_price, total_point) values (@bill, @product, @quantity, @price, @point)";
                SqlCommand cmdAdd = new SqlCommand(addQuery, conn);
                cmdAdd.Parameters.AddWithValue("@bill", idBill);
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
            if (cmbSortBillDe.SelectedIndex == 1 || cmbSortBillDe.SelectedIndex == 2)
            {
                txtSearchBillDe.IsEnabled = false;
                txtMaxBillDetail.Visibility = Visibility.Visible;
                txtMinBillDetail.Visibility = Visibility.Visible;
                lblMaxBillDetail.Visibility = Visibility.Visible;
                lblMinBillDetail.Visibility = Visibility.Visible;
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
                        if (txtSearchBillDe.Text == null || txtSearchBillDe.Text == string.Empty)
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
                        if (Convert.ToInt32(txtMinBillDetail.Text) > Convert.ToInt32(txtMaxBillDetail.Text))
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
    }
}
