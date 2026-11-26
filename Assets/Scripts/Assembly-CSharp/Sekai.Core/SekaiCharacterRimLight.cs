using System;
using NaughtyAttributes;
using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteInEditMode]
	public class SekaiCharacterRimLight : global::UnityEngine.MonoBehaviour
	{
		public enum RimDirectionMode
		{
			TransformForward,
			ScreenVector
		}

		private const string GROUP_NAME_BASIC = "■ 標準リム";

		private const string GROUP_NAME_DIRECTION = "■ リム方向";

		private const string GROUP_NAME_EDGE = "■ エッジリム";

		private const string GROUP_NAME_SHADOW = "■ シャドウリム";

		[global::NaughtyAttributes.BoxGroupAttribute("■ 標準リム")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.ColorUsageAttribute(true, true)]
		private global::UnityEngine.Color rimColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::NaughtyAttributes.BoxGroupAttribute("■ 標準リム")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 10f)]
		private float range = 1f;

		[global::UnityEngine.HideInInspector]
		[global::NaughtyAttributes.BoxGroupAttribute("■ 標準リム")]
		[global::UnityEngine.RangeAttribute(0.001f, 1f)]
		[global::UnityEngine.SerializeField]
		private float edgeSmoothness = 0.001f;

		[global::NaughtyAttributes.BoxGroupAttribute("■ 標準リム")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 10f)]
		private float emission;

		[global::NaughtyAttributes.BoxGroupAttribute("■ リム方向")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("リム方向")]
		private RimDirectionMode directionMode;

		[global::NaughtyAttributes.BoxGroupAttribute("■ リム方向")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("画面上のリムの方向")]
		[global::NaughtyAttributes.EnableIfAttribute("directionMode", RimDirectionMode.ScreenVector)]
		private global::UnityEngine.Vector3 rimDirectionVector;

		[global::NaughtyAttributes.BoxGroupAttribute("■ エッジリム")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("ライト影響度(0:リムが常に出る)")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float lightInfluence;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("シャドウカラーを使用")]
		[global::NaughtyAttributes.BoxGroupAttribute("■ シャドウリム")]
		private bool isUseShadowColor;

		[global::NaughtyAttributes.BoxGroupAttribute("■ シャドウリム")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.ColorUsageAttribute(true, true)]
		[global::NaughtyAttributes.EnableIfAttribute("isUseShadowColor")]
		private global::UnityEngine.Color shadowRimColor;

		[global::NaughtyAttributes.BoxGroupAttribute("■ シャドウリム")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::NaughtyAttributes.LabelAttribute("コントラスト(0:滑らか, 1:二値化)")]
		[global::NaughtyAttributes.EnableIfAttribute("isUseShadowColor")]
		private float shadowSharpness;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private int formationId;

		private static global::UnityEngine.Vector4[] lightArray = new global::UnityEngine.Vector4[12];

		private static global::UnityEngine.Vector4[] colorArray = new global::UnityEngine.Vector4[12];

		private static global::UnityEngine.Vector4[] shadowColorArray = new global::UnityEngine.Vector4[12];

		private static global::UnityEngine.Vector4[] factorArray = new global::UnityEngine.Vector4[12];

		private static float[] shadowSharpnessArray = new float[12];

		private global::UnityEngine.Camera mainCamera;

		public global::UnityEngine.Color Color
		{
			get
			{
				return rimColor;
			}
			set
			{
				rimColor = value;
			}
		}

		public float Emission
		{
			get
			{
				return emission;
			}
			set
			{
				emission = value;
			}
		}

		public global::UnityEngine.Color ShadowRimColor
		{
			get
			{
				return shadowRimColor;
			}
			set
			{
				shadowRimColor = value;
			}
		}

		public void Setup(int formationId, global::UnityEngine.Camera mainCamera = null, float range = 9f)
		{
			this.mainCamera = mainCamera;
			this.formationId = formationId;
			this.range = range;
		}

		private global::UnityEngine.Vector3 GetRimLightDirection(RimDirectionMode mode)
		{
			float num3;
			float num4;
			float num5;
			switch (mode)
			{
			case RimDirectionMode.TransformForward:
			{
				global::UnityEngine.Vector3 forward = transform.forward;
				float z2 = forward.z;
				float x2 = forward.x;
				num3 = forward.y;
				num4 = x2;
				num5 = z2;
				break;
			}
			default:
				throw new global::System.ArgumentOutOfRangeException("mode", mode, null);
			case RimDirectionMode.ScreenVector:
			{
				global::UnityEngine.Camera camera = mainCamera;
				float x = rimDirectionVector.x;
				float y = rimDirectionVector.y;
				float z = rimDirectionVector.z;
				global::UnityEngine.Vector4 vector = camera.transform.localToWorldMatrix * new global::UnityEngine.Vector4
				{
					x = -x,
					y = -y,
					z = -z,
					w = -0f
				};
				if ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) > 1E-05f)
				{
					float num = vector.z / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
					float num2 = vector.x / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
					num3 = vector.y / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
					num4 = num2;
					num5 = num;
				}
				else
				{
					num4 = global::UnityEngine.Vector3.zero.x;
					num3 = global::UnityEngine.Vector3.zero.y;
					num5 = global::UnityEngine.Vector3.zero.z;
				}
				break;
			}
			}
			float z3;
			float y2;
			float x3;
			if ((float)global::System.Math.Sqrt(num5 * num5 + (num4 * num4 + num3 * num3)) > 1E-05f)
			{
				float num6 = num4 / (float)global::System.Math.Sqrt(num5 * num5 + (num4 * num4 + num3 * num3));
				float num7 = num3 / (float)global::System.Math.Sqrt(num5 * num5 + (num4 * num4 + num3 * num3));
				z3 = num5 / (float)global::System.Math.Sqrt(num5 * num5 + (num4 * num4 + num3 * num3));
				y2 = num7;
				x3 = num6;
			}
			else
			{
				x3 = global::UnityEngine.Vector3.zero.x;
				y2 = global::UnityEngine.Vector3.zero.y;
				z3 = global::UnityEngine.Vector3.zero.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x3,
				y = y2,
				z = z3
			};
		}

		public void Reset()
		{
			rimColor = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			transform.localRotation = global::UnityEngine.Quaternion.identity;
		}

		private void Update()
		{
			RimDirectionMode mode = directionMode;
			int num = formationId;
			global::UnityEngine.Vector4[] array = lightArray;
			global::UnityEngine.Vector3 rimLightDirection = GetRimLightDirection(mode);
			array[num] = new global::UnityEngine.Vector4
			{
				x = rimLightDirection.x,
				y = rimLightDirection.y,
				z = rimLightDirection.z
			};
			global::UnityEngine.Vector4[] array2 = colorArray;
			global::UnityEngine.Color color = rimColor;
			array2[formationId] = new global::UnityEngine.Vector4
			{
				x = color.r,
				y = color.g,
				z = color.b,
				w = color.a
			};
			bool flag = isUseShadowColor;
			global::UnityEngine.Vector4[] array3 = shadowColorArray;
			if (flag)
			{
				if (array3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num2 = formationId;
				float r = shadowRimColor.r;
				float g = shadowRimColor.g;
				float b = shadowRimColor.b;
				float a = shadowRimColor.a;
				array3[num2] = new global::UnityEngine.Vector4
				{
					x = r,
					y = g,
					z = b,
					w = a
				};
			}
			else
			{
				int num3 = formationId;
				float r2 = rimColor.r;
				float g2 = rimColor.g;
				float b2 = rimColor.b;
				float a2 = rimColor.a;
				array3[num3] = new global::UnityEngine.Vector4
				{
					x = r2,
					y = g2,
					z = b2,
					w = a2
				};
			}
			float value = lightInfluence;
			int num4 = formationId;
			float x = range;
			float z = edgeSmoothness;
			float y = emission;
			global::UnityEngine.Vector4[] array4 = factorArray;
			float w = global::UnityEngine.Mathf.GammaToLinearSpace(value);
			array4[num4] = new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = w
			};
			shadowSharpnessArray[formationId] = shadowSharpness;
			global::UnityEngine.Shader.SetGlobalVectorArray("_SekaiRimLightArray", lightArray);
			global::UnityEngine.Shader.SetGlobalVectorArray("_SekaiRimLightColorArray", colorArray);
			global::UnityEngine.Shader.SetGlobalVectorArray("_SekaiShadowRimLightColorArray", shadowColorArray);
			global::UnityEngine.Shader.SetGlobalVectorArray("_SekaiRimLightFactor", factorArray);
			global::UnityEngine.Shader.SetGlobalFloatArray("_SekaiRimLightShadowSharpnessArray", shadowSharpnessArray);
		}

		private void OnDrawGizmos()
		{
			global::UnityEngine.Color color = global::UnityEngine.Gizmos.color;
			global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
			{
				g = 1f,
				a = 1f
			};
			global::UnityEngine.Vector3 position = transform.position;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			global::UnityEngine.Gizmos.DrawCube(position, new global::UnityEngine.Vector3
			{
				x = x * 0.2f,
				y = y * 0.2f,
				z = z * 0.2f
			});
			global::UnityEngine.Vector3 position2 = transform.position;
			global::UnityEngine.Vector3 forward = transform.forward;
			global::UnityEngine.Vector3 forward2 = transform.forward;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position2.x - forward.x * 0.1f,
				y = position2.y - forward.y * 0.1f,
				z = position2.z - forward.z * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = forward2.x + forward2.x,
				y = forward2.y + forward2.y,
				z = forward2.z + forward2.z
			});
			global::UnityEngine.Vector3 position3 = transform.position;
			global::UnityEngine.Vector3 up = transform.up;
			global::UnityEngine.Vector3 right = transform.right;
			global::UnityEngine.Vector3 forward3 = transform.forward;
			global::UnityEngine.Vector3 forward4 = transform.forward;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position3.x + (up.x + right.x - forward3.x) * 0.1f,
				y = position3.y + (up.y + right.y - forward3.y) * 0.1f,
				z = position3.z + (up.z + right.z - forward3.z) * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = forward4.x + forward4.x,
				y = forward4.y + forward4.y,
				z = forward4.z + forward4.z
			});
			global::UnityEngine.Vector3 position4 = transform.position;
			global::UnityEngine.Vector3 up2 = transform.up;
			global::UnityEngine.Vector3 right2 = transform.right;
			global::UnityEngine.Vector3 forward5 = transform.forward;
			global::UnityEngine.Vector3 forward6 = transform.forward;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position4.x + (up2.x - right2.x - forward5.x) * 0.1f,
				y = position4.y + (up2.y - right2.y - forward5.y) * 0.1f,
				z = position4.z + (up2.z - right2.z - forward5.z) * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = forward6.x + forward6.x,
				y = forward6.y + forward6.y,
				z = forward6.z + forward6.z
			});
			global::UnityEngine.Vector3 position5 = transform.position;
			global::UnityEngine.Vector3 up3 = transform.up;
			global::UnityEngine.Vector3 right3 = transform.right;
			global::UnityEngine.Vector3 forward7 = transform.forward;
			global::UnityEngine.Vector3 forward8 = transform.forward;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position5.x + (right3.x - up3.x - forward7.x) * 0.1f,
				y = position5.y + (right3.y - up3.y - forward7.y) * 0.1f,
				z = position5.z + (right3.z - up3.z - forward7.z) * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = forward8.x + forward8.x,
				y = forward8.y + forward8.y,
				z = forward8.z + forward8.z
			});
			global::UnityEngine.Vector3 position6 = transform.position;
			global::UnityEngine.Vector3 up4 = transform.up;
			global::UnityEngine.Vector3 right4 = transform.right;
			global::UnityEngine.Vector3 forward9 = transform.forward;
			global::UnityEngine.Vector3 forward10 = transform.forward;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position6.x + (-up4.x - right4.x - forward9.x) * 0.1f,
				y = position6.y + (-up4.y - right4.y - forward9.y) * 0.1f,
				z = position6.z + (-up4.z - right4.z - forward9.z) * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = forward10.x + forward10.x,
				y = forward10.y + forward10.y,
				z = forward10.z + forward10.z
			});
			global::UnityEngine.Gizmos.color = color;
		}

		public SekaiCharacterRimLight()
		{
			rimDirectionVector.x = -1f;
			rimDirectionVector.y = 0f;
			rimDirectionVector.z = 0f;
			lightInfluence = 1f;
			shadowRimColor = new global::UnityEngine.Color
			{
				a = 1f
			};
			shadowSharpness = 0.5f;
		}
	}
}
