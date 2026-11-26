using UnityEngine;

namespace Sekai.Core
{
	public class HoldPosition : global::UnityEngine.MonoBehaviour
	{
		private CharacterModel characterModel;

		public void Setup(CharacterModel characterModel)
		{
			this.characterModel = characterModel;
		}

		private void LateUpdate()
		{
			if (characterModel != null)
			{
				global::UnityEngine.Vector3 localPosition = transform.localPosition;
				global::UnityEngine.Vector3 localPosition2 = characterModel.PositionNote.localPosition;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					x = -localPosition2.x,
					y = localPosition.y,
					z = -localPosition2.z
				};
			}
		}
	}
}
