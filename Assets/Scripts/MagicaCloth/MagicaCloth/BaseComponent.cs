using UnityEngine;

namespace MagicaCloth
{
	public abstract class BaseComponent : global::UnityEngine.MonoBehaviour
	{
		public abstract ComponentType GetComponentType();
	}
}
