using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public class ModelController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.GameObject> characterList = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();

		[global::UnityEngine.SerializeField]
		private float slowTime = 0.1f;

		private bool slow;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void AnimatorAction(global::System.Action<global::UnityEngine.Animator> act)
		{
			foreach (global::UnityEngine.GameObject character in characterList)
			{
				if ((bool)character && character.activeInHierarchy)
				{
					global::UnityEngine.Animator component = character.GetComponent<global::UnityEngine.Animator>();
					if ((bool)component)
					{
						act(component);
					}
				}
			}
		}

		private void ClothAction(global::System.Action<global::MagicaCloth.BaseCloth> act)
		{
			foreach (global::UnityEngine.GameObject character in characterList)
			{
				if (!character || !character.activeInHierarchy)
				{
					continue;
				}
				BaseCloth[] componentsInChildren = character.GetComponentsInChildren<BaseCloth>(includeInactive: true);
				if (componentsInChildren == null)
				{
					continue;
				}
				int num = componentsInChildren.Length;
				if (num < 1)
				{
					continue;
				}
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (act == null)
					{
						throw new global::System.NullReferenceException();
					}
					act(componentsInChildren[(nint)num2]);
					int num4 = componentsInChildren.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
		}

		public void OnNextButton()
		{
			AnimatorAction((global::UnityEngine.Animator ani) =>
			{
				ani.SetTrigger("Next");
			});
		}

		public void OnBackButton()
		{
			AnimatorAction((global::UnityEngine.Animator ani) =>
			{
				ani.SetTrigger("Back");
			});
		}

		public void OnSlowButton()
		{
			bool flag = slow;
			slow = (byte)(sbyte)((flag ? 1u : 0u) ^ 1u) != 0;
			float timeScale = ((!flag) ? slowTime : 1f);
			AnimatorAction((global::UnityEngine.Animator ani) =>
			{
				ani.speed = timeScale;
			});
			ClothAction((BaseCloth cloth) =>
			{
				cloth.SetTimeScale(timeScale);
			});
		}

		public void OnActiveButton()
		{
			ClothAction((BaseCloth cloth) =>
			{
				global::UnityEngine.GameObject gameObject = cloth.gameObject;
				bool activeSelf = cloth.gameObject.activeSelf;
				if (gameObject is null)
				{
					throw new global::System.NullReferenceException();
				}
				gameObject.SetActive(!activeSelf);
			});
		}
	}
}
