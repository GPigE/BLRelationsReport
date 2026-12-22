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
      relationsreportviewmodel.GetNorthEmpireShit();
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
    public MBBindingList<CellViewModel> Cells { get; } = new MBBindingList<CellViewModel>();
    public RelationsReportViewModel(Action onclose)
    {
      onClose = onclose;
    }
    public void ExecuteClose()
    {
      onClose();
    }
    public void GetNorthEmpireShit()
    {
      // Kingdom.All can foreach this so do it for when for reals later

      Kingdom north = Campaign.Current.CampaignObjectManager.Find<Kingdom>("empire");
      Kingdom south = Campaign.Current.CampaignObjectManager.Find<Kingdom>("empire_s");

      Cells.Add(new CellViewModel(north.IsAtWarWith(south),
       north.GetStanceWith(south).GetDailyTributeToPay(north),
        north.IsAllyWith(south),
        Campaign.Current.GetCampaignBehavior<ITradeAgreementsCampaignBehavior>().HasTradeAgreement(north, south, out _)
        ));
    }
  }
  internal class CellViewModel : ViewModel
  {
    public bool Peace { get; }
    public bool War { get; }
    public bool Ally { get; }
    public bool Trade { get; }
    public string TributeText { get; }
    public CellViewModel(bool war, int tribute, bool ally, bool trade)
    {
      War = war;
      Ally = ally;
      Trade = trade;
      TributeText = tribute > 0 ? "Tribute: " + tribute : "";
      Peace = !War && !Ally;
    }
  }
}
