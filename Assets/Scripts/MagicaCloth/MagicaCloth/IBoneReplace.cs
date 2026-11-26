using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public interface IBoneReplace
	{
		global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> GetUsedBones();

		void ReplaceBone<T>(global::System.Collections.Generic.Dictionary<T, global::UnityEngine.Transform> boneReplaceDict) where T : class;
	}
}
