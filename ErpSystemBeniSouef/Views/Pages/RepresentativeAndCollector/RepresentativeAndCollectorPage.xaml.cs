using AutoMapper;
using ErpSystemBeniSouef.Core.Contract;
using ErpSystemBeniSouef.ViewModel;
using Microsoft.Extensions.DependencyInjection;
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

namespace ErpSystemBeniSouef.Views.Pages.RepresentativeAndCollector
{
    /// <summary>
    /// Interaction logic for RepresentativeAndCollectorPage.xaml
    /// </summary>
    public partial class RepresentativeAndCollectorPage : Page
    {
        public RepresentativeAndCollectorPage()
        {
            InitializeComponent();
        }



        private void BtnCollector_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // خد الـ services من الـ AppHost (الـ DI Container)
                var supplierService = App.AppHost.Services.GetRequiredService<ICollector>();
                var mapper = App.AppHost.Services.GetRequiredService<IMapper>();

                // ابعتهم للصفحة
                var suppliersPage = new CollectorPage(supplierService, mapper);

                // افتح الصفحة
                MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(suppliersPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حصل خطأ أثناء تحميل صفحة الموردين: {ex.Message}");
            }

        }

        private void BtnRepresentative_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // خد الـ services من الـ AppHost (الـ DI Container)
                var supplierService = App.AppHost.Services.GetRequiredService<IRepresentative>();
                var mapper = App.AppHost.Services.GetRequiredService<IMapper>();

                // ابعتهم للصفحة
                var suppliersPage = new RepresentativePage(supplierService, mapper);

                // افتح الصفحة
                MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(suppliersPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حصل خطأ أثناء تحميل صفحة الموردين: {ex.Message}");
            }

        }

        private void BtnStorekeepers_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                // خد الـ services من الـ AppHost (الـ DI Container)
                var supplierService = App.AppHost.Services.GetRequiredService<IStoreKeeper>();
                var mapper = App.AppHost.Services.GetRequiredService<IMapper>();

                // ابعتهم للصفحة
                var suppliersPage = new StorekeepersPage(supplierService, mapper);

                // افتح الصفحة
                MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(suppliersPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حصل خطأ أثناء تحميل صفحة الموردين: {ex.Message}");
            }

        }
        private void BtnSuppliers_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // خد الـ services من الـ AppHost (الـ DI Container)
                var supplierService = App.AppHost.Services.GetRequiredService<ISupplier>();
                var mapper = App.AppHost.Services.GetRequiredService<IMapper>();

                // ابعتهم للصفحة
                var suppliersPage = new SuppliersPage(supplierService, mapper);

                // افتح الصفحة
                MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(suppliersPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حصل خطأ أثناء تحميل صفحة الموردين: {ex.Message}");
            }
        }


        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            var Dashboard = new ErpSystemBeniSouef.Views.Pages.Products.Dashboard();
            MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(Dashboard);

        }
    }
}
