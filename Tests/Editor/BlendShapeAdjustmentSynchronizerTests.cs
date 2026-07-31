using System.Linq;
using NUnit.Framework;
using Ritz101411.VRChatFaceModifier.Editor;
using UnityEngine;

namespace Ritz101411.VRChatFaceModifier.Tests
{
    public sealed class BlendShapeAdjustmentSynchronizerTests
    {
        [Test]
        public void Synchronize_PreservesExistingValuesAndCapturesNewBlendShapes()
        {
            var gameObject = new GameObject("Face");
            var mesh = CreateMeshWithBlendShapes("Brow_Thick", "Mouth_Smile");

            try
            {
                var renderer = gameObject.AddComponent<SkinnedMeshRenderer>();
                renderer.sharedMesh = mesh;
                renderer.SetBlendShapeWeight(0, 10f);
                renderer.SetBlendShapeWeight(1, 30f);

                var existing = new[]
                {
                    new BlendShapeAdjustment(
                        "Brow_Thick",
                        sourceNeutralWeight: 5f,
                        targetNeutralWeight: 25f,
                        BlendShapeAdjustmentMode.Excluded),
                };

                var result = BlendShapeAdjustmentSynchronizer.Synchronize(renderer, existing).ToArray();

                Assert.That(result, Has.Length.EqualTo(2));
                Assert.That(result[0].BlendShapeName, Is.EqualTo("Brow_Thick"));
                Assert.That(result[0].SourceNeutralWeight, Is.EqualTo(5f));
                Assert.That(result[0].TargetNeutralWeight, Is.EqualTo(25f));
                Assert.That(result[0].Mode, Is.EqualTo(BlendShapeAdjustmentMode.Excluded));
                Assert.That(result[1].BlendShapeName, Is.EqualTo("Mouth_Smile"));
                Assert.That(result[1].SourceNeutralWeight, Is.EqualTo(30f));
                Assert.That(result[1].TargetNeutralWeight, Is.EqualTo(30f));
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
                Object.DestroyImmediate(mesh);
            }
        }

        [Test]
        public void CaptureCurrentTargets_PreservesSourceAndCapturesCurrentTarget()
        {
            var gameObject = new GameObject("Face");
            var mesh = CreateMeshWithBlendShapes("Brow_Thick");

            try
            {
                var renderer = gameObject.AddComponent<SkinnedMeshRenderer>();
                renderer.sharedMesh = mesh;
                renderer.SetBlendShapeWeight(0, 42f);

                var existing = new[]
                {
                    new BlendShapeAdjustment(
                        "Brow_Thick",
                        sourceNeutralWeight: 5f,
                        targetNeutralWeight: 25f,
                        BlendShapeAdjustmentMode.Excluded),
                };

                var result = BlendShapeAdjustmentSynchronizer.CaptureCurrentTargets(renderer, existing).Single();

                Assert.That(result.SourceNeutralWeight, Is.EqualTo(5f));
                Assert.That(result.TargetNeutralWeight, Is.EqualTo(42f));
                Assert.That(result.Mode, Is.EqualTo(BlendShapeAdjustmentMode.Excluded));
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
                Object.DestroyImmediate(mesh);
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
