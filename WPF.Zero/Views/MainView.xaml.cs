using System.Windows;
using WPF.Core;
using Prism.Services.Dialogs;

namespace WPF.Zero.Views
{
    public partial class MainView : Window
    {
        private readonly IHostDialogService dialog;

        public MainView(IHostDialogService dialog)
        {
            InitializeComponent();
            this.dialog = dialog;

            ColorZone.MouseMove += (s, e) =>
            {
                if(e.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
                {
                    this.DragMove();
                }
            };

            ColorZone.MouseDown += (s, e) =>
            {
                if(e.ClickCount > 1)
                {
                    if (this.WindowState == WindowState.Maximized)
                    {
                        this.WindowState = WindowState.Normal;
                    }
                    else
                    {
                        this.WindowState = WindowState.Maximized;
                    }
                }
            };
        }

        private void ColorZone_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BtnMinClick(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void BtnMaxClick(object sender, RoutedEventArgs e)
        {
            if(this.WindowState == WindowState.Maximized)
            {
                this.WindowState = WindowState.Normal;
            }else
            {
                this.WindowState = WindowState.Maximized;
            }
        }

        private async void BtnCloseClick(object sender, RoutedEventArgs e)
        {
            var dialogResult = await dialog.Question("提示", "确认退出系统?");
            if (dialogResult.Result != ButtonResult.OK) return;

            this.Close();
        }
    }
}
