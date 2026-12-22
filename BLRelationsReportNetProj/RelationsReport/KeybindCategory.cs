using TaleWorlds.InputSystem;

namespace RelationsReport
{
  public class KeybindCategory : GameKeyContext
  {
    public KeybindCategory(string id, int gameKeysCount, GameKeyContextType type = GameKeyContextType.Default) : base(id, gameKeysCount, type)
    {
      HotKey penis = new HotKey("relationsReportModOpenMenu", "relationsReportKeybindCategory", InputKey.Numpad5);
      RegisterHotKey(penis);
    }
  }
}