using UnityEngine;

// Hands what 01 Skills sent (read once by GameLaunch, before the first scene) to the shared static stores
// the game already uses, before any other script's Awake. Put it on one object in the first scene (Game-Arena).
//
// The editorDebug* fields are used ONLY in the Editor, and only when the argument is missing, so a
// build never falls back to Inspector values. Never save a real token in editorDebugToken - type it
// in during Play Mode testing only. ("admin-local" is the launcher team's offline admin account.)
[DefaultExecutionOrder(-100)]
public class LobbyArgsReader : MonoBehaviour
{
    [Header("Editor Testing (used only in the Editor when the argument is missing)")]
    [Tooltip("--token=. Empty = guest, admin-local = admin. Do NOT save a real token in the scene.")]
    [SerializeField] string editorDebugToken;
    [Tooltip("--bot=. Robot name exactly as in BotSkinLibrary (Gravy, RN, Spark, Core, Cyclone, Bolt).")]
    [SerializeField] string editorDebugBot;
    [Tooltip("--skin=. Skin name as listed for that robot in BotSkinLibrary (e.g. 1..6).")]
    [SerializeField] string editorDebugSkin;
    [Tooltip("--playerName=. Ignored for a guest (shown as Guest).")]
    [SerializeField] string editorDebugPlayerName;
    [Tooltip("--level=. 0 = unknown.")]
    [SerializeField, Min(0)] int editorDebugLevel;
    [Tooltip("--lobbyPath=. Lobby .exe to relaunch on Return to Lobby.")]
    [SerializeField] string editorDebugLobbyPath;

    void Awake()
    {
#if UNITY_EDITOR
        GameLaunch.EditorOverride(
            Missing("token") ? editorDebugToken : null,
            Missing("bot") ? editorDebugBot : null,
            Missing("skin") ? editorDebugSkin : null,
            Missing("playerName") ? editorDebugPlayerName : null,
            Missing("level") ? editorDebugLevel : 0,
            Missing("lobbyPath") ? editorDebugLobbyPath : null);
#endif

        AuthTokenStore.Instance.Token = GameLaunch.Token;

        DataTransferHandler.selectedBotName = GameLaunch.Bot;
        DataTransferHandler.selectedSkinName = GameLaunch.Skin;
        DataTransferHandler.playerName = GameLaunch.PlayerName;
        DataTransferHandler.playerLevel = GameLaunch.Level;

        // Needed to hand control back to 01 Skills (LobbyReturn).
        DataTransferHandler.lobbyPath = GameLaunch.LobbyPath;
        DataTransferHandler.gamesManifestPath = GameLaunch.GamesManifest;

        // The networked display name everyone sees (seats, scoreboard, results) comes from PlayerIdentity.
        PlayerIdentity.SetLocalDisplayName(GameLaunch.PlayerName);

        string account = GameLaunch.IsGuest ? "guest" : GameLaunch.IsAdmin ? "admin" : "account";
        Debug.Log($"[LobbyArgsReader] {account} bot='{GameLaunch.Bot}' skin='{GameLaunch.Skin}' name='{GameLaunch.PlayerName}' " +
                  $"level={GameLaunch.Level} lang={GameLaunch.Language} volume={(GameLaunch.HasVolume ? GameLaunch.Volume.ToString("0.##") : "-")} " +
                  $"lobbyPath='{GameLaunch.LobbyPath}'");
    }

#if UNITY_EDITOR
    static bool Missing(string key) => LaunchArgs.Get(key) == null;
#endif
}
