using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace ToDoApp
{
    /// <summary>
    /// Логика главного окна приложения "Менеджер задач".
    /// </summary>
    public partial class MainWindow : Window
    {
        // Коллекция задач, привязанная к ListBox
        private readonly ObservableCollection<TaskItem> _tasks = new();

        public MainWindow()
        {
            InitializeComponent();

            // Привязываем коллекцию к ListBox
            TaskListBox.ItemsSource = _tasks;

            // Несколько задач для демонстрации
            _tasks.Add(new TaskItem("Item 1"));
            _tasks.Add(new TaskItem("Item 2"));
            _tasks.Add(new TaskItem("Item 3"));
            _tasks.Add(new TaskItem("Item 4"));
        }

        // ──────────────────────────────────────────────
        // Добавить задачу
        // ──────────────────────────────────────────────
        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            AddTaskFromInput();
        }

        /// <summary>Добавление задачи по нажатию Enter в TextBox.</summary>
        private void TaskInputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                AddTaskFromInput();
        }

        private void AddTaskFromInput()
        {
            string text = TaskInputBox.Text.Trim();

            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Введите текст задачи.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _tasks.Add(new TaskItem(text));
            TaskInputBox.Clear();
            TaskInputBox.Focus();

            // Прокрутка к последнему элементу
            TaskListBox.ScrollIntoView(_tasks[^1]);
        }

        // ──────────────────────────────────────────────
        // Удалить выбранную задачу
        // ──────────────────────────────────────────────
        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem is TaskItem selected)
            {
                _tasks.Remove(selected);
            }
            else
            {
                MessageBox.Show("Выберите задачу для удаления.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // ──────────────────────────────────────────────
        // Очистить весь список
        // ──────────────────────────────────────────────
        private void ClearList_Click(object sender, RoutedEventArgs e)
        {
            if (_tasks.Count == 0) return;

            var result = MessageBox.Show(
                "Вы уверены, что хотите очистить весь список?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
                _tasks.Clear();
        }

        // ──────────────────────────────────────────────
        // Отметить задачу как выполненную
        // ──────────────────────────────────────────────
        private void MarkDone_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem is not TaskItem selected)
            {
                MessageBox.Show("Выберите задачу для отметки.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Переключаем статус выполнения
            selected.IsDone = !selected.IsDone;

            // Обновляем отображение: пересоздаём коллекцию
            RefreshList();
        }

        // ──────────────────────────────────────────────
        // Сортировать по алфавиту
        // ──────────────────────────────────────────────
        private void SortTasks_Click(object sender, RoutedEventArgs e)
        {
            if (_tasks.Count == 0) return;

            var sorted = _tasks.OrderBy(t => t.IsDone)   // сначала активные
                               .ThenBy(t => t.Title)
                               .ToList();

            _tasks.Clear();
            foreach (var task in sorted)
                _tasks.Add(task);
        }

        // ──────────────────────────────────────────────
        // Вспомогательный метод: обновить привязку после изменения свойств элемента
        // ──────────────────────────────────────────────
        private void RefreshList()
        {
            // Сохраняем индекс выбранного элемента
            int selectedIndex = TaskListBox.SelectedIndex;

            // Перепривязываем источник данных, чтобы WPF подхватил изменения
            var snapshot = _tasks.ToList();
            _tasks.Clear();
            foreach (var t in snapshot)
                _tasks.Add(t);

            // Восстанавливаем выбор
            if (selectedIndex >= 0 && selectedIndex < _tasks.Count)
                TaskListBox.SelectedIndex = selectedIndex;
        }
    }
}
