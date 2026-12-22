using SandBox.View.Map;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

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
}
