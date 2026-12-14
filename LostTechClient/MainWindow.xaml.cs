using LostTechClient.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;

namespace LostTechClient
{
    public partial class MainWindow : Window
    {
        private readonly HttpClient client = new()
        {
            BaseAddress = new Uri("http://localhost:5000/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        public MainWindow()
        {
            InitializeComponent();
            client.DefaultRequestHeaders.Add("X-Student-Id", "student12");

            // Автозагрузка данных при открытии окна
            Loaded += (s, e) => All_Click(null, null);
        }

        private async void All_Click(object sender, RoutedEventArgs e)
        {
            var response = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>("api/equipment");

            if (response == null || !response.Success)
            {
                MessageBox.Show(response?.Message ?? "Ошибка загрузки");
                return;
            }

            EquipmentGrid.ItemsSource = response.Data;
            StatusText.Text = "Получено записей: " + response.Data.Count;

            // Загрузка категорий
            var category = await client.GetFromJsonAsync<ApiResponse<List<string>>>("api/categories");
            if (category != null && category.Success && category.Data != null)
            {
                CategoryBox.ItemsSource = category.Data;
            }
        }

        private async void Available_Click(object sender, RoutedEventArgs e)
        {
            var response = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>("api/equipment/available");

            if (response == null || !response.Success)
            {
                MessageBox.Show(response?.Message ?? "Ошибка загрузки");
                return;
            }

            EquipmentGrid.ItemsSource = response.Data;
            StatusText.Text = "Получено записей: " + response.Data.Count;
        }

        private async void Rented_Click(object sender, RoutedEventArgs e)
        {
            var response = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>("api/equipment/rented");

            if (response == null || !response.Success)
            {
                MessageBox.Show(response?.Message ?? "Ошибка загрузки");
                return;
            }

            EquipmentGrid.ItemsSource = response.Data;
            StatusText.Text = "Получено записей: " + response.Data.Count;
        }

        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            string? category = CategoryBox.SelectedItem?.ToString() ?? CategoryBox.Text;

            if (string.IsNullOrWhiteSpace(category))
            {
                StatusText.Text = "Выберите или введите категорию";
                return;
            }

            string encodedCategory = Uri.EscapeDataString(category.Trim());

            var response = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>(
                $"api/equipment/search?category={encodedCategory}");

            if (response == null || !response.Success)
            {
                MessageBox.Show(response?.Message ?? "Ошибка поиска");
                return;
            }

            EquipmentGrid.ItemsSource = response.Data;
            StatusText.Text = "Получено записей: " + response.Data.Count;
        }

        private async void Filter_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(PriceBox.Text, out int price))
            {
                StatusText.Text = "Введите цену числом";
                return;
            }

            var response = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>(
                $"api/equipment/filter?maxPrice={price}");

            if (response == null || !response.Success)
            {
                MessageBox.Show(response?.Message ?? "Ошибка фильтрации");
                return;
            }

            EquipmentGrid.ItemsSource = response.Data;
            StatusText.Text = "Получено записей: " + response.Data.Count;
        }

        private async void Details_Click(object sender, RoutedEventArgs e)
        {
            var selected = EquipmentGrid.SelectedItem as Equipment;
            if (selected == null)
            {
                MessageBox.Show("Выберите запись в таблице");
                return;
            }

            var result = await client.GetFromJsonAsync<ApiResponse<Equipment>>($"api/equipment/{selected.Id}");
            if (result == null || !result.Success || result.Data == null)
            {
                MessageBox.Show(result?.Message ?? "Ошибка загрузки");
                return;
            }

            var item = result.Data;
            MessageBox.Show($"Название: {item.Title}\nОписание: {item.Description}\nЦена: {item.PricePerDay}");
        }

        private async void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(PriceInput.Text, out int price))
            {
                MessageBox.Show("Введите корректную цену");
                return;
            }

            var eq = new Equipment
            {
                Title = TitleInput.Text,
                Category = CategoryInput.Text,
                SerialNumber = SerialInput.Text,
                PricePerDay = price,
                Description = DescriptionInput.Text
            };

            var response = await client.PostAsJsonAsync("api/equipment", eq);
            var rezult = await response.Content.ReadFromJsonAsync<ApiResponse<Equipment>>();

            MessageBox.Show(rezult?.Message ?? "Нет ответа");
        }

        private async void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (EquipmentGrid.SelectedItem is not Equipment selected)
            {
                MessageBox.Show("Выберите запись для изменения");
                return;
            }

            if (!int.TryParse(PriceInput.Text, out int price))
            {
                MessageBox.Show("Введите корректную цену");
                return;
            }

            var eq = new Equipment
            {
                Title = TitleInput.Text,
                Category = CategoryInput.Text,
                SerialNumber = SerialInput.Text,
                PricePerDay = price,
                Description = DescriptionInput.Text
            };

            var response = await client.PutAsJsonAsync($"api/equipment/{selected.Id}", eq);
            var rezult = await response.Content.ReadFromJsonAsync<ApiResponse<Equipment>>();

            MessageBox.Show(rezult?.Message ?? "Нет ответа");

            // Обновляем список
            var response2 = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>("api/equipment");
            if (response2 != null && response2.Success)
            {
                EquipmentGrid.ItemsSource = response2.Data;
                StatusText.Text = "Получено записей: " + response2.Data.Count;
            }
        }

        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (EquipmentGrid.SelectedItem is not Equipment eq)
            {
                MessageBox.Show("Выберите запись для удаления");
                return;
            }

            var response = await client.DeleteAsync($"api/equipment/{eq.Id}");
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();

            MessageBox.Show(result?.Message ?? "Нет ответа");
            if (result == null || !result.Success)
                return;

            var response2 = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>("api/equipment");
            if (response2 != null && response2.Success)
            {
                EquipmentGrid.ItemsSource = response2.Data;
                StatusText.Text = "Получено записей: " + response2.Data.Count;
            }
        }

        private void EquipmentGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EquipmentGrid.SelectedItem is Equipment eq)
            {
                TitleInput.Text = eq.Title;
                CategoryInput.Text = eq.Category;
                SerialInput.Text = eq.SerialNumber;
                PriceInput.Text = eq.PricePerDay.ToString();
                DescriptionInput.Text = eq.Description;
            }
        }
    }
}


//немного использовал ИИ, ибо была проблема с кнопкой по цене
