using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Sekai.LivePerformance;
using Sekai.Rendering.Setup3DUtility;

namespace Sekai.Live.Model
{
	public class MusicVideoModel
	{
		public class MainModels
		{
			public MusicVideoTimelineModel TimelineModel { get; private set; }

			public MusicVideoLightModel LightModel { get; private set; }

			public MusicVideoStageModel StageModel { get; private set; }

			public MusicVideoCharacterModel CharacterModel { get; private set; }

			public MusicVideoCameraModel CameraModel { get; private set; }

			public MusicVideoPenlightModel PenlightModel { get; private set; }

			public MainModels()
			{
				TimelineModel = Instance.MainTimelineModel;
				LightModel = Instance.MainLightModel;
				StageModel = Instance.MainStageModel;
				CharacterModel = Instance.MainCharacterModel;
				CameraModel = Instance.MainCameraModel;
				PenlightModel = Instance.MainPenlightModel;
			}
		}

		public class CutInModels
		{
			public MusicVideoTimelineModel TimelineModel { get; private set; }

			public MusicVideoLightModel LightModel { get; private set; }

			public MusicVideoStageModel StageModel { get; private set; }

			public MusicVideoCharacterModel CharacterModel { get; private set; }

			public MusicVideoCameraModel CameraModel { get; private set; }

			public MusicVideoPenlightModel PenlightModel { get; private set; }

			public CutInModels(int cutInOrder)
			{
				TimelineModel = Instance.CutInTimelineModles[cutInOrder];
				LightModel = Instance.CutInLightModels[cutInOrder];
				StageModel = Instance.CutInStageModels[cutInOrder];
				CharacterModel = Instance.CutInCharacterModels[cutInOrder];
				CameraModel = Instance.CutInCameraModels[cutInOrder];
				PenlightModel = Instance.CutInPenlightModels[cutInOrder];
			}
		}

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.LivePerformance.VirtualLiveAddonSettings> vlAddonSettings = new global::System.Collections.Generic.Dictionary<int, global::Sekai.LivePerformance.VirtualLiveAddonSettings>();

		public global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType current3DType { get; private set; }

		public static MusicVideoModel Instance { get; private set; }

		public MusicVideoTimelineModel MainTimelineModel { get; private set; }

		public MusicVideoLightModel MainLightModel { get; private set; }

		public MusicVideoStageModel MainStageModel { get; private set; }

		public MusicVideoCharacterModel MainCharacterModel { get; private set; }

		public MusicVideoCameraModel MainCameraModel { get; private set; }

		public MusicVideoPenlightModel MainPenlightModel { get; private set; }

		public MusicVideoTimelineModel[] CutInTimelineModles { get; private set; }

		public MusicVideoLightModel[] CutInLightModels { get; private set; }

		public MusicVideoStageModel[] CutInStageModels { get; private set; }

		public MusicVideoCharacterModel[] CutInCharacterModels { get; private set; }

		public MusicVideoCameraModel[] CutInCameraModels { get; private set; }

		public MusicVideoPenlightModel[] CutInPenlightModels { get; private set; }

		public static bool IsExistInstance => Instance != null;

		public MusicVideoModel(int cutInCount)
		{
			CutInTimelineModles = new MusicVideoTimelineModel[cutInCount];
			CutInCameraModels = new MusicVideoCameraModel[cutInCount];
			CutInLightModels = new MusicVideoLightModel[cutInCount];
			CutInStageModels = new MusicVideoStageModel[cutInCount];
			CutInCharacterModels = new MusicVideoCharacterModel[cutInCount];
			CutInPenlightModels = new MusicVideoPenlightModel[cutInCount];
		}

		public void RegisterMainTimelineModel(MusicVideoTimelineModel timelineModel)
		{
			MainTimelineModel = timelineModel;
		}

		public void RegisterMainCameraModel(MusicVideoCameraModel cameraModel)
		{
			MainCameraModel = cameraModel;
		}

		public void RegisterMainLightModel(MusicVideoLightModel lightModel)
		{
			MainLightModel = lightModel;
		}

		public void RegisterMainStageModel(MusicVideoStageModel stageModel)
		{
			MainStageModel = stageModel;
		}

		public void RegisterMainCharacterModel(MusicVideoCharacterModel characterModel)
		{
			MainCharacterModel = characterModel;
		}

		public void RegisterMainPenlightModel(MusicVideoPenlightModel penlightModel)
		{
			MainPenlightModel = penlightModel;
		}

		public void RegisterCutInTimelineModel(MusicVideoTimelineModel timelineModel, int cutInIndex)
		{
			MusicVideoTimelineModel[] array = CutInTimelineModles;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (timelineModel != null)
			{
				if (((!array.GetType().GetElementType().IsInstanceOfType(timelineModel)) ? null : timelineModel) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[cutInIndex] = timelineModel;
			}
			else
			{
				array[cutInIndex] = timelineModel;
			}
		}

		public void RegisterCutInCameraModel(MusicVideoCameraModel cameraModel, int cutInIndex)
		{
			MusicVideoCameraModel[] array = CutInCameraModels;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (cameraModel != null)
			{
				if (((!array.GetType().GetElementType().IsInstanceOfType(cameraModel)) ? null : cameraModel) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[cutInIndex] = cameraModel;
			}
			else
			{
				array[cutInIndex] = cameraModel;
			}
		}

		public void RegisterCutInLightModel(MusicVideoLightModel lightModel, int cutInIndex)
		{
			MusicVideoLightModel[] array = CutInLightModels;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (lightModel != null)
			{
				if (((!array.GetType().GetElementType().IsInstanceOfType(lightModel)) ? null : lightModel) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[cutInIndex] = lightModel;
			}
			else
			{
				array[cutInIndex] = lightModel;
			}
		}

		public void RegisterCutInStageModel(MusicVideoStageModel stageModel, int cutInIndex)
		{
			MusicVideoStageModel[] array = CutInStageModels;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (stageModel != null)
			{
				if (((!array.GetType().GetElementType().IsInstanceOfType(stageModel)) ? null : stageModel) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[cutInIndex] = stageModel;
			}
			else
			{
				array[cutInIndex] = stageModel;
			}
		}

		public void RegisterCutInCharacterModel(MusicVideoCharacterModel characterModel, int cutInIndex)
		{
			MusicVideoCharacterModel[] array = CutInCharacterModels;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (characterModel != null)
			{
				if (((!array.GetType().GetElementType().IsInstanceOfType(characterModel)) ? null : characterModel) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[cutInIndex] = characterModel;
			}
			else
			{
				array[cutInIndex] = characterModel;
			}
		}

		public void RegisterCutInPenlightModel(MusicVideoPenlightModel penglihtModel, int cutInIndex)
		{
			MusicVideoPenlightModel[] array = CutInPenlightModels;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (penglihtModel != null)
			{
				if (((!array.GetType().GetElementType().IsInstanceOfType(penglihtModel)) ? null : penglihtModel) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[cutInIndex] = penglihtModel;
			}
			else
			{
				array[cutInIndex] = penglihtModel;
			}
		}

		public void RegisterSetup3DType(global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType type)
		{
			current3DType = type;
		}

		public void RegisterVLAddonSettings(int musicId, global::Sekai.LivePerformance.VirtualLiveAddonSettings settings)
		{
			vlAddonSettings[musicId] = settings;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.LivePerformance.VirtualLiveAddonSettings GetVLAddonSettings(int musicId)
		{
			bool flag = vlAddonSettings.TryGetValue(musicId, out var value);
			return value;
		}

		public static void CreateInstance(int cutInCount)
		{
			Instance = new MusicVideoModel(cutInCount);
		}

		internal static void Destroyed(MusicVideoModel instance)
		{
			if (Instance == instance)
			{
				Instance.OnFinalize();
			}
		}

		private void OnFinalize()
		{
			Instance = null;
		}

		public void OnDestroy()
		{
			Destroyed(this);
		}
	}
}
