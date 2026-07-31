using System;
using System.Collections.Generic;

namespace Ritz101411.VRChatFaceModifier
{
    public static class BlendShapeValueTransform
    {
        public static float ApplyNeutralDelta(float animatedWeight, BlendShapeAdjustment adjustment)
        {
            if (adjustment == null)
            {
                return animatedWeight;
            }

            return animatedWeight + adjustment.Delta;
        }

        public static float ApplyNeutralDelta(
            float animatedWeight,
            float sourceNeutralWeight,
            float targetNeutralWeight)
        {
            return animatedWeight + targetNeutralWeight - sourceNeutralWeight;
        }

        public static UnityEngine.AnimationCurve CreateOffsetCurve(
            UnityEngine.AnimationCurve source,
            float delta)
        {
            if (source == null)
            {
                return null;
            }

            var keyframes = source.keys;
            for (var index = 0; index < keyframes.Length; index++)
            {
                keyframes[index].value += delta;
            }

            return new UnityEngine.AnimationCurve(keyframes)
            {
                preWrapMode = source.preWrapMode,
                postWrapMode = source.postWrapMode,
            };
        }

        public static float InferAnimationNeutralWeight(
            IEnumerable<float> animatedWeights,
            float rendererSourceNeutralWeight,
            float tolerance = 0.01f)
        {
            if (animatedWeights == null)
            {
                return rendererSourceNeutralWeight;
            }

            var zeroMatches = 0;
            var rendererSourceMatches = 0;
            var sampleCount = 0;
            var effectiveTolerance = Math.Max(0f, tolerance);

            foreach (var weight in animatedWeights)
            {
                sampleCount++;
                if (Math.Abs(weight) <= effectiveTolerance)
                {
                    zeroMatches++;
                }

                if (Math.Abs(weight - rendererSourceNeutralWeight) <= effectiveTolerance)
                {
                    rendererSourceMatches++;
                }
            }

            if (sampleCount == 0 || (zeroMatches == 0 && rendererSourceMatches == 0))
            {
                return rendererSourceNeutralWeight;
            }

            return rendererSourceMatches > zeroMatches
                ? rendererSourceNeutralWeight
                : 0f;
        }
    }
}
