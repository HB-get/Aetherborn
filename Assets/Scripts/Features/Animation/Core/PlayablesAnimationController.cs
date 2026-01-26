using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Aetherborn.Features.Animation
{
    /// <summary>
    /// Handles keyframe blending using playables to animate game objects
    /// </summary>
    public class PlayablesAnimationController
    {
        PlayableGraph _graph;
        PlayableOutput _playableOutput;
        AnimationLayerMixerPlayable _layerMixer;
        AvatarMask _mask;
        AnimationMixerPlayable[] _mixers;

        /// <summary>
        /// Initialise playables graph and output
        /// Created with a fixed number of channels
        /// </summary>
        public PlayablesAnimationController(Animator animator, int maxChannels)
        {
            _graph = PlayableGraph.Create("Player Animations");
            _graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            _layerMixer = AnimationLayerMixerPlayable.Create(_graph, maxChannels);
            
            _playableOutput = AnimationPlayableOutput.Create(_graph, "Animation Output", animator);
            _playableOutput.SetSourcePlayable(_layerMixer, 0);
            
            _mixers = new AnimationMixerPlayable[maxChannels];
            _graph.Play();
        }

        /// <summary>
        /// Destroys playables graph with object
        /// </summary>
        public void Destroy()
        {
            _graph.Destroy();
        }

        /// <summary>
        /// Creates a new playables mixer as an input to the layer mixer using the specified layer, clips, and mask
        /// </summary>
        public void SetTransition(int layer, AnimationClip from, AnimationClip to, AvatarMask mask = null)
        {
            _mixers[layer] = AnimationMixerPlayable.Create(_graph, 2);
            var fromPlayable = AnimationClipPlayable.Create(_graph, from);
            fromPlayable.SetApplyFootIK(false);
            var toPlayable = AnimationClipPlayable.Create(_graph, to);
            toPlayable.SetApplyFootIK(false);
    
            _mixers[layer].ConnectInput(0, fromPlayable, 0, 1);
            _mixers[layer].ConnectInput(1, toPlayable, 0, 0);
            
            _layerMixer.DisconnectInput(layer);
            _layerMixer.ConnectInput(layer, _mixers[layer], 0, 1);
            
            // Fixes a boog with rigging resetting when you disconnect/reconnect
            _playableOutput.SetSourcePlayable(_playableOutput.GetSourcePlayable());

            if (mask)
            {
                _layerMixer.SetLayerMaskFromAvatarMask((uint)layer, mask);
            }
        }

        /// <summary>
        /// Updates the blending weights for the mixer on the given layer
        /// </summary>
        public void UpdateWeight(int layer, float weight)
        {
            if (_layerMixer.GetInput(layer).IsValid())
            {
                _layerMixer.GetInput(layer).SetInputWeight(0, 1 - weight);
                _layerMixer.GetInput(layer).SetInputWeight(1, weight);
            }
            _graph.Evaluate();
        }
    }
}