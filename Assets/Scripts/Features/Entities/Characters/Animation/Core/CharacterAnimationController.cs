using Aetherborn.Features.Animation;
using System;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public abstract class CharacterAnimationController<TPoses> where TPoses : Enum
    {
        protected readonly PoseLibrary<TPoses> PoseLibrary;
        protected readonly PlayablesAnimationController Playables;
        protected readonly AnimationTransition[] Layers;


        public CharacterAnimationController(Animator animator, PoseLibrary<TPoses> poseLibrary, int maxLayers = 4)
        {
            PoseLibrary = poseLibrary;
            Playables = new PlayablesAnimationController(animator, maxLayers);
            Layers = new AnimationTransition[maxLayers];
        }

        public void Tick(IAnimationContext context, AnimationIntent intent)
        {
            SolvePose(context, intent);
            ApplyPose();
        }

        protected abstract void SolvePose(IAnimationContext context, AnimationIntent intent);

        protected void SetInitialPose(int layer, AnimationClip current)
        {
            ref var state = ref Layers[layer];

            state.Current = current;
        }

        protected void SetLayerTarget(
            int layer,
            AnimationClip target,
            AnimationCurve curve,
            AnimationClip initial = null,
            bool applyFootIK = true)
        {
            ref var state = ref Layers[layer];

            if (state.Target == target)
            {
                return;
            }
            
            state.Current = state.Target;
            if (initial != null)
            {
                state.Current = initial;
            }
            if (state.Current == null)
            {
                state.Current = target;
            }

            state.Target = target;
            state.Curve = curve;
            state.T = 0f;
            state.Active = true;

            Playables.SetTransition(layer, state.Current, target, applyFootIK);
        }


        private void ApplyPose()
        {
            for (int i = 0; i < Layers.Length; i++)
            {
                ref var layer = ref Layers[i];

                if (!layer.Active || layer.Target == null || layer.Current == null)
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