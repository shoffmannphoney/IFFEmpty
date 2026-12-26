using GameCore;
using GameCore.Core;
using IFF.Client;

namespace IFFEmpty.Client;

/// <summary>
/// Game specific parts of the UI of IFFEmpty for the IFF framework (IFF.Client): no additional menu entries, no map.
/// Registered at startup of the client: GameUI.Extension = new EmptyGameUI();
/// </summary>
public class EmptyGameUI : IGameUIExtension
{
    // ---- Identity of the game --------------------------------------------------------------------------------------

    public string GameTitle => IFGame.Game_Title;

    /// <summary>IndexedDB collection of IFFEmpty (separate from the savegames of other games).</summary>
    public string StorageName => IFGame.Current_IDB_Collection;

    public string InfoBlock01 => IFGame.UI_Info_Block01;
    public string InfoBlock02 => IFGame.UI_Info_Block02;

    // ---- Menus -----------------------------------------------------------------------------------------------------

    public List<string> ExtraToolEntries() => new();

    public List<(string Name, string CallString)> ExtraTreeEntries(GameUITree tree) => new();

    // ---- Map (none) ------------------------------------------------------------------------------------------------

    public Type? MapComponentType => null;

    public int MapWidth => 0;
    public int MapHeight => 0;

    public double MapScaleBaseWidth => 1d;
    public double MapScaleBaseHeight => 1d;

    public string? LocToMapButtonId(IFObject? location) => null;

    public int MapButtonIdToLocId(string buttonId) => 0;
}
