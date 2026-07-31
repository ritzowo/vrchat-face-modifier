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
    }
}

