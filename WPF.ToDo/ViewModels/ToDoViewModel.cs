using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.Core;
using WPF.Core.Services;
using System.Collections.ObjectModel;
using WPF.Core.Dtos;
using Prism.Services.Dialogs;

namespace WPF.ToDo.ViewModels
{
    public partial class ToDoViewModel : NavigateViewModel
    {
        private readonly IToDoService appService;
        private readonly IHostDialogService dialog;

        [ObservableProperty]
        private ToDoPagingInfo paging;

        [ObservableProperty]
        private ObservableCollection<ToDoModel> gridModelList;

        public ToDoViewModel(IToDoService appService, IHostDialogService dialog)
        {
            this.appService = appService;
            this.dialog = dialog;
            Paging = new ToDoPagingInfo()
            { 
                PageNumber = 1 ,
                PageSize = 1 , 
            };
            GridModelList = new ObservableCollection<ToDoModel>();
        }

        [RelayCommand]
        private async Task Add()
        {
            var dialogResult = await dialog.ShowDialogAsync("CreateToDoView");
            if(dialogResult.Result == ButtonResult.OK)
            {
                await GetAllAsync();
            }
        }

        [RelayCommand]
        private async Task Search()
        {
           await GetAllAsync();
        }

        [RelayCommand]
        private async Task Edit(ToDoModel model)
        {
            DialogParameters param = new DialogParameters();
            param.Add("Value", model);

            var dialogResult = await dialog.ShowDialogAsync("CreateToDoView", param);
            if (dialogResult.Result == ButtonResult.OK)
            {
                await GetAllAsync();
            }
        }

        [RelayCommand]
        private async Task Delete(ToDoModel model)
        {
            var dialogResult = await dialog.Question();
            if (dialogResult.Result != ButtonResult.OK) return;

            await appService.Delete(model.Id);
            var todo = GridModelList.FirstOrDefault(t => t.Id == model.Id);
            if(todo != null)
            {
                GridModelList.Remove(todo);
            }
        }

        [RelayCommand]
        private async Task Pageing()
        {
            await GetAllAsync();
        }

        /// <summary>
        /// 获取所有待办事项
        /// </summary>
        /// <returns></returns>
        private async Task GetAllAsync()
        {
            var models = await appService.GetAll(Paging);

            GridModelList.Clear();

            if (models != null)
            {
                foreach (var model in models)
                {
                    GridModelList.Add(model);
                }

            }
        }
    }
}
