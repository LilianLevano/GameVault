using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Controls
{
    /// <summary>
    /// A password field with a button that shows or hides the password.
    /// The click handler is display logic of the control itself, so it does not belong in a ViewModel.
    /// </summary>
    public partial class PasswordEntry : ContentView
    {
        public static readonly BindableProperty TextProperty =
            BindableProperty.Create(nameof(Text), typeof(string), typeof(PasswordEntry), string.Empty, BindingMode.TwoWay);

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        public PasswordEntry()
        {
            InitializeComponent();
        }

        private void OnEyeClicked(object? sender, EventArgs e)
        {
            InnerEntry.IsPassword = !InnerEntry.IsPassword;
            EyeButton.Source = InnerEntry.IsPassword ? "eye.png" : "eye_off.png";
        }
    }
}
