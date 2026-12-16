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
            DG_tablazat.SelectedItem = null;
            ChB_kolcson.IsChecked = false;
            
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
                    string sqlHozzaad = "insert into konyvek(cim,szerzo,ev,mufaj,elerheto) Values (@c,@sz,@e,@m,@eler);";
                    MySqlCommand cmdHozzaad= new MySqlCommand(sqlHozzaad,conn);
                    cmdHozzaad.Parameters.AddWithValue("@c",TB_cim.Text);
                    cmdHozzaad.Parameters.AddWithValue("@sz",TB_szerzo.Text);
                    cmdHozzaad.Parameters.AddWithValue("@e",TB_kiadaseve.Text);
                    cmdHozzaad.Parameters.AddWithValue("@m",CB_mufaj.SelectedItem.ToString());
                    if (ChB_kolcson.IsChecked==true)
                    {
                    cmdHozzaad.Parameters.AddWithValue("@eler",1);
                    }
                    else
                    {
                    cmdHozzaad.Parameters.AddWithValue("@eler",0);
                    }
                    int result=cmdHozzaad.ExecuteNonQuery();
                    if (result == 0)
                    {
                        MessageBox.Show("nem lett hozzáadva", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    else
                    {
                        MessageBox.Show("A könyv hozzá let adva", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Information);
                        mezokalap();
                        Betoltes();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("problem " + ex.Message);
                }
            }
        }

        private void BT_modosit_Click(object sender, RoutedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    if (DG_tablazat.SelectedItem==null)
                    {
                        MessageBox.Show("Nincs kiválasztott elem", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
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
                    DataRowView dtr = (DataRowView)DG_tablazat.SelectedItem;
                    MessageBoxResult valasz = MessageBox.Show($"Biztosan mododsitot a(z) {dtr["cim"]} című könyvet?", "Módosítás megerősítése!", MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.No);
                    if (valasz != MessageBoxResult.Yes)
                    {
                        mezokalap();
                        return;
                    }
                    conn.Open();
                    string sqlModosit = "update konyvek set cim=@c,szerzo=@sz,ev=@e,mufaj=@m,elerheto=@eler where id=@id";
                    MySqlCommand cmdModosit = new MySqlCommand(sqlModosit, conn);
                    cmdModosit.Parameters.AddWithValue("@c", TB_cim.Text);
                    cmdModosit.Parameters.AddWithValue("@sz", TB_szerzo.Text);
                    cmdModosit.Parameters.AddWithValue("@e", TB_kiadaseve.Text);
                    cmdModosit.Parameters.AddWithValue("@m", CB_mufaj.SelectedItem.ToString());
                    cmdModosit.Parameters.AddWithValue("@id", dtr["id"]);
                    if (ChB_kolcson.IsChecked == true)
                    {
                        cmdModosit.Parameters.AddWithValue("@eler", 1);
                    }
                    else
                    {
                        cmdModosit.Parameters.AddWithValue("@eler", 0);
                    }

                    int result = cmdModosit.ExecuteNonQuery();
                    if (result == 0)
                    {
                        MessageBox.Show("nem lett módosítva", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    else
                    {
                        MessageBox.Show("A könyv módosítva lett", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Information);
                        mezokalap();
                        Betoltes();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("problem " + ex.Message);
                }    
            }
        }

        private void BT_torol_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (DG_tablazat.SelectedItem == null)
                {
                    MessageBox.Show("Nincs kiválasztott elem", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                DataRowView drv = (DataRowView)DG_tablazat.SelectedItem;
                MessageBoxResult valasz = MessageBox.Show($"Biztosan törlöd a(z) {drv["cim"]} című könyvet?", "Törlés megerősítése!", MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.No);
                if (valasz != MessageBoxResult.Yes) {mezokalap(); return; }
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string sqlTorol = "Delete from konyvek where id=@id;";
                    MySqlCommand cmdTorol = new MySqlCommand(sqlTorol, conn);
                    cmdTorol.Parameters.AddWithValue("@id", drv["id"]);
                    int result = cmdTorol.ExecuteNonQuery();
                    if (result == 1)
                    {
                        MessageBox.Show($"Sikeresen törölve a(z) {drv["cim"]} című könyv.", "Törlés állapota!", MessageBoxButton.OK, MessageBoxImage.Information);
                        mezokalap();
                        Betoltes();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("problem " + ex.Message);
            }
        }

        private void TB_keresescim_TextChanged(object sender, TextChangedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(TB_keresescim.Text))
                    {
                        mezokalap();
                        Betoltes();
                    }
                    else
                    {
                        conn.Open();
                        string sqlBetolt = $"Select * from konyvek where cim like '%{TB_keresescim.Text}%';";
                        MySqlDataAdapter adapter = new MySqlDataAdapter(sqlBetolt, conn);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        DG_tablazat.ItemsSource = dt.DefaultView;
                    }
                }
                catch ( Exception ex)
                {
                    MessageBox.Show("problem " + ex.Message);
                }
            }
            }

        private void CB_mufajszur_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    if (CB_mufajszur.SelectedIndex==0)
                    {
                        mezokalap();
                        Betoltes();
                    }
                    else
                    {
                        conn.Open();
                        string sqlBetolt = $"Select * from konyvek where mufaj ='{CB_mufajszur.SelectedItem}';";
                        MySqlDataAdapter adapter = new MySqlDataAdapter(sqlBetolt, conn);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        DG_tablazat.ItemsSource = dt.DefaultView;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("problem " + ex.Message);
                }
            }
        }
    }
}
