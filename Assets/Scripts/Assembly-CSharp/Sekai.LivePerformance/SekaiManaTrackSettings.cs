using UnityEngine;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "SekaiManaTrackSettings", menuName = "Sekai/LivePerformance/SekaiManaTrackSettings")]
	public class SekaiManaTrackSettings : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture _gridTexture;

		[global::UnityEngine.TooltipAttribute("グリッド(ドット)テクスチャのタイリング(繰り返し)回数。大きいメッシュのモニターほど値を上げるとドットの大きさを一定に保てる。(1,1)で従来どおり。")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _gridTiling = global::UnityEngine.Vector2.one;

		public global::UnityEngine.Texture GridTexture => _gridTexture;

		public global::UnityEngine.Vector2 GridTiling => _gridTiling;
	}
}
