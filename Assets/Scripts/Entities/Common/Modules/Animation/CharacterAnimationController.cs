using System;
using System.Collections.Generic;
using UnityEngine;
using Aetherborn.Systems.Animation;

namespace Aetherborn.Entities.Common
{
    public abstract class CharacterAnimationController<TPoses> : MonoBehaviour, ICharacterAnimationController
        where TPoses : Enum
    {
        private const int MaxLayers = 4;
        
        [SerializeField] protected List<PoseDefinition<TPoses>> poses = new();
        [SerializeField] protected CurveLibrary curves;
        
        private Animator _animator;
        protected readonly Dictionary<TPoses, PoseDefinition<TPoses>> poseDictionary = new ();
        private PlayablesAnimationController _playables;
        private PoseTarget[] _layers;
        
        private void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
            _playables = new PlayablesAnimationController(_animator, MaxLayers);
            _layers = new PoseTarget[MaxLayers];
            
            foreach (PoseDefinition<TPoses> pose in poses)
            {
                poseDictionary[pose.key] = pose;
            }
        }

        public void Tick(CharacterContext ctx)
        {
            SolvePose(ctx);
            ApplyPose();
        }

        public void OnDestroy()
        {
            _playables.OnDestroy();
        }

        protected abstract void SolvePose(CharacterContext ctx);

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

                if (!layer.active || !layer.target)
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