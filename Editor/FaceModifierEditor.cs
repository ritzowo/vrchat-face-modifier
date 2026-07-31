using UnityEditor;
using UnityEngine;

namespace Ritz101411.VRChatFaceModifier.Editor
{
    [CustomEditor(typeof(FaceModifier))]
    public sealed class FaceModifierEditor : UnityEditor.Editor
    {
        private SerializedProperty targetRendererProperty;
        private SerializedProperty neutralAdjustmentsProperty;

        private void OnEnable()
        {
            targetRendererProperty = serializedObject.FindProperty("targetRenderer");
            neutralAdjustmentsProperty = serializedObject.FindProperty("neutralAdjustments");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var previousRenderer = targetRendererProperty.objectReferenceValue as SkinnedMeshRenderer;
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(targetRendererProperty);
            if (EditorGUI.EndChangeCheck())
            {
                FaceModifierPreviewSession.Restore(previousRenderer);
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

            EditorGUILayout.Space();
            DrawToolbar(renderer);

            if (FaceModifierPreviewSession.IsActive(renderer))
            {
                EditorGUILayout.HelpBox(
                    "Preview remains active when selecting other objects and after saving. It is restored before entering Play Mode.",
                    MessageType.Info);
            }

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
                ApplyPreview();
            }
        }

        private void DrawToolbar(SkinnedMeshRenderer renderer)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (neutralAdjustmentsProperty.arraySize == 0)
                {
                    if (GUILayout.Button("Initialize"))
                    {
                        CaptureCurrentTargets(renderer);
                    }
                }
                else
                {
                    if (GUILayout.Button("Capture Current"))
                    {
                        CaptureCurrentTargets(renderer);
                    }

                    if (GUILayout.Button("Refresh List"))
                    {
                        RefreshList(renderer);
                    }
                }
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Preview"))
                {
                    serializedObject.ApplyModifiedProperties();
                    ApplyPreview();
                }

                using (new EditorGUI.DisabledScope(!FaceModifierPreviewSession.IsActive(renderer)))
                {
                    if (GUILayout.Button("Restore"))
                    {
                        FaceModifierPreviewSession.Restore(renderer);
                    }
                }
            }

            if (neutralAdjustmentsProperty.arraySize > 0)
            {
                EditorGUILayout.HelpBox(
                    "Capture Current keeps each Source value and replaces Target with the renderer's current weight. Refresh List preserves existing edits.",
                    MessageType.None);
            }

            if (GUILayout.Button("Convert Existing Renderer Edits..."))
            {
                serializedObject.ApplyModifiedProperties();
                ExistingFaceEditConverterWindow.Open((FaceModifier)target);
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

        private void CaptureCurrentTargets(SkinnedMeshRenderer renderer)
        {
            FaceModifierPreviewSession.Restore(renderer);

            var modifier = (FaceModifier)target;
            Undo.RecordObject(modifier, "Capture current face blend shapes");
            modifier.ReplaceNeutralAdjustments(
                BlendShapeAdjustmentSynchronizer.CaptureCurrentTargets(renderer, modifier.NeutralAdjustments));
            EditorUtility.SetDirty(modifier);
            serializedObject.Update();
        }

        private void RefreshList(SkinnedMeshRenderer renderer)
        {
            FaceModifierPreviewSession.Restore(renderer);

            var modifier = (FaceModifier)target;
            Undo.RecordObject(modifier, "Refresh face blend shape list");
            modifier.ReplaceNeutralAdjustments(
                BlendShapeAdjustmentSynchronizer.Synchronize(renderer, modifier.NeutralAdjustments));
            EditorUtility.SetDirty(modifier);
            serializedObject.Update();
        }

        private void ApplyPreview()
        {
            FaceModifierPreviewSession.Apply((FaceModifier)target);
        }
    }
}
