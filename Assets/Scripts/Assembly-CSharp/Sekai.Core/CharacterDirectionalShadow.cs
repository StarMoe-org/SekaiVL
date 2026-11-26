using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteInEditMode]
	public class CharacterDirectionalShadow : CharacterShadowBase
	{
		private static readonly float OffsetFloor = 0.01f;

		private static readonly float InvisibleHeight = 0.2f;

		private static global::UnityEngine.Mesh m_StaticMesh;

		private global::UnityEngine.MaterialPropertyBlock m_PropertyBlock;

		private global::UnityEngine.Transform m_TargetLightTransform;

		private float m_Width;

		private float m_Height;

		private global::UnityEngine.Color m_Color;

		private bool m_IsAdjustShadow;

		private float m_ToeInitHeight;

		private float m_ToeHeight;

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

		protected override global::UnityEngine.Material Material => null;

		private static global::UnityEngine.Mesh CreateMesh()
		{
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[4];
			global::UnityEngine.Vector2[] array2 = new global::UnityEngine.Vector2[4];
			int[] array3 = new int[6];
			int num = array.Length;
			array[0] = new global::UnityEngine.Vector3
			{
				x = -0.5f,
				z = 1f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector3
			{
				x = 0.5f,
				z = 1f
			};
			if (2u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[2] = new global::UnityEngine.Vector3
			{
				x = -0.5f
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new global::UnityEngine.Vector3
			{
				x = 0.5f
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

		protected override void OnSetup()
		{
			m_PropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			Renderer.GetPropertyBlock(m_PropertyBlock);
			Renderer.enabled = false;
		}

		protected override void OnUpdateShadow()
		{
			if (TargetTransform == null || !Renderer.enabled)
			{
				return;
			}
			global::UnityEngine.Vector3 position = TargetTransform.position;
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.Transform targetLightTransform = m_TargetLightTransform;
			float num = global::UnityEngine.Vector3.forward.x;
			float y = global::UnityEngine.Vector3.forward.y;
			float num2 = global::UnityEngine.Vector3.forward.z;
			if (targetLightTransform != null)
			{
				global::UnityEngine.Vector3 position2 = m_TargetLightTransform.position;
				if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) > 1E-05f)
				{
					float num3 = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f));
					float num4 = 0f / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f));
					num2 = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f));
					y = num4;
					num = num3;
				}
				else
				{
					num = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					num2 = global::UnityEngine.Vector3.zero.z;
				}
			}
			transform.forward = new global::UnityEngine.Vector3
			{
				x = num,
				y = y,
				z = num2
			};
			float width = m_Width;
			float height = m_Height;
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = width,
				y = 1f,
				z = height
			};
			float num5;
			if (CharacterModel == null)
			{
				num5 = global::UnityEngine.Mathf.Epsilon;
			}
			else
			{
				CharacterModel characterModel = CharacterModel;
				num5 = characterModel.Height + characterModel.HeelOffset;
			}
			float height2 = m_Height;
			bool isAdjustShadow = m_IsAdjustShadow;
			float offsetFloor = OffsetFloor;
			transform.position = new global::UnityEngine.Vector3
			{
				x = (isAdjustShadow ? position.x : (position.x + num * (height2 * ((position.y - offsetFloor) / num5)))),
				y = offsetFloor,
				z = (isAdjustShadow ? position.z : (position.z + num2 * (height2 * ((position.y - offsetFloor) / num5))))
			};
		}

		public void SetTargetLight(global::UnityEngine.Transform targetLightTransform)
		{
			m_TargetLightTransform = targetLightTransform;
		}

		public void SetPropertyData(float width, float height, bool isAdjustShadow, global::UnityEngine.Color color, bool isAdjustShadowAlpha)
		{
			float r = m_Color.r;
			float g = m_Color.g;
			float b = m_Color.b;
			float a = m_Color.a;
			m_Width = width;
			m_Height = height;
			m_IsAdjustShadow = isAdjustShadow;
			float r2 = color.r;
			int num;
			if (!r2.Equals(r))
			{
				global::UnityEngine.Color color2 = new global::UnityEngine.Color
				{
					r = r2,
					g = color.g,
					b = color.b,
					a = color.a
				};
				num = 1;
				m_Color = color2;
			}
			else
			{
				float g2 = color.g;
				if (!g2.Equals(g))
				{
					global::UnityEngine.Color color2 = new global::UnityEngine.Color
					{
						r = r2,
						g = g2,
						b = color.b,
						a = color.a
					};
					num = 1;
					m_Color = color2;
				}
				else
				{
					float b2 = color.b;
					if (!b2.Equals(b))
					{
						global::UnityEngine.Color color2 = new global::UnityEngine.Color
						{
							r = r2,
							g = g2,
							b = b2,
							a = color.a
						};
						num = 1;
						m_Color = color2;
					}
					else
					{
						float a2 = color.a;
						bool flag = a2.Equals(a);
						if (!flag)
						{
							global::UnityEngine.Color color3 = new global::UnityEngine.Color
							{
								r = r2,
								g = g2,
								b = b2,
								a = a2
							};
							num = ((!flag) ? 1 : 0) & 1;
							m_Color = color3;
						}
						else
						{
							num = ((!flag) ? 1 : 0) & 1;
						}
					}
				}
			}
			float num2 = ((!(TargetTransform == null)) ? TargetTransform.position.y : 0f);
			float toeHeight = m_ToeHeight;
			if (toeHeight != num2)
			{
				float a3 = CalculateShadowAlpha(isAdjustShadowAlpha, num2);
				m_Color.a = a3;
				m_ToeHeight = num2;
			}
			if ((num | (((toeHeight != num2) ? 1 : 0) & 1)) != 0)
			{
				Renderer.GetPropertyBlock(m_PropertyBlock);
				m_PropertyBlock.SetColor(global::Sekai.ShaderPropertyID.COLOR_ID, m_Color);
				Renderer.SetPropertyBlock(m_PropertyBlock);
			}
		}

		public void SetMaterial(global::UnityEngine.Material material)
		{
			bool flag = material == null;
			Renderer.sharedMaterial = ((!flag) ? material : null);
			Renderer.enabled = !flag;
		}

		public static void ClearMeshAndMaterial()
		{
			UnityEngine.Object.DestroyImmediate(m_StaticMesh);
		}

		public void SetToeInitHeight(float initHeight)
		{
			m_ToeInitHeight = initHeight;
		}

		private float CalculateShadowAlpha(bool isAdjustShadowAlpha, float toeHeight)
		{
			if (isAdjustShadowAlpha)
			{
				if (TargetTransform == null)
				{
					return m_Color.a;
				}
				float toeInitHeight = m_ToeInitHeight;
				float a = m_Color.a;
				float invisibleHeight = InvisibleHeight;
				float num6;
				if (!((toeHeight - toeInitHeight) / invisibleHeight < 0f))
				{
					float num = (toeHeight - toeInitHeight) / invisibleHeight;
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num6 = 1f - ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					num6 = 1f;
				}
				return a * num6;
			}
			return m_Color.a;
		}
	}
}
