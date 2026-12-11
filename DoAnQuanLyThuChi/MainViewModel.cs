using DoAnQuanLyThuChi.Pages;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DoAnQuanLyThuChi
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object parameter) => _execute(parameter);

        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }

    public class MainViewModel : INotifyPropertyChanged
    {
        private Page _currentPage;
        public Page CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value;
                OnPropertyChanged();
            }
        }

        public ICommand NavigateGiaoDichCommand { get; }
        public ICommand NavigateDanhMucCommand { get; }
        public ICommand NavigateNganSachCommand { get; }
        public ICommand NavigateThongKeCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel()
        {
            CurrentPage = new CategoryPage();

            NavigateGiaoDichCommand = new RelayCommand(_ => CurrentPage = new TransactionPage());
            NavigateDanhMucCommand = new RelayCommand(_ => CurrentPage = new CategoryPage());
            NavigateNganSachCommand = new RelayCommand(_ => CurrentPage = new NganSachPage());
            NavigateThongKeCommand = new RelayCommand(_ => MessageBox.Show("Trang Thống kê đang được cập nhật!"));
            LogoutCommand = new RelayCommand(ExecuteLogout);
        }

        private void ExecuteLogout(object obj)
        {
            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất khỏi ứng dụng?",
                "Xác nhận đăng xuất",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}