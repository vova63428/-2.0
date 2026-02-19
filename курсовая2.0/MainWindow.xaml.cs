using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Text;
using System.Windows.Input;
using System.Windows.Data;

namespace kursovaia
{
    public partial class MainWindow : Window
    {
        private List<Button> selectedSeats = new List<Button>();
        private Dictionary<string, string> moviePosters = new Dictionary<string, string>();
        private Dictionary<string, bool[,]> hallSeats = new Dictionary<string, bool[,]>();

        public MainWindow()
        {
            InitializeComponent();
            InitializeMoviePosters();
            InitializeHallSeats();
            CreateSeats();
            imgMoviePoster.Visibility = Visibility.Collapsed;
            txtNoPoster.Visibility = Visibility.Visible;
        }

        private void InitializeMoviePosters()
        {
            moviePosters.Add("fast1", "https://avatars.mds.yandex.net/i?id=767c1f88415cc56d2236a5147001f6a9_l-5343154-images-thumbs&n=13=Форсаж+1");
            moviePosters.Add("fast2", "https://avatars.mds.yandex.net/i?id=7f9ce49bc62f69cc4c536a6276129876_l-4081108-images-thumbs&n=13=Форсаж+2");
            moviePosters.Add("fast3", "https://avatars.mds.yandex.net/i?id=f8106fb66ec2b616d966ccacc372747f_l-2455092-images-thumbs&n=13=Форсаж+3");
            moviePosters.Add("transformers", "https://avatars.mds.yandex.net/i?id=0b5e3846316af3033c79507c1bbd2e28_l-4937498-images-thumbs&n=13=Трансформеры");
            moviePosters.Add("smeshariki", "https://avatars.mds.yandex.net/i?id=3513fb9534a47c145524bbf6aaa9141f_l-4443508-images-thumbs&n=13=Смешарики");
            moviePosters.Add("nupogodi", "https://cdn.culture.ru/images/aeaf7a93-12c8-528a-8b18-3e52c476c44e");
            moviePosters.Add("fixiki", "https://avatars.mds.yandex.net/i?id=85ecc30bf8337f69d74ed060d2b5787902ad1ff9-4438981-images-thumbs&n=13=Фиксики");
            moviePosters.Add("masha", "https://pic.rutubelist.ru/video/2025-11-08/59/9c/599cc2d3ae39820f66936c05ea2aa435.jpg");
        }

        private void InitializeHallSeats()
        {
            hallSeats["hall1"] = new bool[6, 8];
            hallSeats["hall2"] = new bool[6, 8];
            hallSeats["hall3"] = new bool[6, 8];

            Random random = new Random();
            foreach (var hall in hallSeats.Values)
            {
                for (int i = 0; i < 6; i++)
                {
                    for (int j = 0; j < 8; j++)
                    {
                        hall[i, j] = random.Next(0, 4) != 0;
                    }
                }
            }
        }

        private void CreateSeats()
        {
            gridSeats.Children.Clear();

            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    Button seat = new Button();
                    seat.Content = $"{(char)('A' + row)}{col + 1}";
                    seat.Width = 45;
                    seat.Height = 45;
                    seat.Margin = new Thickness(3);
                    seat.Tag = $"{row},{col}";
                    seat.Click += Seat_Click;

                    seat.Background = new SolidColorBrush(Color.FromRgb(76, 175, 80));
                    seat.Foreground = Brushes.White;
                    seat.FontWeight = FontWeights.Bold;
                    seat.FontSize = 12;
                    seat.BorderThickness = new Thickness(0);
                    seat.Cursor = Cursors.Hand;

                    ControlTemplate template = new ControlTemplate(typeof(Button));
                    FrameworkElementFactory borderFactory = new FrameworkElementFactory(typeof(Border));
                    borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(5));
                    borderFactory.SetBinding(Border.BackgroundProperty,
                        new System.Windows.Data.Binding("Background") { RelativeSource = new RelativeSource(RelativeSourceMode.TemplatedParent) });

                    FrameworkElementFactory contentFactory = new FrameworkElementFactory(typeof(ContentPresenter));
                    contentFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
                    contentFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);

                    borderFactory.AppendChild(contentFactory);
                    template.VisualTree = borderFactory;
                    seat.Template = template;

                    Grid.SetRow(seat, row);
                    Grid.SetColumn(seat, col);
                    gridSeats.Children.Add(seat);
                }
            }
            UpdateSeatsStatus();
        }

        private void UpdateSeatsStatus()
        {
            string currentHall = GetCurrentHall();

            if (hallSeats.ContainsKey(currentHall))
            {
                var seats = hallSeats[currentHall];

                foreach (Button seat in gridSeats.Children)
                {
                    if (seat.Tag is string tag)
                    {
                        string[] coordinates = tag.Split(',');
                        int row = int.Parse(coordinates[0]);
                        int col = int.Parse(coordinates[1]);

                        if (!seats[row, col])
                        {
                            seat.Background = new SolidColorBrush(Color.FromRgb(244, 67, 54));
                            seat.IsEnabled = false;
                        }
                        else
                        {
                            seat.Background = new SolidColorBrush(Color.FromRgb(76, 175, 80));
                            seat.IsEnabled = true;
                        }
                    }
                }
            }

            selectedSeats.Clear();
            UpdateSelectedSeatsDisplay();
        }

        private string GetCurrentHall()
        {
            if (lstSessions.SelectedItem is ListBoxItem selectedSession)
            {
                string session = selectedSession.Content.ToString();
                if (session.Contains("Зал 1")) return "hall1";
                if (session.Contains("Зал 2")) return "hall2";
                if (session.Contains("Зал 3")) return "hall3";
            }
            return "hall1";
        }

        private void Seat_Click(object sender, RoutedEventArgs e)
        {
            Button seat = (Button)sender;
            if (!seat.IsEnabled) return;

            if (selectedSeats.Contains(seat))
            {
                selectedSeats.Remove(seat);
                seat.Background = new SolidColorBrush(Color.FromRgb(76, 175, 80));
            }
            else
            {
                selectedSeats.Add(seat);
                seat.Background = new SolidColorBrush(Color.FromRgb(33, 150, 243));
            }

            UpdateSelectedSeatsDisplay();
        }

        private void UpdateSelectedSeatsDisplay()
        {
            if (selectedSeats.Count == 0)
            {
                txtSelectedSeats.Text = "🎯 Выбранные места: не выбрано";
            }
            else
            {
                string seats = "🎯 Выбранные места: ";
                foreach (Button seat in selectedSeats)
                {
                    seats += seat.Content + " ";
                }
                txtSelectedSeats.Text = seats;
            }
        }

        private void CmbMovies_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbMovies.SelectedItem is ComboBoxItem selectedItem)
            {
                string tag = selectedItem.Tag.ToString();
                string movieName = selectedItem.Content.ToString();
                LoadMoviePoster(tag, movieName);
                UpdateSessionsForMovie(movieName);
            }
        }

        private void LoadMoviePoster(string tag, string movieName)
        {
            try
            {
                if (moviePosters.ContainsKey(tag))
                {
                    string posterPath = moviePosters[tag];

                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(posterPath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    imgMoviePoster.Source = bitmap;
                    imgMoviePoster.Visibility = Visibility.Visible;
                    txtNoPoster.Visibility = Visibility.Collapsed;
                }
                else
                {
                    imgMoviePoster.Source = null;
                    imgMoviePoster.Visibility = Visibility.Collapsed;
                    txtNoPoster.Visibility = Visibility.Visible;
                }
            }
            catch
            {
                imgMoviePoster.Source = null;
                imgMoviePoster.Visibility = Visibility.Collapsed;
                txtNoPoster.Visibility = Visibility.Visible;
            }
        }

        private void UpdateSessionsForMovie(string movieName)
        {
            lstSessions.Items.Clear();

            Random random = new Random();
            lstSessions.Items.Add(new ListBoxItem
            {
                Content = $"10:30 - Зал 1 ({random.Next(20, 80)} мест свободно)",
                Tag = "10:30",
                Foreground = Brushes.White
            });

            lstSessions.Items.Add(new ListBoxItem
            {
                Content = $"13:45 - Зал 2 ({random.Next(20, 80)} мест свободно)",
                Tag = "13:45",
                Foreground = Brushes.White
            });

            lstSessions.Items.Add(new ListBoxItem
            {
                Content = $"16:00 - Зал 3 ({random.Next(20, 80)} мест свободно)",
                Tag = "16:00",
                Foreground = Brushes.White
            });

            lstSessions.Items.Add(new ListBoxItem
            {
                Content = $"18:30 - Зал 1 ({random.Next(20, 80)} мест свободно)",
                Tag = "18:30",
                Foreground = Brushes.White
            });

            lstSessions.Items.Add(new ListBoxItem
            {
                Content = $"21:00 - Зал 2 ({random.Next(20, 80)} мест свободно)",
                Tag = "21:00",
                Foreground = Brushes.White
            });
        }

        private void LstSessions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstSessions.SelectedItem is ListBoxItem selectedSession)
            {
                txtSelectedSession.Text = selectedSession.Content.ToString();
                UpdateSeatsStatus();
            }
            else
            {
                txtSelectedSession.Text = "Не выбран";
            }
        }

        private void ShowBookingDialog(string movie, string session, string seats)
        {
            // Создаем простое окно ввода данных
            Window inputWindow = new Window
            {
                Title = "Оформление бронирования",
                Height = 500,
                Width = 400,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = new SolidColorBrush(Color.FromRgb(26, 26, 46)),
                ResizeMode = ResizeMode.NoResize,
                WindowStyle = WindowStyle.SingleBorderWindow
            };

            // Создаем контент для окна
            StackPanel panel = new StackPanel { Margin = new Thickness(20) };

            // Заголовок
            panel.Children.Add(new TextBlock
            {
                Text = "📝 ВВЕДИТЕ ДАННЫЕ",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 20),
                HorizontalAlignment = HorizontalAlignment.Center
            });

            // Информация о брони
            Border infoBorder = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(15, 52, 96)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(10),
                Margin = new Thickness(0, 0, 0, 15)
            };

            StackPanel infoPanel = new StackPanel();
            infoPanel.Children.Add(new TextBlock { Text = $"🎬 Фильм: {movie}", Foreground = Brushes.White, Margin = new Thickness(0, 0, 0, 5) });
            infoPanel.Children.Add(new TextBlock { Text = $"⏰ Сеанс: {session}", Foreground = Brushes.White, Margin = new Thickness(0, 0, 0, 5) });
            infoPanel.Children.Add(new TextBlock { Text = $"💺 Места: {seats}", Foreground = Brushes.White });

            infoBorder.Child = infoPanel;
            panel.Children.Add(infoBorder);

            // Поля ввода
            AddTextBox(panel, "Имя *", out TextBox txtFirstName);
            AddTextBox(panel, "Фамилия *", out TextBox txtLastName);
            AddTextBox(panel, "Отчество", out TextBox txtMiddleName);
            AddTextBox(panel, "Телефон *", out TextBox txtPhone);
            AddTextBox(panel, "Email (по желанию)", out TextBox txtEmail);

            // Способ оплаты
            panel.Children.Add(new TextBlock
            {
                Text = "Способ оплаты *",
                Foreground = new SolidColorBrush(Color.FromRgb(128, 128, 128)),
                Margin = new Thickness(0, 10, 0, 5)
            });

            Border paymentBorder = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(15, 52, 96)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(10),
                Margin = new Thickness(0, 0, 0, 15)
            };

            StackPanel paymentPanel = new StackPanel();
            RadioButton rbCard = new RadioButton
            {
                Content = "💳 Банковская карта",
                Foreground = Brushes.White,
                Margin = new Thickness(5),
                IsChecked = true,
                GroupName = "Payment"
            };
            RadioButton rbCash = new RadioButton
            {
                Content = "💵 Наличные",
                Foreground = Brushes.White,
                Margin = new Thickness(5),
                GroupName = "Payment"
            };

            paymentPanel.Children.Add(rbCard);
            paymentPanel.Children.Add(rbCash);
            paymentBorder.Child = paymentPanel;
            panel.Children.Add(paymentBorder);

            // Кнопки
            Grid buttonGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition());
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition());

            Button btnConfirm = new Button
            {
                Content = "✅ ПОДТВЕРДИТЬ",
                Background = new SolidColorBrush(Color.FromRgb(76, 175, 80)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                Height = 40,
                Margin = new Thickness(0, 0, 5, 0),
                IsEnabled = false
            };

            Button btnCancel = new Button
            {
                Content = "❌ ОТМЕНА",
                Background = new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                Height = 40,
                Margin = new Thickness(5, 0, 0, 0)
            };

            Grid.SetColumn(btnConfirm, 0);
            Grid.SetColumn(btnCancel, 1);
            buttonGrid.Children.Add(btnConfirm);
            buttonGrid.Children.Add(btnCancel);
            panel.Children.Add(buttonGrid);

            // Проверка заполнения полей
            Action checkFields = () =>
            {
                btnConfirm.IsEnabled = !string.IsNullOrWhiteSpace(txtFirstName.Text) &&
                                       !string.IsNullOrWhiteSpace(txtLastName.Text) &&
                                       !string.IsNullOrWhiteSpace(txtPhone.Text);
            };

            txtFirstName.TextChanged += (s, ev) => checkFields();
            txtLastName.TextChanged += (s, ev) => checkFields();
            txtPhone.TextChanged += (s, ev) => checkFields();

            // Обработчики кнопок
            btnConfirm.Click += (s, ev) =>
            {
                string message = $"✅ БРОНЬ УСПЕШНО СОЗДАНА!\n\n" +
                               $"🎬 Фильм: {movie}\n" +
                               $"⏰ Сеанс: {session}\n" +
                               $"💺 Места: {seats}\n\n" +
                               $"👤 Данные покупателя:\n" +
                               $"   Имя: {txtFirstName.Text} {txtLastName.Text}\n" +
                               (string.IsNullOrWhiteSpace(txtMiddleName.Text) ? "" : $"   Отчество: {txtMiddleName.Text}\n") +
                               $"   Телефон: {txtPhone.Text}\n" +
                               (string.IsNullOrWhiteSpace(txtEmail.Text) ? "" : $"   Email: {txtEmail.Text}\n\n") +
                               $"💰 Способ оплаты: {(rbCard.IsChecked == true ? "Банковская карта" : "Наличные")}\n\n" +
                               $"Билеты забронированы.";

                MessageBox.Show(message, "Бронь создана", MessageBoxButton.OK, MessageBoxImage.Information);
                inputWindow.Close();

                MarkSeatsAsReserved();
                selectedSeats.Clear();
                UpdateSelectedSeatsDisplay();
            };

            btnCancel.Click += (s, ev) => inputWindow.Close();

            // Устанавливаем контент и показываем окно
            ScrollViewer scrollViewer = new ScrollViewer { Content = panel };
            inputWindow.Content = scrollViewer;
            inputWindow.ShowDialog();
        }

        private void AddTextBox(StackPanel panel, string labelText, out TextBox textBox)
        {
            panel.Children.Add(new TextBlock
            {
                Text = labelText,
                Foreground = new SolidColorBrush(Color.FromRgb(128, 128, 128)),
                Margin = new Thickness(0, 10, 0, 5)
            });

            textBox = new TextBox
            {
                Background = new SolidColorBrush(Color.FromRgb(15, 52, 96)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Height = 35,
                FontSize = 14,
                Padding = new Thickness(10, 5, 10, 5)
            };
            panel.Children.Add(textBox);
        }

        private void BtnReserve_Click(object sender, RoutedEventArgs e)
        {
            if (cmbMovies.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите фильм.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (lstSessions.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите сеанс.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите хотя бы одно место.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string movie = (cmbMovies.SelectedItem as ComboBoxItem).Content.ToString();
            string session = (lstSessions.SelectedItem as ListBoxItem).Content.ToString();
            string seats = GetSelectedSeatsString();

            ShowBookingDialog(movie, session, seats);
        }

        private void MarkSeatsAsReserved()
        {
            string currentHall = GetCurrentHall();

            if (hallSeats.ContainsKey(currentHall))
            {
                var seats = hallSeats[currentHall];

                foreach (Button seat in selectedSeats)
                {
                    if (seat.Tag is string tag)
                    {
                        string[] coordinates = tag.Split(',');
                        int row = int.Parse(coordinates[0]);
                        int col = int.Parse(coordinates[1]);

                        seats[row, col] = false;
                    }
                }
            }

            UpdateSeatsStatus();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            foreach (Button seat in selectedSeats)
            {
                seat.Background = new SolidColorBrush(Color.FromRgb(76, 175, 80));
            }
            selectedSeats.Clear();
            UpdateSelectedSeatsDisplay();

            cmbMovies.SelectedIndex = -1;
            lstSessions.SelectedIndex = -1;
            txtSelectedSession.Text = "Не выбран";

            imgMoviePoster.Visibility = Visibility.Collapsed;
            txtNoPoster.Visibility = Visibility.Visible;
        }

        private string GetSelectedSeatsString()
        {
            string seats = "";
            foreach (Button seat in selectedSeats)
            {
                seats += seat.Content + " ";
            }
            return seats.Trim();
        }
    }
}