using System;
using Sekai.Core.VirtualLive;
using UnityEngine;

namespace Sekai.MCTimeline
{
	[global::System.SerializableAttribute]
	public class StageObjectData
	{
		public string Name;

		public string ObjectKey;

		public global::UnityEngine.Vector3 Position;

		public float Rotation;

		public int CharacterId;

		public StageObjectData(global::Sekai.Core.VirtualLive.StageObjectSpawnEvent spawnEvent, int characterId)
		{
			ObjectKey = spawnEvent.ObjectKey;
			Position = spawnEvent.Position;
			float rotation = spawnEvent.Rotation;
			CharacterId = characterId;
			Rotation = rotation;
		}
	}
}
