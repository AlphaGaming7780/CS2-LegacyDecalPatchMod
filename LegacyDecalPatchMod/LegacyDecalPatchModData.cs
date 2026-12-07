using Belzont.Interfaces;
using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;

namespace LegacyDecalPatchMod
{
    [FileLocation("K45_LegacyDecalPatchMod_settings")]
    [SettingsUIShowGroupName(DecalReceiverLayersSection)]
    public partial class LegacyDecalPatchModData : BasicModData
    {
        public const string PatchTab = "Patch";
        public const string DecalReceiverLayersSection = "DecalReceiverLayers";

        private int receiveDecalLayerMask = DecalReceiverLayerMask.NamedLayersMask;
        
        public static LegacyDecalPatchModData Instance => (LegacyDecalPatchModData) BasicModData.Instance;

        public LegacyDecalPatchModData(IMod mod) : base(mod)        {        }

        public int EnabledDecalReceiverLayerMask => receiveDecalLayerMask;

        internal bool GetReceiveDecalLayerBit(int bitIndex)
        {
            var flag = unchecked((int)(1u << bitIndex));
            return (receiveDecalLayerMask & flag) != 0;
        }

        internal void SetReceiveDecalLayerBit(int bitIndex, bool enabled)
        {
            var flag = unchecked((int)(1u << bitIndex));
            if (enabled)
                receiveDecalLayerMask |= flag;
            else
                receiveDecalLayerMask &= ~flag;
        }

        public override void OnSetDefaults()
        {
            receiveDecalLayerMask = DecalReceiverLayerMask.NamedLayersMask;
        }
    }
}