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
            //Betoltes();
            mufajbetolt();
            mezokalap();
            //komment2
        }

        private void mezokalap()
        {
            TB_cim.Text = "";
            TB_kiadaseve.Text = "";
            TB_szerzo.Text = "";
            TB_keresescim.Text = "";
            CB_mufaj.ItemsSource=mufajlist;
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
                    mufajlist.Add("mind...");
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
        private bool Szame()
        {
            return true;
        }
    }
}
