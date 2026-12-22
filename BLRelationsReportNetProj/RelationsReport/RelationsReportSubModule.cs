using System;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension.Standalone;

namespace RelationsReport
{
  public class RelationsReportSubModule : MBSubModuleBase
  {
    protected override void OnSubModuleLoad()
    {
      HotKeyManager.RegisterContext(new KeybindCategory("relationsReportKeybindCategory", 0, GameKeyContext.GameKeyContextType.AuxiliarySerializedAndShownInOptions));
      ScreenManager.OnPushScreen += OnPushScreen;
    }
    private void OnPushScreen(ScreenBase pushedScreen)
    {
      if (pushedScreen is MapScreen mapScreen)
        mapScreen.AddMapView<RelationsReportMapView>();
    }
  }
  internal class RelationsReportMapView : MapView
  {
    private RelationsReportViewModel relationsreportviewmodel;
    protected override void CreateLayout()
    {
      base.CreateLayout();
      MapScreen.SceneLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("relationsReportKeybindCategory"));
    }
    protected override void OnMapScreenUpdate(float dt)
    {
      base.OnMapScreenUpdate(dt);
      if (MapScreen.SceneLayer.Input.IsHotKeyPressed("relationsReportModOpenMenu"))
        if (Layer == null)
          OpenScreen();
        else
          CloseScreen();
    }
    protected override bool IsEscaped()
    {
      if (Layer == null)
        return base.IsEscaped();
      CloseScreen();
      return true;
    }
    protected override void OnDeactivate()
    {
      base.OnDeactivate();
      if (Layer != null)
        CloseScreen();
    }
    void OpenScreen()
    {
      MapScreen.SetIsInCampaignOptions(true);
      relationsreportviewmodel = new RelationsReportViewModel(CloseScreen);
      relationsreportviewmodel.GetKingdomsStuffs();
      GauntletLayer layer = new GauntletLayer("RelationsReport", 150, false);
      layer.LoadMovie("RelationsReportScreen", relationsreportviewmodel);
      layer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.Mouse);
      Layer = layer;
      MapScreen.AddLayer(Layer);
    }
    void CloseScreen()
    {
      MapScreen.SetIsInCampaignOptions(false);
      Layer.InputRestrictions.ResetInputRestrictions();
      MapScreen.RemoveLayer(Layer);
      Layer = null;
      relationsreportviewmodel.OnFinalize();
      relationsreportviewmodel = null;
    }
  }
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
            continue;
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
  internal class CellViewModel : ViewModel
  {
    public string KingdomName { get; }
    public bool Peace { get; }
    public bool War { get; }
    public bool Ally { get; }
    public bool Trade { get; }
    public string TributeText { get; }
    public CellViewModel(string kingdomName, bool war, int tribute, bool ally, bool trade)
    {
      KingdomName = kingdomName;
      War = war;
      Ally = ally;
      Trade = trade;
      TributeText = tribute > 0 ? "Tribute: " + tribute : "";
      Peace = !War && !Ally;
    }
  }
}
