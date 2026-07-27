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
                poseDictionary[pose.Key] = pose;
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
            _layers[layer].Time += value;

            if (_layers[layer].Time <= 1)
            {
                return;
            }

            _layers[layer].Time -= 1;
            _playables.CompleteBlend(layer);
            _layers[layer].Active = false;
        }

        protected void SetLayerTarget(int layer, AnimationClip target, 
            AnimationCurve curve, bool applyFootIK = true)
        {
            ref PoseTarget state = ref _layers[layer];

            if (state.Target == target)
            {
                return;
            }

            state.Target = target;
            state.Curve = curve;
            state.Time = 0f;
            state.Active = true;

            _playables.StartBlendTo(layer, target, applyFootIK);
        }


        private void ApplyPose()
        {
            for (int i = 0; i < _layers.Length; i++)
            {
                ref PoseTarget layer = ref _layers[i];

                if (!layer.Active || !layer.Target)
                {
                    _playables.SetLayerWeight(i, 0f);
                    continue;
                }

                // Assume Time is set earlier and this just applies it
                _playables.SetTransitionWeight(i, layer.Weight);
                _playables.SetLayerWeight(i, 1f);
            }
        }

    }

}