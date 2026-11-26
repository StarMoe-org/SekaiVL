using System;
using System.Collections;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core
{
	public class CharacterShadowController : global::UnityEngine.MonoBehaviour
	{
		private static readonly string[] BoneNames = new string[2] { "Left_Toe", "Right_Toe" };

		private CharacterCrossShadow[] m_CrossShadows;

		private CharacterDirectionalShadow[] m_DirectionalShadows;

		private bool m_RequestedDrawDirectionalShadow;

		private bool m_PrevRequestDrawDirectionalSadow;

		private global::UnityEngine.Transform targetTransform;

		private float latestAlpha = float.MinValue;

		public float FadeAlpha { get; set; } = 1f;

		public static CharacterShadowController Create(CharacterModel characterModel)
		{
			CharacterShadowController characterShadowController;
			if (characterModel == null)
			{
				characterShadowController = null;
			}
			else
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("CharacterShadow" + characterModel.formationId);
				global::UnityEngine.Transform transform = gameObject.transform;
				transform.SetParent(characterModel.transform, worldPositionStays: false);
				transform.localPosition = global::UnityEngine.Vector3.zero;
				transform.localRotation = global::UnityEngine.Quaternion.identity;
				global::UnityEngine.Animator animator = gameObject.AddComponent<global::UnityEngine.Animator>();
				characterShadowController = gameObject.AddComponent<CharacterShadowController>();
				characterShadowController.Setup(characterModel);
			}
			return characterShadowController;
		}

		private void Setup(CharacterModel characterModel)
		{
			if (characterModel == null)
			{
				return;
			}
			int num = BoneNames.Length;
			m_CrossShadows = new CharacterCrossShadow[num];
			m_DirectionalShadows = new CharacterDirectionalShadow[num];
			global::UnityEngine.Transform parent = characterModel.transform;
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					global::UnityEngine.Transform transform = SearchBone(parent, BoneNames[(nint)num2]);
					if (!(transform == null))
					{
						global::UnityEngine.Transform transform2 = new global::UnityEngine.GameObject(transform.name).transform;
						transform2.SetParent(base.transform, worldPositionStays: false);
						CharacterCrossShadow[] crossShadows = m_CrossShadows;
						CharacterCrossShadow characterCrossShadow = CreateShadow<CharacterCrossShadow>(transform, transform2, characterModel);
						if (crossShadows == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (characterCrossShadow is not null)
						{
							object obj = characterCrossShadow;
							if (((!crossShadows.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						crossShadows[(nint)num2] = characterCrossShadow;
						CharacterDirectionalShadow[] directionalShadows = m_DirectionalShadows;
						CharacterDirectionalShadow characterDirectionalShadow = CreateShadow<CharacterDirectionalShadow>(transform, transform2, characterModel);
						if (directionalShadows == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (characterDirectionalShadow is not null)
						{
							object obj2 = characterDirectionalShadow;
							if (((!directionalShadows.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						directionalShadows[(nint)num2] = characterDirectionalShadow;
						m_DirectionalShadows[(nint)num2].SetToeInitHeight(transform.position.y);
					}
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
			}
			SetEnableDirectionalShadow(enableDirectionalShadow: false);
			m_RequestedDrawDirectionalShadow = false;
			m_PrevRequestDrawDirectionalSadow = false;
			global::UnityEngine.Rendering.RenderPipelineManager.beginFrameRendering += OnBeginRendering;
		}

		public void ReSetup(CharacterModel characterModel)
		{
			if (characterModel == null)
			{
				return;
			}
			int num = BoneNames.Length;
			m_CrossShadows = new CharacterCrossShadow[num];
			m_DirectionalShadows = new CharacterDirectionalShadow[num];
			global::UnityEngine.Transform parent = characterModel.transform;
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					global::UnityEngine.Transform transform = SearchBone(parent, BoneNames[(nint)num2]);
					if (!(transform == null))
					{
						global::UnityEngine.Transform transform2 = base.transform.Find(transform.name);
						transform2.SetParent(base.transform, worldPositionStays: false);
						CharacterCrossShadow[] crossShadows = m_CrossShadows;
						CharacterCrossShadow characterCrossShadow = SetupShadow<CharacterCrossShadow>(transform, transform2, characterModel);
						if (crossShadows == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (characterCrossShadow is not null)
						{
							object obj = characterCrossShadow;
							if (((!crossShadows.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						crossShadows[(nint)num2] = characterCrossShadow;
						CharacterDirectionalShadow[] directionalShadows = m_DirectionalShadows;
						CharacterDirectionalShadow characterDirectionalShadow = SetupShadow<CharacterDirectionalShadow>(transform, transform2, characterModel);
						if (directionalShadows == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (characterDirectionalShadow is not null)
						{
							object obj2 = characterDirectionalShadow;
							if (((!directionalShadows.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						directionalShadows[(nint)num2] = characterDirectionalShadow;
					}
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
			}
			SetEnableDirectionalShadow(enableDirectionalShadow: false);
			m_RequestedDrawDirectionalShadow = false;
			m_PrevRequestDrawDirectionalSadow = false;
			global::UnityEngine.Rendering.RenderPipelineManager.beginFrameRendering += OnBeginRendering;
		}

		private void OnDestroy()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginFrameRendering -= OnBeginRendering;
		}

		public static void ClearShadowMeshAndMaterial()
		{
			CharacterCrossShadow.ClearMeshAndMaterial();
			CharacterDirectionalShadow.ClearMeshAndMaterial();
		}

		private static global::UnityEngine.Transform SearchBone(global::UnityEngine.Transform parent, string targetName)
		{
			global::System.Collections.IEnumerator enumerator = parent.GetEnumerator();
			global::UnityEngine.Transform transform;
			try
			{
				do
				{
					if (!enumerator.MoveNext())
					{
						transform = null;
						break;
					}
					object current = enumerator.Current;
					if (current == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (!(current is global::UnityEngine.Transform))
					{
						throw new global::System.InvalidCastException();
					}
					transform = current as global::UnityEngine.Transform;
					if (transform.name == targetName)
					{
						break;
					}
					transform = SearchBone(transform, targetName);
				}
				while (!(transform != null));
			}
			finally
			{
				global::System.IDisposable disposable = enumerator as global::System.IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return transform;
		}

		private T CreateShadow<T>(global::UnityEngine.Transform targetBoneTransform, global::UnityEngine.Transform allowBoneRoot, CharacterModel characterModel) where T : CharacterShadowBase
		{
			T result = new global::UnityEngine.GameObject(typeof(T).Name).AddComponent<T>();
			result.transform.SetParent(allowBoneRoot, worldPositionStays: false);
			result.Setup(targetBoneTransform, characterModel);
			return result;
		}

		private T SetupShadow<T>(global::UnityEngine.Transform targetBoneTransform, global::UnityEngine.Transform allowBoneRoot, CharacterModel characterModel) where T : CharacterShadowBase
		{
			T componentInChildren = allowBoneRoot.GetComponentInChildren<T>(includeInactive: true);
			componentInChildren.ReSetup(targetBoneTransform, characterModel);
			return componentInChildren;
		}

		public void SetTargetLight(global::UnityEngine.Transform targetLight)
		{
			m_DirectionalShadows.ForEach((CharacterDirectionalShadow s, int _) =>
			{
				s.SetTargetLight(targetLight);
			});
		}

		public void SetDrawEnable(bool enable)
		{
			if (m_RequestedDrawDirectionalShadow)
			{
				CharacterDirectionalShadow[] directionalShadows = m_DirectionalShadows;
				if (directionalShadows.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					directionalShadows[(nint)num].SetDrawEnable(enable);
					if (num2 + 1 >= directionalShadows.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return;
			}
			CharacterCrossShadow[] crossShadows = m_CrossShadows;
			if (crossShadows.Length < 1)
			{
				return;
			}
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				crossShadows[(nint)num3].SetDrawEnable(enable);
				if (num4 + 1 >= crossShadows.Length)
				{
					break;
				}
				num3 = (uint)(num4 + 1);
				num4++;
			}
		}

		public void RequestEnableDirectionalShadow(bool enable)
		{
			m_RequestedDrawDirectionalShadow = enable;
		}

		public void SetDirectionalShadowData(float width, float height, bool isAdjustShadow, global::UnityEngine.Color color, bool isAdjustShadowAlpha)
		{
			CharacterDirectionalShadow[] directionalShadows = m_DirectionalShadows;
			if (directionalShadows.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				CharacterDirectionalShadow characterDirectionalShadow = directionalShadows[(nint)num];
				if (characterDirectionalShadow != null)
				{
					characterDirectionalShadow.SetPropertyData(width, height, isAdjustShadow, color, isAdjustShadowAlpha);
				}
				if (num + 1L >= directionalShadows.Length)
				{
					break;
				}
				num++;
			}
		}

		public void SetDirectionalShadowMaterial(global::UnityEngine.Material material)
		{
			CharacterDirectionalShadow[] directionalShadows = m_DirectionalShadows;
			if (directionalShadows.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				CharacterDirectionalShadow characterDirectionalShadow = directionalShadows[(nint)num];
				if (characterDirectionalShadow != null)
				{
					characterDirectionalShadow.SetMaterial(material);
				}
				if (num + 1L >= directionalShadows.Length)
				{
					break;
				}
				num++;
			}
		}

		private void SetEnableDirectionalShadow(bool enableDirectionalShadow)
		{
			int num = BoneNames.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				CharacterCrossShadow[] crossShadows = m_CrossShadows;
				if ((uint)num2 >= (uint)crossShadows.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CharacterDirectionalShadow[] directionalShadows = m_DirectionalShadows;
				if ((uint)num2 >= (uint)directionalShadows.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CharacterCrossShadow characterCrossShadow = crossShadows[(nint)num2];
				CharacterDirectionalShadow characterDirectionalShadow = directionalShadows[(nint)num2];
				if (characterCrossShadow != null && characterCrossShadow.gameObject.activeSelf == enableDirectionalShadow)
				{
					characterCrossShadow.gameObject.SetActive(!enableDirectionalShadow);
				}
				if (characterDirectionalShadow != null && characterCrossShadow.gameObject.activeSelf != enableDirectionalShadow)
				{
					characterDirectionalShadow.gameObject.SetActive(enableDirectionalShadow);
				}
				if ((uint)num == num2 + 1L)
				{
					break;
				}
				num2++;
			}
		}

		private void OnBeginRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera[] cameras)
		{
			bool requestedDrawDirectionalShadow = m_RequestedDrawDirectionalShadow;
			if (requestedDrawDirectionalShadow != m_PrevRequestDrawDirectionalSadow)
			{
				m_PrevRequestDrawDirectionalSadow = requestedDrawDirectionalShadow;
				SetEnableDirectionalShadow(requestedDrawDirectionalShadow);
			}
		}

		public void UpdateShadowDitherAlpha(float ditherAlpha)
		{
			if (m_CrossShadows == null)
			{
				if (m_DirectionalShadows != null)
				{
					FadeAlpha = ditherAlpha;
				}
			}
			else
			{
				FadeAlpha = ditherAlpha;
			}
		}
	}
}
