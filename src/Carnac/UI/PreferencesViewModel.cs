using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Windows.Input;
using System.Windows.Media;
using System.Globalization;
using System.Threading;
using Carnac.Logic;
using Carnac.Logic.Enums;
using Carnac.Logic.Models;
using Carnac.Logic.Native;
using SettingsProviderNet;

namespace Carnac.UI
{
    public class PreferencesViewModel : NotifyPropertyChanged
    {
        readonly ISettingsProvider settingsProvider;
        
        public PreferencesViewModel(ISettingsProvider settingsProvider, IScreenManager screenManager)
        {
            this.settingsProvider = settingsProvider;
            
            Screens = new ObservableCollection<DetailedScreen>(screenManager.GetScreens());

            Settings = settingsProvider.GetSettings<PopupSettings>();

            PlaceScreen();

            AvailableColors = new ObservableCollection<AvailableColor>();
            var properties = typeof(Colors).GetProperties(BindingFlags.Static | BindingFlags.Public);
            foreach (var prop in properties)
            {
                var name = prop.Name;
                var value = (Color)prop.GetValue(null, null);

                var availableColor = new AvailableColor(name, value);
                if (Settings.FontColor == name)
                    FontColor = availableColor;
                if (Settings.ItemBackgroundColor == name)
                    ItemBackgroundColor = availableColor;

                if (Settings.LeftClickColor == name)
                    LeftClickColor = availableColor;
                if (Settings.RightClickColor == name)
                    RightClickColor = availableColor;
                if (Settings.ScrollClickColor == name)
                    ScrollClickColor = availableColor;
                if (Settings.XButton1ClickColor == name)
                    XButton1ClickColor = availableColor;
                if (Settings.XButton2ClickColor == name)
                    XButton2ClickColor = availableColor;

                AvailableColors.Add(availableColor);
            }

            if (LeftClickColor == null)
            {
                LeftClickColor = new AvailableColor("OrangeRed", Colors.OrangeRed);
            }
            if (RightClickColor == null)
            {
                RightClickColor = new AvailableColor("RoyalBlue", Colors.RoyalBlue);
            }
            if (ScrollClickColor == null)
            {
                ScrollClickColor = new AvailableColor("Gold", Colors.Gold);
            }
            if (XButton1ClickColor == null)
            {
                XButton1ClickColor = new AvailableColor("Peru", Colors.Peru);
            }
            if (XButton2ClickColor == null)
            {
                XButton2ClickColor = new AvailableColor("Plum", Colors.Plum);
            }


            SaveCommand = new DelegateCommand(SaveSettings);
            ResetToDefaultsCommand = new DelegateCommand(() => settingsProvider.ResetToDefaults<PopupSettings>());
            VisitCommand = new DelegateCommand(Visit);
            SwitchLanguageCommand = new DelegateCommand(SwitchLanguage);

            // Initialize current language
            CurrentLanguage = Thread.CurrentThread.CurrentUICulture.Name.StartsWith("ko") ? "한글" : "English";
        }

        public ICommand VisitCommand { get; private set; }

        public ICommand ResetToDefaultsCommand { get; private set; }

        public ICommand SaveCommand { get; private set; }

        public ICommand SwitchLanguageCommand { get; private set; }

        private string currentLanguage;
        public string CurrentLanguage
        {
            get { return currentLanguage; }
            set
            {
                currentLanguage = value;
                OnPropertyChanged("CurrentLanguage");
            }
        }

        public ObservableCollection<AvailableColor> AvailableColors { get; private set; }

        public ObservableCollection<DetailedScreen> Screens { get; set; }

        public DetailedScreen SelectedScreen { get; set; }

        public PopupSettings Settings { get; set; }

        public string Version
        {
            get { return Assembly.GetExecutingAssembly().GetName().Version.ToString(); }
        }

        readonly List<string> authors = new List<string>
                                                    {
                                                         "Brendan Forster",
                                                         "Alex Friedman",
                                                         "Jon Galloway",
                                                         "Jake Ginnivan",
                                                         "Paul Jenkins",
                                                         "Dmitry Pursanov",
                                                         "Chris Sainty",
                                                         "Andrew Tobin",
                                                         "Henrik Andersson",
                                                         "Boris Fritscher"
                                                     };
        readonly List<string> components = new List<string>
                                                       {
                                                         "MahApps.Metro",
                                                         "Fody",
                                                         "NSubstitute",
                                                         "Reactive Extensions",
                                                         "Squirrel.Windows",
                                                         "MouseKeyHook"
                                                     };
        public string Authors
        {
            get { return string.Join(", ", authors); }
        }

        public string Components
        {
            get { return string.Join(", ", components); }
        }

        public AvailableColor FontColor { get; set; }

        public AvailableColor ItemBackgroundColor { get; set; }

        public AvailableColor LeftClickColor { get; set; }

        public AvailableColor RightClickColor { get; set; }

        public AvailableColor ScrollClickColor { get; set; }

        public AvailableColor XButton1ClickColor { get; set; }

        public AvailableColor XButton2ClickColor { get; set; }

        // Localized string properties
        public string TabGeneral => Properties.Strings.TabGeneral;
        public string TabKeyboard => Properties.Strings.TabKeyboard;
        public string TabMouse => Properties.Strings.TabMouse;
        public string TabAbout => Properties.Strings.TabAbout;
        public string TopOffset => Properties.Strings.TopOffset;
        public string BottomOffset => Properties.Strings.BottomOffset;
        public string LeftOffset => Properties.Strings.LeftOffset;
        public string RightOffset => Properties.Strings.RightOffset;
        public string MaximumDisplayItems => Properties.Strings.MaximumDisplayItems;
        public string AutoUpdate => Properties.Strings.AutoUpdate;
        public string AutoUpdateDescription => Properties.Strings.AutoUpdateDescription;
        public string PopupTextWidth => Properties.Strings.PopupTextWidth;
        public string PopupOpacity => Properties.Strings.PopupOpacity;
        public string PopupFadeDelay => Properties.Strings.PopupFadeDelay;
        public string FontSize => Properties.Strings.FontSize;
        public string FontColour => Properties.Strings.FontColour;
        public string BackgroundColor => Properties.Strings.BackgroundColor;
        public string ShortcutsOnly => Properties.Strings.ShortcutsOnly;
        public string ShortcutsOnlyDescription => Properties.Strings.ShortcutsOnlyDescription;
        public string OnlyKeysWithModifiers => Properties.Strings.OnlyKeysWithModifiers;
        public string OnlyKeysWithModifiersDescription => Properties.Strings.OnlyKeysWithModifiersDescription;
        public string ShowSpaceAsUnicode => Properties.Strings.ShowSpaceAsUnicode;
        public string ShowSpaceAsUnicodeDescription => Properties.Strings.ShowSpaceAsUnicodeDescription;
        public string ShowApplicationIcon => Properties.Strings.ShowApplicationIcon;
        public string ShowApplicationIconDescription => Properties.Strings.ShowApplicationIconDescription;
        public string ProcessFilter => Properties.Strings.ProcessFilter;
        public string ProcessFilterDescription => Properties.Strings.ProcessFilterDescription;
        public string ShowMouseClicks => Properties.Strings.ShowMouseClicks;
        public string ShowClicksAsKeys => Properties.Strings.ShowClicksAsKeys;
        public string ShowScrollAsKeys => Properties.Strings.ShowScrollAsKeys;
        public string MouseKeySize => Properties.Strings.MouseKeySize;
        public string StartScale => Properties.Strings.StartScale;
        public string StartBorder => Properties.Strings.StartBorder;
        public string StartOpacity => Properties.Strings.StartOpacity;
        public string StopScale => Properties.Strings.StopScale;
        public string StopBorder => Properties.Strings.StopBorder;
        public string StopOpacity => Properties.Strings.StopOpacity;
        public string CircleFadeDelay => Properties.Strings.CircleFadeDelay;
        public string LeftClickColorLabel => Properties.Strings.LeftClickColor;
        public string RightClickColorLabel => Properties.Strings.RightClickColor;
        public string ScrollClickColorLabel => Properties.Strings.ScrollClickColor;
        public string XButton1ClickColorLabel => Properties.Strings.XButton1ClickColor;
        public string XButton2ClickColorLabel => Properties.Strings.XButton2ClickColor;
        public string ResetToDefaults => Properties.Strings.ResetToDefaults;
        public string Save => Properties.Strings.Save;
        public string VisitCarnacWebsite => Properties.Strings.VisitCarnacWebsite;
        public string ACode52Project => Properties.Strings.ACode52Project;
        public string AProjectBy => Properties.Strings.AProjectBy;
        public string CarnacUses => Properties.Strings.CarnacUses;
        public string VersionText => Properties.Strings.Version;
        public string Language => Properties.Strings.Language;

        void Visit()
        {
            try
            {
                Process.Start("http://code52.org/carnac/");
            }
            catch
            {
                //I forget what exceptions can be raised if the browser is crashed?
            }
        }

        void SaveSettings()
        {
            if (Screens.Count < 1)
                return;

            if (SelectedScreen == null)
                SelectedScreen = Screens.First();

            Settings.Screen = SelectedScreen.Index;

            if (SelectedScreen.NotificationPlacementTopLeft)
                Settings.Placement = NotificationPlacement.TopLeft;
            else if (SelectedScreen.NotificationPlacementBottomLeft)
                Settings.Placement = NotificationPlacement.BottomLeft;
            else if (SelectedScreen.NotificationPlacementTopRight)
                Settings.Placement = NotificationPlacement.TopRight;
            else if (SelectedScreen.NotificationPlacementBottomRight)
                Settings.Placement = NotificationPlacement.BottomRight;
            else
                Settings.Placement = NotificationPlacement.BottomLeft;

            PlaceScreen();

            Settings.SettingsConfigured = true;
            Settings.FontColor = FontColor.Name;
            Settings.ItemBackgroundColor = ItemBackgroundColor.Name;
            Settings.LeftClickColor = LeftClickColor.Name;
            Settings.RightClickColor = RightClickColor.Name;
            Settings.ScrollClickColor = ScrollClickColor.Name;
            Settings.XButton1ClickColor = XButton1ClickColor.Name;
            Settings.XButton2ClickColor = XButton2ClickColor.Name;
            settingsProvider.SaveSettings(Settings);
        }

        void PlaceScreen()
        {
            if (Screens == null) 
                return;

            SelectedScreen = Screens.FirstOrDefault(s => s.Index == Settings.Screen);

            if (SelectedScreen == null) 
                return;

            switch (Settings.Placement)
            {
                case NotificationPlacement.TopLeft:
                    SelectedScreen.NotificationPlacementTopLeft = true;
                    break;
                case NotificationPlacement.BottomLeft:
                    SelectedScreen.NotificationPlacementBottomLeft = true;
                    break;
                case NotificationPlacement.TopRight:
                    SelectedScreen.NotificationPlacementTopRight = true;
                    break;
                case NotificationPlacement.BottomRight:
                    SelectedScreen.NotificationPlacementBottomRight = true;
                    break;
                default:
                    SelectedScreen.NotificationPlacementBottomLeft = true;
                    break;
            }

            Settings.Left = SelectedScreen.Left;
        }

        void SwitchLanguage()
        {
            CultureInfo newCulture;
            if (Thread.CurrentThread.CurrentUICulture.Name.StartsWith("ko"))
            {
                newCulture = new CultureInfo("en");
                CurrentLanguage = "English";
            }
            else
            {
                newCulture = new CultureInfo("ko-KR");
                CurrentLanguage = "한글";
            }

            Thread.CurrentThread.CurrentUICulture = newCulture;
            Thread.CurrentThread.CurrentCulture = newCulture;
            CultureInfo.DefaultThreadCurrentUICulture = newCulture;
            CultureInfo.DefaultThreadCurrentCulture = newCulture;

            // Notify all properties to refresh
            OnPropertyChanged(string.Empty);
        }
    }
}