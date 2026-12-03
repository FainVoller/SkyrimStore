using SkyrimArmoryNew;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SkyrimArmoryModern
{
    public partial class MainWindow : Window
    {
        private DatabaseHelper dbHelper;
        private List<Weapon> allWeapons;
        private List<Weapon> filteredWeapons;

        public MainWindow()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            LoadWeapons();
            PopulateTypeFilter();
        }

        private void LoadWeapons()
        {
            allWeapons = dbHelper.GetAllWeapons();
            ApplyFilters();
        }

        private void PopulateTypeFilter()
        {
            TypeFilterComboBox.Items.Clear();
            TypeFilterComboBox.Items.Add("Все типы");

            var types = allWeapons.Select(w => w.Type).Distinct().OrderBy(t => t);
            foreach (var type in types)
            {
                TypeFilterComboBox.Items.Add(type);
            }

            TypeFilterComboBox.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            string searchText = SearchTextBox.Text.ToLower();
            string selectedType = TypeFilterComboBox.SelectedItem?.ToString();

            filteredWeapons = allWeapons.AsEnumerable()
                .Where(w => string.IsNullOrEmpty(searchText) ||
                           w.Name.ToLower().Contains(searchText))
                .Where(w => selectedType == null ||
                           selectedType == "Все типы" ||
                           w.Type == selectedType)
                .ToList();

            WeaponsDataGrid.ItemsSource = filteredWeapons;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void TypeFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void AddWeaponButton_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditWeaponWindow(null);
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true)
            {
                LoadWeapons();
                PopulateTypeFilter();
            }
        }

        private void EditWeaponButton_Click(object sender, RoutedEventArgs e)
        {
            if (WeaponsDataGrid.SelectedItem is Weapon selectedWeapon)
            {
                var editWindow = new AddEditWeaponWindow(selectedWeapon);
                editWindow.Owner = this;
                if (editWindow.ShowDialog() == true)
                {
                    LoadWeapons();
                    PopulateTypeFilter();
                }
            }
            else
            {
                MessageBox.Show("Выберите оружие для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteWeaponButton_Click(object sender, RoutedEventArgs e)
        {
            if (WeaponsDataGrid.SelectedItem is Weapon selectedWeapon)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить '{selectedWeapon.Name}'?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    dbHelper.DeleteWeapon(selectedWeapon.Id);
                    LoadWeapons();
                    PopulateTypeFilter();
                }
            }
            else
            {
                MessageBox.Show("Выберите оружие для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}