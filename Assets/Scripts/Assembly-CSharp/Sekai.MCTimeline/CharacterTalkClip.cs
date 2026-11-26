using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace Sekai.MCTimeline
{
	public class CharacterTalkClip : MCTimelineBaseClip
	{
		[global::UnityEngine.SerializeField]
		public string CueName;

		[global::UnityEngine.TextAreaAttribute(3, 30)]
		[global::UnityEngine.SerializeField]
		public string Serif;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.PerformerModel Character;

		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.GameObject TextObj;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterTalkBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterTalkBehaviour>.Create(graph);
			CharacterTalkBehaviour behaviour = scriptPlayable.GetBehaviour();
			if (TextObj != null)
			{
				behaviour.SerifText = TextObj.GetComponent<global::UnityEngine.UI.Text>();
			}
			behaviour.Character = Character;
			behaviour.Serif = Serif;
			behaviour.CueName = CueName;
			behaviour.Offset = Offset;
			behaviour.Director = owner.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return scriptPlayable;
		}
	}
}
