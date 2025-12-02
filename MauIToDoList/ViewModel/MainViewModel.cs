using MauiToDoList.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiToDoList.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _inputTitle = string.Empty;

        public string InputTitle
        {
            get => _inputTitle;
            set
            {
                _inputTitle = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanAddTask));
            }
        }

        public bool CanAddTask => !string.IsNullOrWhiteSpace(InputTitle);

        public ObservableCollection<TitleItem> Titles { get; } = new ObservableCollection<TitleItem>();

        public ICommand SaveCommand { get; }
        public ICommand DeleteItemCommand { get; }

        public MainViewModel()
        {
            SaveCommand = new Command(ExecuteSaveCommand, () => CanAddTask);
            DeleteItemCommand = new Command<TitleItem>(ExecuteDeleteItemCommand);
        }

        private void ExecuteSaveCommand()
        {
            if (!CanAddTask)
            {
                return;
            }

            // Просто добавляем задачу без сообщения
            Titles.Add(new TitleItem(InputTitle));
            InputTitle = string.Empty;

            // Обновляем состояние команды
            (SaveCommand as Command)?.ChangeCanExecute();
        }

        private void ExecuteDeleteItemCommand(TitleItem titleItem)
        {
            if (titleItem == null)
            {
                return; // Просто выходим без сообщения
            }

            // Просто удаляем задачу без сообщения
            Titles.Remove(titleItem);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}