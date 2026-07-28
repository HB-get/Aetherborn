using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

/*
// Setup
controller = new PlayablesAnimationController(animator, 2);

// Layer 0 = locomotion
controller.SetTransition(0, idleClip, walkClip);
controller.SetTransitionWeight(0, 0.0f);

// Layer 1 = upper body additive
controller.SetLayerAdditive(1, true);
controller.SetLayerMask(1, upperBodyMask);

// Play recoil
controller.SetTransition(1, null, recoilClip, applyFootIK: false);
controller.SetLayerWeight(1, 1f);
controller.SetTransitionWeight(1, 1f);
*/

namespace Aetherborn.Systems.Animation
{
    /// <summary>
    /// Handles keyframe blending using playables to animate game objects
    /// </summary>
    public class PlayablesAnimationController
    {
        private PlayableGraph _graph;
        private AnimationLayerMixerPlayable _layerMixer;
        private readonly AnimationMixerPlayable[] _mixers;

        public PlayablesAnimationController(Animator animator, int maxLayers)
        {
            if (!animator)
            {
                throw new NullReferenceException("Animator is null");
            }
            _graph = PlayableGraph.Create("Playables Data Controller");
            _graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            _layerMixer = AnimationLayerMixerPlayable.Create(_graph, maxLayers);
            var output = AnimationPlayableOutput.Create(_graph, "Data Output", animator);
            output.SetSourcePlayable(_layerMixer);
            _mixers = new AnimationMixerPlayable[maxLayers];
            for (int i = 0; i < maxLayers; i++)
            {
                var mixer = AnimationMixerPlayable.Create(_graph, 2);
                _mixers[i] = mixer;
                _layerMixer.ConnectInput(i, mixer, 0);
                _layerMixer.SetInputWeight(i, 0);
            }

            _layerMixer.SetInputWeight(0, 1f);
            _graph.Play();
        }

        /// <summary>
        /// Clean up playables graph on destruction
        /// </summary>
        public void OnDestroy()
        {
            if (_graph.IsValid())
            {
                _graph.Destroy();
            }
        }

        public void SetLayerWeight(int layer, float weight)
        {
            _layerMixer.SetInputWeight(layer, weight);
        }

        public void SetLayerAdditive(int layer, bool additive)
        {
            _layerMixer.SetLayerAdditive((uint)layer, additive);
        }

        public void SetLayerMask(int layer, AvatarMask mask)
        {
            if (mask != null)
            {
                _layerMixer.SetLayerMaskFromAvatarMask((uint)layer, mask);
            }
        }

        /// <summary>
        /// Assign a single/initial pose to the playable graph
        /// </summary>
        private void SetLayerClipImmediate(int layer, AnimationClip clip, bool applyFootIK = true)
        {
            AnimationMixerPlayable mixer = _mixers[layer];
            _layerMixer.DisconnectInput(layer);
            DestroyPlayableRecursive(mixer);

            if (!clip)
            {
                _layerMixer.SetInputWeight(layer, 0f);
                return;
            }

            var newPlayable = AnimationClipPlayable.Create(_graph, clip);
            newPlayable.SetApplyFootIK(applyFootIK);

            var newMixer = AnimationMixerPlayable.Create(_graph, 2);
            newMixer.ConnectInput(0, newPlayable, 0);
            newMixer.SetInputWeight(0, 1f);
            newMixer.SetInputWeight(1, 0f);

            _layerMixer.ConnectInput(layer, newMixer, 0);
            _mixers[layer] = newMixer;
        }

        /// <summary>
        /// Set the current pose to the first input and a new target to the second input
        /// of the given layer
        /// </summary>
        public void StartBlendTo(int layer, AnimationClip target, bool applyFootIK = true)
        {
            AnimationMixerPlayable mixer = _mixers[layer];
            if (!target)
            {
                return;
            }

            Playable oldInput0 = mixer.GetInput(0);
            Playable oldInput1 = mixer.GetInput(1);
            float oldWeight0 = mixer.GetInputWeight(0);
            float oldWeight1 = mixer.GetInputWeight(1);

            if (!oldInput0.IsValid() && !oldInput1.IsValid())
            {
                SetLayerClipImmediate(layer, target, applyFootIK);
                return;
            }

            var newPlayable = AnimationClipPlayable.Create(_graph, target);
            newPlayable.SetApplyFootIK(applyFootIK);

            var transitionMixer = AnimationMixerPlayable.Create(_graph, 2);

            if (oldInput0.IsValid())
            {
                mixer.DisconnectInput(0);
                transitionMixer.ConnectInput(0, oldInput0, 0);
                transitionMixer.SetInputWeight(0, oldWeight0);
            }
            if (oldInput1.IsValid())
            {
                mixer.DisconnectInput(1);
                transitionMixer.ConnectInput(1, oldInput1, 0);
                transitionMixer.SetInputWeight(1, oldWeight1);
            }

            mixer.ConnectInput(0, transitionMixer, 0);
            mixer.ConnectInput(1, newPlayable, 0);

            mixer.SetInputWeight(0, 1f);
            mixer.SetInputWeight(1, 0f);
        }

        /// <summary>
        /// Update the transition for the current blend on the provided layer
        /// </summary>
        public void SetTransitionWeight(int layer, float t)
        {
            t = Mathf.Clamp01(t);
            AnimationMixerPlayable mixer = _mixers[layer];
            mixer.SetInputWeight(0, 1f - t);
            mixer.SetInputWeight(1, t);
        }

        /// <summary>
        /// Clear the current first input for the provided layer and set it to the current second layer
        /// </summary>
        public void CompleteBlend(int layer)
        {
            AnimationMixerPlayable mixer = _mixers[layer];
            Playable oldPlayable = mixer.GetInput(0);
            Playable newPlayable = mixer.GetInput(1);

            if (!newPlayable.IsValid())
            {
                return;
            }

            mixer.DisconnectInput(0);
            mixer.DisconnectInput(1);

            DestroyPlayableRecursive(oldPlayable);

            mixer.ConnectInput(0, newPlayable, 0);
            mixer.SetInputWeight(0, 1f);
            mixer.SetInputWeight(1, 0f);
        }

        /// <summary>
        /// Clear nested mixers
        /// </summary>
        private void DestroyPlayableRecursive(Playable playable)
        {
            if (!playable.IsValid())
            {
                return;
            }

            int count = playable.GetInputCount();
            for (int i = 0; i < count; i++)
            {
                Playable input = playable.GetInput(i);
                DestroyPlayableRecursive(input);
            }

            playable.Destroy();
        }
    }
}