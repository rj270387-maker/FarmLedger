using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using System.Linq;

namespace FarmLedger;

    public class ModEntry : Mod
    {
        private ModConfig Config = null!;

        public override void Entry(IModHelper helper)
        {
            this.Config = helper.ReadConfig<ModConfig>();
            helper.Events.Input.ButtonPressed += OnButtonPressed;
        }    

                private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
                {
                    if (!Context.IsWorldReady || !Context.IsPlayerFree) return;
                    if (e.Button == this.Config.OpenSummaryKey) 
                        {
                        var reports = ProductionScanner.ScanAll(this.Helper.Translation);
                        Game1.activeClickableMenu =new LedgerMenu(reports, this.Helper.Translation);
                        
                }
            }        
    }