using System;

using AppKit;
using Foundation;

namespace fichiers_storyboard_XIB;

[Register("MainWindowController")]
public class MainWindowController : NSWindowController
{
    public MainWindowController (IntPtr handle) : base (handle)
    {
    }

    [Export ("initWithCoder:")]
    public MainWindowController (NSCoder coder) : base (coder)
    {
    }

    public MainWindowController() : base()
    {
        var contentRect = new CGRect(0, 0, 1000, 500);

        base.Window = new MainWindow(
            contentRect,
            NSWindowStyle.Titled | NSWindowStyle.Closable | NSWindowStyle.Miniaturizable | NSWindowStyle.Resizable,
            NSBackingStore.Buffered,
            false
        );

        Window.InitEvents();
    }

    public override void AwakeFromNib ()
    {
        base.AwakeFromNib ();
    }

    public new MainWindow Window {
        get { return (MainWindow)base.Window; }
    }
}