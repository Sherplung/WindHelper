using Celeste.Mod.WindHelper.Backdrops;

namespace Celeste.Mod.WindHelper.Extras;

public static class LoadExtendedWindController
{
    internal static bool WindHelperIsNeeded;

    [OnLoad]
    internal static void Load()
    {
        On.Celeste.LevelLoader.ctor += CheckForWindHelper;
        Everest.Events.Level.OnLoadLevel += LoadCustomWindController;
        On.Celeste.WindController.Update += SeverWindControllerBrainstem;
    }

    [OnUnload]
    internal static void Unload()
    {
        On.Celeste.LevelLoader.ctor -= CheckForWindHelper;
        Everest.Events.Level.OnLoadLevel -= LoadCustomWindController;
        On.Celeste.WindController.Update -= SeverWindControllerBrainstem;
    }

    // Got this from Gravity helper :heart:
    private static bool RequiresWindHelperForSession(Session session)
    {
        bool RequiresWindHelper(EntityData data)
        {
            return data.Name.StartsWith("WindHelper") || data.Has("_windHelper");
        }
        bool windHelperStylegroundExists = false;
        foreach (BinaryPacker.Element child in session.MapData.Background.Children.Union(session.MapData.Foreground.Children)) 
        {
            if (child.Name.Contains("WindHelper"))
            {
                windHelperStylegroundExists = true;
            }
        }
        EntityData entityData = session.MapData.Levels.SelectMany(l => l.Entities).FirstOrDefault(RequiresWindHelper);
        return entityData != null || session.MapData.Levels.SelectMany(l => l.Triggers).Any(RequiresWindHelper) || windHelperStylegroundExists;
    }

    private static void CheckForWindHelper(On.Celeste.LevelLoader.orig_ctor orig, LevelLoader self, Session session, Vector2? startPosition)
    {
        orig(self, session, startPosition);
        WindHelperIsNeeded = RequiresWindHelperForSession(session);
    }

    private static void LoadCustomWindController(Level level, Player.IntroTypes playerIntro, bool _)
    {
        if (!WindHelperIsNeeded) return;

        if (level.windController is not null && (level.windController.GetType() != typeof(ExtendedWindController)))
        {
            Logger.Log(LogLevel.Debug, $"{nameof(WindHelper)}/{nameof(LoadExtendedWindController)}", "Removed level.windController");
            level.windController.RemoveSelf();
        }

        Logger.Log(LogLevel.Debug, $"{nameof(WindHelper)}/{nameof(LoadExtendedWindController)}", "ExtendedWindController loaded");
        level.Add(level.windController = new ExtendedWindController(level.Session.LevelData.WindPattern));

        if (playerIntro == Player.IntroTypes.Transition) return;

        level.windController.SetStartPattern();
    }

    private static void SeverWindControllerBrainstem(On.Celeste.WindController.orig_Update orig, WindController self)
    {
        if (self.Scene.Tracker.GetEntities<ExtendedWindController>().Count != 0) return;
        orig(self);
    }
}