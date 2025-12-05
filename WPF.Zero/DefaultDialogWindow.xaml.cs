using Prism.Services.Dialogs;
using System.Windows;


namespace WPF.Zero
{
    /// <summary>
    /// DefaultDialogWindow.xaml 的交互逻辑
    /// </summary>
    public partial class DefaultDialogWindow : Window,IDialogWindow
    {
        public DefaultDialogWindow()
        {
            InitializeComponent();
        }

        public IDialogResult Result { get; set; }
    }
}
