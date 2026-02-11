using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PetSimulator
{
    public partial class MainGameForm : Form
    {
        private int currentUserID;
        private string adoptedPet;
        private Pet userPet;

        private int happiness = 50;
        private int sadness = 20;
        private int hunger = 30;

        public MainGameForm(int userId)
        {
            InitializeComponent();
            currentUserID = userId;

            LoadUserPet();     // ✅ This should come first
            LoadPetData();
            UpdateUI();

            this.FormClosing += MainGameForm_FormClosing;
        }
        private void MainGameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SavePetStats();
        }
        private void LoadUserPet()
        {
            userPet = Database.GetUserPet(currentUserID); // You will add this method in Database.cs
        }

        private void LoadPetData()
        {
            // Example load: change if loading from DB
            adoptedPet = GetUserPetName(currentUserID);
            lblPetName.Text = adoptedPet;

            // Load image if available
            string imagePath = $"Images/{adoptedPet.ToLower()}.png";
            if (System.IO.File.Exists(imagePath))
            {
                picPet.Image = Image.FromFile(imagePath);
                picPet.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private string GetUserPetName(int userId)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT PetID FROM UserPets WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userId);
                return cmd.ExecuteScalar()?.ToString() ?? "Unknown";
            }
        }

        private void UpdateUI()
        {
            barHappiness.Value = Math.Max(0, Math.Min(100, happiness));
            barSadness.Value = Math.Max(0, Math.Min(100, sadness));
            barHunger.Value = Math.Max(0, Math.Min(100, hunger));

            if (userPet != null)
            {
                lblPetName.Text = userPet.Name;
                picPet.Image = Image.FromFile(userPet.ImagePath);
            }
        }


        private void btnFeed_Click(object sender, EventArgs e)
        {
            hunger -= 10;
            happiness += 5;
            sadness -= 5;
            UpdateUI();
            SavePetStats(); // 👈 added
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            happiness += 10;
            sadness -= 10;
            hunger += 5;
            UpdateUI();
            SavePetStats(); // 👈 added
        }

        private void btnRest_Click(object sender, EventArgs e)
        {
            sadness -= 15;
            hunger += 5;
            happiness += 3;
            UpdateUI();
            SavePetStats(); // 👈 added
        }

        private void timerStats_Tick(object sender, EventArgs e)
        {
            // Pet gets hungrier and sadder over time
            hunger += 1;
            sadness += 1;
            happiness -= 1;
            UpdateUI();
            SavePetStats();
        }
        private void SavePetStats()
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                string query = "UPDATE UserPets SET Happiness = @h, Sadness = @s, Hunger = @hg WHERE UserID= @uid";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@h", happiness);
                cmd.Parameters.AddWithValue("@s", sadness);
                cmd.Parameters.AddWithValue("@hg", hunger);
                cmd.Parameters.AddWithValue("@uid", currentUserID);
                cmd.ExecuteNonQuery();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SavePetStats();
            MessageBox.Show("Your progress has been saved!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close(); // Triggers FormClosing and calls SavePetStats()
        }

    }
}


