using Aetherborn.Features.Animation;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem.XR;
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

namespace Aetherborn.Features.Animation
{
    /// <summary>
    /// Handles keyframe blending using playables to animate game objects
    /// </summary>
    public class PlayablesAnimationController
    {
        private PlayableGraph _graph;
        private AnimationPlayableOutput _output;
        private AnimationLayerMixerPlayable _layerMixer;

        private AnimationMixerPlayable[] _mixers;

        public PlayablesAnimationController(Animator animator, int maxLayers)
        {
            _graph = PlayableGraph.Create("Playables Animation Controller");
            _graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);

            _layerMixer = AnimationLayerMixerPlayable.Create(_graph, maxLayers);

            _output = AnimationPlayableOutput.Create(_graph, "Animation Output", animator);
            _output.SetSourcePlayable(_layerMixer);

            _mixers = new AnimationMixerPlayable[maxLayers];

            for (int i = 0; i < maxLayers; i++)
            {
                var mixer = AnimationMixerPlayable.Create(_graph, 2);
                _mixers[i] = mixer;

                _layerMixer.ConnectInput(i, mixer, 0);
                _layerMixer.SetInputWeight(i, 0);
            }

            // Default: layer 0 is base locomotion
            _layerMixer.SetInputWeight(0, 1f);

            _graph.Play();
        }

        public void Destroy()
        {
            if (_graph.IsValid())
                _graph.Destroy();
        }

        // -----------------------------
        // Layer configuration
        // -----------------------------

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

        // -----------------------------
        // Transitions
        // -----------------------------

        public void SetTransition(
            int layer,
            AnimationClip from,
            AnimationClip to,
            bool applyFootIK = true)
        {
            var mixer = _mixers[layer];

            // Destroy previous inputs (avoid leaks)
            DestroyInputPlayable(mixer, 0);
            DestroyInputPlayable(mixer, 1);

            mixer.DisconnectInput(0);
            mixer.DisconnectInput(1);

            if (from != null)
            {
                var fromPlayable = AnimationClipPlayable.Create(_graph, from);
                fromPlayable.SetApplyFootIK(applyFootIK);
                mixer.ConnectInput(0, fromPlayable, 0);
                mixer.SetInputWeight(0, 1);
            }

            if (to != null)
            {
                var toPlayable = AnimationClipPlayable.Create(_graph, to);
                toPlayable.SetApplyFootIK(applyFootIK);
                mixer.ConnectInput(1, toPlayable, 0);
                mixer.SetInputWeight(1, 0);
            }
        }

        public void SetTransitionWeight(int layer, float t)
        {
            t = Mathf.Clamp01(t);

            var mixer = _mixers[layer];

            mixer.SetInputWeight(0, 1f - t);
            mixer.SetInputWeight(1, t);
        }

        // -----------------------------
        // Utilities
        // -----------------------------

        private static void DestroyInputPlayable(AnimationMixerPlayable mixer, int index)
        {
            if (index >= mixer.GetInputCount())
                return;

            var playable = mixer.GetInput(index);
            if (playable.IsValid())
                playable.Destroy();
        }
    }
}