using TaleWorlds.Library;

namespace RelationsReport
{
  internal class RowViewModel : ViewModel
  {
    public string KingdomName { get; }
    public MBBindingList<CellViewModel> Cells { get; }
    private bool isLeftHovered;
    private bool isTopHovered;
    public string ColorStringToUseTop => isTopHovered ? "#FFD77CFF" : "#FAF4DEFF";
    public string ColorStringToUseLeft => isLeftHovered ? "#FFD77CFF " : "#FAF4DEFF";
    public void SetHovereds(bool left, bool top)
    {
      isTopHovered = top;
      isLeftHovered = left;
      OnPropertyChanged("ColorStringToUseTop");
      OnPropertyChanged("ColorStringToUseLeft");
    }
    public RowViewModel(string kingdomName, MBBindingList<CellViewModel> cells)
    {
      KingdomName = kingdomName;
      Cells = cells;
    }
  }
}
