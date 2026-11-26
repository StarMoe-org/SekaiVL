using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Core.Live
{
	public class EyeFlipbookClip : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture2D _eyeFlipbookTex;

		[global::UnityEngine.MinAttribute(1f)]
		[global::UnityEngine.SerializeField]
		private int _columns = 4;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.MinAttribute(1f)]
		private int _rows = 4;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.MinAttribute(0f)]
		private float _fps = 60f;

		[global::UnityEngine.SerializeField]
		private float _offsetX;

		[global::UnityEngine.SerializeField]
		private float _offsetY;

		public global::UnityEngine.Texture2D EyeFlipbookTex => _eyeFlipbookTex;

		public int Columns => _columns;

		public int Rows => _rows;

		public float Fps => _fps;

		public float OffsetX => _offsetX;

		public float OffsetY => _offsetY;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.EyeFlipbookBehaviour>.Create(graph);
		}
	}
}
