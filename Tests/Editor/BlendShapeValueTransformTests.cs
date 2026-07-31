using NUnit.Framework;
using UnityEngine;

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

        [Test]
        public void CreateOffsetCurve_OffsetsValuesAndPreservesShapeWithoutMutatingSource()
        {
            var source = new AnimationCurve(
                new Keyframe(0f, 10f, 2f, 3f),
                new Keyframe(1f, 40f, 4f, 5f));
            source.preWrapMode = WrapMode.PingPong;
            source.postWrapMode = WrapMode.Loop;

            var result = BlendShapeValueTransform.CreateOffsetCurve(source, 7.5f);

            Assert.That(result.keys[0].value, Is.EqualTo(17.5f));
            Assert.That(result.keys[1].value, Is.EqualTo(47.5f));
            Assert.That(result.keys[0].inTangent, Is.EqualTo(2f));
            Assert.That(result.keys[0].outTangent, Is.EqualTo(3f));
            Assert.That(result.preWrapMode, Is.EqualTo(WrapMode.PingPong));
            Assert.That(result.postWrapMode, Is.EqualTo(WrapMode.Loop));
            Assert.That(source.keys[0].value, Is.EqualTo(10f));
        }

        [Test]
        public void InferAnimationNeutralWeight_UsesZeroWhenCurvesAreAuthoredFromZero()
        {
            var result = BlendShapeValueTransform.InferAnimationNeutralWeight(
                new[] { 0f, 0f, 0f, 20f, 50f },
                rendererSourceNeutralWeight: 42.5f);

            Assert.That(result, Is.EqualTo(0f));
        }

        [Test]
        public void InferAnimationNeutralWeight_UsesRendererSourceWhenItDominatesCurves()
        {
            var result = BlendShapeValueTransform.InferAnimationNeutralWeight(
                new[] { 0f, 100f, 100f, 100f },
                rendererSourceNeutralWeight: 100f);

            Assert.That(result, Is.EqualTo(100f));
        }

        [Test]
        public void InferAnimationNeutralWeight_FallsBackToRendererSourceWithoutKnownBaseline()
        {
            var result = BlendShapeValueTransform.InferAnimationNeutralWeight(
                new[] { 25f, 50f, 75f },
                rendererSourceNeutralWeight: 10f);

            Assert.That(result, Is.EqualTo(10f));
        }
    }
}
