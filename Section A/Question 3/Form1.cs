using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Question_3
{
    public partial class Form1 : Form
    {
        // List that holds the current programming languages added by the user.
        private List<string> languages = new List<string>();
        // Text shown in the txtLanguage textbox when it is empty (placeholder behavior).
        private const string PlaceholderText = "Enter programming language";

        public Form1()
        {
            InitializeComponent();
            // Set up the panel to allow scrolling and have a visible border for better UX
            pnlLanguage.AutoScroll = true;
            pnlLanguage.BorderStyle = BorderStyle.FixedSingle;

            // Wire up Enter/Leave events to implement placeholder behavior
            txtLanguage.Enter += TxtLanguage_Enter;
            txtLanguage.Leave += TxtLanguage_Leave;

            // Ensure placeholder is set after the form is shown so initial focus doesn't hide it
            this.Shown += Form1_Shown;
        }

        // Called once the form has been shown. Ensures the placeholder text is visible
        // by clearing the initial focus and applying the placeholder if the textbox is empty
        private void Form1_Shown(object sender, EventArgs e)
        {
            // Remove focus from textbox so placeholder is visible by default
            this.ActiveControl = null;
            // Set placeholder in case the textbox starts empty
            SetPlaceholder();
        }

        // Handler for the Add button. Validates input, prevents duplicates, adds
        // the language to the internal list and displays a label in the panel
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string language = GetLanguageInput();

            // Prevent empty input
            if (string.IsNullOrWhiteSpace(language))
            {
                MessageBox.Show("Please enter a programming language.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Prevent duplicates
            if (languages.Contains(language, StringComparer.OrdinalIgnoreCase))
            {
                MessageBox.Show($"'{language}' is already in the list.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Add language to list
            languages.Add(language);

            // Create and display label for the added language
            string displayText = $"{language}";

            Label languageLabel = new Label();
            languageLabel.Text = displayText;

            // Match the pictured font: larger, clean sans-serif and autosized
            languageLabel.Font = new Font("Calibri", 12F, FontStyle.Regular);
            languageLabel.AutoSize = true;
            languageLabel.ForeColor = Color.Black;

            // Calculate Y position for vertical stacking
            int yPosition = pnlLanguage.Controls.Count * 20;
            languageLabel.Location = new Point(10, yPosition);

            // Add to panel
            pnlLanguage.Controls.Add(languageLabel);

            // Clear input and show placeholder
            txtLanguage.Text = string.Empty;
            SetPlaceholder();
            // Remove focus so placeholder remains visible
            this.ActiveControl = null;
        }

        // Handler for the Remove button. Confirms and removes the language from
        // the internal list and the UI, then displays a removal notice with time
        private void BtnRemove_Click(object sender, EventArgs e)
        {
            string language = GetLanguageInput();

            // Prevent empty input
            if (string.IsNullOrWhiteSpace(language))
            {
                MessageBox.Show("Please enter a programming language to remove.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if language exists
            if (!languages.Contains(language, StringComparer.OrdinalIgnoreCase))
            {
                MessageBox.Show($"'{language}' is not in the list.", "Language Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Confirm removal
            DialogResult result = MessageBox.Show($"Are you sure you want to remove '{language}'?", "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Remove from languages list (case-insensitive)
                string languageToRemove = languages.FirstOrDefault(l => string.Equals(l, language, StringComparison.OrdinalIgnoreCase));
                languages.Remove(languageToRemove);

                // Remove the label from the panel
                Label labelToRemove = pnlLanguage.Controls.OfType<Label>()
                    .FirstOrDefault(l => l.Text.StartsWith(languageToRemove, StringComparison.OrdinalIgnoreCase));

                if (labelToRemove != null)
                {
                    pnlLanguage.Controls.Remove(labelToRemove);

                    // Recalculate positions for remaining labels
                    int yPos = 0;
                    foreach (Label lbl in pnlLanguage.Controls.OfType<Label>())
                    {
                        lbl.Location = new Point(10, yPos);
                        yPos += 30;
                    }
                }

                // Clear input and show placeholder
                txtLanguage.Text = string.Empty;
                SetPlaceholder();
                // Remove focus so placeholder remains visible
                this.ActiveControl = null;
                // Show removal notice with timestamp
                lblNotice.Font = new Font(lblNotice.Font, FontStyle.Italic);
                string timestampdeleted = DateTime.Now.ToString("dd MMM yyyy HH:mm:ss");
                lblNotice.Text = $"Removed '{languageToRemove}' at {timestampdeleted}";
            }
        }

        // Returns the trimmed text entered by the user, but treats the placeholder
        // as empty input
        private string GetLanguageInput()
        {
            if (string.Equals(txtLanguage.Text, PlaceholderText, StringComparison.OrdinalIgnoreCase) && txtLanguage.ForeColor == Color.Gray)
                return string.Empty;

            return txtLanguage.Text.Trim();
        }

        // Sets the placeholder text in the textbox when it is empty
        private void SetPlaceholder()
        {
            if (string.IsNullOrWhiteSpace(txtLanguage.Text))
            {
                txtLanguage.Text = PlaceholderText;
                txtLanguage.ForeColor = Color.Gray;
            }
        }

        // Clears the placeholder if it is currently shown so the user can type
        private void RemovePlaceholder()
        {
            if (string.Equals(txtLanguage.Text, PlaceholderText, StringComparison.OrdinalIgnoreCase) && txtLanguage.ForeColor == Color.Gray)
            {
                txtLanguage.Text = string.Empty;
                txtLanguage.ForeColor = Color.Black;
            }
        }

        // Event handler: when the textbox receives focus, remove the placeholder
        // so the user can begin typing
        private void TxtLanguage_Enter(object sender, EventArgs e)
        {
            RemovePlaceholder();
        }

        // Event handler: when the textbox loses focus, restore the placeholder
        // if no text was entered
        private void TxtLanguage_Leave(object sender, EventArgs e)
        {
            SetPlaceholder();
        }
    }
}
