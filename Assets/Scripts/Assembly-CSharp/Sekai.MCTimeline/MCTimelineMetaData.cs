using MessagePack;

namespace Sekai.MCTimeline
{
	public class MCTimelineMetaData
	{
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
