using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Ritz101411.VRChatFaceModifier.Editor
{
    internal sealed class ExistingFaceEditConverterWindow : EditorWindow
    {
        private FaceModifier modifier;
        private SkinnedMeshRenderer sourceRenderer;
        private ExistingFaceEditAnalysis analysis;
        private Vector2 scrollPosition;
        private bool showUnchanged;

        public static void Open(FaceModifier modifier)
        {
            if (modifier == null)
            {
                return;
            }

            FaceModifierPreviewSession.Restore(modifier.TargetRenderer);

            var window = GetWindow<ExistingFaceEditConverterWindow>(true, "Convert Existing Face Edits");
            window.minSize = new Vector2(520f, 420f);
            window.modifier = modifier;
            window.sourceRenderer = ExistingFaceEditConverter.FindPrefabSource(modifier.TargetRenderer);
            window.analysis = null;
            window.Show();
        }

        private void OnGUI()
        {
            if (modifier == null || modifier.TargetRenderer == null)
            {
                EditorGUILayout.HelpBox("FaceModifier or its Target Renderer is missing.", MessageType.Error);
                return;
            }

            EditorGUILayout.LabelField("Convert Existing Renderer Edits", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "The current Target Renderer weights become FaceModifier Targets. Source values are read from an unmodified renderer, then the Target Renderer is reset to those Source values.",
                MessageType.Info);

            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.ObjectField("Target Renderer", modifier.TargetRenderer, typeof(SkinnedMeshRenderer), true);
            }

            EditorGUI.BeginChangeCheck();
            sourceRenderer = (SkinnedMeshRenderer)EditorGUILayout.ObjectField(
                "Source Renderer",
                sourceRenderer,
                typeof(SkinnedMeshRenderer),
                true);
            if (EditorGUI.EndChangeCheck())
            {
                analysis = null;
            }

            if (sourceRenderer == null)
            {
                EditorGUILayout.HelpBox(
                    "No Prefab source was found. Instantiate an unmodified avatar and assign its face renderer here.",
                    MessageType.Warning);
            }
            else if (sourceRenderer == modifier.TargetRenderer)
            {
                EditorGUILayout.HelpBox("Source Renderer must be different from Target Renderer.", MessageType.Error);
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Use Prefab Source"))
                {
                    sourceRenderer = ExistingFaceEditConverter.FindPrefabSource(modifier.TargetRenderer);
                    analysis = null;
                }

                using (new EditorGUI.DisabledScope(sourceRenderer == null || sourceRenderer == modifier.TargetRenderer))
                {
                    if (GUILayout.Button("Analyze"))
                    {
                        FaceModifierPreviewSession.Restore(modifier.TargetRenderer);
                        analysis = ExistingFaceEditConverter.Analyze(
                            modifier.TargetRenderer,
                            sourceRenderer,
                            modifier.NeutralAdjustments);
                    }
                }
            }

            if (analysis == null)
            {
                return;
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField(
                $"Resolved: {analysis.ResolvedCount}    Changed: {analysis.ChangedCount}    Unresolved: {analysis.UnresolvedCount}",
                EditorStyles.boldLabel);

            if (analysis.UnresolvedCount > 0)
            {
                EditorGUILayout.HelpBox(
                    "Unresolved BlendShapes are kept unchanged with zero delta. Check that the source uses the same mesh and BlendShape names.",
                    MessageType.Warning);
            }

            showUnchanged = EditorGUILayout.ToggleLeft("Show unchanged BlendShapes", showUnchanged);
            DrawEntries();

            using (new EditorGUI.DisabledScope(analysis.ResolvedCount == 0))
            {
                if (GUILayout.Button("Convert to FaceModifier", GUILayout.Height(30f)))
                {
                    Convert();
                }
            }
        }

        private void DrawEntries()
        {
            var entries = showUnchanged
                ? analysis.Entries
                : analysis.Entries.Where(entry => entry.IsChanged || !entry.SourceResolved).ToArray();

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.MinHeight(180f));
            foreach (var entry in entries)
            {
                using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
                {
                    EditorGUILayout.LabelField(entry.BlendShapeName, GUILayout.MinWidth(190f));
                    if (!entry.SourceResolved)
                    {
                        EditorGUILayout.LabelField("Unresolved", GUILayout.Width(150f));
                        continue;
                    }

                    EditorGUILayout.LabelField(
                        $"{entry.SourceWeight:0.###}  ->  {entry.TargetWeight:0.###}",
                        GUILayout.Width(150f));
                    EditorGUILayout.LabelField($"{entry.Delta:+0.###;-0.###;0}", GUILayout.Width(70f));
                }
            }
            EditorGUILayout.EndScrollView();
        }

        private void Convert()
        {
            if (!EditorUtility.DisplayDialog(
                    "Convert Existing Face Edits",
                    $"Convert {analysis.ChangedCount} changed BlendShapes and reset the renderer to the analyzed Source values?",
                    "Convert",
                    "Cancel"))
            {
                return;
            }

            var renderer = modifier.TargetRenderer;
            FaceModifierPreviewSession.Restore(renderer);
            Undo.RecordObjects(new Object[] { modifier, renderer }, "Convert existing face edits");
            ExistingFaceEditConverter.Apply(modifier, analysis);
            EditorUtility.SetDirty(modifier);
            EditorUtility.SetDirty(renderer);
            if (modifier.gameObject.scene.IsValid())
            {
                EditorSceneManager.MarkSceneDirty(modifier.gameObject.scene);
            }

            FaceModifierPreviewSession.Apply(modifier);
            Selection.activeGameObject = modifier.gameObject;
            Close();
        }
    }
}
