using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF.Zero.Services
{
    /// <summary>
    /// 菜单项
    /// </summary>
    public class NavigationItem
    {
        public NavigationItem(string Icon,string Title,string PageName,ObservableCollection<NavigationItem> items=null) 
        {
            this.Icon = Icon;
            this.Title = Title;
            this.PageName = PageName;
            this.Items = items;
        }
        public string Icon { get; set; }
        public string Title { get; set; }
        public string PageName { get; set; }
        public ObservableCollection<NavigationItem> Items { get; set; }
    }
}
