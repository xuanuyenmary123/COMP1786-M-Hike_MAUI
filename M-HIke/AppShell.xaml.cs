namespace M_HIke
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Views.AddHikePage), typeof(Views.AddHikePage));
            Routing.RegisterRoute(nameof(Views.EditHikePage), typeof(Views.EditHikePage));
        }
    }
}