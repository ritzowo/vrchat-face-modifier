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
                    "Preview remains active when selecting other objects. It is restored before saving or entering Play Mode.",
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
                if (GUILayout.Button("Initialize / Refresh"))
                {
                    Synchronize(renderer);
                }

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
            FaceModifierPreviewSession.Restore(renderer);

            var modifier = (FaceModifier)target;
            Undo.RecordObject(modifier, "Synchronize face blend shapes");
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
