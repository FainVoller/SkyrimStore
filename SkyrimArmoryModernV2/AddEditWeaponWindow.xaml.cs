using SkyrimArmoryNew;
using System.Windows;
using System.Windows.Controls;

namespace SkyrimArmoryModern
{
    public partial class AddEditWeaponWindow : Window
    {
        private Weapon weaponToEdit;
        private DatabaseHelper dbHelper;

        public AddEditWeaponWindow(Weapon weapon)
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            weaponToEdit = weapon;

            if (weapon != null)
            {
                Title = "Редактировать оружие";
                NameTextBox.Text = weapon.Name;

                foreach (ComboBoxItem item in TypeComboBox.Items)
                {
                    if (item.Content.ToString() == weapon.Type)
                    {
                        TypeComboBox.SelectedItem = item;
                        break;
                    }
                }

                DamageTextBox.Text = weapon.Damage.ToString();
                WeightTextBox.Text = weapon.Weight.ToString();
                ValueTextBox.Text = weapon.Value.ToString();
                DescriptionTextBox.Text = weapon.Description;
            }
            else
            {
                Title = "Добавить оружие";
                TypeComboBox.SelectedIndex = 0;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название оружия", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (TypeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип оружия", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int damage;
            if (!int.TryParse(DamageTextBox.Text, out damage))
            {
                MessageBox.Show("Урон должен быть числом", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            double weight;
            if (!double.TryParse(WeightTextBox.Text, out weight))
            {
                MessageBox.Show("Вес должен быть числом", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int value;
            if (!int.TryParse(ValueTextBox.Text, out value))
            {
                MessageBox.Show("Цена должна быть числом", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var weapon = new Weapon
            {
                Name = NameTextBox.Text,
                Type = (TypeComboBox.SelectedItem as ComboBoxItem).Content.ToString(),
                Damage = damage,
                Weight = weight,
                Value = value,
                Description = DescriptionTextBox.Text
            };

            if (weaponToEdit != null)
            {
                weapon.Id = weaponToEdit.Id;
                dbHelper.UpdateWeapon(weapon);
            }
            else
            {
                dbHelper.AddWeapon(weapon);
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}