using TaleWorlds.Library;

namespace RelationsReport
{
  internal class CellViewModel : ViewModel
  {
    public string OtherKingdomName { get; }
    public bool IsEmpty { get; }
    public bool War { get; }
    public bool Peace { get; }
    public bool Ally { get; }
    public bool Trade { get; }
    public string TributeText { get; }
    public CellViewModel(string kingdomName, bool war, int tribute, bool ally, bool trade)
    {
      OtherKingdomName = kingdomName;
      War = war;
      Ally = ally;
      Trade = trade;
      TributeText = tribute > 0 ? "Tribute: " + tribute : "";
      Peace = !War && !Ally;
      IsEmpty = false;
    }
    public CellViewModel()
    {
      TributeText = "";
      IsEmpty = true;
    }
  }
}
