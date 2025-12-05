using Prism.Ioc;
using Prism.Modularity;
using WPF.Bill.ViewModels;
using WPF.Bill.Views;

namespace WPF.Bill
{
    /// <summary>
    /// 账单模块
    /// </summary>
    public class BillModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            
        }

        public void RegisterTypes(IContainerRegistry services)
        {
            services.RegisterForNavigation<BillView, BillViewModel>();
            services.RegisterDialog<CreateBillView, CreateBillViewModel>();
        }
    }
}
