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
            dataGrid.Items.Refresh();
            string fajlba = JsonSerializer.Serialize(diakok);
            File.WriteAllText("diakok.json", fajlba);
        }
    }
}