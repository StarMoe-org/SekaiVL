using System;
using Sekai.Core;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class MeshBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[CustomLabel("演出メッシュ")]
		public global::UnityEngine.GameObject prefab;

		[CustomLabel("キャラクター配置番号")]
		public int characterID = -1;

		[CustomLabel("始点固定")]
		public bool fixedStartingPoint;

		[CustomLabel("Color")]
		public global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[CustomLabel("Intensity")]
		public float intensity = 1f;

		[CustomLabel("オフセット")]
		public global::UnityEngine.Vector3 offset;

		[CustomLabel("スケール")]
		public global::UnityEngine.Vector3 scale = global::UnityEngine.Vector3.one;

		private global::UnityEngine.GameObject go;

		private global::UnityEngine.Transform target;

		private global::UnityEngine.Vector3 targetScale;

		private global::Sekai.Core.ShaderProperty[] properties;

		public override void OnPlayableCreate(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableCreate(playable);
			if (prefab != null)
			{
				go = UnityEngine.Object.Instantiate(prefab, (UnityEngine.Transform)null);
				go.hideFlags = global::UnityEngine.HideFlags.DontSave;
			}
			if (go != null)
			{
				properties = go.GetComponentsInChildren<global::Sekai.Core.ShaderProperty>();
				go.SetActive(value: false);
			}
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableDestroy(playable);
			if (go != null)
			{
				UnityEngine.Object.DestroyImmediate(go);
			}
			properties = new global::Sekai.Core.ShaderProperty[0];
		}

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStart(playable);
			if (go != null && !global::UnityEngine.Application.isPlaying)
			{
				SetTarget(FindCharacterPositionNote(characterID), targetScale);
			}
		}

		public void SetParent(global::UnityEngine.Transform parent)
		{
			if (!(parent == null) && !(go == null))
			{
				target = parent;
				if (!fixedStartingPoint)
				{
					go.transform.SetParent(parent);
				}
				go.transform.localPosition = global::UnityEngine.Vector3.zero;
				go.transform.localRotation = global::UnityEngine.Quaternion.identity;
			}
		}

		public void SetTarget(global::UnityEngine.Transform target, global::UnityEngine.Vector3 targetScale)
		{
			if (!(target == null))
			{
				if (go == null)
				{
					this.target = null;
					this.targetScale = global::UnityEngine.Vector3.one;
					return;
				}
				this.target = target;
				global::UnityEngine.GameObject gameObject = go;
				this.targetScale = targetScale;
				bool flag = fixedStartingPoint;
				global::UnityEngine.Transform transform = gameObject.transform;
				if (flag)
				{
					SetTransform(transform, offset, scale);
					return;
				}
				transform.SetParent(target);
				go.transform.localPosition = global::UnityEngine.Vector3.zero;
				go.transform.localRotation = global::UnityEngine.Quaternion.identity;
			}
			else
			{
				this.target = null;
				this.targetScale = global::UnityEngine.Vector3.one;
			}
		}

		private global::UnityEngine.Transform FindCharacterPositionNote(int id)
		{
			if ((uint)id >> 31 << 31 == 0)
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.Find("Character" + (int)id);
				if (gameObject == null)
				{
					return null;
				}
				global::Sekai.Core.CharacterModel component = gameObject.GetComponent<global::Sekai.Core.CharacterModel>();
				if (component == null)
				{
					return null;
				}
				return component.PositionNote;
			}
			return null;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (!(go == null))
			{
				SetTransform(go.transform, offset, scale);
				SetProperty(default, 0f);
				go.SetActive(value: true);
			}
		}

		private void SetTransform(global::UnityEngine.Transform transform, global::UnityEngine.Vector3 targetPosition, global::UnityEngine.Vector3 targetScale)
		{
			float num;
			float num2;
			float z;
			if (!fixedStartingPoint)
			{
				global::UnityEngine.Transform parent = transform.parent;
				if (fixedStartingPoint)
				{
					num = this.targetScale.x;
					num2 = this.targetScale.y;
					z = this.targetScale.z;
				}
				else
				{
					global::UnityEngine.Vector3 lossyScale = parent.lossyScale;
					float x = lossyScale.x;
					float y = lossyScale.y;
					z = lossyScale.z;
					num2 = y;
					num = x;
				}
			}
			else
			{
				num = this.targetScale.x;
				num2 = this.targetScale.y;
				z = this.targetScale.z;
			}
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = targetScale.x / num,
				y = targetScale.y / num2,
				z = targetScale.z / z
			};
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = targetPosition.x / num,
				y = targetPosition.y / num2,
				z = targetPosition.z / z
			};
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			if (!(go == null))
			{
				go.SetActive(value: false);
			}
		}

		public void SetProperty(global::UnityEngine.Color color, float intensity)
		{
			if (properties.IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.Core.ShaderProperty[] array = properties;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.Core.ShaderProperty shaderProperty = array[(nint)num];
				shaderProperty.Color = color;
				shaderProperty.Intensity = intensity;
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void FollowingCharacter()
		{
			if (!(target == null) && fixedStartingPoint)
			{
				global::UnityEngine.Transform transform = go.transform;
				global::UnityEngine.Vector3 position = go.transform.position;
				global::UnityEngine.Vector3 position2 = target.position;
				float z;
				float y;
				float x;
				if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 1E-05f)
				{
					float num = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					float num2 = (position.y - position2.y) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					z = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					y = num2;
					x = num;
				}
				else
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
				}
				transform.up = new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
			}
		}
	}
}
