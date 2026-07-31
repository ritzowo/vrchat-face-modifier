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
            return Synchronize(renderer, existingAdjustments, false);
        }

        public static IReadOnlyList<BlendShapeAdjustment> CaptureCurrentTargets(
            SkinnedMeshRenderer renderer,
            IReadOnlyList<BlendShapeAdjustment> existingAdjustments)
        {
            return Synchronize(renderer, existingAdjustments, true);
        }

        private static IReadOnlyList<BlendShapeAdjustment> Synchronize(
            SkinnedMeshRenderer renderer,
            IReadOnlyList<BlendShapeAdjustment> existingAdjustments,
            bool captureCurrent)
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
                var currentWeight = renderer.GetBlendShapeWeight(index);
                if (existingByName.TryGetValue(blendShapeName, out var existing))
                {
                    result.Add(new BlendShapeAdjustment(
                        blendShapeName,
                        existing.SourceNeutralWeight,
                        captureCurrent ? currentWeight : existing.TargetNeutralWeight,
                        existing.Mode));
                    continue;
                }

                result.Add(new BlendShapeAdjustment(blendShapeName, currentWeight, currentWeight));
            }

            return result;
        }
    }
}
