using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Library;

namespace RelationsReport
{
  internal class RelationsReportViewModel : ViewModel
  {
    private readonly Action onClose;
    public MBBindingList<RowViewModel> Rows { get; } = new MBBindingList<RowViewModel>();
    public MBBindingList<HeroCharacterViewModel> HeroesMet { get; } = new MBBindingList<HeroCharacterViewModel>();
    private HeroCharacterViewModel currentSelectedHero;
    public HeroCharacterViewModel CurrentSelectedHero => currentSelectedHero;
    private bool showingFactionRelations;
    public bool ShowingFactionRelations => showingFactionRelations;
    private bool showingHeroesRelations;
    public bool ShowingHeroesRelations => showingHeroesRelations;
    public bool IsHeroSelected => CurrentSelectedHero != null;
    public void ShowFactionRelationsScreen()
    {
      showingFactionRelations = true;
      showingHeroesRelations = false;
      GetKingdomsStuffs();
      RefreshScreenValues();
    }
    public void ShowHeroesRelationsScreen()
    {
      showingFactionRelations = false;
      showingHeroesRelations = true;
      GetHeroesStuffs();
      RefreshScreenValues();
    }
    private void RefreshScreenValues()
    {
      OnPropertyChanged("ShowingFactionRelations");
      OnPropertyChanged("ShowingHeroesRelations");
    }
    public void ExecuteClose()
    {
      onClose();
    }
    public void GetHeroesStuffs()
    {
      HeroesMet.Clear();
      foreach (var hero in Hero.AllAliveHeroes.Where(hero => hero.IsLord).OrderByDescending(hero => hero.GetRelationWithPlayer()))
        if (hero.HasMet)
          HeroesMet.Add(new HeroCharacterViewModel(hero, ChangeSelectedHero));
    }
    public void GetKingdomsStuffs()
    {
      Rows.Clear();
      foreach (var kingdom in Kingdom.All.Where(kingdom => !kingdom.IsEliminated))
      {
        MBBindingList<CellViewModel> cells = new MBBindingList<CellViewModel>();
        foreach (var kingdomOther in Kingdom.All.Where(kingdomOther => !kingdomOther.IsEliminated))
        {
          if (kingdom == kingdomOther)
          {
            cells.Add(new CellViewModel());
            continue;
          }
          cells.Add(new CellViewModel(
          ChangeHoveredKingdom,
          ResetHoveredKingdom,
          kingdom.ToString(),
          kingdomOther.ToString(),
          kingdom.IsAtWarWith(kingdomOther),
          kingdom.GetStanceWith(kingdomOther).GetDailyTributeToPay(kingdom),
          kingdom.IsAllyWith(kingdomOther),
          Campaign.Current.GetCampaignBehavior<ITradeAgreementsCampaignBehavior>().HasTradeAgreement(kingdom, kingdomOther, out _)
            ));
        }
        Rows.Add(new RowViewModel(kingdom.ToString(), cells));
      }
    }
    public void ChangeSelectedHero(HeroCharacterViewModel heroVm)
    {
      currentSelectedHero = heroVm;
      OnPropertyChanged("CurrentSelectedHero");
      OnPropertyChanged("IsHeroSelected");
    }
    public void ResetHoveredKingdom()
    {
      ChangeHoveredKingdom(null);
    }
    public void ChangeHoveredKingdom(CellViewModel gridcellVm)
    {
      foreach (var row in Rows)
        row.SetHovereds(gridcellVm?.OwnKingdomName == row.KingdomName, gridcellVm?.OtherKingdomName == row.KingdomName);
    }
    public RelationsReportViewModel(Action onclose)
    {
      onClose = onclose;
    }
  }
}
