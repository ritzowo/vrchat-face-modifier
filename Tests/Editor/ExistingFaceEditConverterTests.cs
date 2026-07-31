using System.Linq;
using NUnit.Framework;
using Ritz101411.VRChatFaceModifier.Editor;
using UnityEngine;

namespace Ritz101411.VRChatFaceModifier.Tests
{
    public sealed class ExistingFaceEditConverterTests
    {
        [Test]
        public void AnalyzeAndApply_UsesSourceNamesPreservesModesAndResetsRenderer()
        {
            var targetObject = new GameObject("TargetFace");
            var sourceObject = new GameObject("SourceFace");
            var targetMesh = CreateMeshWithBlendShapes("Brow_Thick", "Mouth_Small");
            var sourceMesh = CreateMeshWithBlendShapes("Mouth_Small", "Brow_Thick");

            try
            {
                var targetRenderer = targetObject.AddComponent<SkinnedMeshRenderer>();
                targetRenderer.sharedMesh = targetMesh;
                targetRenderer.SetBlendShapeWeight(0, 35f);
                targetRenderer.SetBlendShapeWeight(1, 40f);

                var sourceRenderer = sourceObject.AddComponent<SkinnedMeshRenderer>();
                sourceRenderer.sharedMesh = sourceMesh;
                sourceRenderer.SetBlendShapeWeight(0, 48f);
                sourceRenderer.SetBlendShapeWeight(1, 10f);

                var modifier = targetObject.AddComponent<FaceModifier>();
                modifier.SetTargetRenderer(targetRenderer);
                modifier.ReplaceNeutralAdjustments(new[]
                {
                    new BlendShapeAdjustment("Brow_Thick", 0f, 0f, BlendShapeAdjustmentMode.Excluded),
                });

                var analysis = ExistingFaceEditConverter.Analyze(
                    targetRenderer,
                    sourceRenderer,
                    modifier.NeutralAdjustments);

                Assert.That(analysis.ChangedCount, Is.EqualTo(2));
                Assert.That(analysis.UnresolvedCount, Is.Zero);
                var brow = analysis.Entries.Single(entry => entry.BlendShapeName == "Brow_Thick");
                Assert.That(brow.SourceWeight, Is.EqualTo(10f));
                Assert.That(brow.TargetWeight, Is.EqualTo(35f));
                Assert.That(brow.Mode, Is.EqualTo(BlendShapeAdjustmentMode.Excluded));

                ExistingFaceEditConverter.Apply(modifier, analysis);

                Assert.That(targetRenderer.GetBlendShapeWeight(0), Is.EqualTo(10f));
                Assert.That(targetRenderer.GetBlendShapeWeight(1), Is.EqualTo(48f));
                Assert.That(modifier.NeutralAdjustments[0].SourceNeutralWeight, Is.EqualTo(10f));
                Assert.That(modifier.NeutralAdjustments[0].TargetNeutralWeight, Is.EqualTo(35f));
                Assert.That(modifier.NeutralAdjustments[0].Mode, Is.EqualTo(BlendShapeAdjustmentMode.Excluded));
                Assert.That(modifier.NeutralAdjustments[1].SourceNeutralWeight, Is.EqualTo(48f));
                Assert.That(modifier.NeutralAdjustments[1].TargetNeutralWeight, Is.EqualTo(40f));
            }
            finally
            {
                Object.DestroyImmediate(targetObject);
                Object.DestroyImmediate(sourceObject);
                Object.DestroyImmediate(targetMesh);
                Object.DestroyImmediate(sourceMesh);
            }
        }

        [Test]
        public void Analyze_UnresolvedBlendShapeUsesZeroDeltaFallback()
        {
            var targetObject = new GameObject("TargetFace");
            var sourceObject = new GameObject("SourceFace");
            var targetMesh = CreateMeshWithBlendShapes("TargetOnly");
            var sourceMesh = CreateMeshWithBlendShapes("SourceOnly");

            try
            {
                var targetRenderer = targetObject.AddComponent<SkinnedMeshRenderer>();
                targetRenderer.sharedMesh = targetMesh;
                targetRenderer.SetBlendShapeWeight(0, 27f);
                var sourceRenderer = sourceObject.AddComponent<SkinnedMeshRenderer>();
                sourceRenderer.sharedMesh = sourceMesh;

                var analysis = ExistingFaceEditConverter.Analyze(targetRenderer, sourceRenderer, null);
                var entry = analysis.Entries.Single();

                Assert.That(entry.SourceResolved, Is.False);
                Assert.That(entry.SourceWeight, Is.EqualTo(27f));
                Assert.That(entry.TargetWeight, Is.EqualTo(27f));
                Assert.That(entry.Delta, Is.Zero);
            }
            finally
            {
                Object.DestroyImmediate(targetObject);
                Object.DestroyImmediate(sourceObject);
                Object.DestroyImmediate(targetMesh);
                Object.DestroyImmediate(sourceMesh);
            }
        }

        private static Mesh CreateMeshWithBlendShapes(params string[] names)
        {
            var mesh = new Mesh
            {
                vertices = new[] { Vector3.zero },
            };
            var deltas = new[] { Vector3.zero };
            foreach (var name in names)
            {
                mesh.AddBlendShapeFrame(name, 100f, deltas, deltas, deltas);
            }
            return mesh;
        }
    }
}
