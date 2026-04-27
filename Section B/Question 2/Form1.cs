using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Question_2
{
    public partial class Form1 : Form
    {
        // This form allows users to input their
        // name, ID number, and citizenship status, validate the ID,
        // and generate a summary of their digital citizen profile
        private CitizenProfile profile;

        public Form1()
        {
            InitializeComponent();
        }

        // This event handler is triggered when the "Validate" button is clicked
        private void btnValidate_Click(object sender, EventArgs e)
        {
            // Use a try-catch block to handle any exceptions that may occur during validation
            try
            {
                // Retrieve the input values from the form controls
                string name = txtName.Text;
                string id = txtID.Text;
                string status = cmbCitizen.Text;

                // Create a new CitizenProfile object using the input values
                profile = new CitizenProfile(name, id, status);

                // Validate the ID and display the result in the lblResult label
                string result = profile.ValidateID();
                lblResult.Text = result;
            }
            catch (Exception ex)
            {
                // Display an error message if there is an exception during validation
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // This event handler is triggered when the "Generate Profile" button is clicked
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // Use a try-catch block to handle any exceptions that may occur during profile generation
            try
            {

                // Check if the profile has been created and validated before generating the summary
                if (profile == null)
                {
                    MessageBox.Show("Please validate ID first.");
                    return;
                }
                else
                {
                    // Generate a summary of the digital citizen profile and display it in the txtOutput TextBox
                    // The Environment.NewLine is used to ensure that each piece of information is displayed on a new line
                    txtOutput.Text = "==== DIGITAL CITIZEN SUMMARY ====" + Environment.NewLine +
                        $"Name: {profile.FullName}" + Environment.NewLine +
                        $"ID Number: {profile.IDNumber}" + Environment.NewLine +
                        $"Age: {profile.Age}" + Environment.NewLine +
                        $"Citizenship: {profile.CitizenshipStatus}" + Environment.NewLine +
                        $"Validation: {profile.ValidateID()}" + Environment.NewLine +
                        $"Processed at: Home Affairs Digital Desk" + Environment.NewLine +
                        $"Timestamp: {DateTime.Now: yyyy/MM/dd HH:mm:ss}";
                }
            }
            catch (Exception ex)
            {
                // Display an error message if there is an exception during profile generation
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
