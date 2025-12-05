using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ImTools;
using System.Windows.Input;

namespace WPF.Core.Controls
{
    public class DataPager : Control
    {
        //propdp
        public int PageSize
        {
            get { return (int)GetValue(PageSizeProperty); }
            set { SetValue(PageSizeProperty, value); }
        }

        public int PageCount
        {
            get { return (int)GetValue(PageCountProperty); }
            set { SetValue(PageCountProperty, value); }
        }

        public int PageNumber
        {
            get { return (int)GetValue(PageNumberProperty); }
            set { SetValue(PageNumberProperty, value); }
        }

        public static readonly DependencyProperty PageSizeProperty =
            DependencyProperty.Register("PageSize", typeof(int), typeof(DataPager), new PropertyMetadata(0));

        public static readonly DependencyProperty PageNumberProperty =
            DependencyProperty.Register("PageNumber", typeof(int), typeof(DataPager), new PropertyMetadata(PageNumberChangedCallback));

        public static readonly DependencyProperty PageCountProperty =
            DependencyProperty.Register("PageCount", typeof(int), typeof(DataPager), new PropertyMetadata(PageCountChangedCallback));

        public ICommand PageingCommand
        {
            get { return (ICommand)GetValue(PageingCommandProperty); }
            set { SetValue(PageingCommandProperty, value); }
        }

        public static readonly DependencyProperty PageingCommandProperty =
            DependencyProperty.Register("PageingCommand", typeof(ICommand), typeof(DataPager), new PropertyMetadata(null));

        public static void PageNumberChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is DataPager pager)
            {
                if (e.OldValue != e.NewValue)
                {
                    //pager.txtNumber.Text = e.NewValue.ToString();
                    pager.UpdateControlsValue();
                }
            }
        }

        public static void PageCountChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if(d is DataPager pager)
            {
                if (e.OldValue != e.NewValue)
                {
                    //pager.txtCount.Text = e.NewValue.ToString();
                    pager.UpdateControlsValue();
                }
            }
        }

        private void UpdateControlsValue()
        {
            if (txtCount != null)
            {
                txtCount.Text = PageCount.ToString();
            }

            if (txtNumber != null)
            {
                txtNumber.Text = PageNumber.ToString();
            }
        }

        private TextBlock txtCount, txtNumber;

        public override void OnApplyTemplate()
        {
            txtCount = (TextBlock)GetTemplateChild("txtCount");
            txtNumber = (TextBlock)GetTemplateChild("txtNumber");

            if (GetTemplateChild("btnHome") is Button btnHome)
            {
                btnHome.Click += (s, e) =>
                {
                    PageNumber = 1;
                    PageingCommand?.Execute(null);
                };
            }

            if (GetTemplateChild("btnPrev") is Button btnPrev)
            {
                btnPrev.Click += (s, e) =>
                {
                    if (PageNumber > 1)
                    {
                        PageNumber -= 1;
                        PageingCommand?.Execute(null);
                    }
                };
            }

            if (GetTemplateChild("btnNext") is Button btnNext)
            {
                btnNext.Click += (s, e) =>
                {
                    if (PageNumber == PageCount) return;

                    PageNumber += 1;
                    PageingCommand?.Execute(null);
                };
            }

            if (GetTemplateChild("btnEnd") is Button btnEnd)
            {
                btnEnd.Click += (s, e) =>
                {
                    if (PageNumber != PageCount)
                    {
                        PageNumber = PageCount;
                        PageingCommand?.Execute(null);
                    }
                };
            }

            base.OnApplyTemplate();
        }
    }
}
