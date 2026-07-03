namespace fichiers_storyboard_XIB;

[Register("AppDelegate")]
public class AppDelegate : NSApplicationDelegate
{
    private MainWindowController mainWindowController;
    private NSStatusItem statusItem;
    
    public override void DidFinishLaunching (NSNotification notification)
    {
        mainWindowController = new MainWindowController ();
        mainWindowController.Window.MakeKeyAndOrderFront (this);
        
        var secondWindow = new SecondWindow();
        secondWindow.MakeKeyAndOrderFront(this);

        // Create a Status Bar Menu
        statusItem = NSStatusBar.SystemStatusBar.CreateStatusItem(NSStatusItemLength.Variable);

        statusItem.Button.Title = "Phrases";

        var menu = new NSMenu();

        var address = new NSMenuItem("Address");
        address.Activated += (sender, e) =>
        {
            Console.WriteLine("Address Selected");
        };
        menu.AddItem(address);

        var date = new NSMenuItem("Date");
        date.Activated += (sender, e) =>
        {
            Console.WriteLine("Date Selected");
        };
        menu.AddItem(date);

        statusItem.Menu = menu;
    }

    public override void WillTerminate(NSNotification notification)
    {
        // Insert code here to tear down your application
    }
}