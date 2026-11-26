using MessagePack;

namespace Sekai.MCTimeline
{
	public class MCTimelineMasterData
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
	}
}
