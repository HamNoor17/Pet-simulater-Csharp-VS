using System;
using System.Configuration;
using System.Data.SqlClient;

namespace PetSimulator
{
    public static class Database
    {

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=PetSimulatorDB;Integrated Security=True;");
        }


        // ✅ Check login and return user ID
        public static int ValidateUser(string username, string password)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT  UserID FROM Users WHERE Username = @Username AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : -1;
            }
        }

        // ✅ Register new user
        public static bool RegisterUser(string username, string password)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@Username", username);
                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                    return false;

                string query = "INSERT INTO Users (Username, Password) VALUES (@Username, @Password)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ✅ Assign pet to user by inserting into UserPets
        public static bool AssignPetToUser(int userId, int petId)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();

                // Check if the user already has a pet
                string checkQuery = "SELECT COUNT(*) FROM UserPets WHERE UserID = @UserID";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@UserID", userId);
                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                        return false; // User already has a pet
                }

                // Insert the new pet for the user
                string insertQuery = @"INSERT INTO UserPets (UserID, PetID, Happiness, Sadness, Hunger)
                               VALUES (@UserID, @PetID, 100, 0, 0)";
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@PetID", petId);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }



        // ✅ Check if user already has a pet
        public static bool UserHasPet(int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM UserPets WHERE UserID = = @UserID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userId);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        // ✅ Get adopted pet name (optional use)
        public static Pet GetUserPet(int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();

                string query = @"SELECT P.PetID, P.PetName
                         FROM UserPets UP
                         JOIN Pets P ON UP.PetID = P.PetID
                         WHERE UP.UserID = @UserID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int petId = reader.GetInt32(0);
                        string petName = reader.GetString(1);

                        string imagePath = $"Images/{petName.ToLower()}.png"; // Match with your file naming
                        return new Pet(petId, petName, imagePath);
                    }
                }
            }
            return null;
        }
    }
    }
