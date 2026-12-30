using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Menus;

namespace FarmLedger;

public class LedgerMenu :  IClickableMenu
{
    private readonly List<LocationReport> Reports;
    private readonly ITranslationHelper I18n;
    

    public LedgerMenu(List<LocationReport> reports, ITranslationHelper i18n)
        : base(
            x: (Game1.uiViewport.Width - 800) / 2,
            y: (Game1.uiViewport.Height - Math.Max(360, 280 + reports.Count * 45)) / 2,
            width: 800,
            height: Math.Max(360, 280 + reports.Count * 45),
            showUpperRightCloseButton: true)
    {
        this.Reports = reports;
        this.I18n = i18n;
        this.upperRightCloseButton.bounds.Y += 64;
    }
    public override void draw(SpriteBatch b)
    {
        b.Draw(Game1.fadeToBlackRect, Game1.graphics.GraphicsDevice.Viewport.Bounds,Color.Black * 0.75f);
        Game1.drawDialogueBox(this.xPositionOnScreen, this.yPositionOnScreen, this.width, this.height, speaker: false, drawOnlyBox: true);
        string title = this.I18n.Get("menu.title");
        Utility.drawTextWithShadow(b, title, Game1.dialogueFont, new Vector2(this.xPositionOnScreen +48, this.yPositionOnScreen +108), Game1.textColor);
        int currentY = this.yPositionOnScreen +175;
            if (this.Reports.Count == 0)
                {
                    string emptyText = this.I18n.Get("menu.empty");
                    Utility.drawTextWithShadow(b, emptyText, Game1.smallFont, new Vector2(this.xPositionOnScreen + 48, currentY), Game1.textColor);
                }
            else {foreach(var report in this.Reports)
            {
                string rowText = this.I18n.Get("menu.row", new
                {
                    location = report.LocationDisplayName,
                    ready = report.ReadyCount,
                    readyGold = $"{report.ReadyGold:N0}",
                    working = report.WorkingCount,
                    workingGold = $"{report.WorkingGold:N0}"
                });
                Utility.drawTextWithShadow(b, rowText, Game1.smallFont, new Vector2(this.xPositionOnScreen + 48, currentY), Game1.textColor);
                currentY += 42;
                }}
                
                string totalText = this.I18n.Get("menu.total", new
                {
                    ready = this.Reports.Sum(r => r.ReadyCount),
                    readyGold = $"{this.Reports.Sum(r => r.ReadyGold):N0}",
                    working = this.Reports.Sum(r => r.WorkingCount),
                    workingGold = $"{this.Reports.Sum(r => r.WorkingGold):N0}"
                });
                
                Utility.drawTextWithShadow(b, totalText, Game1.smallFont, new Vector2(this.xPositionOnScreen + 48, this.yPositionOnScreen + this.height - 75), Game1.textColor);
    
                base.draw(b);
                this.drawMouse(b);
            }           
            public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
                {
                    base.gameWindowSizeChanged(oldBounds, newBounds);
                    this.xPositionOnScreen = (Game1.uiViewport.Width - this.width) / 2;
                    this.yPositionOnScreen = (Game1.uiViewport.Height - this.height) / 2;
                    this.upperRightCloseButton.bounds.X = this.xPositionOnScreen + this.width - 36;
                    this.upperRightCloseButton.bounds.Y = this.yPositionOnScreen + 64;
                }
              
            
    
}