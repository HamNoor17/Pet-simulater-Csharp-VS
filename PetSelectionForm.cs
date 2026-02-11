using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using System;

namespace PetSimulator
{
    public partial class PetSelectionForm : Form
    {
        private List<Pet> pets = new List<Pet>();
        private int currentIndex = 0;
        private int currentUserID;

        public PetSelectionForm(int userId)
        {
            InitializeComponent();
            currentUserID = userId;
            LoadPets();
            DisplayPets();
        }

        private void LoadPets()
        {
            pets.Add(new Pet(1,"Beauty", "Images/beauty.png"));
            pets.Add(new Pet(2,"Berry", "Images/berry.png"));
            pets.Add(new Pet(3,"Bibbidy", "Images/bibbidy.png"));
            pets.Add(new Pet(4,"Bloom", "Images/bloom.png"));
            pets.Add(new Pet(5,"Lily", "Images/lily.png"));
            pets.Add(new Pet(6,"Macaron", "Images/macaron.png"));
            pets.Add(new Pet(7,"Matey", "Images/matey.png"));
            pets.Add(new Pet(8,"Meadow", "Images/meadow.png"));
            pets.Add(new Pet(9,"Muffin", "Images/muffin.png"));
            pets.Add(new Pet(10,"Pumpkin", "Images/pumpkin.png"));
            pets.Add(new Pet(11,"Summer", "Images/summer.png"));
            pets.Add(new Pet(12,"Teacup", "Images/teacup.png"));
          
        }

        private void DisplayPets()
        {
            try
            {
                picCenter.Image = Image.FromFile(pets[currentIndex].ImagePath);
                lblPetName.Text = pets[currentIndex].Name;

                if (currentIndex > 0)
                {
                    picLeft.Image = Image.FromFile(pets[currentIndex - 1].ImagePath);
                    picLeft.Visible = true;
                }
                else
                {
                    picLeft.Image = null;
                    picLeft.Visible = false;
                }

                if (currentIndex < pets.Count - 1)
                {
                    picRight.Image = Image.FromFile(pets[currentIndex + 1].ImagePath);
                    picRight.Visible = true;
                }
                else
                {
                    picRight.Image = null;
                    picRight.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading pet images: " + ex.Message);
            }
        }


        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < pets.Count - 1)
            {
                currentIndex++;
                DisplayPets();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                DisplayPets();
            }
        }

        private void btnAdopt_Click(object sender, EventArgs e)
        {
            Pet selectedPet = pets[currentIndex];

            // 👇 Use Pet.ID instead of Pet.Name
            bool success = Database.AssignPetToUser(currentUserID, selectedPet.ID);
            if (success)
            {
                MessageBox.Show($"You adopted {selectedPet.Name}!");
                MainGameForm gameForm = new MainGameForm(currentUserID);
                gameForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Error adopting pet. Please try again.");
            }
        }

        private void picCenter_Click(object sender, EventArgs e)
        {

        }

        private void PetSelectionForm_Load(object sender, EventArgs e)
        {

        }
    }

    public class Pet
    {
        public string Name { get; set; }
        public int ID { get; set; }
        public string ImagePath { get; set; }

        public Pet( int id,string name, string path)
        {
            ID = id;
            Name = name;
            ImagePath = path;
        }
    }
}