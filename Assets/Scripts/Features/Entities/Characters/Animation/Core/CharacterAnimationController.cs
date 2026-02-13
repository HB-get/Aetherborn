using Aetherborn.Features.Animation;
using System;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public abstract class CharacterAnimationController<TPoses> where TPoses : Enum
    {
        protected readonly PoseLibrary<TPoses> PoseLibrary;
        protected readonly PlayablesAnimationController Playables;
        protected readonly PoseTarget[] Layers;


        public CharacterAnimationController(Animator animator, PoseLibrary<TPoses> poseLibrary, int maxLayers = 4)
        {
            PoseLibrary = poseLibrary;
            Playables = new PlayablesAnimationController(animator, maxLayers);
            Layers = new PoseTarget[maxLayers];
        }

        public void Tick(IAnimationContext context, AnimationIntent intent)
        {
            SolvePose(context, intent);
            ApplyPose();
        }

        protected abstract void SolvePose(IAnimationContext context, AnimationIntent intent);

        protected void UpdateT(int layer, float value = 0)
        {
            Layers[layer].T += value;

            if (Layers[layer].T > 1)
            {
                Layers[layer].T -= 1;
                Playables.CompleteBlend(layer);
                Layers[layer].Active = false;
            }
        }

        protected void SetLayerTarget(int layer, AnimationClip target, 
            AnimationCurve curve, bool applyFootIK = true)
        {
            ref var state = ref Layers[layer];

            if (state.Target == target)
            {
                return;
            }

            state.Target = target;
            state.Curve = curve;
            state.T = 0f;
            state.Active = true;

            Playables.StartBlendTo(layer, target, applyFootIK);
        }


        private void ApplyPose()
        {
            for (int i = 0; i < Layers.Length; i++)
            {
                ref var layer = ref Layers[i];

                if (!layer.Active || layer.Target == null)
                {
                    Playables.SetLayerWeight(i, 0f);
                    continue;
                }

                // Assume T is set earlier and this just applies it
                Playables.SetTransitionWeight(i, layer.Weight);
                Playables.SetLayerWeight(i, 1f);
            }
        }

    }

}