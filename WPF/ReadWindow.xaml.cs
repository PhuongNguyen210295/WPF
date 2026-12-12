using System;
using System.Linq;
using System.Windows;

namespace WPF
{
    /// <summary>Shows every person in the database.</summary>
    public partial class ReadWindow : Window
    {
        public ReadWindow()
        {
            InitializeComponent();
        }

        private void Display_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = new NABAEntities4())
                {
                    DataDisplay.ItemsSource = db.People.OrderBy(p => p.Id).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the data:\n" + ex.Message, "Load failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CloseDisplay_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
