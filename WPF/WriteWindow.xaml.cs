using System;
using System.Linq;
using System.Windows;

namespace WPF
{
    /// <summary>Form for adding a person to the database.</summary>
    public partial class WriteWindow : Window
    {
        private const int MaxNameLength = 50; // matches the nvarchar(50) columns

        public WriteWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string firstName = FirstName.Text.Trim();
            string lastName = LastName.Text.Trim();

            if (firstName.Length == 0 || lastName.Length == 0)
            {
                MessageBox.Show("Please enter both a first and a last name.", "Missing name",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (firstName.Length > MaxNameLength || lastName.Length > MaxNameLength)
            {
                MessageBox.Show($"Names can be at most {MaxNameLength} characters.", "Name too long",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new NABAEntities4())
                {
                    // Next free id: one more than the largest existing id (0 when the table is empty).
                    // Using Count() instead would reuse an id after a row is deleted.
                    int nextId = (db.People.Max(p => (int?)p.Id) ?? -1) + 1;
                    db.People.Add(new Person { Id = nextId, Firstname = firstName, Lastname = lastName });
                    db.SaveChanges();
                }
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The person could not be saved:\n" + ex.Message, "Save failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
