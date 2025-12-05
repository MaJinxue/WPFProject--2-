using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace WPF.Zero
{
    /// <summary>
    /// 密码框的行为
    /// </summary>
    public class PasswordBehavior:Behavior<PasswordBox>
    {
        protected override void OnAttached()
        {
            AssociatedObject.PasswordChanged += AssociatedObject_PasswordChanged;
            base.OnAttached();
        }

        protected override void OnDetaching()
        {
            AssociatedObject.PasswordChanged -= AssociatedObject_PasswordChanged;
            base.OnDetaching();
        }

        private void AssociatedObject_PasswordChanged(object sender, RoutedEventArgs e)
        {
            //当密码框控件的密码发生变化时，去获取附加属性的Password值，如果不同，就更新附加属性
            var passwordBox = sender as PasswordBox;
            string password = PasswordExtension.GetPassword(passwordBox);
            if (passwordBox != null&&password!=passwordBox.Password)
            {
                PasswordExtension.SetPassword(passwordBox, passwordBox.Password);
            }
        }
    }

    internal class PasswordExtension
    {
        //prop,双击Tab
        public static string GetPassword(DependencyObject obj)
        {
            return (string)obj.GetValue(PasswordProperty);
        }

        public static void SetPassword(DependencyObject obj, string value)
        {
            obj.SetValue(PasswordProperty, value);
        }

        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.RegisterAttached("Password", typeof(string), typeof(PasswordExtension), new PropertyMetadata(null, PropertyChangedCallBack));

        public static void PropertyChangedCallBack(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        {
            //当附加属性Password发生变化时，去更新附加属性的附加对象上的密码框本来的Password的值
            var passwordBox = obj as PasswordBox;
            string password = (string)e.NewValue;

            if (password != null && passwordBox.Password!= password)
            {
                passwordBox.Password = password;
            }
        }
    }
}
