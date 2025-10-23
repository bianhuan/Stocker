using HandyControl.Tools.Extension;
using Microsoft.EntityFrameworkCore;
using ModuleA.Database;
using ModuleA.Views;
using Prism.Commands;
using Prism.Mvvm;
using Proj.Common.Lua;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Data;


namespace ModuleA.ViewModels
{
    public class LeftContentViewModel : BindableBase
    {
        private IDialogService _dialogService;// 对话框服务接口

        private readonly ProductContext _context = new ProductContext();
        private CollectionViewSource categoryViewSource;

        public string Title { get; set; }
        public LeftContentViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;
            
        }
        private DelegateCommand _TestCommand;
        public DelegateCommand CommandName =>
            _TestCommand ?? (_TestCommand = new DelegateCommand(ExecuteCommandName));

        void ExecuteCommandName()
        {
            ScriptRunner.Instance.RunScript("Lua/Common.lua", "Greet");
            var message = "This is a message that should be shown in the dialog.";
            //using the dialog service as-is
            _dialogService.ShowDialog("NotificationDialog", new DialogParameters($"message={message}"), r =>
            {
                if (r.Result == ButtonResult.None)
                    Title = "Result is None";
                else if (r.Result == ButtonResult.OK)
                    Title = "Result is OK";
                else if (r.Result == ButtonResult.Cancel)
                    Title = "Result is Cancel";
                else
                    Title = "I Don't know what you did!?";
            });
            //_dialogService.ShowDialog(message);
        }

    }
}
