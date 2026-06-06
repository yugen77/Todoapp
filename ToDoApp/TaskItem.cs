using System.Windows;
using System.Windows.Media;

namespace ToDoApp
{
    /// <summary>
    /// Представляет одну задачу в списке.
    /// </summary>
    public class TaskItem
    {
        public string Title { get; set; }
        public bool IsDone { get; set; }

        public TaskItem(string title)
        {
            Title = title;
            IsDone = false;
        }

        /// <summary>Текст для отображения (с пометкой если выполнена).</summary>
        public string DisplayText => IsDone ? $"✔ {Title}" : Title;

        /// <summary>Зачёркивание для выполненных задач.</summary>
        public TextDecorationCollection? TextDecoration =>
            IsDone ? TextDecorations.Strikethrough : null;

        /// <summary>Цвет текста: серый для выполненных, чёрный для активных.</summary>
        public Brush TextColor =>
            IsDone ? Brushes.Gray : Brushes.Black;
    }
}
