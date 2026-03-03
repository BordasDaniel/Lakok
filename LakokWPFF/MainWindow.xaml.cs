using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LakokWPFF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        static ObservableCollection<LakokCLI.Lako> lakok = [];

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                lakok = new ObservableCollection<LakokCLI.Lako>(LakokCLI.Program.Beolvas());
                dataGrid.ItemsSource = lakok;

                MessageBox.Show("Sikeres beolvasás!");
            } catch (Exception ex)
            {
                MessageBox.Show($"Sikertelen beolvasás: {ex.Message}");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(areaTextBox.Text) && !string.IsNullOrEmpty(nameTextBox.Text) && !string.IsNullOrEmpty(addressTextBox.Text) && !string.IsNullOrEmpty(residentsTextBox.Text))
            {
                try
                {
                    int area = int.Parse(areaTextBox.Text);
                    int residents = int.Parse(residentsTextBox.Text);
                    LakokCLI.Lako newLako = new(addressTextBox.Text, residents, nameTextBox.Text, area, 0);
                    lakok.Add(newLako);

                    MessageBox.Show("Sikeres hozzáadás!");
                } catch (Exception ex)
                {
                    MessageBox.Show($"Hiba történt a hozzáadás során: {ex.Message}");
                }
            } else
            {
                MessageBox.Show("Kérem töltse ki az összes mezőt!");
            }
        }

        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is LakokCLI.Lako selectedLako)
            {
                areaTextBox.Text = selectedLako.LakasMeret.ToString();
                nameTextBox.Text = selectedLako.Tulaj.ToString();
                addressTextBox.Text = selectedLako.Cim.ToString();
                residentsTextBox.Text = selectedLako.LakokSzama.ToString();
            }
              
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedIndex != null)
            {
                lakok[dataGrid.SelectedIndex].Tartozas = 0;
                MessageBox.Show("Sikeres tartozás rendezés!");
                dataGrid.ItemsSource = null;
                dataGrid.ItemsSource = lakok;


            } else
            {
                MessageBox.Show("Kérem válasszon ki egy lakót a törléshez!");
            }
        }
    }
}