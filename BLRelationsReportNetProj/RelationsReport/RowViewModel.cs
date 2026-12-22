using TaleWorlds.Library;

namespace RelationsReport
{
  internal class RowViewModel : ViewModel
  {
    public string KingdomName { get; }
    public MBBindingList<CellViewModel> Cells { get; }
    public RowViewModel(string kingdomName, MBBindingList<CellViewModel> cells)
    {
      KingdomName = kingdomName;
      Cells = cells;
    }
  }
}
