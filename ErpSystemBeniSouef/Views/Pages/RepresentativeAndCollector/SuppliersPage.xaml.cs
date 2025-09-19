using AutoMapper;
using ErpSystemBeniSouef.Core.Contract;
using ErpSystemBeniSouef.Core.DTOs.MainAreaDtos;
using ErpSystemBeniSouef.Core.DTOs.SubAreaDtos;
using ErpSystemBeniSouef.Core.DTOs.SupplierDto;
using ErpSystemBeniSouef.Dtos.MainAreaDto;
using ErpSystemBeniSouef.Service.MainAreaServices;
using ErpSystemBeniSouef.Service.SubAreaServices;
using ErpSystemBeniSouef.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for SuppliersPage.xaml
    /// </summary>
    public partial class SuppliersPage : Page
    {
        private readonly ISupplier _supplier;
        private readonly IMapper _mapper;
        ObservableCollection<SupplierDto> observalSupplierDto = new ObservableCollection<SupplierDto>();
        ObservableCollection<SupplierDto> observalSupplierforFilter = new ObservableCollection<SupplierDto>();
        IReadOnlyList<SupplierDto> supplierDto = new List<SupplierDto>();
        public SuppliersPage(ISupplier supplier, IMapper mapper)
        {
            InitializeComponent();
            _supplier = supplier; 
            _mapper = mapper;

            Loaded += async (s, e) =>
            { await LoadMainRegions(); };
            dgCollectors.ItemsSource = observalSupplierDto;
        }


        #region My Supplir
        private async Task LoadMainRegions()
        {
            try
            {
                supplierDto = await _supplier.GetAllAsync();

                observalSupplierDto.Clear();

                if (supplierDto != null && supplierDto.Any())
                {
                    foreach (var item in supplierDto)
                    {
                        observalSupplierDto.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حصل خطأ أثناء تحميل الموردين: {ex.Message}");
            }
        }

        #endregion

        #region Add Btn Region

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string inputSupplirName = txtSupplierName.Text;
           
            if (string.IsNullOrWhiteSpace(inputSupplirName))
            {
                MessageBox.Show("من فضلك ادخل بيانات صحيحة في كل الحقول");
                return;
            }

             CreateSupplierDto newSupplirArea = new CreateSupplierDto()
            {
                Name = txtSupplierName.Text.Trim(),
               
            };
            SupplierDto createdSupplier = _supplier.Create(newSupplirArea);

            if (createdSupplier != null)
            {
                MessageBox.Show(" تم إضافة المورد بنجاح");
               
                observalSupplierDto.Add(createdSupplier); 
            }
            else
            {
                MessageBox.Show(" حصل خطأ أثناء الإضافة");
            }


        }

        #endregion

        #region  Delete Btn Region

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            

            if (dgCollectors.SelectedItems.Count == 0)
            {
                MessageBox.Show("من فضلك اختر علي الاقل صف قبل الحذف");
                return;
            }

            List<SupplierDto> selectedItemsDto = dgCollectors.SelectedItems.Cast<SupplierDto>().ToList();
            int deletedCount = 0;
            foreach (var item in selectedItemsDto)
            {
                bool success = _supplier.SoftDelete(item.Id);
                if (success)
                {
                    observalSupplierDto.Remove(item);
                    deletedCount++;
                }
            }

            if (deletedCount > 0)
            {
                string ValueOfString = "مورد";
                if (deletedCount > 1)
                    ValueOfString = "موردين";
                MessageBox.Show($"تم حذف {deletedCount} {ValueOfString} أساسية");
            }
            else
            {
                MessageBox.Show("لم يتم حذف أي مورد أساسية بسبب خطأ ما");
            }
        }

        #endregion

        #region My Supplir Search 

        private void SearchByItemTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var query = SearchByItemTextBox.Text?.ToLower() ?? "";

            // فلترة النتائج
            var filtered = observalSupplierDto
                .Where(i => i.Name != null && i.Name.ToLower().Contains(query))
                .ToList();
            // تحديث الـ DataGrid
            observalSupplierforFilter.Clear();
            foreach (var item in filtered)
            {
                observalSupplierforFilter.Add(item);
            }

            // تحديث الاقتراحات
            var suggestions = filtered.Select(i => i.Name);
            if (suggestions.Any())
            {
                SuggestionsItemsListBox.ItemsSource = suggestions;
                dgCollectors.ItemsSource = filtered;
                SuggestionsPopup.IsOpen = true;
            }
            else
            {
                SuggestionsPopup.IsOpen = false;
            }

        }

        #endregion

        #region Suggestions Items List Box Region

        private void SuggestionsItemsListBoxForText_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SuggestionsItemsListBox.SelectedItem != null)
            {
                string fullname = (string)SuggestionsItemsListBox.SelectedItem;
                SearchByItemTextBox.Text = fullname;
                SuggestionsPopup.IsOpen = false;

                // فلترة DataGrid بالاختيار
                var filtered = observalSupplierDto
                    .Where(i => i.Name == fullname)
                    .ToList();

                observalSupplierforFilter.Clear();
                foreach (var item in filtered)
                {
                    observalSupplierforFilter.Add(item);
                }
            }
        }
        #endregion

        #region dgMainRegions_SelectionChanged Region

        private void dgCollectors_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgCollectors.SelectedItem is SupplierDto selected)
            {
                txtSupplierName.Text = selected.Name;
                editBtn.Visibility = Visibility.Visible;
            }
        }


        #endregion

        #region My updateSupplir

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgCollectors.SelectedItem is not SupplierDto selected)
            {
                MessageBox.Show("من فضلك اختر مورد للتعديل");
                return;
            }

            string newName = txtSupplierName.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName))
            {
                MessageBox.Show("من فضلك أدخل اسم المورد");
                return;
            }

            if (observalSupplierDto.Any(m => m.Name == newName && m.Id != selected.Id))
            {
                MessageBox.Show("الاسم مستخدم بالفعل");
                return;
            }

            var updateDto = new UpdateSupplierDto
            {
                Id = selected.Id,
                Name = newName
            };

            bool success = _supplier.Update(updateDto);

            if (success)
            {
                selected.Name = newName; // عدل نفس العنصر
                dgCollectors.Items.Refresh();
                MessageBox.Show("تم تعديل المورد بنجاح");
            }
            else
            {
                MessageBox.Show("حدث خطأ أثناء التعديل");
            }
        }

        #endregion

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            var Dashboard = new RepresentativeAndCollectorPage();
            MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(Dashboard);

        }
    }
}
