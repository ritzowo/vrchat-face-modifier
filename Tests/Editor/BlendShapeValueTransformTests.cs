using NUnit.Framework;

namespace Ritz101411.VRChatFaceModifier.Tests
{
    public sealed class BlendShapeValueTransformTests
    {
        [Test]
        public void ApplyNeutralDelta_PreservesExpressionDeltaFromSourceNeutral()
        {
            var result = BlendShapeValueTransform.ApplyNeutralDelta(
                animatedWeight: 60f,
                sourceNeutralWeight: 10f,
                targetNeutralWeight: 25f);

            Assert.That(result, Is.EqualTo(75f));
        }

        [Test]
        public void ApplyNeutralDelta_ExcludedAdjustmentLeavesValueUnchanged()
        {
            var adjustment = new BlendShapeAdjustment(
                "eyeBlinkLeft",
                sourceNeutralWeight: 0f,
                targetNeutralWeight: 20f,
                BlendShapeAdjustmentMode.Excluded);

            var result = BlendShapeValueTransform.ApplyNeutralDelta(100f, adjustment);

            Assert.That(result, Is.EqualTo(100f));
        }

        [Test]
        public void Adjustment_DeltaUsesTargetMinusSource()
        {
            var adjustment = new BlendShapeAdjustment("Brow_Thick", 15f, 40f);

            Assert.That(adjustment.Delta, Is.EqualTo(25f));
        }
    }
}

