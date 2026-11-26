using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Cinemachine.CinemachineDollyCart))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.4f, 0.7f, 0.2f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CinemachineDollyCartClip))]
	public class CinemachineDollyCartTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::Cinemachine.CinemachineDollyCart _cinemachineDollyCart;

		[global::UnityEngine.SerializeField]
		private string _dollyCartName;

		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		public global::Cinemachine.CinemachineDollyCart CinemachineDollyCart => _cinemachineDollyCart;

		public string DollyCartName => _dollyCartName;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Debug.Log("CinemachineDollyCartTrack: CreateTrackMixer");
			global::UnityEngine.Playables.Playable playable = base.CreateTrackMixer(graph, go, inputCount);
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.CinemachineDollyCartMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.CinemachineDollyCartMixerBehaviour>.Create(graph, inputCount);
			_playableDirector = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			if (_playableDirector == null)
			{
				global::UnityEngine.Debug.Log("CinemachineDollyCartTrack: _playableDirector == null");
			}
			else
			{
				global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
				if (enumerable != null)
				{
					CinemachineDollyCartMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
					behaviour.SetCinemachineDollyCartTrack(this);
					behaviour.SetClips(enumerable.ToArray());
					global::UnityEngine.Object genericBinding = _playableDirector.GetGenericBinding(this);
					if (genericBinding is not null)
					{
						_cinemachineDollyCart = genericBinding as global::Cinemachine.CinemachineDollyCart;
						if (genericBinding is global::Cinemachine.CinemachineDollyCart)
						{
							global::Cinemachine.CinemachineDollyCart cinemachineDollyCart = genericBinding as global::Cinemachine.CinemachineDollyCart;
						}
					}
					else
					{
						_cinemachineDollyCart = null;
					}
					if (_cinemachineDollyCart == null)
					{
						global::UnityEngine.Debug.Log("CinemachineDollyCartTrack: _cinemachineDollyCart == null");
					}
				}
				else
				{
					global::UnityEngine.Debug.Log("CinemachineDollyCartTrack: clips == null");
				}
			}
			return scriptPlayable;
		}

		public void SetDollyCartName(string dollyCartName)
		{
			_dollyCartName = dollyCartName;
		}

		public void SetDollyCart(global::Cinemachine.CinemachineDollyCart cinemachineDollyCart)
		{
			_cinemachineDollyCart = cinemachineDollyCart;
			if (!(_playableDirector == null))
			{
				_playableDirector.SetGenericBinding(this, _cinemachineDollyCart);
			}
		}
	}
}
