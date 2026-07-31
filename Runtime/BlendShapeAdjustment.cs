using System;
using UnityEngine;

namespace Ritz101411.VRChatFaceModifier
{
    public enum BlendShapeAdjustmentMode
    {
        Additive,
        Excluded,
    }

    [Serializable]
    public sealed class BlendShapeAdjustment
    {
        [SerializeField] private string blendShapeName = string.Empty;
        [SerializeField] private float sourceNeutralWeight;
        [SerializeField] private float targetNeutralWeight;
        [SerializeField] private BlendShapeAdjustmentMode mode;

        public BlendShapeAdjustment(
            string blendShapeName,
            float sourceNeutralWeight,
            float targetNeutralWeight,
            BlendShapeAdjustmentMode mode = BlendShapeAdjustmentMode.Additive)
        {
            this.blendShapeName = blendShapeName ?? throw new ArgumentNullException(nameof(blendShapeName));
            this.sourceNeutralWeight = sourceNeutralWeight;
            this.targetNeutralWeight = targetNeutralWeight;
            this.mode = mode;
        }

        public string BlendShapeName => blendShapeName;
        public float SourceNeutralWeight => sourceNeutralWeight;
        public float TargetNeutralWeight => targetNeutralWeight;
        public BlendShapeAdjustmentMode Mode => mode;

        public float Delta => mode == BlendShapeAdjustmentMode.Excluded
            ? 0f
            : targetNeutralWeight - sourceNeutralWeight;
    }
}

