using Game.Settings;
using Game.UI.Widgets;

namespace LegacyDecalPatchMod
{
    public partial class LegacyDecalPatchModData
    {
        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        [SettingsUIButtonGroup("applyDecalPatch")]
        [SettingsUIButton]
        public bool ApplyDecalReceiverLayers { set => ManagedBatchDecalPatchApplier.Apply(); }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerTerrain
        {
            get => GetReceiveDecalLayerBit(0);
            set => SetReceiveDecalLayerBit(0, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerRoads
        {
            get => GetReceiveDecalLayerBit(1);
            set => SetReceiveDecalLayerBit(1, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBuildings
        {
            get => GetReceiveDecalLayerBit(2);
            set => SetReceiveDecalLayerBit(2, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerVehicles
        {
            get => GetReceiveDecalLayerBit(3);
            set => SetReceiveDecalLayerBit(3, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerCreatures
        {
            get => GetReceiveDecalLayerBit(4);
            set => SetReceiveDecalLayerBit(4, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerOther
        {
            get => GetReceiveDecalLayerBit(5);
            set => SetReceiveDecalLayerBit(5, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit6
        {
            get => GetReceiveDecalLayerBit(6);
            set => SetReceiveDecalLayerBit(6, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit7
        {
            get => GetReceiveDecalLayerBit(7);
            set => SetReceiveDecalLayerBit(7, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit8
        {
            get => GetReceiveDecalLayerBit(8);
            set => SetReceiveDecalLayerBit(8, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit9
        {
            get => GetReceiveDecalLayerBit(9);
            set => SetReceiveDecalLayerBit(9, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit10
        {
            get => GetReceiveDecalLayerBit(10);
            set => SetReceiveDecalLayerBit(10, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit11
        {
            get => GetReceiveDecalLayerBit(11);
            set => SetReceiveDecalLayerBit(11, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit12
        {
            get => GetReceiveDecalLayerBit(12);
            set => SetReceiveDecalLayerBit(12, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit13
        {
            get => GetReceiveDecalLayerBit(13);
            set => SetReceiveDecalLayerBit(13, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit14
        {
            get => GetReceiveDecalLayerBit(14);
            set => SetReceiveDecalLayerBit(14, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit15
        {
            get => GetReceiveDecalLayerBit(15);
            set => SetReceiveDecalLayerBit(15, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit16
        {
            get => GetReceiveDecalLayerBit(16);
            set => SetReceiveDecalLayerBit(16, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit17
        {
            get => GetReceiveDecalLayerBit(17);
            set => SetReceiveDecalLayerBit(17, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit18
        {
            get => GetReceiveDecalLayerBit(18);
            set => SetReceiveDecalLayerBit(18, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit19
        {
            get => GetReceiveDecalLayerBit(19);
            set => SetReceiveDecalLayerBit(19, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit20
        {
            get => GetReceiveDecalLayerBit(20);
            set => SetReceiveDecalLayerBit(20, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit21
        {
            get => GetReceiveDecalLayerBit(21);
            set => SetReceiveDecalLayerBit(21, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit22
        {
            get => GetReceiveDecalLayerBit(22);
            set => SetReceiveDecalLayerBit(22, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit23
        {
            get => GetReceiveDecalLayerBit(23);
            set => SetReceiveDecalLayerBit(23, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit24
        {
            get => GetReceiveDecalLayerBit(24);
            set => SetReceiveDecalLayerBit(24, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit25
        {
            get => GetReceiveDecalLayerBit(25);
            set => SetReceiveDecalLayerBit(25, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit26
        {
            get => GetReceiveDecalLayerBit(26);
            set => SetReceiveDecalLayerBit(26, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit27
        {
            get => GetReceiveDecalLayerBit(27);
            set => SetReceiveDecalLayerBit(27, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit28
        {
            get => GetReceiveDecalLayerBit(28);
            set => SetReceiveDecalLayerBit(28, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit29
        {
            get => GetReceiveDecalLayerBit(29);
            set => SetReceiveDecalLayerBit(29, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit30
        {
            get => GetReceiveDecalLayerBit(30);
            set => SetReceiveDecalLayerBit(30, value);
        }

        [SettingsUISection(PatchTab, DecalReceiverLayersSection)]
        public bool ReceiveDecalLayerBit31
        {
            get => GetReceiveDecalLayerBit(31);
            set => SetReceiveDecalLayerBit(31, value);
        }

    }
}
