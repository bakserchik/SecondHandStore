using SecondHandStore.Data;
using SecondHandStore.UI;

namespace SecondHandStore;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Database.Initialize();
        Application.Run(new MainForm());
    }
}
