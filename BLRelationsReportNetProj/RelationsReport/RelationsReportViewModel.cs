using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Library;

namespace RelationsReport
{
  internal class RelationsReportViewModel : ViewModel
  {
    private readonly Action onClose;
    public MBBindingList<RowViewModel> Rows { get; } = new MBBindingList<RowViewModel>();
    private bool showingFactionRelations;
    public bool ShowingFactionRelations => showingFactionRelations;
    private bool showingHeroesRelations;
    public bool ShowingHeroesRelations => showingHeroesRelations;
    public void ShowFactionRelationsScreen()
    {
      showingFactionRelations = true;
      showingHeroesRelations = false;
      RefreshScreenValues();
    }
    public void ShowHeroesRelationsScreen()
    {
      showingFactionRelations = false;
      showingHeroesRelations = true;
      RefreshScreenValues();
    }
    private void RefreshScreenValues()
    {
      OnPropertyChanged("ShowingFactionRelations");
      OnPropertyChanged("ShowingHeroesRelations");
    }
    public RelationsReportViewModel(Action onclose)
    {
      onClose = onclose;
    }
    public void ExecuteClose()
    {
      onClose();
    }
    public void GetKingdomsStuffs()
    {
      foreach (var kingdom in Kingdom.All)
      {
        MBBindingList<CellViewModel> cells = new MBBindingList<CellViewModel>();
        foreach (var kingdomOther in Kingdom.All)
        {
          if (kingdom == kingdomOther)
          {
            cells.Add(new CellViewModel());
            continue;
          }
          cells.Add(new CellViewModel(kingdomOther.Name.ToString(),
            kingdom.IsAtWarWith(kingdomOther),
           kingdom.GetStanceWith(kingdomOther).GetDailyTributeToPay(kingdom),
            kingdom.IsAllyWith(kingdomOther),
            Campaign.Current.GetCampaignBehavior<ITradeAgreementsCampaignBehavior>().HasTradeAgreement(kingdom, kingdomOther, out _)
            ));
        }
        Rows.Add(new RowViewModel(kingdom.ToString(), cells));
      }
    }
  }
}
