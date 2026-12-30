namespace FarmLedger;

public class LocationReport
{
    public string LocationDisplayName {get; set;} = "";
    public int ReadyCount {get; set;}
    public int WorkingCount {get; set;}
    public int ReadyGold {get; set;}
    public int WorkingGold {get; set;}
}