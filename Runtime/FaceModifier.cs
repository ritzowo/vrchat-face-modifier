using System.Collections.Generic;
using UnityEngine;

namespace Ritz101411.VRChatFaceModifier
{
    [AddComponentMenu("VRChat Face Modifier/Face Modifier")]
    [DisallowMultipleComponent]
    public sealed class FaceModifier : MonoBehaviour
    {
        [SerializeField] private SkinnedMeshRenderer targetRenderer;
        [SerializeField] private List<BlendShapeAdjustment> neutralAdjustments = new List<BlendShapeAdjustment>();

        public SkinnedMeshRenderer TargetRenderer => targetRenderer;
        public IReadOnlyList<BlendShapeAdjustment> NeutralAdjustments => neutralAdjustments;

        public void SetTargetRenderer(SkinnedMeshRenderer renderer)
        {
            targetRenderer = renderer;
        }

        public void ReplaceNeutralAdjustments(IEnumerable<BlendShapeAdjustment> adjustments)
        {
            neutralAdjustments.Clear();
            if (adjustments != null)
            {
                neutralAdjustments.AddRange(adjustments);
            }
        }
    }
}
