using NUnit.Framework;
using Ritz101411.VRChatFaceModifier.Editor;
using UnityEngine;

namespace Ritz101411.VRChatFaceModifier.Tests
{
    public sealed class FaceModifierPreviewSessionTests
    {
        [TearDown]
        public void TearDown()
        {
            FaceModifierPreviewSession.RestoreAll();
        }

        [Test]
        public void Preview_RemainsActiveWhenInspectorIsDestroyedAndRestoresOnRequest()
        {
            var gameObject = new GameObject("Avatar");
            var mesh = CreateMeshWithBlendShape("Mouth_Laugh1");
            UnityEditor.Editor inspector = null;

            try
            {
                var renderer = gameObject.AddComponent<SkinnedMeshRenderer>();
                renderer.sharedMesh = mesh;
                renderer.SetBlendShapeWeight(0, 10f);

                var modifier = gameObject.AddComponent<FaceModifier>();
                modifier.SetTargetRenderer(renderer);
                modifier.ReplaceNeutralAdjustments(new[]
                {
                    new BlendShapeAdjustment("Mouth_Laugh1", 10f, 35f),
                });

                FaceModifierPreviewSession.Apply(modifier);
                inspector = UnityEditor.Editor.CreateEditor(modifier, typeof(FaceModifierEditor));
                Object.DestroyImmediate(inspector);
                inspector = null;

                Assert.That(renderer.GetBlendShapeWeight(0), Is.EqualTo(35f));
                Assert.That(FaceModifierPreviewSession.IsActive(renderer), Is.True);

                FaceModifierPreviewSession.Restore(renderer);

                Assert.That(renderer.GetBlendShapeWeight(0), Is.EqualTo(10f));
                Assert.That(FaceModifierPreviewSession.IsActive(renderer), Is.False);
            }
            finally
            {
                if (inspector != null)
                {
                    Object.DestroyImmediate(inspector);
                }

                Object.DestroyImmediate(gameObject);
                Object.DestroyImmediate(mesh);
            }
        }

        [Test]
        public void Preview_IsRestoredForSceneSerializationAndReappliedAfterSave()
        {
            var gameObject = new GameObject("Avatar");
            var mesh = CreateMeshWithBlendShape("Mouth_Laugh1");

            try
            {
                var renderer = gameObject.AddComponent<SkinnedMeshRenderer>();
                renderer.sharedMesh = mesh;
                renderer.SetBlendShapeWeight(0, 10f);

                var modifier = gameObject.AddComponent<FaceModifier>();
                modifier.SetTargetRenderer(renderer);
                modifier.ReplaceNeutralAdjustments(new[]
                {
                    new BlendShapeAdjustment("Mouth_Laugh1", 10f, 35f),
                });

                FaceModifierPreviewSession.Apply(modifier);
                Assert.That(renderer.GetBlendShapeWeight(0), Is.EqualTo(35f));

                FaceModifierPreviewSession.PrepareForSceneSave(gameObject.scene);

                Assert.That(renderer.GetBlendShapeWeight(0), Is.EqualTo(10f));
                Assert.That(FaceModifierPreviewSession.IsActive(renderer), Is.False);

                FaceModifierPreviewSession.ReapplyAfterSceneSave(gameObject.scene);

                Assert.That(renderer.GetBlendShapeWeight(0), Is.EqualTo(35f));
                Assert.That(FaceModifierPreviewSession.IsActive(renderer), Is.True);
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
                Object.DestroyImmediate(mesh);
            }
        }

        private static Mesh CreateMeshWithBlendShape(string name)
        {
            var mesh = new Mesh
            {
                vertices = new[] { Vector3.zero },
            };
            var deltas = new[] { Vector3.zero };
            mesh.AddBlendShapeFrame(name, 100f, deltas, deltas, deltas);
            return mesh;
        }
    }
}
