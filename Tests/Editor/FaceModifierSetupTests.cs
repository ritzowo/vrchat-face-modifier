using NUnit.Framework;
using Ritz101411.VRChatFaceModifier.Editor;
using UnityEngine;

namespace Ritz101411.VRChatFaceModifier.Tests
{
    public sealed class FaceModifierSetupTests
    {
        [Test]
        public void CreateOrMoveToDedicatedContainer_CreatesChildWithIdentityTransform()
        {
            var avatarRoot = new GameObject("Avatar");

            try
            {
                var modifier = FaceModifierSetup.CreateOrMoveToDedicatedContainer(avatarRoot, false);

                Assert.That(modifier, Is.Not.Null);
                Assert.That(modifier.gameObject.name, Is.EqualTo(FaceModifierContainerUtility.ContainerName));
                Assert.That(modifier.transform.parent, Is.EqualTo(avatarRoot.transform));
                Assert.That(modifier.transform.localPosition, Is.EqualTo(Vector3.zero));
                Assert.That(modifier.transform.localRotation, Is.EqualTo(Quaternion.identity));
                Assert.That(modifier.transform.localScale, Is.EqualTo(Vector3.one));
                Assert.That(FaceModifierContainerUtility.IsDedicatedContainer(modifier), Is.True);
            }
            finally
            {
                Object.DestroyImmediate(avatarRoot);
            }
        }

        [Test]
        public void CreateOrMoveToDedicatedContainer_ReusesExistingDedicatedContainer()
        {
            var avatarRoot = new GameObject("Avatar");

            try
            {
                var first = FaceModifierSetup.CreateOrMoveToDedicatedContainer(avatarRoot, false);
                var second = FaceModifierSetup.CreateOrMoveToDedicatedContainer(avatarRoot, false);

                Assert.That(second, Is.SameAs(first));
                Assert.That(avatarRoot.GetComponentsInChildren<FaceModifier>(true), Has.Length.EqualTo(1));
            }
            finally
            {
                Object.DestroyImmediate(avatarRoot);
            }
        }

        [Test]
        public void CreateOrMoveToDedicatedContainer_MigratesExistingConfiguration()
        {
            var avatarRoot = new GameObject("Avatar");
            var face = new GameObject("Face");
            face.transform.SetParent(avatarRoot.transform, false);

            try
            {
                var renderer = face.AddComponent<SkinnedMeshRenderer>();
                var existing = avatarRoot.AddComponent<FaceModifier>();
                existing.SetTargetRenderer(renderer);
                existing.ReplaceNeutralAdjustments(new[]
                {
                    new BlendShapeAdjustment("Eyelash_Up", 42.5f, 87.6f),
                });

                var migrated = FaceModifierSetup.CreateOrMoveToDedicatedContainer(avatarRoot, false);

                Assert.That(existing == null, Is.True);
                Assert.That(migrated.gameObject, Is.Not.SameAs(avatarRoot));
                Assert.That(migrated.TargetRenderer, Is.SameAs(renderer));
                Assert.That(migrated.NeutralAdjustments, Has.Count.EqualTo(1));
                Assert.That(migrated.NeutralAdjustments[0].BlendShapeName, Is.EqualTo("Eyelash_Up"));
                Assert.That(migrated.NeutralAdjustments[0].TargetNeutralWeight, Is.EqualTo(87.6f));
            }
            finally
            {
                Object.DestroyImmediate(avatarRoot);
            }
        }

        [Test]
        public void RemoveAuthoringObject_RemovesEmptyDedicatedContainer()
        {
            var avatarRoot = new GameObject("Avatar");
            var modifier = FaceModifierSetup.CreateOrMoveToDedicatedContainer(avatarRoot, false);
            var container = modifier.gameObject;

            try
            {
                FaceModifierContainerUtility.RemoveAuthoringObject(modifier);

                Assert.That(container == null, Is.True);
                Assert.That(avatarRoot.transform.childCount, Is.Zero);
            }
            finally
            {
                Object.DestroyImmediate(avatarRoot);
            }
        }

        [Test]
        public void RemoveAuthoringObject_PreservesGameObjectWithOtherContent()
        {
            var avatarRoot = new GameObject("Avatar");
            var modifier = avatarRoot.AddComponent<FaceModifier>();

            try
            {
                FaceModifierContainerUtility.RemoveAuthoringObject(modifier);

                Assert.That(avatarRoot != null, Is.True);
                Assert.That(avatarRoot.GetComponent<FaceModifier>(), Is.Null);
            }
            finally
            {
                Object.DestroyImmediate(avatarRoot);
            }
        }
    }
}
