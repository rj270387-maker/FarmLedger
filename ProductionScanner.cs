using StardewValley;
using System.Collections.Generic;
using StardewModdingAPI;

namespace FarmLedger;

public static class ProductionScanner
{
    public static List<LocationReport> ScanAll(ITranslationHelper i18n)
    {
        var reports = new List<LocationReport>();

        Utility.ForEachLocation(location => 
        {   
            int ready = 0;
            int working = 0;
            int readyGold = 0;
            int workingGold = 0;
            
            foreach(StardewValley.Object obj in location.objects.Values)
            {
                if (obj.heldObject.Value == null) continue;
                if (obj is StardewValley.Objects.Chest) continue;
                int itemValue = obj.heldObject.Value.sellToStorePrice() * obj.heldObject.Value.Stack;

                if (obj. readyForHarvest.Value) 
                {
                    ready++;
                    readyGold += itemValue;
                }
                else if (obj.MinutesUntilReady > 0)
                {
                    working++;
                    workingGold +=itemValue;
                }


                    
            }
                if (ready > 0 || working > 0)
                {
                    Translation customName = i18n.Get($"location.{location.Name}");
                    string displayName = customName.HasValue() ? customName.ToString() : location.DisplayName;

                    reports.Add(new LocationReport
                {
                    LocationDisplayName = location.DisplayName = displayName,
                    ReadyCount = ready,
                    WorkingCount = working,
                    ReadyGold = readyGold,
                    WorkingGold = workingGold
                });

                }
                return true;
        });
            return reports;
    }        
}