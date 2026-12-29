using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public interface IVLResourceManager : IVLCharacterResource
	{
		VirtualLiveStageSettings GetStageSettings(int stageId);
		void LoadStateCharacter(int[] character3dIds, bool isMcState, int musicId = 0);
		void UnloadCharacter();
		global::Sekai.Core.MusicItemModel GetMusicItemModel(int musicItemId);
		EffectController GetEffect(string bundleName);
		GameObject GetStage(StageModelData stageModelData);
		GameObject GetStageObject(string assetName);
		bool TryGetMcExtension(int stageId, out GameObject extension);
		GameObject[] GetStageDecorations(int musicId);
		GameObject GetExtentionModel(int stageId);
		void RecycleStage(GameObject stage);
		void RenewStage(StageModelData stageModelData);
		void RecycleObject(GameObject obj);
		void RecycleObjects(GameObject[] objects);
	}
}
