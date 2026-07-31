using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ritz101411.VRChatFaceModifier.Editor
{
    [InitializeOnLoad]
    internal static class FaceModifierPreviewSession
    {
        private static readonly Dictionary<SkinnedMeshRenderer, float[]> Snapshots =
            new Dictionary<SkinnedMeshRenderer, float[]>();

        static FaceModifierPreviewSession()
        {
            AssemblyReloadEvents.beforeAssemblyReload += RestoreAll;
            EditorApplication.quitting += RestoreAll;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            EditorSceneManager.sceneSaving += OnSceneSaving;
        }

        public static bool IsActive(SkinnedMeshRenderer renderer)
        {
            return renderer != null && Snapshots.ContainsKey(renderer);
        }

        public static void Apply(FaceModifier modifier)
        {
            if (modifier == null)
            {
                return;
            }

            var renderer = modifier.TargetRenderer;
            if (renderer == null || renderer.sharedMesh == null)
            {
                return;
            }

            if (!Snapshots.ContainsKey(renderer))
            {
                var snapshot = new float[renderer.sharedMesh.blendShapeCount];
                for (var index = 0; index < snapshot.Length; index++)
                {
                    snapshot[index] = renderer.GetBlendShapeWeight(index);
                }

                Snapshots.Add(renderer, snapshot);
            }

            foreach (var adjustment in modifier.NeutralAdjustments)
            {
                if (adjustment == null)
                {
                    continue;
                }

                var index = renderer.sharedMesh.GetBlendShapeIndex(adjustment.BlendShapeName);
                if (index < 0)
                {
                    continue;
                }

                var weight = adjustment.Mode == BlendShapeAdjustmentMode.Excluded
                    ? adjustment.SourceNeutralWeight
                    : adjustment.TargetNeutralWeight;
                renderer.SetBlendShapeWeight(index, weight);
            }

            SceneView.RepaintAll();
        }

        public static void Restore(SkinnedMeshRenderer renderer)
        {
            if (object.ReferenceEquals(renderer, null)
                || !Snapshots.TryGetValue(renderer, out var snapshot))
            {
                return;
            }

            Snapshots.Remove(renderer);
            if (renderer != null && renderer.sharedMesh != null)
            {
                var count = Mathf.Min(snapshot.Length, renderer.sharedMesh.blendShapeCount);
                for (var index = 0; index < count; index++)
                {
                    renderer.SetBlendShapeWeight(index, snapshot[index]);
                }
            }

            SceneView.RepaintAll();
        }

        public static void RestoreAll()
        {
            foreach (var renderer in Snapshots.Keys.ToArray())
            {
                Restore(renderer);
            }
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode)
            {
                RestoreAll();
            }
        }

        private static void OnSceneSaving(Scene scene, string path)
        {
            RestoreAll();
        }
    }
}
