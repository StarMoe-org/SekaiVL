using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterReflectionOffAllClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 0.2f)]
	public class CharacterReflectionOffAllTrack : CharacterTrackAsset<CharacterReflectionOffAllClip>
	{
		private bool needUpdateTrackName = true;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterReflectionOffAllBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterReflectionOffAllBehaviour>.Create(graph);
			global::UnityEngine.Object asset = clip.asset;
			CharacterReflectionOffAllClip characterReflectionOffAllClip = ((asset is null) ? null : (asset as CharacterReflectionOffAllClip));
			if (characterReflectionOffAllClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(characterReflectionOffAllClip, state);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterReflectionOffAllMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterReflectionOffAllMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(state);
			return scriptPlayable;
		}

		private void OnValidate()
		{
			needUpdateTrackName = true;
		}

		protected override void OnBeforeTrackSerialize()
		{
			base.OnBeforeTrackSerialize();
			if (needUpdateTrackName)
			{
				name = "ReflectionOff_All";
				needUpdateTrackName = false;
			}
		}
	}
}
