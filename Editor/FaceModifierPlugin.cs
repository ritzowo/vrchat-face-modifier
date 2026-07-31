using nadena.dev.ndmf;
using nadena.dev.ndmf.animator;
using nadena.dev.ndmf.fluent;
using UnityEngine;

[assembly: ExportsPlugin(typeof(Ritz101411.VRChatFaceModifier.Editor.FaceModifierPlugin))]

namespace Ritz101411.VRChatFaceModifier.Editor
{
    internal sealed class FaceModifierPlugin : Plugin<FaceModifierPlugin>
    {
        public override string QualifiedName => "com.ritz101411.vrchat-face-modifier";
        public override string DisplayName => "VRChat Face Modifier";
        public override Color? ThemeColor => new Color(0.42f, 0.28f, 0.85f, 1f);

        protected override void Configure()
        {
            InPhase(BuildPhase.Transforming)
                .WithRequiredExtension(typeof(AnimatorServicesContext), sequence =>
                {
                    sequence
                        .AfterPlugin("nadena.dev.modular-avatar")
                        .Run("Apply neutral face adjustments", FaceModifierBuildProcessor.Process);
                });
        }
    }
}
