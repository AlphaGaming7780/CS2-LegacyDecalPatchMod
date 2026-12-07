using Belzont.Interfaces;
using Game.Modding;

namespace LegacyDecalPatchMod
{
    public class LegacyDecalPatchModData : BasicModData
    {
        private LegacyDecalPatchMod mod;
        public LegacyDecalPatchModData(IMod mod) : base(mod)
        {
            this.mod = mod as LegacyDecalPatchMod;
        }

        public override void OnSetDefaults()
        {
        }
    }
}