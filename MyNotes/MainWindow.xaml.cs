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
using System.Collections.ObjectModel;
using System.IO;
using Newtonsoft.Json;

namespace MyNotes
{
    public partial class MainWindow : Window
    {
        private int NoteCounter = 0;
        private ObservableCollection<MyNote> NoteList { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            LoadNotesFromFile();
            this.DataContext = NoteList;
        }

        private void BtnNewNote_Click(object sender, RoutedEventArgs e)
        {
            string newName = "NewNote";

            while (NoteList.Any(n => n.Title == newName))
            {
                newName = $"NewNote{++NoteCounter}";
            }

            var newNote = new MyNote { Title = newName, Content = "" };
            NoteList.Add(newNote);

            Notes.SelectedItem = newNote;
            NoteBox.Focus();
            SaveNotesToFile();
        }

        private void BtnRename_Click(object sender, RoutedEventArgs e)
        {
            if (Notes.SelectedItem is MyNote selectedNote)
            {
                if (!string.IsNullOrWhiteSpace(TxtNewTitle.Text))
                {
                    selectedNote.Title = TxtNewTitle.Text;
                    Notes.Items.Refresh();
                    TxtNewTitle.Clear();
                    SaveNotesToFile();
                }
            }
            else
            {
                TxtNewTitle.Clear();
            }
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveNotesToFile();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (Notes.SelectedItem is MyNote note)
            {
                MessageBoxResult result = MessageBox.Show("You are about to delete selected note!", "Deletion Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    NoteList.Remove(note);
                    SaveNotesToFile();
                }
            }
            else
            {
                MessageBox.Show("Please select a note!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnColor_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button clickedButton)
            {
                if (Notes.SelectedItem != null)
                {
                    string selectedColor = clickedButton.Tag.ToString();

                    var converter = new System.Windows.Media.BrushConverter();

                    NoteBox.Foreground = (System.Windows.Media.Brush)converter.ConvertFromString(selectedColor);
                }
            }
        }

        private void Btn_PreviewMouseDown(object sender, MouseEventArgs e)
        {
            if (sender is Button clickedButton)
            {
                clickedButton.RenderTransform = new System.Windows.Media.ScaleTransform(0.95, 0.95);
            }
        }

        private void Btn_PreviewMouseUp(object sender, MouseEventArgs e)
        {
            if (sender is Button clickedButton)
            {
                clickedButton.RenderTransform = new System.Windows.Media.ScaleTransform(1.0, 1.0);
            }
        }


        private void SaveNotesToFile()
        {
            string json = JsonConvert.SerializeObject(NoteList, Formatting.Indented);
            File.WriteAllText("notes.json", json);
        }

        private void LoadNotesFromFile()
        {
            if (File.Exists("notes.json"))
            {
                string json = File.ReadAllText("notes.json");
                NoteList = JsonConvert.DeserializeObject<ObservableCollection<MyNote>>(json);
            }
            else
            {
                NoteList = new ObservableCollection<MyNote>();
            }
        }
    }
}