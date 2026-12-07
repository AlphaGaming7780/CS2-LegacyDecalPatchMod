using Belzont.Utils;
using Game.Rendering;
using System.Collections.Generic;
using UnityEngine;

namespace LegacyDecalPatchMod
{
    /// <summary>
    /// Game patch: <see cref="ManagedBatchSystem.MaterialKey.receivesDecals"/> only accepts
    /// Terrain|Roads|Buildings (<c>&amp; 7</c>), then strips HDRP decal reception for Vehicles/Creatures/Other.
    /// Treats meshes on enabled <see cref="DecalLayers"/> bits as decal receivers; keep mask <c>0</c> as non-receiving.
    /// Unset (<c>-1</c>) still receives (same as vanilla).
    /// </summary>
    public class ManagedBatchDecalReceivePatches : Redirector, IRedirectableWorldless
    {
        /// <summary>Layers that receive decals in vanilla (<c>k_DecalReceiverLayers</c> in the game).</summary>
        private const int k_VanillaReceiverLayers = (int)(DecalLayers.Terrain | DecalLayers.Roads | DecalLayers.Buildings);

        private static readonly int k_SupportDecals = Shader.PropertyToID("_SupportDecals");

        /// <summary>Per template material: does the template itself accept decals?</summary>
        private static readonly Dictionary<Material, bool> s_TemplateSupportsDecals = new Dictionary<Material, bool>();

        public void Awake()
        {
            var getter = typeof(ManagedBatchSystem.MaterialKey)
                .GetProperty(nameof(ManagedBatchSystem.MaterialKey.receivesDecals), RedirectorUtils.allFlags)
                ?.GetGetMethod(true);
            AddRedirect(
                getter,
                GetType().GetMethod(nameof(BeforeGetReceivesDecals), RedirectorUtils.allFlags));
        }

        /// <returns><c>false</c> to skip the original getter.</returns>
        private static bool BeforeGetReceivesDecals(ManagedBatchSystem.MaterialKey __instance, ref bool __result)
        {
            // Vanilla: mask == -1 || (mask & 7) != 0  → Vehicles/Creatures/Other rejected
            var settings = LegacyDecalPatchModData.Instance;
            if (settings == null)
            {
                return true;
            }

            var mask = __instance.decalLayerMask;
            if (mask == -1)
            {
                __result = true;
                return false;
            }

            if ((mask & settings.EnabledDecalReceiverLayerMask) == 0)
            {
                __result = false;
                return false;
            }

            // Layers the game no longer treats as receivers (Vehicles, Creatures, Other...):
            // only if the material template itself accepts decals.
            // Since 1.7.0 the vegetation templates (VegLeaves, VegRoot, VegImpostor) have
            // _SupportDecals = 0 and no NoDecal variant, but the plants' own .Material files
            // still carry _SupportDecals = 1. Turning decals on for them builds a
            // "decals + alpha test" material in the non-decal alpha-test queue (2450),
            // and the leaves lose their alpha cutout.
            __result = (mask & k_VanillaReceiverLayers) != 0
                || TemplateSupportsDecals(__instance.template);
            return false;
        }

        private static bool TemplateSupportsDecals(Material template)
        {
            if (template == null)
            {
                return true; // material-based path (no template): keep the mod's behavior
            }

            if (!s_TemplateSupportsDecals.TryGetValue(template, out var supports))
            {
                supports = !template.HasProperty(k_SupportDecals) || template.GetFloat(k_SupportDecals) != 0f;
                s_TemplateSupportsDecals[template] = supports;
            }

            return supports;
        }
    }
}
