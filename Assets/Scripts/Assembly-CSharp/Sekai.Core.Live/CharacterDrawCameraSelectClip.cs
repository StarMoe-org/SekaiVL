using UnityEngine;

namespace Sekai.Core.Live
{
	public class CharacterDrawCameraSelectClip : CharacterClip
	{
		[global::UnityEngine.SerializeField]
		private DisplayCameraLayerKinds _displayCameraLayerKind = DisplayCameraLayerKinds.Both;

		public DisplayCameraLayerKinds DisplayCameraLayerKind => _displayCameraLayerKind;
	}
}
