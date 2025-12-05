using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF.Zero.Services
{
    public interface INavigationMenuService
    {
        ObservableCollection<NavigationItem> GetNavigationItems();
    }

    public class NavigationMenuService : INavigationMenuService
    {
        public ObservableCollection<NavigationItem> GetNavigationItems()
        {
            return new ObservableCollection<NavigationItem>()
            {
                new NavigationItem("Home","系统功能","",new ObservableCollection<NavigationItem>()
                {
                    new NavigationItem("FormatListChecks","待办事项","ToDoView"),
                    new NavigationItem("Notebook","记事本","NoteBookView"),
                    new NavigationItem("PiggyBankOutline","我的账单","BillView"),
                }),

                 new NavigationItem("Home","软件设置","",new ObservableCollection<NavigationItem>()
                {
                    new NavigationItem("CogOutline","系统设置","SettingView"),
                })
            };
        }
    }
}
