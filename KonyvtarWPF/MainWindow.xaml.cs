using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MySqlConnector;
using System.Data;

namespace KonyvtarWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        string connString = "server=localhost;user=root;password=;database=konyvtar_db;";
        List<string> mufajlist = new List<string>();
        public MainWindow()
        {
            InitializeComponent();
            Betoltes();
            mufajbetolt();
            mezokalap();
            //teszt3

        }

        private void mezokalap()
        {
            TB_cim.Text = "";
            TB_kiadaseve.Text = "";
            TB_szerzo.Text = "";
            TB_keresescim.Text = "";
            CB_mufaj.ItemsSource=mufajlist;
            CB_mufaj.SelectedIndex = 0;
            CB_mufajszur.ItemsSource=mufajlist;
            CB_mufajszur.SelectedIndex=0;
            
        }

        private void mufajbetolt()
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sqlMufaj = "SELECT DISTINCT mufaj FROM `konyvek` WHERE 1;";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(sqlMufaj, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    mufajlist.Add("minden mufaj");
                    foreach (DataRow sor in dt.Rows)
                    {
                        mufajlist.Add(sor["mufaj"].ToString());

                    }

                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("problem " + ex.Message);
                }
            }
        }

            private void Betoltes()
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                    try
                    {
                        conn.Open();
                        string sqlBetolt = "Select * from konyvek;";
                        MySqlDataAdapter adapter = new MySqlDataAdapter(sqlBetolt, conn);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        DG_tablazat.ItemsSource = dt.DefaultView;

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("problem " + ex.Message);
                    }
            }
        private bool Szame(string szoveg)
        {
            return int.TryParse(szoveg, out int szam);
        }

        private void DG_tablazat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DG_tablazat.SelectedItem == null)
            {
                return;
            }
            DataRowView drv = DG_tablazat.SelectedItem as DataRowView;
            TB_cim.Text = drv["cim"].ToString();
            TB_kiadaseve.Text = drv["ev"].ToString();
            TB_szerzo.Text = drv["szerzo"].ToString();
            CB_mufaj.SelectedItem = drv["mufaj"].ToString();
        }

        private void BT_alaphelyzet_Click(object sender, RoutedEventArgs e)
        {
            mezokalap();
        }

        private void BT_hozzaad_Click(object sender, RoutedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connString)) {
                try
                {
                    if (string.IsNullOrWhiteSpace(TB_cim.Text) || string.IsNullOrWhiteSpace(TB_szerzo.Text))
                    {
                        MessageBox.Show("toltsd ki minden mezőt");
                        return;
                    }
                    else if (!Szame(TB_kiadaseve.Text))
                    {
                        MessageBox.Show("az ev szam legyen");
                        return;
                    }
                    if (CB_mufaj.SelectedIndex == 0)
                    {
                        MessageBox.Show("valasz mufajt");
                        return;
                    }
                    conn.Open();
                    string sqlHozzaad = "insert into konyvek(cim,szerzo,ev,mufaj) Values (@c,@sz,@e,@m);";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("problem " + ex.Message);
                }
            }
        }
    }
}
