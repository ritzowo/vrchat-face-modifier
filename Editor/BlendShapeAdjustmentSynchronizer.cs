using System.Collections.Generic;
using UnityEngine;

namespace Ritz101411.VRChatFaceModifier.Editor
{
    public static class BlendShapeAdjustmentSynchronizer
    {
        public static IReadOnlyList<BlendShapeAdjustment> Synchronize(
            SkinnedMeshRenderer renderer,
            IReadOnlyList<BlendShapeAdjustment> existingAdjustments)
        {
            var result = new List<BlendShapeAdjustment>();
            if (renderer == null || renderer.sharedMesh == null)
            {
                return result;
            }

            var existingByName = new Dictionary<string, BlendShapeAdjustment>();
            if (existingAdjustments != null)
            {
                foreach (var adjustment in existingAdjustments)
                {
                    if (adjustment != null && !string.IsNullOrEmpty(adjustment.BlendShapeName))
                    {
                        existingByName[adjustment.BlendShapeName] = adjustment;
                    }
                }
            }

            var mesh = renderer.sharedMesh;
            for (var index = 0; index < mesh.blendShapeCount; index++)
            {
                var blendShapeName = mesh.GetBlendShapeName(index);
                if (existingByName.TryGetValue(blendShapeName, out var existing))
                {
                    result.Add(new BlendShapeAdjustment(
                        blendShapeName,
                        existing.SourceNeutralWeight,
                        existing.TargetNeutralWeight,
                        existing.Mode));
                    continue;
                }

                var currentWeight = renderer.GetBlendShapeWeight(index);
                result.Add(new BlendShapeAdjustment(blendShapeName, currentWeight, currentWeight));
            }

            return result;
        }
    }
}

