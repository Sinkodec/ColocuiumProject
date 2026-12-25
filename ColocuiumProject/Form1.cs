using System;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ColocuiumProject
{
    public partial class Form1 : Form
    {
        private const int MaxDays = 31;
        private string[] dates = new string[MaxDays];
        private double[] temperaturesCelsius = new double[MaxDays];
        private int count = 0;

        private string initialTempHint = "";

        public Form1()
        {
            InitializeComponent();
            BindEvents();
        }

        private void BindEvents()
        {
            // Запоминаем любой текст-подсказку, который вписан в поле температуры в дизайнере
            initialTempHint = txtTemp.Text;

            // Привязка кнопок и клавиши Enter
            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            txtDate.KeyDown += Input_KeyDown;
            txtTemp.KeyDown += Input_KeyDown;

            // Переключатели °C / °F и флажок
            rbCelsius.CheckedChanged += FilterOrUnit_Changed;
            rbFahrenheit.CheckedChanged += FilterOrUnit_Changed;
            chkFrostOnly.CheckedChanged += FilterOrUnit_Changed;

            // Автоочистка подсказки при клике в поле температуры
            txtTemp.Enter += (s, e) =>
            {
                if (!string.IsNullOrEmpty(initialTempHint) && txtTemp.Text == initialTempHint)
                {
                    txtTemp.Clear();
                    txtTemp.ForeColor = SystemColors.WindowText;
                }
            };
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            txtDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
            UpdateUI();
        }

        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AddRecord();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            AddRecord();
        }

        // Проверка и добавление новой записи
        private void AddRecord()
        {
            if (count >= MaxDays)
            {
                MessageBox.Show("Нельзя добавить больше 31 дня!", "Ограничение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string dateInput = txtDate.Text.Trim();
            if (!IsValidDate(dateInput))
            {
                MessageBox.Show("Введите корректную дату в формате ДД.ММ.ГГГГ (например, 25.12.2026).", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDate.Focus();
                return;
            }

            if (IsDuplicateDate(dateInput))
            {
                MessageBox.Show("Запись с такой датой уже существует!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDate.Focus();
                return;
            }

            if (!TryParseTemperature(txtTemp.Text, out double tempC))
            {
                MessageBox.Show("Температура должна быть числом от -60 до +60 (не более 1 знака после запятой).", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTemp.Focus();
                return;
            }

            dates[count] = dateInput;
            temperaturesCelsius[count] = tempC;
            count++;

            txtTemp.Clear();
            txtTemp.Focus();
            UpdateUI();
        }

        // Проверка корректности даты
        private bool IsValidDate(string dateStr)
        {
            return DateTime.TryParseExact(dateStr, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
        }

        // Проверка на дубликат даты
        private bool IsDuplicateDate(string dateStr)
        {
            for (int i = 0; i < count; i++)
            {
                if (dates[i] == dateStr) return true;
            }
            return false;
        }

        // Валидация температуры (-60..+60, до 1 знака после запятой)
        private bool TryParseTemperature(string input, out double result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;

            string trimmed = input.Trim();
            if (!Regex.IsMatch(trimmed, @"^[+-]?\d+([.,]\d)?$")) return false;

            string normalized = trimmed.Replace(',', '.');
            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out result)) return false;

            return result >= -60.0 && result <= 60.0;
        }

        // Удаление выбранного дня
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (count == 0)
            {
                MessageBox.Show("Список пуст. Нечего удалять.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (lstDays.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите день из списка для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int actualIndex = GetActualIndexFromSelected();
            if (actualIndex == -1) return;

            DialogResult confirm = MessageBox.Show(
                $"Удалить запись за {dates[actualIndex]}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                RemoveAt(actualIndex);
                UpdateUI();
            }
        }

        // Поиск реального индекса в массиве с учетом фильтра морозных дней
        private int GetActualIndexFromSelected()
        {
            int visibleIdx = 0;
            for (int i = 0; i < count; i++)
            {
                if (chkFrostOnly.Checked && temperaturesCelsius[i] >= 0) continue;
                if (visibleIdx == lstDays.SelectedIndex) return i;
                visibleIdx++;
            }
            return -1;
        }

        // Сдвиг элементов параллельных массивов при удалении
        private void RemoveAt(int index)
        {
            for (int i = index; i < count - 1; i++)
            {
                dates[i] = dates[i + 1];
                temperaturesCelsius[i] = temperaturesCelsius[i + 1];
            }
            count--;
        }

        // Полная очистка списка через меню
        private void MenuClearList_Click(object sender, EventArgs e)
        {
            if (count == 0)
            {
                MessageBox.Show("Список уже пуст.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Вы уверены, что хотите полностью очистить список дней?",
                "Подтверждение очистки",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                count = 0;
                UpdateUI();
            }
        }

        // Окно "О программе"
        private void MenuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Программа «Погода за месяц»\nУчет дневной температуры и расчет статистики.\nФакультет МиКН СОГУ",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void FilterOrUnit_Changed(object sender, EventArgs e)
        {
            UpdateUI();
        }

        // Перевод из Цельсия в Фаренгейт
        private double ConvertTemperature(double celsius)
        {
            return rbFahrenheit.Checked ? (celsius * 9.0 / 5.0 + 32.0) : celsius;
        }

        // Форматирование числа со знаком (+ / -) и запятой
        private string FormatTemp(double temp)
        {
            string unit = rbFahrenheit.Checked ? "°F" : "°C";
            string sign = temp > 0 ? "+" : "";
            string number = temp.ToString("0.0", new CultureInfo("ru-RU"));
            return $"{sign}{number} {unit}";
        }

        // Обновление списка и статистики
        private void UpdateUI()
        {
            RefreshList();
            RefreshStatistics();
        }

        private void RefreshList()
        {
            lstDays.Items.Clear();
            for (int i = 0; i < count; i++)
            {
                if (chkFrostOnly.Checked && temperaturesCelsius[i] >= 0) continue;

                double displayTemp = ConvertTemperature(temperaturesCelsius[i]);
                lstDays.Items.Add($"{dates[i]} — {FormatTemp(displayTemp)}");
            }
        }

        private void RefreshStatistics()
        {
            if (count == 0)
            {
                lblStats.Text = "Средняя: —   Минимум: —   Максимум: —";
                return;
            }

            double sum = 0;
            double min = temperaturesCelsius[0];
            double max = temperaturesCelsius[0];

            for (int i = 0; i < count; i++)
            {
                double t = temperaturesCelsius[i];
                sum += t;
                if (t < min) min = t;
                if (t > max) max = t;
            }

            double avgDisplay = ConvertTemperature(sum / count);
            double minDisplay = ConvertTemperature(min);
            double maxDisplay = ConvertTemperature(max);

            lblStats.Text = $"Средняя: {FormatTemp(avgDisplay)}   Минимум: {FormatTemp(minDisplay)}   Максимум: {FormatTemp(maxDisplay)}";
        }

    }
}