using Game.Rendering;

namespace LegacyDecalPatchMod
{
    /// <summary>
    /// <see cref="ManagedBatchSystem.MaterialKey.decalLayerMask"/> is an <see cref="int"/> cast from
    /// <see cref="DecalLayers"/> flags (Game.Rendering/DecalLayers.cs).
    /// </summary>
    public static class DecalReceiverLayerMask
    {
        public const int LayerBitCount = 32;

        /// <summary>Bits 0–5: Terrain, Roads, Buildings, Vehicles, Creatures, Other.</summary>
        public const int NamedLayersMask = (1 << 6) - 1;

        /// <summary>All receiver bits enabled (matches former <c>0xFF</c> behaviour extended to full int).</summary>
        public const int AllLayersMask = -1;

        public static string GetReceiveDecalLayerPropertyName(int bitIndex)
        {
            return bitIndex switch
            {
                0 => nameof(LegacyDecalPatchModData.ReceiveDecalLayerTerrain),
                1 => nameof(LegacyDecalPatchModData.ReceiveDecalLayerRoads),
                2 => nameof(LegacyDecalPatchModData.ReceiveDecalLayerBuildings),
                3 => nameof(LegacyDecalPatchModData.ReceiveDecalLayerVehicles),
                4 => nameof(LegacyDecalPatchModData.ReceiveDecalLayerCreatures),
                5 => nameof(LegacyDecalPatchModData.ReceiveDecalLayerOther),
                _ => $"ReceiveDecalLayerBit{bitIndex}",
            };
        }

        public static string GetDefaultEnglishLabel(int bitIndex)
        {
            return bitIndex switch
            {
                0 => "Terrain",
                1 => "Roads",
                2 => "Buildings",
                3 => "Vehicles",
                4 => "Creatures",
                5 => "Other",
                _ => $"Bit {bitIndex} (not set)",
            };
        }
    }
}