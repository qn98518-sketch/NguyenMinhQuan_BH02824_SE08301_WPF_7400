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
    /// Interaction logic for WareHouseEmployeeForm.xaml
    /// </summary>
    public partial class WareHouseEmployeeForm : Window
    {
        string id = "";
        public WareHouseEmployeeForm(string id)
        {
            InitializeComponent();
            this.id = id;
            txtId.IsEnabled = false;
            txtImportId.IsEnabled = false;
            txtImportTotalPrice.IsEnabled = false;
            cmbSortImport.ItemsSource = new string[] { "ID", "Price range" };
            cmbSortImport.SelectedIndex = 0;
            cmbSortImport.IsEditable = false;
            txtMaxImport.Visibility = Visibility.Collapsed;
            txtMinImport.Visibility = Visibility.Collapsed;
            lblMaxImport.Visibility = Visibility.Collapsed;
            lblMinImport.Visibility = Visibility.Collapsed;
            txtImportDetailId.IsEnabled = false;
            cmbSortImportDetail.ItemsSource = new string[] { "ID", "Price range" };
            cmbSortImportDetail.SelectedIndex = 0;
            cmbSortImportDetail.IsEditable = false;
            txtMaxImportDetail.Visibility = Visibility.Collapsed;
            txtMinImportDetail.Visibility = Visibility.Collapsed;
            lblMaxImportDetail.Visibility = Visibility.Collapsed;
            lblMinImportDetail_.Visibility = Visibility.Collapsed;
            loadForm();
            loadImport();
            loadDistributor();
            loadImportDetail();
            loadProduct();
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
                lvProIm.ItemsSource = products;
            }
            catch (Exception ex)
            {
                throw;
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

        //private void lvEmployeeIm_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (lvEmployeeIm.SelectedItems.Count == 0) return;
        //    if (lvEmployeeIm.SelectedItem is Employee em)
        //    {
        //        txtImportEmployee.Text = em.Idd.ToString();
        //    }
        //}

        private void btnImportAdd_Click(object sender, RoutedEventArgs e)
        {
            if (txtImportDistributor.Text == string.Empty)
            {
                MessageBox.Show("Please choose a distributor!", "Failed",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtImportDistributor.Focus();
                return;
            }
            //if (txtImportEmployee.Text == string.Empty)
            //{
            //    MessageBox.Show("Please choose an employee!", "Failed",
            //                    MessageBoxButton.OK, MessageBoxImage.Warning);
            //    txtImportEmployee.Focus();
            //    return;
            //}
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
                //string checkEmp = "select * from Employee where CAST(employee_id as varchar(36)) like @id";
                //SqlCommand cmdEmp = new SqlCommand(checkEmp, conn);
                //cmdEmp.Parameters.AddWithValue("@id", "%" + txtImportEmployee.Text + "%");
                //SqlDataReader rEmp = cmdEmp.ExecuteReader();
                //int countEmp = 0;
                //Guid idEmp = Guid.Empty;
                //while (rEmp.Read()) { countEmp++; idEmp = rEmp.GetGuid(rEmp.GetOrdinal("employee_id")); }
                //if (countEmp == 0)
                //{
                //    MessageBox.Show("Employee's id does not exist!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                //    txtImportEmployee.Focus(); return;
                //}
                //if (countEmp > 1)
                //{
                //    MessageBox.Show("There are multiple employee IDs matched, type more detail!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                //    txtImportEmployee.Focus(); return;
                //}
                //rEmp.Close();

                string addQuery = "insert into Import (distributor_id, employee_id, import_date, total_import_price) values (@dis, @emp, @date, 0)";
                SqlCommand cmd = new SqlCommand(addQuery, conn);
                cmd.Parameters.AddWithValue("@dis", idDis);
                cmd.Parameters.AddWithValue("@emp", Guid.Parse(txtId.Text));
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
            //if (txtImportEmployee.Text == string.Empty)
            //{
            //    MessageBox.Show("Please choose an employee!", "Failed",
            //                    MessageBoxButton.OK, MessageBoxImage.Warning);
            //    txtImportEmployee.Focus(); return;
            //}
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
                //string checkEmp = "select * from Employee where CAST(employee_id as varchar(36)) like @id";
                //SqlCommand cmdEmp = new SqlCommand(checkEmp, conn);
                //cmdEmp.Parameters.AddWithValue("@id", "%" + txtImportEmployee.Text + "%");
                //SqlDataReader rEmp = cmdEmp.ExecuteReader();
                //int countEmp = 0; Guid idEmp = Guid.Empty;
                //while (rEmp.Read()) { countEmp++; idEmp = rEmp.GetGuid(rEmp.GetOrdinal("employee_id")); }
                //if (countEmp == 0) { MessageBox.Show("Employee's id does not exist!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportEmployee.Focus(); return; }
                //if (countEmp > 1) { MessageBox.Show("Multiple employee IDs matched!", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning); txtImportEmployee.Focus(); return; }
                //rEmp.Close();

                string updateQuery = "update Import set distributor_id = @dis, employee_id = @emp, import_date = @date where import_id = @id";
                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@dis", idDis);
                cmd.Parameters.AddWithValue("@emp", Guid.Parse(txtId.Text));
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
            //txtImportEmployee.Text = "";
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
                txtSearchImport.Visibility = Visibility.Visible;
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

        private void loadDistributor()
        {
            SqlConnection con = new SqlConnection(connectionString);
            try
            {
                con.Open();
                string loadQuery = "select * from Distributor";
                SqlCommand cmd = new SqlCommand(loadQuery, con);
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
                //lvDis.ItemsSource = list;
                lvDisIm1.ItemsSource = list;
                con.Close();
            }
            catch (Exception ex)
            {
                throw;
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
    }
}
