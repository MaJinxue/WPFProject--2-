using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.Core;
using WPF.Core.Dtos;
using WPF.Core.Services;

namespace WPF.NoteBook.ViewModels
{
    public class CreateNoteBookViewModel : HostDialogViewModel
    {
        public CreateNoteBookViewModel(INoteBookService appService)
        {
            this.appService = appService;
        }

        private NoteBookModel model;
        private readonly INoteBookService appService;

        public NoteBookModel Model
        {
            get { return model; }
            set { model = value; RaisePropertyChanged(); }
        }

        public override async void Save()
        {
            if (Model.Id == 0)
            {
                await appService.Create(Model);
            }
            else
            {
                await appService.Update(Model);
            }

            base.Save();
        }

        public override void OnDialogOpened(IDialogParameters parameters)
        {
            if (parameters.ContainsKey("Value"))
            {
                //编辑
                Model = parameters.GetValue<NoteBookModel>("Value");
            }
            else
            {
                //新增
                Model = new NoteBookModel();
            }
        }
    }
}

