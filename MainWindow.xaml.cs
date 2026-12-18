using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
namespace _28
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Count { get; set; }
        public override string ToString()
        {
            return $"«{Title}» — {Author} ({Year} г.) | В наличии: {Count} шт.";
        }
    }
    public class Order
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string ClientLogin { get; set; } = string.Empty;
        public string ClientFullName { get; set; } = string.Empty;
        public string OrderDate { get; set; } = string.Empty;
    }
    public static class OrderStorage
    {
        private static readonly string _filePath = "orders.txt";
        public static List<Order> Orders { get; set; } = new List<Order>();
        public static void LoadFromFile()
        {
            Orders.Clear();
            if (!File.Exists(_filePath)) return;
            using (StreamReader reader = new StreamReader(_filePath, Encoding.UTF8))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split(';');
                    if (parts.Length == 6 &&
                        int.TryParse(parts[0], out int id) &&
                        int.TryParse(parts[1], out int bookId))
                    {
                        Orders.Add(new Order
                        {
                            Id = id,
                            BookId = bookId,
                            BookTitle = parts[2],
                            ClientLogin = parts[3],
                            ClientFullName = parts[4],
                            OrderDate = parts[5]
                        });
                    }
                }
            }
        }
        public static void SaveToFile()
        {
            using (StreamWriter writer = new StreamWriter(_filePath, false, Encoding.UTF8))
            {
                foreach (var order in Orders)
                {
                    writer.WriteLine($"{order.Id};{order.BookId};{order.BookTitle};{order.ClientLogin};{order.ClientFullName};{order.OrderDate}");
                }
            }
        }
        public static void AddOrder(Book book, User client)
        {
            LoadFromFile();
            int nextId = Orders.Any() ? Orders.Max(o => o.Id) + 1 : 1;
            Orders.Add(new Order
            {
                Id = nextId,
                BookId = book.Id,
                BookTitle = book.Title,
                ClientLogin = client.Account.Login,
                ClientFullName = client.FullName,
                OrderDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm")
            });
            SaveToFile();
        }
        public static void RemoveOrder(int orderId)
        {
            LoadFromFile();
            var order = Orders.FirstOrDefault(o => o.Id == orderId);
            if (order != null)
            {
                Orders.Remove(order);
                SaveToFile();
            }
        }
    }
    public class FileService
    {
        private readonly string _filePath;
        public FileService(string filePath = "books.txt")
        {
            _filePath = filePath;
        }
        public void WriteBooks(List<Book> books)
        {
            using (StreamWriter writer = new StreamWriter(_filePath, false, Encoding.UTF8))
            {
                foreach (var book in books)
                {
                    writer.WriteLine($"{book.Id};{book.Title};{book.Author};{book.Year};{book.Count}");
                }
            }
        }
        public List<Book> ReadBooks()
        {
            var result = new List<Book>();
            if (!File.Exists(_filePath))
            {
                return result;
            }
            using (StreamReader reader = new StreamReader(_filePath, Encoding.UTF8))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split(';');
                    if (parts.Length == 5 &&
                        int.TryParse(parts[0], out int id) &&
                        int.TryParse(parts[3], out int year) &&
                        int.TryParse(parts[4], out int count))
                    {
                        result.Add(new Book
                        {
                            Id = id,
                            Title = parts[1],
                            Author = parts[2],
                            Year = year,
                            Count = count
                        });
                    }
                }
            }
            return result;
        }
    }
    public static class BookStorage
    {
        private static readonly FileService _fileService = new FileService("books.txt");
        public static List<Book> Books { get; set; } = new List<Book>();
        public static void LoadFromFile()
        {
            var loadedBooks = _fileService.ReadBooks();
            if (loadedBooks.Any())
            {
                Books = loadedBooks;
            }
        }
        public static void SaveToFile()
        {
            _fileService.WriteBooks(Books);
        }
        public static List<Book> GetBooksCopy()
        {
            return Books.Select(b => new Book
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Year = b.Year,
                Count = b.Count
            }).ToList();
        }
        public static void SaveBook(Book book)
        {
            var existing = Books.FirstOrDefault(b => b.Id == book.Id);
            if (existing == null)
            {
                book.Id = Books.Any() ? Books.Max(b => b.Id) + 1 : 1;
                Books.Add(book);
            }
            else
            {
                existing.Title = book.Title;
                existing.Author = book.Author;
                existing.Year = book.Year;
                existing.Count = book.Count;
            }
            SaveToFile();
        }
        public static bool ChangeBookCount(int bookId, int delta)
        {
            LoadFromFile();
            var book = Books.FirstOrDefault(b => b.Id == bookId);
            if (book == null) return false;
            if (book.Count + delta < 0) return false;

            book.Count += delta;
            SaveToFile();
            return true;
        }
    }
    public class UserFileService
    {
        private readonly string _filePath;
        public UserFileService(string filePath = "users.txt")
        {
            _filePath = filePath;
        }
        public void WriteUsers(List<User> users)
        {
            using (StreamWriter writer = new StreamWriter(_filePath, false, Encoding.UTF8))
            {
                foreach (var user in users)
                {
                    if (user is Client client)
                    {
                        writer.WriteLine($"Client;{client.FullName};{client.Account.Login};{client.Account.Password};{client.ReaderTicketNumber}");
                    }
                    else if (user is Employee emp)
                    {
                        writer.WriteLine($"Employee;{emp.FullName};{emp.Account.Login};{emp.Account.Password};{emp.Position};{emp.Department.Id};{emp.Department.Name}");
                    }
                }
            }
        }
        public List<User> ReadUsers()
        {
            var result = new List<User>();
            if (!File.Exists(_filePath))
            {
                return result;
            }
            using (StreamReader reader = new StreamReader(_filePath, Encoding.UTF8))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split(';');
                    if (parts[0] == "Client" && parts.Length == 5)
                    {
                        result.Add(new Client(parts[1], new Account(parts[2], parts[3]), parts[4]));
                    }
                    else if (parts[0] == "Employee" && parts.Length == 7 && int.TryParse(parts[5], out int depId))
                    {
                        var department = new Department(depId, parts[6]);
                        result.Add(new Employee(parts[1], new Account(parts[2], parts[3]), parts[4], department));
                    }
                }
            }
            return result;
        }
    }
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Department(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
    public class Account
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public Account(string login, string password)
        {
            Login = login;
            Password = password;
        }
    }
    public abstract class User
    {
        public string FullName { get; set; }
        public Account Account { get; set; }
        protected User(string fullName, Account account)
        {
            FullName = fullName;
            Account = account;
        }
        public abstract string GetRoleInfo();
    }
public class Client : User
    {
        public string ReaderTicketNumber { get; set; }
        public Client(string fullName, Account account, string ticketNumber)
        : base(fullName, account)
        {
            ReaderTicketNumber = ticketNumber;
        }
        public override string GetRoleInfo()
        {
            return $"Клиент: {FullName} (билет №{ReaderTicketNumber})";
        }
    }
    public class Employee : User
    {
        public string Position { get; set; }
        public Department Department { get; set; }
        public Employee(string fullName, Account account, string position, Department department)
        : base(fullName, account)
        {
            Position = position;
            Department = department;
        }
        public override string GetRoleInfo()
        {
            return $"Сотрудник: {FullName} | {Position} ({Department.Name})";
        }
    }
    public partial class MainWindow : Window
    {
        private readonly UserFileService _userFileService = new UserFileService("users.txt");
        private List<User> _users = new List<User>();
        private User? _currentUser;
        private List<Book> _clientBooks = new List<Book>();
        private Book? _selectedBook;
        public MainWindow()
        {
            InitializeComponent();
            InitializeData();
        }
        private void InitializeData()
        {
            _users = _userFileService.ReadUsers();
            if (!_users.Any())
            {
                var depAbonement = new Department(1, "Отдел абонемента");
                var depArchive = new Department(2, "Книгохранилище");
                _users = new List<User>
                {
                    new Client("Расулинова Алина Армановна", new Account("client", "123"), "ЧБ-1045"),
                    new Employee("Змушко Яна Викторовна", new Account("admin", "321"), "Старший библиотекарь", depAbonement),
                    new Employee("Яковлева Полина Владимировна", new Account("staff", "132"), "Архивариус", depArchive)
                };
                _userFileService.WriteUsers(_users);
            }
            BookStorage.LoadFromFile();
            if (!BookStorage.Books.Any())
            {
                BookStorage.Books = new List<Book>
                {
                    new Book { Id = 1, Title = "Маленький принц", Author = "Антуан де Сент-Экзюпери", Year = 1943, Count = 5 },
                    new Book { Id = 2, Title = "Преступление и наказание", Author = "Ф. М. Достоевский", Year = 1866, Count = 3 },
                    new Book { Id = 3, Title = "Мастер и Маргарита", Author = "М. А. Булгаков", Year = 1967, Count = 7 },
                    new Book { Id = 4, Title = "Гарри Поттер и философский камень", Author = "Джоан Роулинг", Year = 1997, Count = 2 }
                };
                BookStorage.SaveToFile();
            }
            OrderStorage.LoadFromFile();
            _clientBooks = BookStorage.GetBooksCopy();       
        }
        private void RefreshBooksUI()
        {
            BookStorage.LoadFromFile();
            if (_currentUser is Client)
            {
                _clientBooks = BookStorage.GetBooksCopy();
                ClientBooksListBox.ItemsSource = null;
                ClientBooksListBox.ItemsSource = _clientBooks;
            }
            else if (_currentUser is Employee)
            {
                EmployeeBooksDataGrid.ItemsSource = null;
                EmployeeBooksDataGrid.ItemsSource = BookStorage.GetBooksCopy();
            }
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            _users = _userFileService.ReadUsers();
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;
            _currentUser = _users.FirstOrDefault(u => u.Account.Login == login && u.Account.Password == password);
            if (_currentUser == null)
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            BookStorage.LoadFromFile();
            LoginPanel.Visibility = Visibility.Collapsed;
            BooksPanel.Visibility = Visibility.Visible;
            UserInfoTextBlock.Text = _currentUser.GetRoleInfo();
            if (_currentUser is Client)
            {
                ClientBooksListBox.Visibility = Visibility.Visible;
                EmployeeBooksDataGrid.Visibility = Visibility.Collapsed;
                ClientActionsPanel.Visibility = Visibility.Visible;
                EmployeeActionsPanel.Visibility = Visibility.Collapsed;
            }
            else if (_currentUser is Employee)
            {
                EmployeeBooksDataGrid.Visibility = Visibility.Visible;
                ClientBooksListBox.Visibility = Visibility.Collapsed;
                ClientActionsPanel.Visibility = Visibility.Collapsed;
                EmployeeActionsPanel.Visibility = Visibility.Visible;
            }
            RefreshBooksUI();
        }
        private void OrderBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null) return;
            if (ClientBooksListBox.SelectedItem is Book selectedBook)
            {
                if (BookStorage.ChangeBookCount(selectedBook.Id, -1))
                {
                    OrderStorage.AddOrder(selectedBook, _currentUser);
                    RefreshBooksUI();
                    MessageBox.Show($"Книга «{selectedBook.Title}» успешно заказана!", "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("К сожалению, этой книги сейчас нет в наличии!", "Нет в наличии", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу из списка для заказа!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void SupplyBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeeBooksDataGrid.SelectedItem is Book selectedBook)
            {
                if (BookStorage.ChangeBookCount(selectedBook.Id, +1))
                {
                    RefreshBooksUI();
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу в таблице для поставки (+1)!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void OpenOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            BooksPanel.Visibility = Visibility.Collapsed;
            OrdersPanel.Visibility = Visibility.Visible;
            RefreshOrdersUI();
        }
        private void RefreshOrdersUI()
        {
            OrderStorage.LoadFromFile();
            OrdersDataGrid.ItemsSource = null;
            if (_currentUser is Client)
            {
                OrdersDataGrid.ItemsSource = OrderStorage.Orders
                .Where(o => o.ClientLogin == _currentUser.Account.Login)
                .ToList();
            }
            else
            {
                OrdersDataGrid.ItemsSource = OrderStorage.Orders.ToList();
            }
        }
        private void CancelOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is Order selectedOrder)
            {
                OrderStorage.RemoveOrder(selectedOrder.Id);
                BookStorage.ChangeBookCount(selectedOrder.BookId, +1);
                RefreshOrdersUI();
                MessageBox.Show($"Заказ №{selectedOrder.Id} на книгу «{selectedOrder.BookTitle}» отменён. Экземпляр возвращён на склад.", "Заказ отменён", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите заказ в таблице для отмены!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void CloseOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            OrdersPanel.Visibility = Visibility.Collapsed;
            BooksPanel.Visibility = Visibility.Visible;
            RefreshBooksUI();
        }
        private void OpenRegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegFullNameTextBox.Clear();
            RegLoginTextBox.Clear();
            RegPasswordBox.Clear();
            RegTicketTextBox.Clear();
            RegPositionTextBox.Clear();
            RegRoleComboBox.SelectedIndex = 0;
            LoginPanel.Visibility = Visibility.Collapsed;
            RegisterPanel.Visibility = Visibility.Visible;
        }
        private void RegRoleComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RegClientFieldsPanel == null || RegEmployeeFieldsPanel == null) return;
            if (RegRoleComboBox.SelectedIndex == 0)
            {
                RegClientFieldsPanel.Visibility = Visibility.Visible;
                RegEmployeeFieldsPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                RegClientFieldsPanel.Visibility = Visibility.Collapsed;
                RegEmployeeFieldsPanel.Visibility = Visibility.Visible;
            }
        }
        private void RegisterConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = RegFullNameTextBox.Text.Trim();
            string login = RegLoginTextBox.Text.Trim();
            string password = RegPasswordBox.Password;
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните ФИО, логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (_users.Any(u => u.Account.Login == login))
            {
                MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            User newUser;
            if (RegRoleComboBox.SelectedIndex == 0)
            {
                string ticket = RegTicketTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(ticket))
                {
                    MessageBox.Show("Введите номер читательского билета!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                newUser = new Client(fullName, new Account(login, password), ticket);
            }
            else
            {
                string position = RegPositionTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(position))
                {
                    MessageBox.Show("Введите должность сотрудника!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var selectedDep = (ComboBoxItem)RegDepartmentComboBox.SelectedItem;
                int depId = int.Parse(selectedDep.Tag.ToString()!);
                string depName = selectedDep.Content.ToString()!;
                newUser = new Employee(fullName, new Account(login, password), position, new Department(depId, depName));
            }
            _users.Add(newUser);
            _userFileService.WriteUsers(_users);
            MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            RegisterPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }
        private void CancelRegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegisterPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }
        private void OpenChangePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            OldPasswordBox.Clear();
            NewPasswordBox.Clear();
            ConfirmPasswordBox.Clear();
            BooksPanel.Visibility = Visibility.Collapsed;
            ChangePasswordPanel.Visibility = Visibility.Visible;
        }
        private void SavePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null) return;
            string oldPass = OldPasswordBox.Password;
            string newPass = NewPasswordBox.Password;
            string confirmPass = ConfirmPasswordBox.Password;
            if (oldPass != _currentUser.Account.Password)
            {
                MessageBox.Show("Неверно указан старый пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(newPass))
            {
                MessageBox.Show("Новый пароль не может быть пустым!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (newPass != confirmPass)
            {
                MessageBox.Show("Новые пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _currentUser.Account.Password = newPass;
            _userFileService.WriteUsers(_users);
            MessageBox.Show("Пароль успешно изменен и сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            ChangePasswordPanel.Visibility = Visibility.Collapsed;
            BooksPanel.Visibility = Visibility.Visible;
        }
        private void CancelChangePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            ChangePasswordPanel.Visibility = Visibility.Collapsed;
            BooksPanel.Visibility = Visibility.Visible;
        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            _currentUser = null;
            LoginTextBox.Clear();
            PasswordBox.Clear();
            BooksPanel.Visibility = Visibility.Collapsed;
            OrdersPanel.Visibility = Visibility.Collapsed;
            BookEditPanel.Visibility = Visibility.Collapsed;
            ChangePasswordPanel.Visibility = Visibility.Collapsed;
            ClientBooksListBox.Visibility = Visibility.Collapsed;
            EmployeeBooksDataGrid.Visibility = Visibility.Collapsed;
            ClientActionsPanel.Visibility = Visibility.Collapsed;
            EmployeeActionsPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshBooksUI();
        }
        private void AddBookButton_Click(object sender, RoutedEventArgs e)
        {
            _selectedBook = null;
            EditTitleTextBlock.Text = "Добавление книги";
            TitleTextBox.Clear();
            AuthorTextBox.Clear();
            YearTextBox.Clear();
            CountTextBox.Clear();
            BooksPanel.Visibility = Visibility.Collapsed;
            BookEditPanel.Visibility = Visibility.Visible;
        }
        private void EditBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeeBooksDataGrid.SelectedItem is Book book)
            {
                _selectedBook = book;
                EditTitleTextBlock.Text = "Редактирование книги";
                TitleTextBox.Text = book.Title;
                AuthorTextBox.Text = book.Author;
                YearTextBox.Text = book.Year.ToString();
                CountTextBox.Text = book.Count.ToString();
                BooksPanel.Visibility = Visibility.Collapsed;
                BookEditPanel.Visibility = Visibility.Visible;
            }
            else
            {
                MessageBox.Show("Выберите книгу!");
            }
        }
        private void SaveBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(YearTextBox.Text, out int year) || !int.TryParse(CountTextBox.Text, out int count))
            {
                MessageBox.Show("Введите числа в поля Год и Количество!");
                return;
            }
            BookStorage.SaveBook(new Book
            {
                Id = _selectedBook != null ? _selectedBook.Id : 0,
                Title = TitleTextBox.Text,
                Author = AuthorTextBox.Text,
                Year = year,
                Count = count
            });
            BookEditPanel.Visibility = Visibility.Collapsed;
            BooksPanel.Visibility = Visibility.Visible;
            RefreshBooksUI();
        }
        private void CancelEditButton_Click(object sender, RoutedEventArgs e)
        {
            BookEditPanel.Visibility = Visibility.Collapsed;
            BooksPanel.Visibility = Visibility.Visible;
        }
    }
}