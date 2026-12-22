using SandBox.View.Map;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;

namespace RelationsReport
{
  internal class RelationsReportMapView : MapView
  {
    private RelationsReportViewModel relationsReportViewModel;
    private GauntletLayer gauntletLayer;
    protected override void CreateLayout()
    {
      base.CreateLayout();
      MapScreen.SceneLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("relationsReportKeybindCategory"));
    }
    protected override void OnMapScreenUpdate(float dt)
    {
      base.OnMapScreenUpdate(dt);
      if (MapScreen.SceneLayer.Input.IsHotKeyPressed("relationsReportModOpenMenu"))
        if (relationsReportViewModel == null)
          OpenScreen();
        else
          CloseScreen();
    }
    protected override bool IsEscaped()
    {
      if (relationsReportViewModel == null)
        return base.IsEscaped();
      CloseScreen();
      return true;
    }
    protected override void OnDeactivate()
    {
      if (relationsReportViewModel != null)
        CloseScreen();
      base.OnDeactivate();
    }
    void OpenScreen()
    {
      relationsReportViewModel = new RelationsReportViewModel(CloseScreen);
      relationsReportViewModel.GetKingdomsStuffs();
      gauntletLayer = new GauntletLayer("relationsReportGauntletLayer", 150);
      gauntletLayer.LoadMovie("RelationsReportScreen", relationsReportViewModel);
      relationsReportViewModel.ShowFactionRelationsScreen();
      gauntletLayer.InputRestrictions.SetInputRestrictions(true, TaleWorlds.Library.InputUsageMask.Mouse);
      MapScreen.AddLayer(gauntletLayer);
      MapScreen.SetIsInCampaignOptions(true);
    }
    void CloseScreen()
    {
      gauntletLayer.InputRestrictions.ResetInputRestrictions();
      MapScreen.RemoveLayer(gauntletLayer);
      gauntletLayer = null;
      MapScreen.SetIsInCampaignOptions(false);
      relationsReportViewModel.OnFinalize();
      relationsReportViewModel = null;
    }
  }
}
