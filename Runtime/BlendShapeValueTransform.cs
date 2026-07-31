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
    }
}
