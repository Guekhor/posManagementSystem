using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace POS_ManagementSystem
{
    public partial class RegisterForm : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\asus\Documents\Inventory.mdf;Integrated Security=True;Connect Timeout=30");
        public RegisterForm()
        {
            InitializeComponent();
            register_showPass.CheckedChanged += register_showPass_CheckedChanged;

        }

        private void exit_btn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void register_label_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Hide();
        }

        private void login_btn_Click(object sender, EventArgs e)
        {
            if (register_username.Text == "" || register_password.Text == "" || register_cPassword.Text == "")
            {
                MessageBox.Show("Please fill all empty fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (checkConnection())
                {
                    try
                    {
                        connect.Open();
                        string checkName = "SELECT * FROM users WHERE username = @username";
                        using (SqlCommand cmd = new SqlCommand(checkName, connect))
                        {
                            cmd.Parameters.AddWithValue("@username", register_username.Text.Trim());
                            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            if (table.Rows.Count > 0)
                            {
                                MessageBox.Show(register_username.Text.Trim() + " is already taken", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else if (register_password.Text.Length < 8)
                            {
                                MessageBox.Show(register_username.Text.Trim() + " Invalid Password, at least 8 characters are needed", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            }
                            else if (register_password.Text.Trim() != register_password.Text.Trim())
                            {
                                MessageBox.Show(register_username.Text.Trim() + " Password does not match, Please try again", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            }
                            else
                            {

                                string insertData = "INSERT INTO users (username,password,role,status,date)" + " VALUES (@username,@password,@role,@status,@date)";
                                using (SqlCommand insertD = new SqlCommand(insertData, connect))
                                {
                                    insertD.Parameters.AddWithValue("@username", register_username.Text.Trim());
                                    insertD.Parameters.AddWithValue("@password", register_password.Text.Trim());
                                    insertD.Parameters.AddWithValue("@role", "Cashier");
                                    insertD.Parameters.AddWithValue("@status", "Approval");
                                    DateTime today = DateTime.Today;
                                    insertD.Parameters.AddWithValue("@date", today);
                                    insertD.ExecuteNonQuery();

                                    MessageBox.Show("Registered successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    Form1 loginForm = new Form1();
                                    loginForm.Show();
                                    this.Hide();
                                }
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Connection failed: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {

                    }
                }
            }
        }
        public bool checkConnection()
        {
            if (connect.State == ConnectionState.Closed)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void register_showPass_CheckedChanged(object sender, EventArgs e)
        {
            if (register_password.InvokeRequired || register_cPassword.InvokeRequired)
            {
                register_password.Invoke(new Action(() =>
                {
                    register_password.UseSystemPasswordChar = !register_showPass.Checked;
                    register_cPassword.UseSystemPasswordChar = !register_showPass.Checked;
                    register_password.Focus();
                }));
            }
            else
            {
                register_password.UseSystemPasswordChar = !register_showPass.Checked;
                register_cPassword.UseSystemPasswordChar = !register_showPass.Checked;
                register_password.Focus();
            }
        }
    }
}
