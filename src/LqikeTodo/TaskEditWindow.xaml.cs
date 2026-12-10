using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace LqikeTodo
{
    public partial class TaskEditWindow : Window
    {
        readonly TaskItem _task;
        public TaskItem Result { get; private set; }

        public TaskEditWindow(TaskItem task)
        {
            InitializeComponent();
            _task = task;

            if (task == null)
            {
                Header.Text = "新建";
                Title = "新建";
            }
            else
            {
                Header.Text = "编辑";
                Title = "编辑";
                TitleBox.Text = task.Title;
                SubsBox.Text = string.Join("\n", task.Subs.Select(s => s.T));
                TimeBox.Text = (task.Start != "" ? task.Start : task.Due).Replace("T", " ");
                NoteBox.Text = task.Note;
                if (task.IsEvent) KindEvent.IsChecked = true; else KindTodo.IsChecked = true;
            }
            UpdateLabel();
            Loaded += (_, __) => TitleBox.Focus();
            KeyDown += (s, e) => { if (e.Key == Key.Escape) DialogResult = false; if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control) Save(s, null); };
        }

        void OnDrag(object s, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed) { try { DragMove(); } catch { } }
        }

        void KindChanged(object s, RoutedEventArgs e) => UpdateLabel();

        void UpdateLabel()
        {
            if (TimeLabel == null) return;
            TimeLabel.Text = KindEvent.IsChecked == true ? "开始时间" : "截止时间";
        }

        void Cancel(object s, RoutedEventArgs e) => DialogResult = false;

        void Save(object s, RoutedEventArgs e)
        {
            var title = TitleBox.Text.Trim();
            if (string.IsNullOrEmpty(title)) title = "未命名";

            var time = TimeBox.Text.Trim();
            if (!string.IsNullOrEmpty(time) && DateTime.TryParse(time, out var dt))
                time = dt.ToString("yyyy-MM-ddTHH:mm:ss");

            var target = _task ?? new TaskItem();
            target.Title = title;
            target.Note = NoteBox.Text.Trim();
            target.Kind = KindEvent.IsChecked == true ? "event" : "todo";

            // 子项：保留原来的勾选状态
            var old = target.Subs.ToDictionary(x => x.T, x => x.Done);
            target.Subs.Clear();
            foreach (var line in SubsBox.Text.Split('\n').Select(x => x.Trim()).Where(x => x.Length > 0))
                target.Subs.Add(new SubItem { T = line, Done = old.TryGetValue(line, out var d) && d });

            if (target.Kind == "event") { target.Start = time; target.Due = time; }
            else { target.Due = time; target.Start = ""; }

            Result = target;
            DialogResult = true;
        }
    }
}