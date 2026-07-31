using System.Collections.Generic;
using System.Linq;
using nadena.dev.ndmf;
using nadena.dev.ndmf.animator;
using UnityEditor;
using UnityEngine;

namespace Ritz101411.VRChatFaceModifier.Editor
{
    internal static class FaceModifierBuildProcessor
    {
        private const string BlendShapePropertyPrefix = "blendShape.";

        public static void Process(BuildContext context)
        {
            var modifiers = context.AvatarRootObject.GetComponentsInChildren<FaceModifier>(true);
            if (modifiers.Length == 0)
            {
                return;
            }

            var animatorServices = context.Extension<AnimatorServicesContext>();
            var processedBindings = new HashSet<BlendShapeTarget>();

            foreach (var modifier in modifiers)
            {
                ApplyModifier(animatorServices, modifier, processedBindings);
                FaceModifierContainerUtility.RemoveAuthoringObject(modifier);
            }
        }

        private static void ApplyModifier(
            AnimatorServicesContext animatorServices,
            FaceModifier modifier,
            ISet<BlendShapeTarget> processedBindings)
        {
            var renderer = modifier.TargetRenderer;
            if (renderer == null || renderer.sharedMesh == null)
            {
                Debug.LogWarning("[VRChat Face Modifier] Target renderer or mesh is missing.", modifier);
                return;
            }

            foreach (var adjustment in modifier.NeutralAdjustments)
            {
                if (adjustment == null || adjustment.Mode == BlendShapeAdjustmentMode.Excluded)
                {
                    continue;
                }

                var blendShapeIndex = renderer.sharedMesh.GetBlendShapeIndex(adjustment.BlendShapeName);
                if (blendShapeIndex < 0)
                {
                    Debug.LogWarning(
                        $"[VRChat Face Modifier] Blend shape '{adjustment.BlendShapeName}' was not found on '{renderer.name}'.",
                        modifier);
                    continue;
                }

                var target = new BlendShapeTarget(renderer, adjustment.BlendShapeName);
                if (!processedBindings.Add(target))
                {
                    Debug.LogWarning(
                        $"[VRChat Face Modifier] Duplicate adjustment for '{renderer.name}/{adjustment.BlendShapeName}' was ignored.",
                        modifier);
                    continue;
                }

                renderer.SetBlendShapeWeight(blendShapeIndex, adjustment.TargetNeutralWeight);
                OffsetAnimationCurves(animatorServices, renderer, adjustment);
            }
        }

        private static void OffsetAnimationCurves(
            AnimatorServicesContext animatorServices,
            SkinnedMeshRenderer renderer,
            BlendShapeAdjustment adjustment)
        {
            var propertyName = BlendShapePropertyPrefix + adjustment.BlendShapeName;
            var bindings = animatorServices.ObjectPathRemapper
                .GetAllPathsForObject(renderer.gameObject)
                .Distinct()
                .Select(path => EditorCurveBinding.FloatCurve(
                    path,
                    typeof(SkinnedMeshRenderer),
                    propertyName))
                .ToArray();

            var animatedWeights = new List<float>();
            foreach (var binding in bindings)
            {
                foreach (var clip in animatorServices.AnimationIndex.GetClipsForBinding(binding))
                {
                    var curve = clip.GetFloatCurve(binding);
                    if (curve == null)
                    {
                        continue;
                    }

                    animatedWeights.AddRange(curve.keys.Select(key => key.value));
                }
            }

            if (animatedWeights.Count == 0)
            {
                return;
            }

            var animationNeutralWeight = BlendShapeValueTransform.InferAnimationNeutralWeight(
                animatedWeights,
                adjustment.SourceNeutralWeight);
            var animationDelta = adjustment.TargetNeutralWeight - animationNeutralWeight;
            if (animationDelta == 0f)
            {
                return;
            }

            foreach (var binding in bindings)
            {
                var clips = animatorServices.AnimationIndex.GetClipsForBinding(binding).ToList();
                foreach (var clip in clips)
                {
                    var curve = clip.GetFloatCurve(binding);
                    if (curve == null)
                    {
                        continue;
                    }

                    var offsetCurve = BlendShapeValueTransform.CreateOffsetCurve(curve, animationDelta);
                    clip.SetFloatCurve(binding, offsetCurve);
                }
            }
        }

        private readonly struct BlendShapeTarget
        {
            private readonly SkinnedMeshRenderer renderer;
            private readonly string blendShapeName;

            public BlendShapeTarget(SkinnedMeshRenderer renderer, string blendShapeName)
            {
                this.renderer = renderer;
                this.blendShapeName = blendShapeName;
            }

            public override bool Equals(object obj)
            {
                return obj is BlendShapeTarget other
                       && renderer == other.renderer
                       && blendShapeName == other.blendShapeName;
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    return ((renderer != null ? renderer.GetHashCode() : 0) * 397)
                           ^ (blendShapeName != null ? blendShapeName.GetHashCode() : 0);
                }
            }
        }
    }
}
