using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using PracticalWork6Bin.Models;
using PracticalWork6Bin.Serialization;

namespace PracticalWork6Bin
{
    public class MainForm : Form
    {
        private readonly TextBox _txtFullName;
        private readonly NumericUpDown _numAge;
        private readonly TextBox _txtGroup;
        private readonly NumericUpDown _numAverageScore;
        private readonly ComboBox _cmbCurrentFormat;
        private readonly ComboBox _cmbAutoSaveFormat;
        private readonly ComboBox _cmbLoadOnStartFormat;
        private readonly CheckBox _chkAutoSave;
        private readonly ListBox _lstStudents;
        private readonly Label _lblStatus;

        private StudentRepository _repository;
        private AppSettings _settings;

        public MainForm()
        {
            Text = "Практична робота №6 - Серіалізація в BIN";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(920, 600);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label lblTitle = new Label
            {
                Text = "Керування списком студентів і серіалізація даних",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            Label lblName = new Label { Text = "ПІБ:", AutoSize = true, Location = new Point(20, 65) };
            _txtFullName = new TextBox { Location = new Point(140, 60), Width = 250 };

            Label lblAge = new Label { Text = "Вік:", AutoSize = true, Location = new Point(20, 100) };
            _numAge = new NumericUpDown { Location = new Point(140, 95), Width = 120, Minimum = 16, Maximum = 99, Value = 18 };

            Label lblGroup = new Label { Text = "Група:", AutoSize = true, Location = new Point(20, 135) };
            _txtGroup = new TextBox { Location = new Point(140, 130), Width = 250 };

            Label lblScore = new Label { Text = "Середній бал:", AutoSize = true, Location = new Point(20, 170) };
            _numAverageScore = new NumericUpDown { Location = new Point(140, 165), Width = 120, DecimalPlaces = 2, Increment = 0.1M, Minimum = 1, Maximum = 100, Value = 90 };

            Button btnAdd = new Button { Text = "Додати", Location = new Point(20, 210), Width = 110 };
            Button btnDelete = new Button { Text = "Видалити вибране", Location = new Point(140, 210), Width = 140 };
            Button btnFillDemo = new Button { Text = "Демо-дані", Location = new Point(290, 210), Width = 100 };

            Label lblCurrentFormat = new Label { Text = "Формат зараз:", AutoSize = true, Location = new Point(20, 270) };
            _cmbCurrentFormat = new ComboBox { Location = new Point(140, 265), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbCurrentFormat.Items.AddRange(new object[] { SerializationFormat.Bin, SerializationFormat.Json, SerializationFormat.Xml });
            _cmbCurrentFormat.SelectedIndex = 0;

            Button btnSave = new Button { Text = "Зберегти", Location = new Point(20, 305), Width = 120 };
            Button btnLoad = new Button { Text = "Завантажити", Location = new Point(150, 305), Width = 120 };
            Button btnClear = new Button { Text = "Очистити", Location = new Point(280, 305), Width = 110 };

            GroupBox grpSettings = new GroupBox
            {
                Text = "Налаштування програми",
                Location = new Point(20, 355),
                Size = new Size(410, 150)
            };

            _chkAutoSave = new CheckBox { Text = "Увімкнути автозбереження", Location = new Point(15, 30), AutoSize = true };

            Label lblAutoSaveFormat = new Label { Text = "Формат автозбереження:", Location = new Point(15, 65), AutoSize = true };
            _cmbAutoSaveFormat = new ComboBox { Location = new Point(180, 60), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbAutoSaveFormat.Items.AddRange(new object[] { SerializationFormat.Bin, SerializationFormat.Json, SerializationFormat.Xml });

            Label lblLoadOnStartFormat = new Label { Text = "Формат завантаження:", Location = new Point(15, 100), AutoSize = true };
            _cmbLoadOnStartFormat = new ComboBox { Location = new Point(180, 95), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbLoadOnStartFormat.Items.AddRange(new object[] { SerializationFormat.Bin, SerializationFormat.Json, SerializationFormat.Xml });

            Button btnSaveSettings = new Button { Text = "Зберегти налаштування", Location = new Point(15, 120), Width = 160 };
            btnSaveSettings.Click += BtnSaveSettings_Click;

            grpSettings.Controls.Add(_chkAutoSave);
            grpSettings.Controls.Add(lblAutoSaveFormat);
            grpSettings.Controls.Add(_cmbAutoSaveFormat);
            grpSettings.Controls.Add(lblLoadOnStartFormat);
            grpSettings.Controls.Add(_cmbLoadOnStartFormat);
            grpSettings.Controls.Add(btnSaveSettings);

            _lstStudents = new ListBox { Location = new Point(460, 60), Size = new Size(420, 445), Font = new Font("Consolas", 10F) };
            _lblStatus = new Label { Text = "Стан: програма готова до роботи", AutoSize = true, Location = new Point(20, 525), ForeColor = Color.DarkGreen };

            Controls.Add(lblTitle);
            Controls.Add(lblName);
            Controls.Add(_txtFullName);
            Controls.Add(lblAge);
            Controls.Add(_numAge);
            Controls.Add(lblGroup);
            Controls.Add(_txtGroup);
            Controls.Add(lblScore);
            Controls.Add(_numAverageScore);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnFillDemo);
            Controls.Add(lblCurrentFormat);
            Controls.Add(_cmbCurrentFormat);
            Controls.Add(btnSave);
            Controls.Add(btnLoad);
            Controls.Add(btnClear);
            Controls.Add(grpSettings);
            Controls.Add(_lstStudents);
            Controls.Add(_lblStatus);

            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            btnFillDemo.Click += BtnFillDemo_Click;
            btnSave.Click += BtnSave_Click;
            btnLoad.Click += BtnLoad_Click;
            btnClear.Click += BtnClear_Click;
            Load += MainForm_Load;
            FormClosing += MainForm_FormClosing;

            _repository = new StudentRepository();
            _settings = new AppSettings();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            _settings = SettingsManager.Load();

            _chkAutoSave.Checked = _settings.AutoSaveEnabled;
            _cmbAutoSaveFormat.SelectedItem = _settings.AutoSaveFormat;
            _cmbLoadOnStartFormat.SelectedItem = _settings.LoadFormatOnStart;
            _cmbCurrentFormat.SelectedItem = _settings.LoadFormatOnStart;

            TryLoadData(_settings.LoadFormatOnStart, true);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtFullName.Text) || string.IsNullOrWhiteSpace(_txtGroup.Text))
            {
                MessageBox.Show("Заповніть ПІБ та групу.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student student = new Student
            {
                FullName = _txtFullName.Text.Trim(),
                Age = (int)_numAge.Value,
                GroupName = _txtGroup.Text.Trim(),
                AverageScore = (double)_numAverageScore.Value
            };

            _repository.Students.Add(student);
            RefreshStudentList();
            ClearInputFields();
            SetStatus("Студента додано до колекції.");
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_lstStudents.SelectedIndex < 0)
            {
                MessageBox.Show("Оберіть запис для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _repository.Students.RemoveAt(_lstStudents.SelectedIndex);
            RefreshStudentList();
            SetStatus("Обраний запис видалено.");
        }

        private void BtnFillDemo_Click(object sender, EventArgs e)
        {
            _repository.Students.Clear();
            _repository.Students.Add(new Student { FullName = "Іваненко Марія Олегівна", Age = 18, GroupName = "КН-21", AverageScore = 95.40 });
            _repository.Students.Add(new Student { FullName = "Петренко Андрій Сергійович", Age = 19, GroupName = "КН-21", AverageScore = 88.75 });
            _repository.Students.Add(new Student { FullName = "Шевченко Олена Вікторівна", Age = 18, GroupName = "КН-22", AverageScore = 91.20 });
            RefreshStudentList();
            SetStatus("Тестові дані успішно додано.");
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            SerializationFormat format = (SerializationFormat)_cmbCurrentFormat.SelectedItem;
            SaveData(format);
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            SerializationFormat format = (SerializationFormat)_cmbCurrentFormat.SelectedItem;
            TryLoadData(format, false);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            _repository.Students.Clear();
            RefreshStudentList();
            SetStatus("Список очищено.");
        }

        private void BtnSaveSettings_Click(object sender, EventArgs e)
        {
            _settings.AutoSaveEnabled = _chkAutoSave.Checked;
            _settings.AutoSaveFormat = (SerializationFormat)_cmbAutoSaveFormat.SelectedItem;
            _settings.LoadFormatOnStart = (SerializationFormat)_cmbLoadOnStartFormat.SelectedItem;
            SettingsManager.Save(_settings);
            SetStatus("Налаштування програми збережено.");
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _settings.AutoSaveEnabled = _chkAutoSave.Checked;
            _settings.AutoSaveFormat = (SerializationFormat)_cmbAutoSaveFormat.SelectedItem;
            _settings.LoadFormatOnStart = (SerializationFormat)_cmbLoadOnStartFormat.SelectedItem;
            SettingsManager.Save(_settings);

            if (_settings.AutoSaveEnabled)
            {
                SaveData(_settings.AutoSaveFormat);
            }
        }

        private void SaveData(SerializationFormat format)
        {
            try
            {
                string filePath = GetDataFilePath(format);
                IDataSerializer<StudentRepository> serializer = SerializerFactory.CreateRepositorySerializer(format);
                serializer.Serialize(_repository, filePath);
                SetStatus(string.Format("Дані збережено у файл: {0}", filePath));
                MessageBox.Show(string.Format("Дані успішно збережено у форматі {0}.\nФайл: {1}", format, filePath), "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка під час збереження: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TryLoadData(SerializationFormat format, bool silentMode)
        {
            try
            {
                string filePath = GetDataFilePath(format);
                if (!File.Exists(filePath))
                {
                    if (!silentMode)
                    {
                        MessageBox.Show("Файл для завантаження ще не створено. Спочатку виконайте збереження.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    SetStatus("Файл для завантаження не знайдено.");
                    return;
                }

                IDataSerializer<StudentRepository> serializer = SerializerFactory.CreateRepositorySerializer(format);
                _repository = serializer.Deserialize(filePath);
                RefreshStudentList();
                SetStatus(string.Format("Дані завантажено з файлу: {0}", filePath));

                if (!silentMode)
                {
                    MessageBox.Show(string.Format("Дані успішно завантажено з формату {0}.", format), "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                if (!silentMode)
                {
                    MessageBox.Show("Помилка під час завантаження: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                SetStatus("Не вдалося завантажити дані.");
            }
        }

        private void RefreshStudentList()
        {
            _lstStudents.Items.Clear();
            foreach (Student student in _repository.Students)
            {
                _lstStudents.Items.Add(student);
            }
        }

        private void ClearInputFields()
        {
            _txtFullName.Clear();
            _txtGroup.Clear();
            _numAge.Value = 18;
            _numAverageScore.Value = 90;
        }

        private void SetStatus(string message)
        {
            _lblStatus.Text = "Стан: " + message;
        }

        private static string GetDataFilePath(SerializationFormat format)
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;

            switch (format)
            {
                case SerializationFormat.Bin:
                    return Path.Combine(baseDirectory, "students.bin");
                case SerializationFormat.Json:
                    return Path.Combine(baseDirectory, "students.json");
                case SerializationFormat.Xml:
                    return Path.Combine(baseDirectory, "students.xml");
                default:
                    return Path.Combine(baseDirectory, "students.bin");
            }
        }
    }
}
