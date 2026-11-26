using System.Diagnostics;
using UnityEngine;

namespace MagicaCloth
{
	public static class Develop
	{
		[global::System.Diagnostics.ConditionalAttribute("MAGICACLOTH_DEBUG")]
		public static void Log(string str)
		{
			global::UnityEngine.Debug.Log(str);
		}
	}
}
