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

namespace Rad_sa_studentima
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static DataClasses1DataContext dt = new DataClasses1DataContext();
        public MainWindow()
        {
            InitializeComponent();
            PuniCombo();
        }

        private void PuniCombo()
        {
            var predmet = from p in dt.Predmets
                          select p;
            ComboBox1.ItemsSource = predmet;
        }

        private void PuniDataGrid()
        {
            var student = from s in dt.Students
                          join p in dt.Prijavas
                          on s.StudentID equals p.StudentID
                          where p.PredmetID == ((Predmet)ComboBox1.SelectedItem).PredmetID
                          select new { s.Ime, s.Prezime, s.GodinaUpisa, p.StudentID, p.PredmetID, p.Ocena };
            DataGrid1.ItemsSource = student;
            txtUkupno.Text = "Ukupno: " + student.Count();
        }

        private void ComboBox1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            PuniDataGrid();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            GroupBox1.IsEnabled = true;

            var selektovanRed = DataGrid1.SelectedItem;
            if( selektovanRed == null)
            {
                MessageBox.Show("Niste selektovali prijavu!");
            }
            else
            {
                dynamic red = selektovanRed;
                tbIzmeniPredmetID.Text = red.PredmetID.ToString();  
                tbIzmeniStudentID.Text = red.StudentID.ToString();
                tbIzmeniOcena.Text = red.Ocena.ToString();

                rbMaxOcena.IsChecked = false;
                rbMinOcena.IsChecked = false;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int novaOcena = 0;
            
            if(!int.TryParse(tbIzmeniStudentID.Text, out int studentId) ||
               !int.TryParse(tbIzmeniPredmetID.Text, out int predmetId))
            {
                MessageBox.Show("Greska!");
                return;
            }
            if(!int.TryParse(tbIzmeniOcena.Text, out novaOcena))
            {
                MessageBox.Show("Unesite brojcanu vrednost!");
                return;
            }
            else if(novaOcena < 5 ||  novaOcena > 10) 
            {
                MessageBox.Show("Unesite brojcanu vrednost izmedju 5 i 10!");
                return;
            }
                var prijava = (from p in dt.Prijavas
                               where p.StudentID == studentId && p.PredmetID == predmetId
                               select p).FirstOrDefault();
            if( prijava != null )
            {
                try
                {
                    prijava.Ocena = novaOcena;
                    dt.SubmitChanges();
                    MessageBox.Show("Uspesno promenjena ocena!");
                    PuniDataGrid();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message); return;
                }
            }
            else
            {
                MessageBox.Show("Nema prijave!");
            }

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbUnesiStudentID.Text, out int studentId) ||
             !int.TryParse(tbUnesiPredmetID.Text, out int predmetId) ||
             !int.TryParse(tbUnesiOcena.Text, out int ocena))
            {
                MessageBox.Show("Greska!");
                return;
            }
            
            var novaPrijava = (from p in dt.Prijavas
                               where p.StudentID == studentId && p.PredmetID==predmetId
                               select p).FirstOrDefault();
            if( novaPrijava == null )
            {
                try
                {
                    Prijava nova = new Prijava();
                    nova.StudentID = studentId;
                    nova.PredmetID = predmetId;
                    nova.Ocena = ocena;
                    dt.Prijavas.InsertOnSubmit(nova);
                    dt.SubmitChanges();
                    MessageBox.Show("Uspesna prijava!");
                    PuniDataGrid();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message); return;
                }
            }
            else
            {
                MessageBox.Show("Nema nove prijave!");
            }

        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            GrBoxObrisi.IsEnabled = true;

        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbObrisiStudentID.Text, out int studentId) ||
            !int.TryParse(tbObrisiPredmetID.Text, out int predmetId))
            {
                MessageBox.Show("Greska!");
                return;
            }
            var brisiPrijavu = (from p in dt.Prijavas
                                where p.StudentID == studentId &&  p.PredmetID == predmetId
                                select p).FirstOrDefault();
            if(brisiPrijavu != null)
            {
                dt.Prijavas.DeleteOnSubmit(brisiPrijavu);
                dt.SubmitChanges();
                MessageBox.Show("Uspesno obrisano!");
                PuniDataGrid();
            }
            else
            {
                MessageBox.Show("Nema prijave za brisanje!");
            }
        }
    }
}
