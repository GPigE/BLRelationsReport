using System;
using TaleWorlds.Library;

namespace RelationsReport
{
  internal class CellViewModel : ViewModel
  {
    public string OwnKingdomName { get; }
    public string OtherKingdomName { get; }
    public bool IsEmpty { get; }
    public bool War { get; }
    public bool Peace { get; }
    public bool Ally { get; }
    public bool Trade { get; }
    public string TributeText { get; }
    public Action<CellViewModel> _onSetAsCurrent;
    public Action _onResetCurrent;
    public void ExecuteSetAsCurrent() => _onSetAsCurrent?.Invoke(this);
    public void ExecuteResetCurrent() => _onResetCurrent?.Invoke();
    public CellViewModel(Action<CellViewModel> actionsetcurrent, Action resetcurrent, string kingdomName, string otherKingdomName, bool war, int tribute, bool ally, bool trade)
    {
      _onSetAsCurrent = actionsetcurrent;
      _onResetCurrent = resetcurrent;
      OwnKingdomName = kingdomName;
      OtherKingdomName = otherKingdomName;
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
