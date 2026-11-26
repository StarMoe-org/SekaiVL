using UnityEngine;

namespace Sekai.Live.Model
{
	public class MusicVideoPenlightModel
	{
		public global::UnityEngine.GameObject penlightObj;

		public global::UnityEngine.GameObject PenlightObj => penlightObj;

		public MusicVideoPenlightModel(global::UnityEngine.GameObject penlightObj)
		{
			this.penlightObj = penlightObj;
		}
	}
}
