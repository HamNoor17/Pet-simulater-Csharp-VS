using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PetSimulator
{
    public partial class AdminForm : Form
    {
        private string selectedTable = "";

        public AdminForm()
        {
            InitializeComponent();
            LoadTableList();
        }

        private void LoadTableList()
        {
            // Add all table names here manually or fetch dynamically
            cmbTables.Items.AddRange(new string[]
            {
                "Users",
                "Pets",
                "UserPets"
            });
        }

        private void cmbTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedTable = cmbTables.SelectedItem.ToString();
            LoadTableData(selectedTable);
        }

        private void LoadTableData(string tableName)
        {
            using (SqlConnection con = Database.GetConnection())
            {
                try
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter($"SELECT * FROM {tableName}", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading table: " + ex.Message);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(selectedTable))
            {
                LoadTableData(selectedTable);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(selectedTable) || string.IsNullOrEmpty(search))
            {
                MessageBox.Show("Please select a table and enter search text.");
                return;
            }

            using (SqlConnection con = Database.GetConnection())
            {
                try
                {
                    con.Open();
                    string query = $"SELECT * FROM {selectedTable} WHERE ";
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;

                    if (selectedTable == "Users")
                    {
                        query += "Username LIKE @search OR CAST(UserID AS VARCHAR) LIKE @search";
                    }
                    else if (selectedTable == "Pets")
                    {
                        query += "PetName LIKE @search OR CAST(PetID AS VARCHAR) LIKE @search";
                    }
                    else if (selectedTable == "UserPets")
                    {
                        query += "CAST(UserID AS VARCHAR) LIKE @search OR CAST(PetID AS VARCHAR) LIKE @search";
                    }

                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Search error: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.");
                return;
            }

            int rowIndex = dataGridView1.SelectedRows[0].Index;
            if (rowIndex < 0) return;

            DataRowView row = dataGridView1.Rows[rowIndex].DataBoundItem as DataRowView;
            if (row == null)
            {
                MessageBox.Show("Invalid row.");
                return;
            }

            string keyColumn = dataGridView1.Columns[0].Name; // assumes 1st column is primary key
            object keyValue = row[keyColumn];

            using (SqlConnection con = Database.GetConnection())
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand($"DELETE FROM {selectedTable} WHERE {keyColumn} = @id", con);
                    cmd.Parameters.AddWithValue("@id", keyValue);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Deleted successfully.");
                    else
                        MessageBox.Show("Delete failed.");

                    LoadTableData(selectedTable);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete error: " + ex.Message);
                }
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)

        {
            if (string.IsNullOrEmpty(selectedTable))
            {
                MessageBox.Show("Please select a table first.");
                return;
            }

            using (SqlConnection con = Database.GetConnection())
            {
                try
                {
                    con.Open();

                    if (selectedTable == "Users")
                    {
                        string username = Microsoft.VisualBasic.Interaction.InputBox("Enter username:", "Insert User");
                        if (string.IsNullOrWhiteSpace(username)) return;

                        string password = Microsoft.VisualBasic.Interaction.InputBox("Enter password:", "Insert User");
                        if (string.IsNullOrWhiteSpace(password)) return;

                        string insertQuery = "INSERT INTO Users (Username, Password) VALUES (@username, @password)";
                        SqlCommand cmd = new SqlCommand(insertQuery, con);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("User inserted successfully!");
                    }
                    else if (selectedTable == "UserPets")
                    {
                        string userIdText = Microsoft.VisualBasic.Interaction.InputBox("Enter UserID:", "Insert UserPet");
                        if (!int.TryParse(userIdText, out int userId)) return;

                        string petIdText = Microsoft.VisualBasic.Interaction.InputBox("Enter PetID:", "Insert UserPet");
                        if (!int.TryParse(petIdText, out int petId)) return;

                        string insertQuery = "INSERT INTO UserPets (UserID, PetID, Happiness, Sadness, Hunger) VALUES (@userId, @petId, 100, 0, 0)";
                        SqlCommand cmd = new SqlCommand(insertQuery, con);
                        cmd.Parameters.AddWithValue("@userId", userId);
                        cmd.Parameters.AddWithValue("@petId", petId);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("UserPet inserted successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Insert not supported for this table.");
                    }

                    LoadTableData(selectedTable); // Refresh the grid
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Insert error: " + ex.Message);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to update.");
                return;
            }

            int rowIndex = dataGridView1.SelectedRows[0].Index;
            if (rowIndex < 0) return;

            DataRowView row = dataGridView1.Rows[rowIndex].DataBoundItem as DataRowView;
            if (row == null)
            {
                MessageBox.Show("Invalid row.");
                return;
            }

            string keyColumn = dataGridView1.Columns[0].Name; // assumes 1st column is primary key
            object keyValue = row[keyColumn];

            // Ask user for column and new value
            string columnToUpdate = Microsoft.VisualBasic.Interaction.InputBox("Enter the column name you want to update:", "Update");
            if (string.IsNullOrWhiteSpace(columnToUpdate)) return;

            if (!dataGridView1.Columns.Contains(columnToUpdate))
            {
                MessageBox.Show("Invalid column name.");
                return;
            }

            string newValue = Microsoft.VisualBasic.Interaction.InputBox($"Enter new value for {columnToUpdate}:", "Update");
            if (newValue == "") return;

            using (SqlConnection con = Database.GetConnection())
            {
                try
                {
                    con.Open();
                    string updateQuery = $"UPDATE {selectedTable} SET {columnToUpdate} = @value WHERE {keyColumn} = @id";
                    SqlCommand cmd = new SqlCommand(updateQuery, con);
                    cmd.Parameters.AddWithValue("@value", newValue);
                    cmd.Parameters.AddWithValue("@id", keyValue);
                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                        MessageBox.Show("Update successful!");
                    else
                        MessageBox.Show("Update failed.");

                    LoadTableData(selectedTable); // Refresh grid
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Update error: " + ex.Message);
                }
            }
        
    }
    }
}

   
