using System;
using System.Globalization;
using Windows.Gaming.Input;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace AppleEater
{
    // Hosts the HTML5 game (Web/index.html) and forwards the Xbox controller
    // to it as a backup in case the WebView's own Gamepad API sees nothing.
    public sealed partial class MainPage : Page
    {
        private readonly DispatcherTimer _timer;
        private string _last = "";
        private bool _ready;
        private bool _sending;

        public MainPage()
        {
            InitializeComponent();

            Web.NavigationCompleted += (s, e) =>
            {
                _ready = true;
                Web.Focus(FocusState.Programmatic);
            };
            Web.Navigate(new Uri("ms-appx-web:///Web/index.html"));

            // The B button must not close the app: the game uses it as "back"
            SystemNavigationManager.GetForCurrentView().BackRequested += (s, e) => e.Handled = true;

            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            _timer.Tick += OnTick;
            _timer.Start();
        }

        private async void OnTick(object sender, object e)
        {
            if (!_ready || _sending) return;
            var pads = Gamepad.Gamepads;
            if (pads.Count == 0) return;

            var r = pads[0].GetCurrentReading();
            // Y axes are flipped so "down" is positive, like the browser Gamepad API
            string state = string.Format(CultureInfo.InvariantCulture,
                "{0:0.00},{1:0.00},{2:0.00},{3:0.00},{4:0.00},{5:0.00},{6}",
                r.LeftThumbstickX, -r.LeftThumbstickY,
                r.RightThumbstickX, -r.RightThumbstickY,
                r.LeftTrigger, r.RightTrigger, (int)r.Buttons);
            if (state == _last) return;
            _last = state;

            _sending = true;
            try { await Web.InvokeScriptAsync("__setPad", new[] { state }); }
            catch { }
            finally { _sending = false; }
        }
    }
}
