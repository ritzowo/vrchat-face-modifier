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
        private sealed class PreviewState
        {
            public PreviewState(FaceModifier modifier, float[] snapshot)
            {
                Modifier = modifier;
                Snapshot = snapshot;
            }

            public FaceModifier Modifier { get; set; }

            public float[] Snapshot { get; }
        }

        private static readonly Dictionary<SkinnedMeshRenderer, PreviewState> PreviewStates =
            new Dictionary<SkinnedMeshRenderer, PreviewState>();

        private static readonly HashSet<FaceModifier> PendingSavePreviews =
            new HashSet<FaceModifier>();

        static FaceModifierPreviewSession()
        {
            AssemblyReloadEvents.beforeAssemblyReload += RestoreAll;
            EditorApplication.quitting += RestoreAll;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            EditorSceneManager.sceneSaving += OnSceneSaving;
            EditorSceneManager.sceneSaved += OnSceneSaved;
        }

        public static bool IsActive(SkinnedMeshRenderer renderer)
        {
            return renderer != null && PreviewStates.ContainsKey(renderer);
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

            if (!PreviewStates.TryGetValue(renderer, out var state))
            {
                var snapshot = new float[renderer.sharedMesh.blendShapeCount];
                for (var index = 0; index < snapshot.Length; index++)
                {
                    snapshot[index] = renderer.GetBlendShapeWeight(index);
                }

                PreviewStates.Add(renderer, new PreviewState(modifier, snapshot));
            }
            else
            {
                state.Modifier = modifier;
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
            Restore(renderer, true);
        }

        private static void Restore(SkinnedMeshRenderer renderer, bool cancelPendingSavePreview)
        {
            if (object.ReferenceEquals(renderer, null)
                || !PreviewStates.TryGetValue(renderer, out var state))
            {
                return;
            }

            PreviewStates.Remove(renderer);
            if (cancelPendingSavePreview && state.Modifier != null)
            {
                PendingSavePreviews.Remove(state.Modifier);
            }

            if (renderer != null && renderer.sharedMesh != null)
            {
                var count = Mathf.Min(state.Snapshot.Length, renderer.sharedMesh.blendShapeCount);
                for (var index = 0; index < count; index++)
                {
                    renderer.SetBlendShapeWeight(index, state.Snapshot[index]);
                }
            }

            SceneView.RepaintAll();
        }

        public static void RestoreAll()
        {
            PendingSavePreviews.Clear();
            foreach (var renderer in PreviewStates.Keys.ToArray())
            {
                Restore(renderer, false);
            }
        }

        internal static void PrepareForSceneSave(Scene scene)
        {
            var previewsInScene = PreviewStates
                .Where(pair => pair.Value.Modifier != null
                               && pair.Value.Modifier.gameObject.scene == scene)
                .ToArray();

            foreach (var preview in previewsInScene)
            {
                PendingSavePreviews.Add(preview.Value.Modifier);
                Restore(preview.Key, false);
            }
        }

        internal static void ReapplyAfterSceneSave(Scene scene)
        {
            var previewsToReapply = PendingSavePreviews
                .Where(modifier => modifier != null && modifier.gameObject.scene == scene)
                .ToArray();

            foreach (var modifier in previewsToReapply)
            {
                PendingSavePreviews.Remove(modifier);
                Apply(modifier);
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
            PrepareForSceneSave(scene);
        }

        private static void OnSceneSaved(Scene scene)
        {
            ReapplyAfterSceneSave(scene);
        }
    }
}
