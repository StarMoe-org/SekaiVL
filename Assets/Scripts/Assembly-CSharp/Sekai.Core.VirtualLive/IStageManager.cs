using System.Collections.Generic;
using Sekai.Live;
using Sekai.LivePerformance;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public interface IStageManager
	{
		global::UnityEngine.Transform Root { get; }

		StageModelData CurrentStageModel { get; }

		global::Sekai.SekaiAmbientLight AmbientLight { get; }

		global::Sekai.SekaiGlobalSpotLight GlobalSpotLight { get; }

		global::Sekai.Core.SekaiFlareLight FlareLight { get; }

		global::Sekai.Core.SekaiGlobalCharacterShadowLight CharacterShadowLight { get; }

		global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.SekaiCharacterAmbientLight> CharacterAmbientLights { get; }

		global::Sekai.Core.MainCamera MainCamera { get; }

		global::Sekai.Core.SubCamera SubCamera { get; }

		global::UnityEngine.GameObject SubCameraRootObject { get; }

		void UpdateGlobalIntensity(float intensity, float duration = 0f);

		StageObject SpawnStage(StageModelData stageModelData, LivePerformanceManager livePerformanceManager, global::Sekai.LivePerformance.VirtualLiveAddonSettings addonSettings, bool useMcExtension);

		void RenewStage(StageModelData stageModelData);

		void SampleAnimations(global::System.Collections.Generic.IEnumerable<StageAnimationSample> samples);

		global::Sekai.Core.CharacterModel SpawnCharacter(int i, int character3dId);

		void UnspawnCharacter(int i);

		void UnspawnCharacters();

		global::UnityEngine.GameObject SpawnStageObject(string stageObjectKey);

		void UnspawnStageObjects();

		void Reset();

		void UpdateGlobalSpotLight(global::UnityEngine.Color outerColor, global::UnityEngine.Vector3 position, float radiusNear, float radiusFar, float duration = 0f, float offset = 0f);

		void UpdateFog(global::UnityEngine.Color color, float near, float far, float duration = 0f);

		void UpdateStageAmbientLight(global::UnityEngine.Color color, float intensity, float duration, float startTime = 0f);

		void UpdateStageGrowLight(float intensity, float duration, float startTime = 0f);

		void UpdateCharacterAmbientLight(global::UnityEngine.Color color, float intensity, int characterIndex, float duration, float startTime = 0f);

		void UpdateCharacterRimLight(global::UnityEngine.Color color, int characterIndex, float duration, float startTime = 0f);

		void SpawnStageEffect(string bundleName, float duration, float offset);

		void SpawnCharacterEffect(string bundleName, int characterIndex, float duration, float offset);

		void SpawnEffect(string bundleName, global::UnityEngine.Vector3 position, float offset);

		void UnspawnEffects();

		void SetAnimationLayer(StageAnimationTarget target, string[] bundleNames);

		void PlayAnimation(StageAnimationTarget target, IRhythmEvent rhythmEvent);

		StageAnimationTarget GetStageDecorationAnimationTarget(int index);

		void UpdateRhythm(global::Sekai.Live.MusicScoreInfo info);
	}
}
