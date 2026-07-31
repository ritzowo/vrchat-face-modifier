using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ritz101411.VRChatFaceModifier.Editor
{
    [CustomEditor(typeof(FaceModifier))]
    public sealed class FaceModifierEditor : UnityEditor.Editor
    {
        private SerializedProperty targetRendererProperty;
        private SerializedProperty neutralAdjustmentsProperty;
        private SkinnedMeshRenderer previewRenderer;
        private readonly Dictionary<int, float> previewSnapshot = new Dictionary<int, float>();

        private void OnEnable()
        {
            targetRendererProperty = serializedObject.FindProperty("targetRenderer");
            neutralAdjustmentsProperty = serializedObject.FindProperty("neutralAdjustments");
        }

        private void OnDisable()
        {
            RestorePreview();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var previousRenderer = targetRendererProperty.objectReferenceValue as SkinnedMeshRenderer;
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(targetRendererProperty);
            if (EditorGUI.EndChangeCheck())
            {
                RestorePreview();
                serializedObject.ApplyModifiedProperties();
                serializedObject.Update();
            }

            var renderer = targetRendererProperty.objectReferenceValue as SkinnedMeshRenderer;
            if (renderer == null)
            {
                EditorGUILayout.HelpBox("Select the face SkinnedMeshRenderer to begin.", MessageType.Info);
                serializedObject.ApplyModifiedProperties();
                return;
            }

            if (renderer.sharedMesh == null)
            {
                EditorGUILayout.HelpBox("The selected renderer does not have a shared mesh.", MessageType.Error);
                serializedObject.ApplyModifiedProperties();
                return;
            }

            if (previousRenderer != renderer && previewRenderer != null)
            {
                RestorePreview();
            }

            EditorGUILayout.Space();
            DrawToolbar(renderer);

            if (neutralAdjustmentsProperty.arraySize == 0)
            {
                EditorGUILayout.HelpBox(
                    "Initialize the blend shape list from the selected renderer.",
                    MessageType.Info);
                serializedObject.ApplyModifiedProperties();
                return;
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Neutral Face", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            for (var index = 0; index < neutralAdjustmentsProperty.arraySize; index++)
            {
                DrawAdjustment(neutralAdjustmentsProperty.GetArrayElementAtIndex(index));
            }

            var valuesChanged = EditorGUI.EndChangeCheck();
            serializedObject.ApplyModifiedProperties();

            if (valuesChanged)
            {
                ApplyPreview(renderer);
            }
        }

        private void DrawToolbar(SkinnedMeshRenderer renderer)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Initialize / Refresh"))
                {
                    Synchronize(renderer);
                }

                if (GUILayout.Button("Preview"))
                {
                    serializedObject.ApplyModifiedProperties();
                    ApplyPreview(renderer);
                }

                using (new EditorGUI.DisabledScope(previewRenderer == null))
                {
                    if (GUILayout.Button("Restore"))
                    {
                        RestorePreview();
                    }
                }
            }
        }

        private static void DrawAdjustment(SerializedProperty adjustmentProperty)
        {
            var nameProperty = adjustmentProperty.FindPropertyRelative("blendShapeName");
            var sourceProperty = adjustmentProperty.FindPropertyRelative("sourceNeutralWeight");
            var targetProperty = adjustmentProperty.FindPropertyRelative("targetNeutralWeight");
            var modeProperty = adjustmentProperty.FindPropertyRelative("mode");

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(nameProperty.stringValue, GUILayout.MinWidth(160f));
                    EditorGUILayout.PropertyField(modeProperty, GUIContent.none, GUILayout.Width(90f));
                }

                using (new EditorGUI.DisabledScope(
                           modeProperty.enumValueIndex == (int)BlendShapeAdjustmentMode.Excluded))
                {
                    targetProperty.floatValue = EditorGUILayout.Slider(
                        "Target",
                        targetProperty.floatValue,
                        0f,
                        100f);
                }

                EditorGUILayout.LabelField("Source", sourceProperty.floatValue.ToString("0.###"));
            }
        }

        private void Synchronize(SkinnedMeshRenderer renderer)
        {
            RestorePreview();

            var modifier = (FaceModifier)target;
            Undo.RecordObject(modifier, "Synchronize face blend shapes");
            modifier.ReplaceNeutralAdjustments(
                BlendShapeAdjustmentSynchronizer.Synchronize(renderer, modifier.NeutralAdjustments));
            EditorUtility.SetDirty(modifier);
            serializedObject.Update();
        }

        private void ApplyPreview(SkinnedMeshRenderer renderer)
        {
            if (renderer == null || renderer.sharedMesh == null)
            {
                return;
            }

            if (previewRenderer != null && previewRenderer != renderer)
            {
                RestorePreview();
            }

            if (previewRenderer == null)
            {
                previewRenderer = renderer;
                previewSnapshot.Clear();
                for (var index = 0; index < renderer.sharedMesh.blendShapeCount; index++)
                {
                    previewSnapshot[index] = renderer.GetBlendShapeWeight(index);
                }
            }

            var modifier = (FaceModifier)target;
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

        private void RestorePreview()
        {
            if (previewRenderer != null && previewRenderer.sharedMesh != null)
            {
                foreach (var pair in previewSnapshot)
                {
                    if (pair.Key >= 0 && pair.Key < previewRenderer.sharedMesh.blendShapeCount)
                    {
                        previewRenderer.SetBlendShapeWeight(pair.Key, pair.Value);
                    }
                }
            }

            previewSnapshot.Clear();
            previewRenderer = null;
            SceneView.RepaintAll();
        }
    }
}
