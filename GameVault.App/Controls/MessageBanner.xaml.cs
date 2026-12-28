using Microsoft.Maui.Controls.Shapes;

namespace GameVault.App.Controls
{
    /// <summary>
    /// Shows an error, info, succes or warning message. Hidden as long as Text is empty.
    /// </summary>
    public partial class MessageBanner : ContentView
    {
        private const string TriangleIcon = "M12,4 L21,20 L3,20 Z M12,10 L12,14 M12,17 L12,17.5";
        private const string CircleIcon = "M12,3 A9,9 0 1 1 12,21 A9,9 0 1 1 12,3 Z M12,11 L12,16 M12,7.5 L12,8";
        private const string CheckIcon = "M4,12 L10,18 L20,6";

        public static readonly BindableProperty TextProperty =
            BindableProperty.Create(nameof(Text), typeof(string), typeof(MessageBanner), string.Empty, propertyChanged: OnMessageChanged);

        public static readonly BindableProperty KindProperty =
            BindableProperty.Create(nameof(Kind), typeof(MessageKind), typeof(MessageBanner), MessageKind.Error, propertyChanged: OnMessageChanged);

        public string? Text
        {
            get => (string?)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        public MessageKind Kind
        {
            get => (MessageKind)GetValue(KindProperty);
            set => SetValue(KindProperty, value);
        }

        public MessageBanner()
        {
            InitializeComponent();
            Refresh();
        }

        private static void OnMessageChanged(BindableObject bindable, object oldValue, object newValue) =>
            ((MessageBanner)bindable).Refresh();

        private void Refresh()
        {
            var textColor = FindColor($"{Kind}Text");

            Box.BackgroundColor = FindColor($"{Kind}Background");
            Box.Stroke = new SolidColorBrush(FindColor($"{Kind}Stroke"));
            MessageLabel.TextColor = textColor;
            MessageLabel.Text = Text;

            var iconData = Kind switch
            {
                MessageKind.Success => CheckIcon,
                MessageKind.Info => CircleIcon,
                _ => TriangleIcon
            };
            Icon.Stroke = new SolidColorBrush(textColor);
            Icon.Data = (Geometry)new PathGeometryConverter().ConvertFromInvariantString(iconData)!;

            IsVisible = !string.IsNullOrEmpty(Text);
        }

        private static Color FindColor(string key) => Application.Current?.Resources.TryGetValue(key, out var value) == true && value is Color color ? color : Colors.Transparent;
    }
}
