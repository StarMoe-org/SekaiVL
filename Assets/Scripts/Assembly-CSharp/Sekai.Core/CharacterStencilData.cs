using UnityEngine.Rendering;

namespace Sekai.Core
{
	public struct CharacterStencilData
	{
		public uint StencilRef;

		public uint ReadMask;

		public uint WriteMask;

		public global::UnityEngine.Rendering.CompareFunction Comp;

		public global::UnityEngine.Rendering.StencilOp Pass;

		public global::UnityEngine.Rendering.StencilOp Fail;

		public global::UnityEngine.Rendering.StencilOp ZFail;
	}
}
