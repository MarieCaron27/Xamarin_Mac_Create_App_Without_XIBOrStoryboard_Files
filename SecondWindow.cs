using System;

using AppKit;
using Foundation;

namespace fichiers_storyboard_XIB;

[Register("SecondWindow")]
public class SecondWindow : NSWindow
{ 
    public SecondWindow() : base(
        new CGRect(200, 200, 400, 300), 
        NSWindowStyle.Titled | NSWindowStyle.Closable, 
        NSBackingStore.Buffered, 
        false)
    { 
        Title = "Seconde fenêtre";
        ContentView = new NSView(Frame);
        
        var button = new NSButton(new CGRect(10, 10, 100, 30))
        {
            Title = "Clique"
        };
        
        ContentView.AddSubview(button);
    }

    public override void AwakeFromNib()
    {
        base.AwakeFromNib();

        // Do any additional setup after loading the view.
        var ClickMeButton = new NSButton (new CGRect (10, 10, 100, 30)){
            AutoresizingMask = NSViewResizingMask.MinYMargin
        };
        this.ContentView.AddSubview (ClickMeButton);
    }
}