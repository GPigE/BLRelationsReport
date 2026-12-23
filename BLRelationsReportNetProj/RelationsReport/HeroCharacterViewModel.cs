using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Items;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace RelationsReport
{
  internal class HeroCharacterViewModel : ViewModel
  {
    public string NameText { get; }
    public string NameLinkText { get; }
    public string KingdomRankText { get; }
    public string NameRelation => $"{NameText} - {RelationToPlayer}";
    public bool IsPregnant { get; }
    public float RelationToPlayer { get; }
    public HintViewModel PregnantHint { get; }
    public MBBindingList<EncyclopediaTraitItemVM> Traits { get; }
    public HeroViewModel HeroCharacter { get; }
    private Action<HeroCharacterViewModel> SelectHeroMethod;
    public void SelectThisHero() => SelectHeroMethod?.Invoke(this);
    public void GoToCharacterNameLink(string the) => Campaign.Current.EncyclopediaManager.GoToLink(the);
    public HeroCharacterViewModel(Hero hero, Action<HeroCharacterViewModel> selectHeroMethod)
    {
      SelectHeroMethod = selectHeroMethod;
      NameText = hero.Name.ToString();
      KingdomRankText = (hero.Clan != null && hero.Clan.Kingdom != null) ? CampaignUIHelper.GetHeroKingdomRank(hero) : null;
      IsPregnant = hero.IsPregnant;
      PregnantHint = new HintViewModel(GameTexts.FindText("str_pregnant"));
      MBBindingList<EncyclopediaTraitItemVM> bababooey = new MBBindingList<EncyclopediaTraitItemVM>();
      foreach (var trait in CampaignUIHelper.GetHeroTraits())
      {
        if (hero.GetTraitLevel(trait) == 0)
          continue;
        bababooey.Add(new EncyclopediaTraitItemVM(trait, hero));
      }
      Traits = bababooey;
      HeroCharacter = new HeroViewModel(TaleWorlds.Core.ViewModelCollection.CharacterViewModel.StanceTypes.EmphasizeFace);
      HeroCharacter.FillFrom(hero, -1, hero.IsNotable, true);
      HeroCharacter.SetEquipment(EquipmentIndex.Head, default);
      HeroCharacter.SetEquipment(EquipmentIndex.HorseHarness, default);
      HeroCharacter.SetEquipment(EquipmentIndex.Horse, default);
      RelationToPlayer = hero.GetRelationWithPlayer();
      NameLinkText = hero.EncyclopediaLinkWithName.ToString();
    }
  }
}
