using System.Linq;
using nadena.dev.ndmf.runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Ritz101411.VRChatFaceModifier.Editor
{
    internal static class FaceModifierContainerUtility
    {
        internal const string ContainerName = "VRChat Face Modifier";

        internal static bool IsDedicatedContainer(FaceModifier modifier)
        {
            if (modifier == null || modifier.gameObject.name != ContainerName)
            {
                return false;
            }

            return modifier.transform.childCount == 0
                   && modifier.gameObject.GetComponents<Component>()
                       .All(component => component is Transform || component is FaceModifier);
        }

        internal static void RemoveAuthoringObject(FaceModifier modifier)
        {
            if (modifier == null)
            {
                return;
            }

            if (IsDedicatedContainer(modifier))
            {
                Object.DestroyImmediate(modifier.gameObject);
            }
            else
            {
                Object.DestroyImmediate(modifier);
            }
        }
    }

    internal static class FaceModifierSetup
    {
        private const string MenuPath = "GameObject/VRChat Face Modifier/Add Face Modifier";
        private const string UndoName = "Add VRChat Face Modifier";

        [MenuItem(MenuPath, false, 20)]
        private static void AddFaceModifier()
        {
            var avatarRoot = FindAvatarRoot(Selection.activeGameObject);
            if (avatarRoot == null)
            {
                EditorUtility.DisplayDialog(
                    "VRChat Face Modifier",
                    "Select an avatar root or one of its children first.",
                    "OK");
                return;
            }

            var modifier = CreateOrMoveToDedicatedContainer(avatarRoot);
            Selection.activeGameObject = modifier.gameObject;
            EditorGUIUtility.PingObject(modifier.gameObject);
        }

        [MenuItem(MenuPath, true)]
        private static bool ValidateAddFaceModifier()
        {
            return FindAvatarRoot(Selection.activeGameObject) != null;
        }

        internal static GameObject FindAvatarRoot(GameObject selectedObject)
        {
            if (selectedObject == null)
            {
                return null;
            }

            var avatarRoot = RuntimeUtil.FindAvatarInParents(selectedObject.transform);
            return avatarRoot != null ? avatarRoot.gameObject : null;
        }

        internal static FaceModifier CreateOrMoveToDedicatedContainer(
            GameObject avatarRoot,
            bool recordUndo = true)
        {
            if (avatarRoot == null)
            {
                return null;
            }

            var existingModifiers = avatarRoot.GetComponentsInChildren<FaceModifier>(true);
            var dedicatedModifier = existingModifiers
                .FirstOrDefault(FaceModifierContainerUtility.IsDedicatedContainer);
            if (dedicatedModifier != null)
            {
                return dedicatedModifier;
            }

            if (existingModifiers.Length > 1)
            {
                Debug.LogWarning(
                    "[VRChat Face Modifier] Multiple FaceModifier components already exist. No component was moved.",
                    avatarRoot);
                return existingModifiers[0];
            }

            var existingModifier = existingModifiers.FirstOrDefault();
            var previewWasActive = existingModifier != null
                                   && FaceModifierPreviewSession.IsActive(existingModifier.TargetRenderer);
            if (previewWasActive)
            {
                FaceModifierPreviewSession.Restore(existingModifier.TargetRenderer);
            }

            var container = new GameObject(FaceModifierContainerUtility.ContainerName);
            if (recordUndo)
            {
                Undo.RegisterCreatedObjectUndo(container, UndoName);
                Undo.SetTransformParent(container.transform, avatarRoot.transform, UndoName);
            }
            else
            {
                container.transform.SetParent(avatarRoot.transform, false);
            }

            container.transform.localPosition = Vector3.zero;
            container.transform.localRotation = Quaternion.identity;
            container.transform.localScale = Vector3.one;

            var modifier = recordUndo
                ? Undo.AddComponent<FaceModifier>(container)
                : container.AddComponent<FaceModifier>();
            if (existingModifier != null)
            {
                if (recordUndo)
                {
                    Undo.RecordObject(modifier, UndoName);
                }

                EditorUtility.CopySerialized(existingModifier, modifier);
                if (recordUndo)
                {
                    Undo.DestroyObjectImmediate(existingModifier);
                }
                else
                {
                    Object.DestroyImmediate(existingModifier);
                }
            }

            EditorUtility.SetDirty(modifier);
            if (recordUndo && avatarRoot.scene.IsValid())
            {
                EditorSceneManager.MarkSceneDirty(avatarRoot.scene);
            }

            if (previewWasActive)
            {
                FaceModifierPreviewSession.Apply(modifier);
            }

            return modifier;
        }
    }
}
