using KitabxanaPlus.Forms;

namespace KitabxanaPlus;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var store = new LibraryStore();
        Application.Run(new DashboardForm(store));
    }
}
