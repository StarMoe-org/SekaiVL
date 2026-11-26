using System;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class CharacterMeshOffClip : CharacterClip
	{
		[global::System.SerializableAttribute]
		public enum MeshOffState
		{
			AllHide,
			BodyHide,
			FaceHide,
			HairHide,
			None
		}

		[global::UnityEngine.SerializeField]
		private MeshOffState state;

		public MeshOffState State => state;
	}
}
