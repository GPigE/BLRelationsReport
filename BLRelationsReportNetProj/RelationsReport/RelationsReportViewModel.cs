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
