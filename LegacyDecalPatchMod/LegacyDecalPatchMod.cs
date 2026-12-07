using Belzont.Interfaces;
using Belzont.Utils;
using Game;
using Game.Modding;
using Game.SceneFlow;

namespace LegacyDecalPatchMod
{
    public class LegacyDecalPatchMod : BasicIMod, IMod
    {
        public override void OnDispose()
        {

        }

        public override BasicModData CreateSettingsFile()
        {
            return new LegacyDecalPatchModData(this);
        }

        public override void DoOnCreateWorld(UpdateSystem updateSystem)
        {

        }

        public override void DoOnLoad()
        {
            LogUtils.DoInfoLog(nameof(OnLoad));

            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
                LogUtils.DoInfoLog($"Current mod asset at {asset.path}");
        }
    }
}