using System.Collections.Generic;
using System.Linq;
using Sekai.Core.VirtualLive;

namespace Sekai
{
	public class MCData : BaseVirtualLiveData
	{
		public global::Sekai.Core.VirtualLive.MasterOfCeremonyData MasterOfCeremonyData { get; private set; }

		public MCData(MasterVirtualLiveSetlist setlist)
		{
			Setlist = setlist;
		}

		public override void Setup()
		{
			StageModelData = new global::Sekai.Core.VirtualLive.StageModelData(Setlist);
			MasterOfCeremonyData = AssetBundleUtility.LoadAsset<global::Sekai.Core.VirtualLive.MasterOfCeremonyData>(AssetBundleNames.GetVirtualLivePerformerScenarioBundleName(Setlist.assetbundleName), Setlist.assetbundleName, disposeAssetBundle: true);
			if (MasterOfCeremonyData == null)
			{
				LogError("MCDataが存在しない(name=" + Setlist.assetbundleName + ")");
				return;
			}
			Character3dIds = new global::System.Collections.Generic.HashSet<int>(from x in MasterOfCeremonyData.GetEventArray()
				where x.Character3dId != -1
				select x.Character3dId).ToArray();
			MusicVocals = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal>();
		}

		public override global::System.Collections.Generic.List<string> GetDownloadAssetBundleNameList()
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			if (!(MasterOfCeremonyData == null))
			{
				bool flag = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerSeBundleName("mc_common"));
				string id = MasterOfCeremonyData.Id;
				bool flag2 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerVoiceBundleName((id != null) ? id : ""));
				global::Sekai.Core.VirtualLive.BaseEvent[] eventArray = MasterOfCeremonyData.GetEventArray();
				foreach (global::Sekai.Core.VirtualLive.BGMEvent item in eventArray.OfType<global::Sekai.Core.VirtualLive.BGMEvent>())
				{
					bool flag3 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerBGMBundleName(item.BGMKey));
				}
				foreach (global::Sekai.Core.VirtualLive.BaseEvent item2 in from x in eventArray.OfType<global::Sekai.Core.VirtualLive.BaseEvent>()
					where !string.IsNullOrEmpty(x.MotionKey)
					select x)
				{
					bool flag4 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerMotionBundleName(item2.MotionKey));
				}
				foreach (global::Sekai.Core.VirtualLive.CharacterMoveEvent item3 in from x in eventArray.OfType<global::Sekai.Core.VirtualLive.CharacterMoveEvent>()
					where !string.IsNullOrEmpty(x.MoveKey)
					select x)
				{
					bool flag5 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerMotionBundleName(item3.MoveKey));
				}
				foreach (global::Sekai.Core.VirtualLive.CharacterRotateEvent item4 in from x in eventArray.OfType<global::Sekai.Core.VirtualLive.CharacterRotateEvent>()
					where !string.IsNullOrEmpty(x.RotationKey)
					select x)
				{
					bool flag6 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerMotionBundleName(item4.RotationKey));
				}
				foreach (global::Sekai.Core.VirtualLive.BaseEvent item5 in from x in eventArray.OfType<global::Sekai.Core.VirtualLive.BaseEvent>()
					where !string.IsNullOrEmpty(x.FaicialKey)
					select x)
				{
					bool flag7 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerFacialBundleName(item5.FaicialKey));
				}
				foreach (global::Sekai.Core.VirtualLive.StageObjectSpawnEvent item6 in from x in eventArray.OfType<global::Sekai.Core.VirtualLive.StageObjectSpawnEvent>()
					where !string.IsNullOrEmpty(x.ObjectKey)
					select x)
				{
					bool flag8 = hashSet.Add(AssetBundleNames.GetStageObjectBundleName(item6.ObjectKey));
				}
				foreach (string item7 in from x in eventArray.OfType<global::Sekai.Core.VirtualLive.IMCEffect>()
					where !string.IsNullOrEmpty(x.EffectKey)
					select x.EffectKey)
				{
					bool flag9 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerEffectBundleName(item7));
				}
				bool flag10 = hashSet.Add(global::Sekai.Core.VirtualLive.VirtualLiveConfig.UNIQUE_CONTROL_FACE_DATA_BUNDLE_NAME);
			}
			return hashSet.ToList();
		}
	}
}
