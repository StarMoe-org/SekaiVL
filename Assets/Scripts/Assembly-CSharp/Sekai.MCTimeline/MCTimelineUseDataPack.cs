using MessagePack;

namespace Sekai.MCTimeline
{
	public class MCTimelineUseDataPack
	{
		[global::MessagePack.KeyAttribute("gameCharacters")]
		public global::Sekai.MasterGameCharacter[] gameCharacters;

		[global::MessagePack.KeyAttribute("gameCharacterUnits")]
		public global::Sekai.MasterGameCharacterUnit[] gameCharacterUnits;

		[global::MessagePack.KeyAttribute("character3ds")]
		public global::Sekai.MasterCharacter3D[] character3ds;

		[global::MessagePack.KeyAttribute("costume3ds")]
		public global::Sekai.MasterCostume3D[] costume3ds;

		[global::MessagePack.KeyAttribute("costume3dModels")]
		public global::Sekai.MasterCostume3DModel[] costume3dModels;

		[global::MessagePack.KeyAttribute("timelineDetails")]
		public VirtualLiveMCTimelineDetail[] timelineDetails;

		[global::MessagePack.KeyAttribute("mcEffects")]
		public MCEffect[] mcEffects;

		[global::MessagePack.KeyAttribute("avatarMotions")]
		public global::Sekai.MasterAvatarMotion[] avatarMotions;

		[global::MessagePack.KeyAttribute("cheers")]
		public MCCheer[] cheers;

		[global::MessagePack.KeyAttribute("commonMetas")]
		public MCCommonMeta[] commonMetas;

		[global::MessagePack.KeyAttribute("systemMetas")]
		public MCSystemMeta[] systemMetas;

		[global::MessagePack.KeyAttribute("motions")]
		public MCMotion[] motions;
	}
}
