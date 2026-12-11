using System.IO;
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
using System.Text.Json;
using System.Text.Encodings.Web;

namespace Diakok
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Diak> diakok = new List<Diak>();
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }
        private void Load()
        {
            
            
                string diakokstring = File.ReadAllText("diakok.json");
                
                diakok = JsonSerializer.Deserialize<List<Diak>>(diakokstring); 
                      
                dataGrid.ItemsSource = diakok;
            
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            Diak uj = new Diak(new Nev(vezetek.Text, kereszt.Text), telefon.Text, email.Text, int.Parse(zsebpenz.Text), telefontipus.Text);
            diakok.Add(uj);
            kiiras();
        }

        private void kiiras()
        {
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(diakok);
            File.WriteAllText("diakok.json", fajlba);
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            if(dataGrid.SelectedItem is Diak)
            {
                var d = dataGrid.SelectedItem as Diak;
                diakok.Remove(d);
                kiiras();
            }
        }

        private void modositas(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                var d = dataGrid.SelectedItem as Diak;

                d.név.vezetéknév = vezetek.Text;
                d.név.keresztnév = kereszt.Text;
                d.telefonszám = telefon.Text;
                d.emailcím = email.Text;
                d.zsebpénz = int.Parse(zsebpenz.Text);
                d.telefonTípus = telefontipus.Text;
                kiiras();
            }
        }

        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                var d = dataGrid.SelectedItem as Diak;

                vezetek.Text = d.név.vezetéknév;
                kereszt.Text = d.név.keresztnév;
                telefon.Text = d.telefonszám;
                email.Text = d.emailcím;
                zsebpenz.Text = d.zsebpénz.ToString();
                telefontipus.Text = d.telefonTípus;
            }
        }
    }
}