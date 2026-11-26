using UnityEngine;

namespace Sekai.Live.Model
{
	public class MusicVideoStageModel
	{
		private readonly global::UnityEngine.GameObject stageObj;

		private readonly global::UnityEngine.GameObject[] stageDecorationObjs;

		private readonly global::UnityEngine.GameObject stageExtensionObj;

		public global::UnityEngine.GameObject StageObj => stageObj;

		public global::UnityEngine.GameObject[] StageDecorationObjs => stageDecorationObjs;

		public global::UnityEngine.GameObject StageExtensionObj => stageExtensionObj;

		public MusicVideoStageModel(global::UnityEngine.GameObject stageObj, global::UnityEngine.GameObject[] stageDecorationObjs, global::UnityEngine.GameObject StageExtensionObj)
		{
			this.stageObj = stageObj;
			this.stageDecorationObjs = stageDecorationObjs;
			stageExtensionObj = StageExtensionObj;
		}
	}
}
