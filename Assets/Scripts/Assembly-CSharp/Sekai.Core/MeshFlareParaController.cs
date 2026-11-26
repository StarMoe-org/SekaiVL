using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Sekai.Core.Live;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.DefaultExecutionOrder(1)]
	public class MeshFlareParaController : global::UnityEngine.MonoBehaviour
	{
		private static float DISTANCE = 0.1f;

		private global::System.Collections.Generic.List<global::UnityEngine.Material> _materials;

		private global::UnityEngine.Camera _targetCamera;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.GameObject> _meshFlareParaObject;

		private bool[] _dirty;

		private global::UnityEngine.Vector3[] _pos;

		private global::UnityEngine.Vector2[] _scaleXY;

		private bool[] _zTest;

		private readonly int FLARE_PARA_COUNT = 3;

		private readonly float PARAMETER_POSITION_WEIGHT = 0.01f;

		private readonly float PARAMETER_SCALE_WEIGHT = 0.1f;

		private readonly string MULTIPLY_BLEND_SHADER_KEYWORD = "_MULTIPLY_BLEND";

		private readonly string SHADER_NAME = "Sekai/Live/MeshFlarePara";

		private readonly float ZERO_VALUE_THRESHOLD = 0.001f;

		public void Setup(global::UnityEngine.Camera targetCamera, global::UnityEngine.Texture2D[] texture2Ds)
		{
			_dirty = new bool[FLARE_PARA_COUNT];
			_pos = new global::UnityEngine.Vector3[FLARE_PARA_COUNT];
			_scaleXY = new global::UnityEngine.Vector2[FLARE_PARA_COUNT];
			_zTest = new bool[FLARE_PARA_COUNT];
			_targetCamera = targetCamera;
			SetupParentTransform();
			_materials = new global::System.Collections.Generic.List<global::UnityEngine.Material>();
			if (FLARE_PARA_COUNT < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			int num3 = 3000;
			while (true)
			{
				global::UnityEngine.Texture2D texture2D = texture2Ds[(nint)num];
				if (texture2D == null)
				{
					global::UnityEngine.Debug.LogError($"index = {num2}のMeshFlarePara用テクスチャが存在しません.");
				}
				global::UnityEngine.Material material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find(SHADER_NAME));
				material.renderQueue = num3 + FLARE_PARA_COUNT;
				material.SetTexture(global::Sekai.ShaderPropertyID.MESH_FLARE_PARA_TEX_ID, texture2D);
				_materials.Add(material);
				_meshFlareParaObject[num2].GetComponent<global::UnityEngine.MeshRenderer>().sharedMaterial = _materials[num2];
				SetupMeshTransform(_meshFlareParaObject[num2]);
				_meshFlareParaObject[num2].SetActive(value: false);
				if (num + 1L >= FLARE_PARA_COUNT)
				{
					break;
				}
				num++;
				num2++;
				num3 += -1;
			}
		}

		private void SetupParentTransform()
		{
			transform.SetParent(_targetCamera.transform);
			transform.localPosition = global::UnityEngine.Vector3.forward;
			transform.localEulerAngles = global::UnityEngine.Vector3.zero;
			transform.localScale = global::UnityEngine.Vector3.one;
		}

		private void SetupMeshTransform(global::UnityEngine.GameObject gameObject)
		{
			gameObject.transform.SetParent(base.transform);
			float num = global::ReSekai.Decompiler.NativeImports.tanf(_targetCamera.fieldOfView * 0.5f * ((float)3.141592653589793 / 180f));
			global::UnityEngine.Transform transform = gameObject.transform;
			float x = global::UnityEngine.Vector3.forward.x;
			float y = global::UnityEngine.Vector3.forward.y;
			float z = global::UnityEngine.Vector3.forward.z;
			float dISTANCE = DISTANCE;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x * dISTANCE,
				y = y * dISTANCE,
				z = z * dISTANCE
			};
			gameObject.transform.localScale = new global::UnityEngine.Vector3
			{
				x = num * 0.2f,
				y = num * 0.2f,
				z = num * 0.2f
			};
			gameObject.transform.localEulerAngles = default;
		}

		public void SetBlendModePropertyBlock(int order, global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode meshFlareParaBlendMode)
		{
			if (!(_materials[order] == null))
			{
				int value;
				int value2;
				if ((uint)meshFlareParaBlendMode <= 5u)
				{
					int num = meshFlareParaBlendMode switch
					{
						global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Overwrite => 1, 
						global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Add => 1, 
						global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.TransparentAdd => 5, 
						global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.AlphaBlend => 5, 
						_ => 2, 
					};
					value = meshFlareParaBlendMode switch
					{
						global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Overwrite => 0, 
						global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Add => 1, 
						global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.TransparentAdd => 1, 
						global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.AlphaBlend => 10, 
						global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Multiply => 0, 
						_ => 2, 
					};
					value2 = num;
				}
				else
				{
					value2 = 5;
					value = 1;
				}
				_materials[order].SetInt(global::Sekai.ShaderPropertyID.MESH_FLARE_PARA_BLEND_SRC_ID, value2);
				_materials[order].SetInt(global::Sekai.ShaderPropertyID.MESH_FLARE_PARA_BLEND_DST_ID, value);
			}
		}

		public void SetMultiBlendShaderKeyword(int order, bool enable)
		{
			if (!(_materials[order] == null))
			{
				global::UnityEngine.Material material = _materials[order];
				string mULTIPLY_BLEND_SHADER_KEYWORD = MULTIPLY_BLEND_SHADER_KEYWORD;
				if (enable)
				{
					material.EnableKeyword(mULTIPLY_BLEND_SHADER_KEYWORD);
				}
				else
				{
					material.DisableKeyword(mULTIPLY_BLEND_SHADER_KEYWORD);
				}
			}
		}

		public void SetColorPropertyBlock(int order, global::UnityEngine.Color color)
		{
			if (!(_materials[order] == null))
			{
				float zERO_VALUE_THRESHOLD = ZERO_VALUE_THRESHOLD;
				_materials[order].SetColor(global::Sekai.ShaderPropertyID.MESH_FLARE_PARA_COLOR_ID, new global::UnityEngine.Color
				{
					r = ((!(color.r < zERO_VALUE_THRESHOLD)) ? color.r : 0f),
					g = ((!(color.g < zERO_VALUE_THRESHOLD)) ? color.g : 0f),
					b = ((!(color.b < zERO_VALUE_THRESHOLD)) ? color.b : 0f),
					a = ((!(color.a < zERO_VALUE_THRESHOLD)) ? color.a : 0f)
				});
			}
		}

		public void SetPositionAndScaleParams(int order, global::UnityEngine.Vector3 position, global::UnityEngine.Vector2 scaleXY, bool zTest)
		{
			_dirty[order] = true;
			_pos[order] = position;
			_scaleXY[order] = scaleXY;
			_zTest[order] = zTest;
		}

		public void SetActiveObj(int order, bool isActive)
		{
			if (!(_meshFlareParaObject[order] == null))
			{
				_meshFlareParaObject[order].SetActive(isActive);
			}
		}

		public void SetTheta(int order, float theta)
		{
			if (!(_meshFlareParaObject[order] == null))
			{
				_meshFlareParaObject[order].transform.localRotation = global::UnityEngine.Quaternion.AngleAxis(theta, global::UnityEngine.Vector3.forward);
			}
		}

		public void SetZTest(int order, bool zTest)
		{
			if (!(_materials[order] == null))
			{
				_materials[order].SetFloat(global::Sekai.ShaderPropertyID.MESH_FLARE_PARA_ZTEST_ID, (!zTest) ? 8f : 4f);
			}
		}

		public void SetTiling(int order, global::UnityEngine.Vector2 tiling)
		{
			if (!(_materials[order] == null))
			{
				_materials[order].SetTextureScale(global::Sekai.ShaderPropertyID.MESH_FLARE_PARA_TEX_ID, tiling);
			}
		}

		public void ResetPositionAndScale(int order)
		{
			if (!(_meshFlareParaObject[order] == null))
			{
				global::UnityEngine.Transform transform = _meshFlareParaObject[order].transform;
				float x = global::UnityEngine.Vector3.forward.x;
				float y = global::UnityEngine.Vector3.forward.y;
				float z = global::UnityEngine.Vector3.forward.z;
				float dISTANCE = DISTANCE;
				transform.position = new global::UnityEngine.Vector3
				{
					x = x * dISTANCE,
					y = y * dISTANCE,
					z = z * dISTANCE
				};
				_meshFlareParaObject[order].transform.localScale = global::UnityEngine.Vector3.zero;
			}
		}

		public bool GetIsActiveObj(int order)
		{
			if (_meshFlareParaObject[order] == null)
			{
				return false;
			}
			return _meshFlareParaObject[order].activeSelf;
		}

		public void Unload()
		{
			if (!_materials.IsNullOrEmpty())
			{
				global::System.Collections.Generic.List<global::UnityEngine.Material> materials = _materials;
				for (int num = 0; num < materials.Count; num++)
				{
					UnityEngine.Object.Destroy(materials[num]);
					_materials[num] = null;
					materials = _materials;
				}
			}
			if (!_meshFlareParaObject.IsNullOrEmpty())
			{
				global::System.Collections.Generic.List<global::UnityEngine.GameObject> meshFlareParaObject = _meshFlareParaObject;
				for (int num2 = 0; num2 < meshFlareParaObject.Count; num2++)
				{
					UnityEngine.Object.Destroy(meshFlareParaObject[num2]);
					_meshFlareParaObject[num2] = null;
					meshFlareParaObject = _meshFlareParaObject;
				}
			}
		}

		private global::UnityEngine.Vector2Int GetShaderBlendMode(global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode meshFlareParaBlendMode)
		{
			uint num4;
			uint num5;
			uint num6;
			uint num7;
			if ((uint)meshFlareParaBlendMode <= 5u)
			{
				uint num = (uint)((meshFlareParaBlendMode switch
				{
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Overwrite => 1L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Add => 1L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.TransparentAdd => 5L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.AlphaBlend => 5L, 
					_ => 2L, 
				}) & 0xFFFFFFFFL);
				uint num2 = (uint)((meshFlareParaBlendMode switch
				{
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Overwrite => 0L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Add => 4294967296L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.TransparentAdd => 4294967296L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.AlphaBlend => 42949672960L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Multiply => 0L, 
					_ => 8589934592L, 
				}) & 0xFFFFFFFFL);
				uint num3 = (uint)((ulong)(meshFlareParaBlendMode switch
				{
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Overwrite => 1L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Add => 1L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.TransparentAdd => 5L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.AlphaBlend => 5L, 
					_ => 2L, 
				}) >> 32);
				num4 = (uint)((ulong)(meshFlareParaBlendMode switch
				{
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Overwrite => 0L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Add => 4294967296L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.TransparentAdd => 4294967296L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.AlphaBlend => 42949672960L, 
					global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode.Multiply => 0L, 
					_ => 8589934592L, 
				}) >> 32);
				num5 = num3;
				num6 = num2;
				num7 = num;
			}
			else
			{
				num7 = 5u;
				num6 = 0u;
				num5 = 0u;
				num4 = 1u;
			}
			return new global::UnityEngine.Vector2Int((int)(num7 | num6), (int)(num5 | num4));
		}

		private void UpdatePositionAndScale()
		{
			float fieldOfView = _targetCamera.fieldOfView;
			float dISTANCE = DISTANCE;
			float num = global::ReSekai.Decompiler.NativeImports.tanf(fieldOfView * 0.5f * ((float)3.141592653589793 / 180f));
			int width = global::UnityEngine.Screen.width;
			int height = global::UnityEngine.Screen.height;
			int fLARE_PARA_COUNT = FLARE_PARA_COUNT;
			if (fLARE_PARA_COUNT < 1)
			{
				return;
			}
			bool[] dirty = _dirty;
			long num2 = 0L;
			int num3 = -32;
			long num4 = 0L;
			int num5 = 0;
			long num6 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)dirty.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (dirty[(nint)(num3 + 32L)])
				{
					bool[] zTest = _zTest;
					if ((uint)num2 >= (uint)zTest.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float referenceHolder = default;
					ref float reference = ref referenceHolder;
					if (zTest[(nint)(num3 + 32L)])
					{
						global::UnityEngine.Vector3[] pos = _pos;
						if ((uint)num2 >= (uint)pos.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						reference = ref pos[(nint)num4].z;
					}
					else
					{
						zTest = _zTest;
						reference = ref DISTANCE;
					}
					if ((uint)num2 >= (uint)zTest.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x;
					float y;
					float z;
					if (zTest[(nint)(num3 + 32L)])
					{
						global::UnityEngine.Vector3[] pos2 = _pos;
						if ((uint)num2 >= (uint)pos2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						x = pos2[(nint)num4].x;
						y = pos2[(nint)num4].y;
						z = pos2[(nint)num4].z;
					}
					else
					{
						global::UnityEngine.Camera targetCamera = _targetCamera;
						float distance = reference;
						global::UnityEngine.Transform transform = targetCamera.transform;
						global::UnityEngine.Vector3[] pos3 = _pos;
						if ((uint)num2 >= (uint)pos3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float pARAMETER_POSITION_WEIGHT = PARAMETER_POSITION_WEIGHT;
						float x2 = pos3[(nint)num4].x;
						float y2 = pos3[(nint)num4].y;
						global::UnityEngine.Vector3 vector = ScreenToWorldPoint(nearClipPlane: targetCamera.nearClipPlane, farClipPlane: targetCamera.farClipPlane, position: transform.position, rotation: transform.rotation, screenPosition: new global::UnityEngine.Vector2
						{
							x = x2 * (float)width * pARAMETER_POSITION_WEIGHT,
							y = pARAMETER_POSITION_WEIGHT * (y2 * (float)height)
						}, fov: fieldOfView, width: width, height: height, distance: distance);
						float x3 = vector.x;
						float y3 = vector.y;
						z = vector.z;
						y = y3;
						x = x3;
					}
					_meshFlareParaObject[num5].transform.position = new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					};
					global::UnityEngine.Transform transform2 = _meshFlareParaObject[num5].transform;
					global::UnityEngine.Vector2[] scaleXY = _scaleXY;
					if ((uint)num2 >= (uint)scaleXY.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (transform2 is null)
					{
						throw new global::System.NullReferenceException();
					}
					float pARAMETER_SCALE_WEIGHT = PARAMETER_SCALE_WEIGHT;
					float x4 = scaleXY[(nint)num6].x;
					float y4 = scaleXY[(nint)num6].y;
					transform2.localScale = new global::UnityEngine.Vector3
					{
						x = (dISTANCE + dISTANCE) * num * (pARAMETER_SCALE_WEIGHT * x4),
						y = (dISTANCE + dISTANCE) * num * (pARAMETER_SCALE_WEIGHT * y4),
						z = 1f
					};
					dirty = _dirty;
					if ((uint)num2 >= (uint)dirty.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					dirty[(nint)(num3 + 32L)] = false;
					fLARE_PARA_COUNT = FLARE_PARA_COUNT;
				}
				if (num2 + 1L >= fLARE_PARA_COUNT)
				{
					break;
				}
				num2++;
				num3++;
				num4++;
				num5++;
				num6++;
			}
		}

		private global::UnityEngine.Matrix4x4 WorldToCameraMatrix(global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation)
		{
			return global::UnityEngine.Matrix4x4.TRS(position, rotation, new global::UnityEngine.Vector3
			{
				x = 1f,
				y = 1f,
				z = -1f
			});
		}

		private global::UnityEngine.Matrix4x4 ProjectionMatrix(float fov, float width, float height, float nearClipPlane, float farClipPlane)
		{
			return global::UnityEngine.Matrix4x4.Perspective(fov, width / height, nearClipPlane, farClipPlane);
		}

		private global::UnityEngine.Matrix4x4 ViewportMatrix(float width, float height, float nearClipPlane, float farClipPlane)
		{
			float m = global::UnityEngine.Matrix4x4.identity.m31;
			float m2 = global::UnityEngine.Matrix4x4.identity.m02;
			float m3 = global::UnityEngine.Matrix4x4.identity.m12;
			float m4 = global::UnityEngine.Matrix4x4.identity.m22;
			float m5 = global::UnityEngine.Matrix4x4.identity.m00;
			float m6 = global::UnityEngine.Matrix4x4.identity.m10;
			float m7 = global::UnityEngine.Matrix4x4.identity.m20;
			float m8 = global::UnityEngine.Matrix4x4.identity.m30;
			float m9 = global::UnityEngine.Matrix4x4.identity.m01;
			float m10 = global::UnityEngine.Matrix4x4.identity.m11;
			float m11 = global::UnityEngine.Matrix4x4.identity.m21;
			float m12 = global::UnityEngine.Matrix4x4.identity.m31;
			float m13 = global::UnityEngine.Matrix4x4.identity.m32;
			float m14 = global::UnityEngine.Matrix4x4.identity.m33;
			return new global::UnityEngine.Matrix4x4
			{
				m00 = width * 0.5f,
				m10 = m6,
				m20 = m7,
				m30 = m8,
				m01 = m9,
				m11 = height * 0.5f,
				m21 = m11,
				m31 = m12,
				m02 = m2,
				m12 = m3,
				m22 = (farClipPlane - nearClipPlane) * 0.5f,
				m32 = m13,
				m03 = width * 0.5f,
				m13 = height * 0.5f,
				m23 = (nearClipPlane + farClipPlane) * 0.5f,
				m33 = m14
			};
		}

		private global::UnityEngine.Vector3 ScreenToWorldPoint(global::UnityEngine.Vector2 screenPosition, float nearClipPlane, float farClipPlane, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation, float fov, float width, float height, float distance)
		{
			global::UnityEngine.Matrix4x4 matrix4x = global::UnityEngine.Matrix4x4.TRS(position, rotation, new global::UnityEngine.Vector3
			{
				x = 1f,
				y = 1f,
				z = -1f
			});
			global::UnityEngine.Matrix4x4 inverse = global::UnityEngine.Matrix4x4.Perspective(fov, width / height, nearClipPlane + distance, farClipPlane).inverse;
			global::UnityEngine.Matrix4x4 inverse2 = ViewportMatrix(width, height, nearClipPlane + distance, farClipPlane).inverse;
			global::UnityEngine.Matrix4x4 matrix4x2 = matrix4x * inverse * inverse2;
			float x;
			float y;
			float z;
			if (screenPosition.x * matrix4x2.m30 + screenPosition.y * matrix4x2.m31 + (nearClipPlane + distance) * matrix4x2.m32 + matrix4x2.m33 == 0f)
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			else
			{
				float num = (matrix4x2.m00 * screenPosition.x + matrix4x2.m01 * screenPosition.y + matrix4x2.m02 * (nearClipPlane + distance) + matrix4x2.m03) / (screenPosition.x * matrix4x2.m30 + screenPosition.y * matrix4x2.m31 + (nearClipPlane + distance) * matrix4x2.m32 + matrix4x2.m33);
				float num2 = (matrix4x2.m10 * screenPosition.x + matrix4x2.m11 * screenPosition.y + matrix4x2.m12 * (nearClipPlane + distance) + matrix4x2.m13) / (screenPosition.x * matrix4x2.m30 + screenPosition.y * matrix4x2.m31 + (nearClipPlane + distance) * matrix4x2.m32 + matrix4x2.m33);
				z = (screenPosition.x * matrix4x2.m20 + screenPosition.y * matrix4x2.m21 + (nearClipPlane + distance) * matrix4x2.m22 + matrix4x2.m23) / (screenPosition.x * matrix4x2.m30 + screenPosition.y * matrix4x2.m31 + (nearClipPlane + distance) * matrix4x2.m32 + matrix4x2.m33);
				y = num2;
				x = num;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		private global::UnityEngine.Color CorrectColorValue(global::UnityEngine.Color color)
		{
			float zERO_VALUE_THRESHOLD = ZERO_VALUE_THRESHOLD;
			return new global::UnityEngine.Color
			{
				r = ((!(color.r < zERO_VALUE_THRESHOLD)) ? color.r : 0f),
				g = ((!(color.g < zERO_VALUE_THRESHOLD)) ? color.g : 0f),
				b = ((!(color.b < zERO_VALUE_THRESHOLD)) ? color.b : 0f),
				a = ((!(color.a < zERO_VALUE_THRESHOLD)) ? color.a : 0f)
			};
		}

		private void LateUpdate()
		{
			UpdatePositionAndScale();
		}
	}
}
