using UnityEngine.Rendering;

namespace Sekai.Core
{
	public static class CharacterStencilDataFactory
	{
		public static CharacterMaterialData Create(CharacterMaterialType type, int formationId)
		{
			uint renderQueue;
			uint stencilRef2;
			uint readMask;
			int writeMask;
			global::UnityEngine.Rendering.CompareFunction comp2;
			global::UnityEngine.Rendering.StencilOp pass2;
			int stencilRef;
			int num2;
			global::UnityEngine.Rendering.CompareFunction comp;
			global::UnityEngine.Rendering.StencilOp pass;
			if ((uint)type <= 8u)
			{
				switch (type)
				{
				default:
					renderQueue = 2000u;
					stencilRef2 = 0u;
					readMask = 255u;
					writeMask = 255;
					comp2 = global::UnityEngine.Rendering.CompareFunction.Always;
					pass2 = global::UnityEngine.Rendering.StencilOp.Replace;
					stencilRef = 0;
					num2 = 255;
					comp = global::UnityEngine.Rendering.CompareFunction.Disabled;
					pass = global::UnityEngine.Rendering.StencilOp.Keep;
					break;
				case CharacterMaterialType.Face:
					renderQueue = 2000u;
					stencilRef2 = 0u;
					readMask = 255u;
					writeMask = 255;
					comp2 = global::UnityEngine.Rendering.CompareFunction.Always;
					pass2 = global::UnityEngine.Rendering.StencilOp.Replace;
					stencilRef = 0;
					num2 = 255;
					comp = global::UnityEngine.Rendering.CompareFunction.Disabled;
					pass = global::UnityEngine.Rendering.StencilOp.Keep;
					break;
				case CharacterMaterialType.Eyebrow:
					renderQueue = 2001u;
					goto IL_0343;
				case CharacterMaterialType.Eyelash:
					renderQueue = 2001u;
					goto IL_0343;
				case CharacterMaterialType.EyeHighlight:
					renderQueue = 2000u;
					stencilRef2 = 0u;
					readMask = 255u;
					writeMask = 255;
					comp2 = global::UnityEngine.Rendering.CompareFunction.Always;
					pass2 = global::UnityEngine.Rendering.StencilOp.Replace;
					stencilRef = 0;
					num2 = 255;
					comp = global::UnityEngine.Rendering.CompareFunction.Disabled;
					pass = global::UnityEngine.Rendering.StencilOp.Keep;
					break;
				case CharacterMaterialType.Body:
					renderQueue = 2000u;
					stencilRef2 = 0u;
					readMask = 255u;
					writeMask = 255;
					comp2 = global::UnityEngine.Rendering.CompareFunction.Always;
					pass2 = global::UnityEngine.Rendering.StencilOp.Replace;
					stencilRef = 0;
					num2 = 255;
					comp = global::UnityEngine.Rendering.CompareFunction.Disabled;
					pass = global::UnityEngine.Rendering.StencilOp.Keep;
					break;
				case CharacterMaterialType.Acc:
					renderQueue = 2000u;
					stencilRef2 = 0u;
					readMask = 255u;
					writeMask = 255;
					comp2 = global::UnityEngine.Rendering.CompareFunction.Always;
					pass2 = global::UnityEngine.Rendering.StencilOp.Replace;
					stencilRef = 0;
					num2 = 255;
					comp = global::UnityEngine.Rendering.CompareFunction.Disabled;
					pass = global::UnityEngine.Rendering.StencilOp.Keep;
					break;
				case CharacterMaterialType.Other:
					renderQueue = 2000u;
					stencilRef2 = 0u;
					readMask = 255u;
					writeMask = 255;
					comp2 = global::UnityEngine.Rendering.CompareFunction.Always;
					pass2 = global::UnityEngine.Rendering.StencilOp.Replace;
					stencilRef = 0;
					num2 = 255;
					comp = global::UnityEngine.Rendering.CompareFunction.Disabled;
					pass = global::UnityEngine.Rendering.StencilOp.Keep;
					break;
				case CharacterMaterialType.Hair:
				{
					byte num = (byte)(~(byte)((1 << formationId) & 0xFF));
					pass = global::UnityEngine.Rendering.StencilOp.Keep;
					comp = global::UnityEngine.Rendering.CompareFunction.Disabled;
					num2 = 255;
					stencilRef = 0;
					pass2 = global::UnityEngine.Rendering.StencilOp.Replace;
					comp2 = global::UnityEngine.Rendering.CompareFunction.Always;
					writeMask = num;
					readMask = 255u;
					stencilRef2 = 0u;
					renderQueue = 2451u;
					break;
				}
				case CharacterMaterialType.Eye:
					{
						renderQueue = 2002u;
						goto IL_0343;
					}
					IL_0343:
					stencilRef2 = 255u;
					readMask = 255u;
					writeMask = 1 << formationId;
					comp2 = global::UnityEngine.Rendering.CompareFunction.Always;
					pass2 = global::UnityEngine.Rendering.StencilOp.Replace;
					stencilRef = 1 << formationId;
					num2 = 1 << formationId;
					comp = global::UnityEngine.Rendering.CompareFunction.Equal;
					pass = global::UnityEngine.Rendering.StencilOp.Zero;
					break;
				}
			}
			else
			{
				renderQueue = 0u;
				stencilRef2 = 0u;
				readMask = 0u;
				writeMask = 0;
				comp2 = global::UnityEngine.Rendering.CompareFunction.Disabled;
				pass2 = global::UnityEngine.Rendering.StencilOp.Keep;
				stencilRef = 0;
				num2 = 0;
				comp = global::UnityEngine.Rendering.CompareFunction.Disabled;
				pass = global::UnityEngine.Rendering.StencilOp.Keep;
			}
			return new CharacterMaterialData
			{
				RenderQueue = renderQueue,
				BaseStencil = 
				{
					StencilRef = stencilRef2,
					ReadMask = readMask,
					WriteMask = (uint)writeMask,
					Comp = comp2,
					Pass = pass2
				},
				OverlayStencil = 
				{
					StencilRef = (uint)stencilRef,
					ReadMask = (uint)num2,
					WriteMask = (uint)num2,
					Comp = comp,
					Pass = pass
				}
			};
		}
	}
}
