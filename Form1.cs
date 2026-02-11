using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PetSimulator
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.Load += LoginForm_Load;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            MakeRoundedControl(txtUsername, 15);
            MakeRoundedControl(txtPassword, 15);
            MakeRoundedControl(btnLogin, 20);

           
        }

        private void MakeRoundedControl(Control control, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(control.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(control.Width - radius, control.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, control.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            control.Region = new Region(path);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            // ✅ Hardcoded admin login
            if (username == "admin" && password == "admin123")
            {
                this.Hide();
                AdminForm adminForm = new AdminForm();
                adminForm.Show();
                return;
            }

            using (SqlConnection con = Database.GetConnection())
            {
                try
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("SELECT UserID FROM Users WHERE Username=@username AND Password=@password", con);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        int userId = Convert.ToInt32(result);

                        SqlCommand checkPet = new SqlCommand("SELECT COUNT(*) FROM UserPets WHERE UserID = @userId", con);
                        checkPet.Parameters.AddWithValue("@userId", userId);
                        int petCount = (int)checkPet.ExecuteScalar();
                        MessageBox.Show("Login Successfully!");
                        this.Hide();

                        if (petCount == 0)
                        {
                            PetSelectionForm petSelection = new PetSelectionForm(userId);
                            petSelection.Show();
                        }
                        else
                        {
                            MainGameForm mainGame = new MainGameForm(userId);
                            mainGame.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }


        private void linkRegister_LinkClicked(object sender, EventArgs e)
        {
            this.Hide();
            RegisterForm register = new RegisterForm();
            register.Show();
        }
    }
}

