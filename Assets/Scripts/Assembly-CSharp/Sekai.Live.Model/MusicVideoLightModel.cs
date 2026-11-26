using Sekai.Core;
using Sekai.Core.Rendering;

namespace Sekai.Live.Model
{
	public class MusicVideoLightModel
	{
		public readonly global::Sekai.Core.SekaiGlobalSettings GlobalSettings;

		public readonly global::Sekai.SekaiAmbientLight AmbientLight;

		public readonly global::Sekai.SekaiDirectionalLight DirectionalLight;

		public readonly global::Sekai.SekaiGlobalSpotLight GlobalSpotLight;

		public readonly global::Sekai.Core.SekaiCharacterRimLight[] CharacterRimLights;

		public readonly global::Sekai.Core.SekaiCharacterAmbientLight[] CharacterAmbientLights;

		public readonly global::Sekai.Core.SekaiGlobalCharacterShadowLight ShadowLight;

		public readonly global::Sekai.Core.SekaiFlareLight FlareLight;

		public readonly global::Sekai.Core.Rendering.RenderStagePointLight[] PointLights;

		public MusicVideoLightModel(global::Sekai.Core.SekaiGlobalSettings globalSettings = null, global::Sekai.SekaiAmbientLight ambientLight = null, global::Sekai.SekaiDirectionalLight directionalLight = null, global::Sekai.SekaiGlobalSpotLight globalSpotLight = null, global::Sekai.Core.SekaiCharacterRimLight[] characterRimLights = null, global::Sekai.Core.SekaiCharacterAmbientLight[] characterAmbientLights = null, global::Sekai.Core.SekaiGlobalCharacterShadowLight shadowLights = null, global::Sekai.Core.SekaiFlareLight flareLight = null, global::Sekai.Core.Rendering.RenderStagePointLight[] pointLights = null)
		{
			GlobalSettings = globalSettings;
			AmbientLight = ambientLight;
			DirectionalLight = directionalLight;
			GlobalSpotLight = globalSpotLight;
			CharacterRimLights = characterRimLights;
			CharacterAmbientLights = characterAmbientLights;
			ShadowLight = shadowLights;
			FlareLight = flareLight;
			PointLights = pointLights;
		}
	}
}
