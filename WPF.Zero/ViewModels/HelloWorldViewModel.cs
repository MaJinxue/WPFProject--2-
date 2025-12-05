using Prism.Services.Dialogs;
using WPF.Core;

namespace WPF.Zero.ViewModels
{
    internal class HelloWorldViewModel : DialogViewModel
    {
        public override async void OnDialogOpened(IDialogParameters parameters)
        {
            await Task.Delay(2000);
            OnDialogClosed();
        }
    }
}
