using System.Collections.Generic;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class CharacterConstraintMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private CharacterConstraintTrack _characterConstraintTrack;

		private global::UnityEngine.Timeline.TimelineClip[] _clips;

		private global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource> _constraintSources = new global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource>();

		public void SetCharacterConstraintTrack(CharacterConstraintTrack characterConstraintTrack)
		{
			_characterConstraintTrack = characterConstraintTrack;
		}

		public void SetClips(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			_clips = clips;
		}

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStart(playable);
			InActivePlayerParentConstraint();
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (_characterConstraintTrack == null)
			{
				return;
			}
			global::UnityEngine.Transform characterTransform = _characterConstraintTrack.CharacterTransform;
			if (characterTransform == null)
			{
				bool flag = _characterConstraintTrack.UpdateCharacterBinding();
			}
			if (characterTransform == null)
			{
				return;
			}
			if (_clips != null)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource> constraintSources = _constraintSources;
				int count = constraintSources.Count;
				constraintSources.Clear();
				if (playable.GetInputCount() >= 1)
				{
					int num = 0;
					long num2 = 0L;
					float num3 = 0f;
					while (true)
					{
						float inputWeight = playable.GetInputWeight(num);
						global::UnityEngine.Object asset = _clips[(nint)num2].asset;
						CharacterConstraintClip characterConstraintClip = ((asset is null || !(asset is CharacterConstraintClip)) ? null : (asset as CharacterConstraintClip));
						if (characterConstraintClip == null)
						{
							break;
						}
						global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource> constraintSources2 = _constraintSources;
						global::UnityEngine.Transform constraintTargetTransform = characterConstraintClip.ConstraintTargetTransform;
						constraintSources2.Add(new global::UnityEngine.Animations.ConstraintSource
						{
							sourceTransform = constraintTargetTransform,
							weight = inputWeight
						});
						if (num + 1 < playable.GetInputCount())
						{
							num++;
							num2++;
							num3 += inputWeight;
							continue;
						}
						if (!(num3 + inputWeight > 0f))
						{
							InActivePlayerParentConstraint();
						}
						else
						{
							global::Sekai.Utility.ConstraintUtility.AddParentConstraint(characterTransform, _constraintSources, num3 + inputWeight).locked = true;
						}
						return;
					}
					global::UnityEngine.Debug.LogError("[CharacterConstraintMixerBehaviour]: characterConstraintClip == null");
				}
				else
				{
					InActivePlayerParentConstraint();
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError("[CharacterConstraintMixerBehaviour]: clips == null");
			}
		}

		private void InActivePlayerParentConstraint()
		{
			global::UnityEngine.Transform transform = _characterConstraintTrack?.CharacterTransform;
			if (!(transform == null))
			{
				global::Sekai.Utility.ConstraintUtility.RemoveParentConstraint(transform);
				transform.localPosition = global::UnityEngine.Vector3.zero;
				transform.localRotation = global::UnityEngine.Quaternion.identity;
			}
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableDestroy(playable);
			InActivePlayerParentConstraint();
		}
	}
}
