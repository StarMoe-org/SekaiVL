using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteInEditMode]
	public class CharacterCrossShadow : CharacterShadowBase
	{
		private static readonly string MaterialPath = "Materials/Live/CharacterShadow";

		private static readonly float InvisibleHeight = 0.2f;

		private static readonly float OffsetFloor = 0.015f;

		private static global::UnityEngine.Material m_StaticMaterial;

		private static global::UnityEngine.Mesh m_StaticMesh;

		private global::UnityEngine.MaterialPropertyBlock m_PropertyBlock;

		protected override global::UnityEngine.Mesh Mesh
		{
			get
			{
				if (m_StaticMesh == null)
				{
					m_StaticMesh = CreateMesh();
				}
				return m_StaticMesh;
			}
		}

		protected override global::UnityEngine.Material Material
		{
			get
			{
				if (m_StaticMaterial == null)
				{
					m_StaticMaterial = new global::UnityEngine.Material(global::UnityEngine.Resources.Load<global::UnityEngine.Material>(MaterialPath));
				}
				return m_StaticMaterial;
			}
		}

		protected override void OnSetup()
		{
			m_PropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			Renderer.GetPropertyBlock(m_PropertyBlock);
		}

		private static global::UnityEngine.Mesh CreateMesh()
		{
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[4];
			global::UnityEngine.Vector2[] array2 = new global::UnityEngine.Vector2[4];
			int[] array3 = new int[6];
			int num = array.Length;
			array[0] = new global::UnityEngine.Vector3
			{
				x = -0.5f,
				z = 0.5f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector3
			{
				x = 0.5f,
				z = 0.5f
			};
			if (2u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[2] = new global::UnityEngine.Vector3
			{
				x = -0.5f,
				z = -0.5f
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new global::UnityEngine.Vector3
			{
				x = 0.5f,
				z = -0.5f
			};
			int num2 = array2.Length;
			array2[0] = new global::UnityEngine.Vector2
			{
				y = 1f
			};
			if (num2 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[1] = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			};
			array2[2] = default;
			if (num2 == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[3] = new global::UnityEngine.Vector2
			{
				x = 1f
			};
			int num3 = array3.Length;
			array3[0] = 0;
			array3[1] = 1;
			array3[2] = 2;
			array3[3] = 1;
			array3[4] = 3;
			array3[5] = 2;
			global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
			mesh.vertices = array;
			mesh.uv = array2;
			mesh.triangles = array3;
			mesh.RecalculateBounds();
			return mesh;
		}

		protected override void OnUpdateShadow()
		{
			if (!(TargetTransform == null))
			{
				global::UnityEngine.Vector3 position = TargetTransform.position;
				float offsetFloor = OffsetFloor;
				transform.position = new global::UnityEngine.Vector3
				{
					x = position.x,
					y = offsetFloor,
					z = position.z
				};
				global::UnityEngine.MeshRenderer renderer = Renderer;
				float invisibleHeight = InvisibleHeight;
				renderer.GetPropertyBlock(m_PropertyBlock);
				global::UnityEngine.MaterialPropertyBlock propertyBlock = m_PropertyBlock;
				int aLPHA_ID = global::Sekai.ShaderPropertyID.ALPHA_ID;
				float value;
				if (!(position.y / invisibleHeight < 0f))
				{
					float num = position.y / invisibleHeight;
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					value = 1f - ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					value = 1f;
				}
				propertyBlock.SetFloat(aLPHA_ID, value);
				Renderer.SetPropertyBlock(m_PropertyBlock);
			}
		}

		public static void ClearMeshAndMaterial()
		{
			bool isPlaying = global::UnityEngine.Application.isPlaying;
			global::UnityEngine.Mesh staticMesh = m_StaticMesh;
			if (isPlaying)
			{
				UnityEngine.Object.Destroy(staticMesh);
				UnityEngine.Object.Destroy(m_StaticMaterial);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(staticMesh);
				UnityEngine.Object.DestroyImmediate(m_StaticMaterial);
			}
			m_StaticMesh = null;
			m_StaticMaterial = null;
		}
	}
}
