using UnityEngine;

namespace Sekai.Core
{
	public class MeshFlareParaTexData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private int id;

		[global::UnityEngine.HeaderAttribute("MeshFlarePara機能で用いるテクスチャ.")]
		[global::UnityEngine.HeaderAttribute("注:配列数は3で固定にしてください.")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture2D[] _texture2Ds = new global::UnityEngine.Texture2D[3];

		public global::UnityEngine.Texture2D[] Texture2Ds => _texture2Ds;
	}
}
