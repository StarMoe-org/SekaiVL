namespace Sekai.Core.Live
{
	public interface IMusicVideo3DPlayer
	{
		void SetNodeActive(bool active);

		void UpdateCharacterState(global::Sekai.Core.CharacterModel.ModelState state);

		void OnOffScreenSimulateUpdate(bool offscreenSimulate);
	}
}
