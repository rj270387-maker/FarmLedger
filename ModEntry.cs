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
            helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;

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
            private void OnGameLaunched(object? sender, StardewModdingAPI.Events.GameLaunchedEventArgs e)
                {
                    var configMenu = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
                    if (configMenu is null)
                        return;

                    configMenu.Register(
                        mod: this.ModManifest,
                        reset: () => this.Config = new ModConfig(),
                        save: () => this.Helper.WriteConfig(this.Config)
                    );

                    configMenu.AddKeybind(
                        mod: this.ModManifest,
                        name: () => this.Helper.Translation.Get("config.hotkey.name"),
                        tooltip: () => this.Helper.Translation.Get("config.hotkey.tooltip"),
                        getValue: () => this.Config.OpenSummaryKey,
                        setValue: value => this.Config.OpenSummaryKey = value
                    );
                }

    }
