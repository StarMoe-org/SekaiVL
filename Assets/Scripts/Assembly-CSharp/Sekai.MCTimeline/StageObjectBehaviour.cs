using System.Collections.Generic;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class StageObjectBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::System.Collections.Generic.List<global::Sekai.MCTimeline.StageObjectData> StageObjectDataList { get; set; }

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter> GameCharacters { get; set; }

		public global::Sekai.Core.VirtualLive.IStageManager Stage { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			foreach (StageObjectData item in StageObjectDataList)
			{
				SpawnStageObject(item, GameCharacters[item.CharacterId]);
			}
		}

		private void SpawnStageObject(StageObjectData spawnData, global::Sekai.MasterGameCharacter masterGameCharacter)
		{
			global::UnityEngine.GameObject gameObject = Stage.SpawnStageObject(spawnData.ObjectKey);
			gameObject.transform.localPosition = spawnData.Position;
			global::UnityEngine.Transform transform = gameObject.transform;
			float rotation = spawnData.Rotation;
			float y = global::UnityEngine.Vector3.up.y;
			float z = global::UnityEngine.Vector3.up.z;
			float x = global::UnityEngine.Vector3.up.x;
			transform.localEulerAngles = new global::UnityEngine.Vector3
			{
				x = rotation * x,
				y = rotation * y,
				z = rotation * z
			};
			global::UnityEngine.Transform transform2 = gameObject.transform;
			float num = ((masterGameCharacter != null) ? (masterGameCharacter.height * 0.01f) : 1f);
			float y2 = global::UnityEngine.Vector3.one.y;
			float z2 = global::UnityEngine.Vector3.one.z;
			float x2 = global::UnityEngine.Vector3.one.x;
			transform2.localScale = new global::UnityEngine.Vector3
			{
				x = x2 * num,
				y = y2 * num,
				z = z2 * num
			};
		}
	}
}
