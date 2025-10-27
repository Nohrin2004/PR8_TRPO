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
using TRPO_8.Classes;

namespace TRPO_8.Pages
{
    /// <summary>
    /// Логика взаимодействия для PriemPacienta.xaml
    /// </summary>
    public partial class PriemPacienta : Page
    {
        public Pacient pat = new Pacient();
        public PriemPacienta(Pacient pacient)
        {
            InitializeComponent();
            pat = pacient;
            DataContext = pat;
            Loaded += MainPage_Loaded;
        }

        private void GoBackToMainFromPacient(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
        private void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAppointment();
            LoadInfo();
        }
        private void LoadInfo()
        {

            PacientInfoText.Text = $"{pat.LastName} {pat.Name} (ID: {pat.ID})";
        }

        private void LoadAppointment()
        {

            AppointmentHistoryListView.ItemsSource = pat.AppointmentStories
                .OrderByDescending(a => a.Date)
                .ToList();
        }

        private void ChangePatient_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(PriemDiagnos.Text))
            {


                MessageBox.Show("Введите диагноз");

                return;
            }

            var newAppointment = new Appoinment
            {

                Date = DateTime.Now,
                DoctorId = MainWindow.currentDoctor.ID,
                Diagnosis = PriemDiagnos.Text,
                Recommendations = PriemRecomend.Text


            };

            pat.AppointmentStories.Add(newAppointment);
            pat.SaveToFile();
            MessageBox.Show("Прием записан");
            LoadAppointment();
            PriemDiagnos.Text = "";
            PriemRecomend.Text = "";
        }
    }
}
