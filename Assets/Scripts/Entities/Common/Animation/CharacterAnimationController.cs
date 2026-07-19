using System;
using UnityEngine;
using Aetherborn.Systems.Animation;

namespace Aetherborn.Entities.Common
{
    public abstract class CharacterAnimationController<TPoses> where TPoses : Enum
    {
        protected readonly PoseLibrary<TPoses> poseLibrary;
        private readonly PlayablesAnimationController _playables;
        private readonly PoseTarget[] _layers;


        protected CharacterAnimationController(Animator animator, PoseLibrary<TPoses> poses, int maxLayers = 4)
        {
            poseLibrary = poses;
            _playables = new PlayablesAnimationController(animator, maxLayers);
            _layers = new PoseTarget[maxLayers];
        }

        public void Tick(IAnimationContext context, AnimationIntent intent)
        {
            SolvePose(context, intent);
            ApplyPose();
        }

        protected abstract void SolvePose(IAnimationContext context, AnimationIntent intent);

        protected void UpdateT(int layer, float value = 0)
        {
            _layers[layer].T += value;

            if (_layers[layer].T <= 1)
            {
                return;
            }

            _layers[layer].T -= 1;
            _playables.CompleteBlend(layer);
            _layers[layer].active = false;
        }

        protected void SetLayerTarget(int layer, AnimationClip target, 
            AnimationCurve curve, bool applyFootIK = true)
        {
            ref PoseTarget state = ref _layers[layer];

            if (state.target == target)
            {
                return;
            }

            state.target = target;
            state.curve = curve;
            state.T = 0f;
            state.active = true;

            _playables.StartBlendTo(layer, target, applyFootIK);
        }


        private void ApplyPose()
        {
            for (int i = 0; i < _layers.Length; i++)
            {
                ref PoseTarget layer = ref _layers[i];

                if (!layer.active || layer.target == null)
                {
                    _playables.SetLayerWeight(i, 0f);
                    continue;
                }

                // Assume T is set earlier and this just applies it
                _playables.SetTransitionWeight(i, layer.Weight);
                _playables.SetLayerWeight(i, 1f);
            }
        }

    }

}