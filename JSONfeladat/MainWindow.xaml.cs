using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace JSONfeladat
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public class Diak
    {

        public Nev név { get; set; }
        public string telefonszám { get; set; }
        public string emailcím { get; set; }
        public int zsebpénz { get; set; }
        public string telefonTípus { get; set; }
        public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefonTípus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpénz = zsebpénz;
            this.telefonTípus = telefonTípus;
        }
    }

    public class Nev
    {
        public string keresztnév { get; set; }
        public string vezetéknév { get; set; }

        public override string ToString()
        {
            return $"{vezetéknév} {keresztnév}";
        }

        public Nev(string keresztnév, string vezetéknév)
        {
            this.keresztnév = keresztnév;
            this.vezetéknév = vezetéknév;
        }
    }


    public partial class MainWindow : Window
    {
        List<Diak> diakok = new List<Diak>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string jsonfile = File.ReadAllText("diakok.json");
            MessageBox.Show(jsonfile);
            diakok = JsonSerializer.Deserialize<List<Diak>>(jsonfile);
            dg.ItemsSource = diakok;
        }
        private void jsonkiiras(List<Diak> lista)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fileba = JsonSerializer.Serialize<List<Diak>>(lista, options);
            File.WriteAllText("diakok.json", fileba);
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                Nev nev = new Nev(kernev.Text, veznev.Text);
                Diak ujdiak = new Diak(nev, telszam.Text, email.Text, int.Parse(zsebpenz.Text), telefontipus.Text);
                diakok.Add(ujdiak);
                dg.Items.Refresh();
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                string fajlba = JsonSerializer.Serialize<List<Diak>>(diakok, options);
                File.WriteAllText("diakok.json", fajlba);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void torles(object sender, RoutedEventArgs e)
        {
            if (dg.SelectedItem is Diak)
            {
                diakok.Remove((Diak)dg.SelectedItem);
                dg.Items.Refresh();
                jsonkiiras(diakok);
            }
        }
        private void betoltes(object sender, SelectionChangedEventArgs e)
        {
            if (dg.SelectedItem is Diak)
            {
                Diak diak = (Diak)dg.SelectedItem;
                kernev.Text = diak.név.keresztnév;
                veznev.Text = diak.név.vezetéknév;
                telszam.Text = diak.telefonszám;
                email.Text = diak.emailcím;
                zsebpenz.Text = diak.zsebpénz.ToString();
                if (diak.telefonTípus.ToLower() == "android")
                {
                    telefontipus.SelectedIndex = 0;
                }
                else if (diak.telefonTípus.ToLower() == "ios" || diak.telefonTípus.ToLower() == "iphone")
                {
                    telefontipus.SelectedIndex = 1;
                }
                else
                {
                    telefontipus.SelectedIndex = 2;
                }
            }
        }
        private void modositas(object sender, RoutedEventArgs e)
        {
            torles(sender, e);
            hozzaadas(sender, e);
            kernev.Text = "";
            veznev.Text = "";
            telszam.Text = "";
            email.Text = "";
            zsebpenz.Text = "";
            telefontipus.SelectedIndex = -1;
        }
    }
}