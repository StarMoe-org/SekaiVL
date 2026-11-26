namespace Sekai.Core.VirtualLive
{
	public interface IVLCharacterResource
	{
		int CharacterCount { get; }

		global::Sekai.Core.CharacterModel GetCharacter(int character3dId);

		global::Sekai.Core.CharacterModel GetCharacterAtIndex(int index);
	}
}
