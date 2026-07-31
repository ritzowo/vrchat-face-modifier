using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ritz101411.VRChatFaceModifier.Editor
{
    public sealed class ExistingFaceEditEntry
    {
        internal ExistingFaceEditEntry(
            int targetBlendShapeIndex,
            string blendShapeName,
            float sourceWeight,
            float targetWeight,
            BlendShapeAdjustmentMode mode,
            bool sourceResolved)
        {
            TargetBlendShapeIndex = targetBlendShapeIndex;
            BlendShapeName = blendShapeName;
            SourceWeight = sourceWeight;
            TargetWeight = targetWeight;
            Mode = mode;
            SourceResolved = sourceResolved;
        }

        internal int TargetBlendShapeIndex { get; }
        public string BlendShapeName { get; }
        public float SourceWeight { get; }
        public float TargetWeight { get; }
        public BlendShapeAdjustmentMode Mode { get; }
        public bool SourceResolved { get; }
        public float Delta => SourceResolved ? TargetWeight - SourceWeight : 0f;
        public bool IsChanged => SourceResolved && !Mathf.Approximately(SourceWeight, TargetWeight);
    }

    public sealed class ExistingFaceEditAnalysis
    {
        internal ExistingFaceEditAnalysis(
            SkinnedMeshRenderer targetRenderer,
            SkinnedMeshRenderer sourceRenderer,
            IReadOnlyList<ExistingFaceEditEntry> entries)
        {
            TargetRenderer = targetRenderer;
            SourceRenderer = sourceRenderer;
            Entries = entries;
        }

        public SkinnedMeshRenderer TargetRenderer { get; }
        public SkinnedMeshRenderer SourceRenderer { get; }
        public IReadOnlyList<ExistingFaceEditEntry> Entries { get; }
        public int ChangedCount => Entries.Count(entry => entry.IsChanged);
        public int UnresolvedCount => Entries.Count(entry => !entry.SourceResolved);
        public int ResolvedCount => Entries.Count - UnresolvedCount;
    }

    public static class ExistingFaceEditConverter
    {
        public static SkinnedMeshRenderer FindPrefabSource(SkinnedMeshRenderer targetRenderer)
        {
            if (targetRenderer == null || !PrefabUtility.IsPartOfPrefabInstance(targetRenderer))
            {
                return null;
            }

            return PrefabUtility.GetCorrespondingObjectFromSource(targetRenderer)
                   ?? PrefabUtility.GetCorrespondingObjectFromOriginalSource(targetRenderer);
        }

        public static ExistingFaceEditAnalysis Analyze(
            SkinnedMeshRenderer targetRenderer,
            SkinnedMeshRenderer sourceRenderer,
            IReadOnlyList<BlendShapeAdjustment> existingAdjustments)
        {
            if (targetRenderer == null)
            {
                throw new ArgumentNullException(nameof(targetRenderer));
            }

            if (targetRenderer.sharedMesh == null)
            {
                throw new ArgumentException("Target renderer does not have a shared mesh.", nameof(targetRenderer));
            }

            var existingModes = new Dictionary<string, BlendShapeAdjustmentMode>();
            if (existingAdjustments != null)
            {
                foreach (var adjustment in existingAdjustments)
                {
                    if (adjustment != null && !string.IsNullOrEmpty(adjustment.BlendShapeName))
                    {
                        existingModes[adjustment.BlendShapeName] = adjustment.Mode;
                    }
                }
            }

            var entries = new List<ExistingFaceEditEntry>();
            var targetMesh = targetRenderer.sharedMesh;
            var sourceMesh = sourceRenderer != null ? sourceRenderer.sharedMesh : null;

            for (var targetIndex = 0; targetIndex < targetMesh.blendShapeCount; targetIndex++)
            {
                var blendShapeName = targetMesh.GetBlendShapeName(targetIndex);
                var targetWeight = targetRenderer.GetBlendShapeWeight(targetIndex);
                var sourceIndex = sourceMesh != null
                    ? sourceMesh.GetBlendShapeIndex(blendShapeName)
                    : -1;
                var sourceResolved = sourceIndex >= 0;
                var sourceWeight = sourceResolved
                    ? sourceRenderer.GetBlendShapeWeight(sourceIndex)
                    : targetWeight;
                var mode = existingModes.TryGetValue(blendShapeName, out var existingMode)
                    ? existingMode
                    : BlendShapeAdjustmentMode.Additive;

                entries.Add(new ExistingFaceEditEntry(
                    targetIndex,
                    blendShapeName,
                    sourceWeight,
                    targetWeight,
                    mode,
                    sourceResolved));
            }

            return new ExistingFaceEditAnalysis(targetRenderer, sourceRenderer, entries);
        }

        public static void Apply(FaceModifier modifier, ExistingFaceEditAnalysis analysis)
        {
            if (modifier == null)
            {
                throw new ArgumentNullException(nameof(modifier));
            }

            if (analysis == null)
            {
                throw new ArgumentNullException(nameof(analysis));
            }

            var renderer = modifier.TargetRenderer;
            if (renderer == null || renderer != analysis.TargetRenderer || renderer.sharedMesh == null)
            {
                throw new InvalidOperationException("The analyzed target renderer no longer matches the FaceModifier.");
            }

            var adjustments = new List<BlendShapeAdjustment>(analysis.Entries.Count);
            foreach (var entry in analysis.Entries)
            {
                adjustments.Add(new BlendShapeAdjustment(
                    entry.BlendShapeName,
                    entry.SourceWeight,
                    entry.TargetWeight,
                    entry.Mode));

                if (entry.SourceResolved
                    && entry.TargetBlendShapeIndex >= 0
                    && entry.TargetBlendShapeIndex < renderer.sharedMesh.blendShapeCount)
                {
                    renderer.SetBlendShapeWeight(entry.TargetBlendShapeIndex, entry.SourceWeight);
                }
            }

            modifier.ReplaceNeutralAdjustments(adjustments);
        }
    }
}
