using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Ioc;
using Prism.Modularity;
using WPF.ToDo.ViewModels;
using WPF.ToDo.Views;

namespace WPF.ToDo
{
    /// <summary>
    /// 待办事项模块
    /// </summary>
    public class ToDoModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            
        }

        public void RegisterTypes(IContainerRegistry services)
        {
            services.RegisterForNavigation<ToDoView, ToDoViewModel>();
            services.RegisterDialog<CreateToDoView, CreateViewModel>();
        }
    }
}
