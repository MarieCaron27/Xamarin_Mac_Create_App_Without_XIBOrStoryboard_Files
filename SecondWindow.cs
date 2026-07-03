using System;

using AppKit;
using Foundation;

namespace fichiers_storyboard_XIB;

[Register("SecondWindow")]
public class SecondWindow : NSWindow
{
    public SecondWindow() : base()
    {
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