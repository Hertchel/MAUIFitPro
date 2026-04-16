using MauiFitPro.Pages;

namespace MauiFitPro
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register routes for navigation
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            Routing.RegisterRoute(nameof(ForgotPage), typeof(ForgotPage));
            Routing.RegisterRoute(nameof(SplashPage), typeof(SplashPage));

            Routing.RegisterRoute(nameof(DashboardPage), typeof(DashboardPage));
            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
            Routing.RegisterRoute(nameof(WorkoutsPage), typeof(WorkoutsPage));
            Routing.RegisterRoute(nameof(SchedulePage), typeof(SchedulePage));
            Routing.RegisterRoute(nameof(ProgressPage), typeof(ProgressPage));


            Routing.RegisterRoute("DashboardPage", typeof(Pages.DashboardPage));
            Routing.RegisterRoute("RegisterPage", typeof(Pages.RegisterPage));
            Routing.RegisterRoute("ForgotPage", typeof(Pages.ForgotPage));
        }
    }
}