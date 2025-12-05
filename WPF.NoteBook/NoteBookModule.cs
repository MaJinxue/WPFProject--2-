using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Ioc;
using Prism.Modularity;
using WPF.NoteBook.ViewModels;
using WPF.NoteBook.Views;

namespace WPF.NoteBook
{
    /// <summary>
    /// 笔记本模块
    /// </summary>
    public class NoteBookModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            
        }

        public void RegisterTypes(IContainerRegistry services)
        {
            services.RegisterForNavigation<NoteBookView, NoteBookViewModel>();
            services.RegisterDialog<CreateNoteBookView, CreateNoteBookViewModel>();
        }
    }
}
