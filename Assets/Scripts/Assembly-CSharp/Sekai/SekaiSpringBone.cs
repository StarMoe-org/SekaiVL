using System;
using Beebyte.Obfuscator;
using UTJ;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class SekaiSpringBone : global::UTJ.SpringBone
	{
		[global::System.FlagsAttribute]
		public enum ColliderFlag
		{
			Hip = 1,
			Chest = 2,
			L_Arm = 4,
			R_Arm = 8,
			L_Elbow = 0x10,
			R_Elbow = 0x20
		}

		public ColliderFlag colliderFlag;
	}
}
