using System.Collections.Generic;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class StageObjectClip : MCTimelineBaseClip
	{
		[global::UnityEngine.SerializeField]
		public global::System.Collections.Generic.List<global::Sekai.MCTimeline.StageObjectData> StageObjectDataList;

		[global::UnityEngine.HideInInspector]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter> GameCharacters;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.IStageManager Stage;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.StageObjectBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.StageObjectBehaviour>.Create(graph);
			StageObjectBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.StageObjectDataList = StageObjectDataList;
			behaviour.GameCharacters = GameCharacters;
			behaviour.Stage = Stage;
			return scriptPlayable;
		}
	}
}
