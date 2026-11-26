using System;
using System.Collections.Generic;
using CP;
using DG.Tweening;
using Sekai.Live;
using Sekai.LivePerformance;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class FarAvatarGroup : global::UnityEngine.MonoBehaviour
	{
		public class CloneAvatar
		{
			public global::UnityEngine.GameObject Avatar;

			private global::UnityEngine.MaterialPropertyBlock block;

			private int colorId;

			public global::UnityEngine.MeshFilter MeshFilter { get; private set; }

			public global::UnityEngine.MeshRenderer Renderer { get; private set; }

			public void Setup(global::UnityEngine.GameObject avatar)
			{
				Avatar = avatar;
				MeshFilter = avatar.GetComponentInChildren<global::UnityEngine.MeshFilter>();
				Renderer = avatar.GetComponentInChildren<global::UnityEngine.MeshRenderer>();
				colorId = global::UnityEngine.Shader.PropertyToID("_LightColor");
				block = new global::UnityEngine.MaterialPropertyBlock();
				Renderer.GetPropertyBlock(block);
				ChangeRandomColor();
			}

			public void ChangeRandomColor()
			{
				ChangeColor(PenlightColorData.GetRandom());
			}

			public void ChangeColor(PenlightColorData colorData)
			{
				Renderer.GetPropertyBlock(block);
				block.SetColor(colorId, colorData.MasterPenlightColor.Color);
				Renderer.SetPropertyBlock(block);
			}
		}

		public class CloneAvatarGroup
		{
			public global::UnityEngine.Transform Root;

			public float JumpVelocity;

			public float JumpTime;
		}

		private const int OriginalModelCount = 7;

		private const int CloneModelCount = 3000;

		private const int MeshBakingFrameDivision = 2;

		private global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarBaseAvatar> baseAvatars = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarBaseAvatar>();

		private global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar> cloneAvatars = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar>();

		private global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatarGroup> cloneAvatarsGroups = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatarGroup>();

		private global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar> activeAvatars = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar>();

		private VirtualLiveController controller;

		private float jumpPower;

		private float jumpGravity;

		private float jumpBaseHeight;

		private bool isJumpMode;

		private float jumpCpuRandomTimeMin;

		private float jumpCpuRandomTimeMax;

		private float autoJumpRandomness;

		private bool? penlightVisibleOverride;

		private float JumpCpuRandomTime => UnityEngine.Random.Range(jumpCpuRandomTimeMin, jumpCpuRandomTimeMax);

		public void Setup(VirtualLiveController controller)
		{
			this.controller = controller;
			CreateOriginal();
			CreateClone();
			jumpBaseHeight = transform.position.y;
		}

		private void CreateOriginal()
		{
			global::UnityEngine.GameObject prefab = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Core/VirtualLive/Prefab/FarAvatar");
			string[] array = new string[4] { "low_right", "low_right", "low_right", "low_right" };
			int num = 0;
			int num2 = 0;
			while (true)
			{
				FarBaseAvatar component = global::CP.GameObjectUtility.Instantiate(prefab, transform).GetComponent<FarBaseAvatar>();
				int num3 = array.Length;
				int num4 = num;
				int num5 = num;
				int num6 = num3;
				int num7 = num5;
				if ((uint)(num4 - num6 switch
				{
					0 => 0, 
					-1 => -num7, 
					_ => num7 / num6, 
				} * num3) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (component is null)
				{
					throw new global::System.NullReferenceException();
				}
				int num8 = num;
				int num9 = num;
				int num10 = num3;
				int num11 = num9;
				component.Setup(array[num8 - num10 switch
				{
					0 => 0, 
					-1 => -num11, 
					_ => num11 / num10, 
				} * num3], (float)num2 / 6f, num);
				baseAvatars.Add(component);
				CloneAvatarGroup cloneAvatarGroup = new CloneAvatarGroup();
				cloneAvatarGroup.Root = new global::UnityEngine.GameObject("Clone" + num).transform;
				global::UnityEngine.Transform root = cloneAvatarGroup.Root;
				cloneAvatarGroup.JumpVelocity = 0f;
				root.SetPositionAndRotation(transform.position, transform.rotation);
				cloneAvatarGroup.Root.SetParent(transform);
				cloneAvatarsGroups.Add(cloneAvatarGroup);
				if (num + 1 >= 7)
				{
					break;
				}
				num2 = num + 1;
				num++;
			}
		}

		private void CreateClone()
		{
			global::UnityEngine.GameObject prefab = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Core/VirtualLive/Prefab/FarCloneAvatar");
			int num = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarBaseAvatar> list = baseAvatars;
				global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatarGroup> list2 = cloneAvatarsGroups;
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int count = list.Count;
				int num2 = num;
				int num3 = num;
				int num4 = count;
				int num5 = num3;
				global::UnityEngine.GameObject avatar = global::CP.GameObjectUtility.Instantiate(prefab, list2[num2 - num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				} * count].Root);
				CloneAvatar cloneAvatar = new CloneAvatar();
				cloneAvatar.Setup(avatar);
				global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarBaseAvatar> list3 = baseAvatars;
				int count2 = list3.Count;
				global::UnityEngine.MeshFilter meshFilter = cloneAvatar.MeshFilter;
				int num6 = num;
				int num7 = num;
				int num8 = count2;
				int num9 = num7;
				meshFilter.sharedMesh = list3[num6 - num8 switch
				{
					0 => 0, 
					-1 => -num9, 
					_ => num9 / num8, 
				} * count2].BakedMesh;
				global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarBaseAvatar> list4 = baseAvatars;
				int count3 = list4.Count;
				global::UnityEngine.MeshRenderer renderer = cloneAvatar.Renderer;
				int num10 = num;
				int num11 = num;
				int num12 = count3;
				int num13 = num11;
				renderer.sharedMaterial = list4[num10 - num12 switch
				{
					0 => 0, 
					-1 => -num13, 
					_ => num13 / num12, 
				} * count3].Material;
				cloneAvatar.Avatar.SetActive(value: false);
				cloneAvatars.Add(cloneAvatar);
				if (num + 1 == 3000)
				{
					break;
				}
				num++;
			}
		}

		public void InitializeFarAvatars()
		{
			int num = 0;
			while (true)
			{
				global::UnityEngine.Transform transform = cloneAvatars[num].Avatar.transform;
				global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarBaseAvatar> list = baseAvatars;
				global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatarGroup> list2 = cloneAvatarsGroups;
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int count = list.Count;
				int num2 = num;
				int num3 = num;
				int num4 = count;
				int num5 = num3;
				transform.SetParent(list2[num2 - num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				} * count].Root);
				cloneAvatars[num].Avatar.SetActive(value: false);
				if (num + 1 == 3000)
				{
					break;
				}
				num++;
			}
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar> list3 = activeAvatars;
			int count2 = list3.Count;
			list3.Clear();
		}

		public global::UnityEngine.Transform Relayout(global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 centerPosition, int index)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar> list = cloneAvatars;
			if (list.Count > index)
			{
				global::UnityEngine.GameObject avatar = list[index].Avatar;
				avatar.SetActive(value: true);
				avatar.transform.position = position;
				avatar.transform.LookAt(centerPosition);
				global::UnityEngine.Transform transform = avatar.transform;
				global::UnityEngine.Vector3 position2 = transform.position;
				float num = UnityEngine.Random.Range(-0.2f, 0.2f);
				float num2 = UnityEngine.Random.Range(-0.2f, 0.2f);
				float num3 = UnityEngine.Random.Range(-0.2f, 0.2f);
				transform.position = new global::UnityEngine.Vector3
				{
					x = position2.x + num,
					y = position2.y + num2,
					z = position2.z + num3
				};
				global::UnityEngine.Transform transform2 = avatar.transform;
				global::UnityEngine.Vector3 eulerAngles = transform2.eulerAngles;
				float num4 = UnityEngine.Random.Range(-10f, 10f);
				transform2.eulerAngles = new global::UnityEngine.Vector3
				{
					x = eulerAngles.x + 0f,
					y = eulerAngles.y + num4,
					z = eulerAngles.z + 0f
				};
				global::UnityEngine.Transform transform3 = avatar.transform;
				global::UnityEngine.Vector3 position3 = avatar.transform.position;
				global::UnityEngine.Vector3 position4 = avatar.transform.position;
				float heightFarAvatarOffset = controller.BootData.VirtualLiveSettingData.HeightFarAvatarOffset;
				global::UnityEngine.Vector3 position5 = avatar.transform.position;
				transform3.position = new global::UnityEngine.Vector3
				{
					x = position3.x,
					y = position4.y + heightFarAvatarOffset,
					z = position5.z
				};
				global::UnityEngine.Transform transform4 = avatar.transform;
				global::UnityEngine.Vector3 position6 = transform4.position;
				float x = global::UnityEngine.Vector3.up.x;
				float y = global::UnityEngine.Vector3.up.y;
				float z = global::UnityEngine.Vector3.up.z;
				transform4.position = new global::UnityEngine.Vector3
				{
					x = position6.x - x * 0.2f,
					y = position6.y - y * 0.2f,
					z = position6.z - z * 0.2f
				};
				VirtualLiveStageSettings stageSettings = controller.VlResource.GetStageSettings(controller.Stage.CurrentStageModel.StageInfo.Id);
				if (avatar.activeSelf && stageSettings.CheckAvatarPositionIsActive(avatar.transform.position))
				{
					global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar> list2 = cloneAvatars;
					activeAvatars.Add(list2[index]);
				}
				bool? flag = penlightVisibleOverride;
				int num5 = (((!flag.HasValue) ? stageSettings.IsViewFarAvatarPenlight : (flag == true)) ? 1 : 0);
				cloneAvatars[index].Renderer.enabled = num5 != 0;
				return avatar.transform;
			}
			return null;
		}

		public global::UnityEngine.GameObject GetAvatar(int index)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar> list = cloneAvatars;
			if (list.Count > index)
			{
				return list[index].Avatar;
			}
			return null;
		}

		public void SetPenlightVisible(bool visible)
		{
			bool? flag = null;
			flag = visible;
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar> list = cloneAvatars;
			penlightVisibleOverride = flag;
			foreach (CloneAvatar item in list)
			{
				if (item.Avatar.activeSelf)
				{
					item.Renderer.enabled = visible;
				}
			}
		}

		public void ResetPenlightVisibleOverride()
		{
			VirtualLiveController virtualLiveController = controller;
			penlightVisibleOverride = null;
			VirtualLiveStageSettings stageSettings = virtualLiveController.VlResource.GetStageSettings(controller.Stage.CurrentStageModel.StageInfo.Id);
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar> list = cloneAvatars;
			bool isViewFarAvatarPenlight = stageSettings.IsViewFarAvatarPenlight;
			foreach (CloneAvatar item in list)
			{
				if (item.Avatar.activeSelf)
				{
					item.Renderer.enabled = isViewFarAvatarPenlight;
				}
			}
		}

		public void StartJumpMode(float powerMin, float powerMax, float gravity, float cpuRandomTimeMin, float cpuRandomTimeMax, float autoJumpRandomness)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatarGroup> list = cloneAvatarsGroups;
			isJumpMode = true;
			jumpPower = powerMax;
			jumpGravity = gravity;
			jumpCpuRandomTimeMin = cpuRandomTimeMin;
			jumpCpuRandomTimeMax = cpuRandomTimeMax;
			this.autoJumpRandomness = autoJumpRandomness;
			for (int num = 0; num < list.Count; num++)
			{
				float num2 = jumpPower;
				Jump(num2 + UnityEngine.Random.Range(-num2 * autoJumpRandomness, 0f), num);
				cloneAvatarsGroups[num].JumpTime = UnityEngine.Random.Range(jumpCpuRandomTimeMin, jumpCpuRandomTimeMax);
				list = cloneAvatarsGroups;
			}
		}

		public void FinishJumpMode()
		{
			if (isJumpMode)
			{
				isJumpMode = false;
			}
		}

		private float GetRandomJumpPower(float power, float randomness)
		{
			return UnityEngine.Random.Range(-power * randomness, 0f) + power;
		}

		public void Jump(float power, int index)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatarGroup> list = cloneAvatarsGroups;
			if (list.Count > index)
			{
				list[index].JumpVelocity = power;
			}
		}

		private void UpdateJump()
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatarGroup> list = cloneAvatarsGroups;
			for (int num = 0; num < list.Count; num++)
			{
				if (isJumpMode)
				{
					CloneAvatarGroup cloneAvatarGroup = list[num];
					cloneAvatarGroup.JumpTime -= global::UnityEngine.Time.deltaTime;
					if (cloneAvatarsGroups[num].JumpTime <= 0f)
					{
						float num2 = jumpPower;
						Jump(num2 + UnityEngine.Random.Range(autoJumpRandomness * -num2, 0f), num);
						cloneAvatarsGroups[num].JumpTime = UnityEngine.Random.Range(jumpCpuRandomTimeMin, jumpCpuRandomTimeMax);
					}
				}
				CloneAvatarGroup cloneAvatarGroup2 = cloneAvatarsGroups[num];
				cloneAvatarGroup2.JumpVelocity -= jumpGravity * global::UnityEngine.Time.deltaTime;
				global::UnityEngine.Vector3 position = cloneAvatarsGroups[num].Root.position;
				float jumpVelocity = cloneAvatarsGroups[num].JumpVelocity;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num3 = jumpBaseHeight;
				if (position.y + jumpVelocity * deltaTime <= num3)
				{
					cloneAvatarsGroups[num].JumpVelocity = 0f;
					num3 = jumpBaseHeight;
				}
				cloneAvatarsGroups[num].Root.position = new global::UnityEngine.Vector3
				{
					x = position.x,
					y = ((!(position.y + jumpVelocity * deltaTime > num3)) ? num3 : (position.y + jumpVelocity * deltaTime)),
					z = position.z
				};
				list = cloneAvatarsGroups;
			}
		}

		private void Update()
		{
			UpdateJump();
		}

		private void LateUpdate()
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarBaseAvatar> list = baseAvatars;
			int num = 0;
			bool flag = false;
			while (num < list.Count)
			{
				if ((global::UnityEngine.Time.frameCount & 1) != 0 == flag)
				{
					baseAvatars[num].BakeMesh();
				}
				list = baseAvatars;
				int num2 = num + 1;
				flag = !flag;
				num = num2;
			}
		}

		public void ChangeMotion(global::Sekai.MasterAvatarMotion motion, float fadeTime = 0f)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarBaseAvatar> list = baseAvatars;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].ChangeMotion(motion, fadeTime);
				list = baseAvatars;
			}
		}

		public void StartAdjustRhythm()
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarBaseAvatar> list = baseAvatars;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].StartAdjustRhythm();
				list = baseAvatars;
			}
		}

		public void UpdateRhythm(global::Sekai.Live.MusicScoreInfo info, AvatarEvent performanceEvent)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarBaseAvatar> list = baseAvatars;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].UpdateRhythm(info, performanceEvent);
				list = baseAvatars;
			}
		}

		public void UpdateRhythm(global::Sekai.Live.MusicScoreInfo info, global::Sekai.LivePerformance.AvatarBehaviour.EventData timelineEvent)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarBaseAvatar> list = baseAvatars;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].UpdateRhythm(info, timelineEvent);
				list = baseAvatars;
			}
		}

		public void EndAdjustRhythm()
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarBaseAvatar> list = baseAvatars;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].EndAdjustRhythm();
				list = baseAvatars;
			}
		}

		public void ChangePenlightColor(PenlightColorData colorData, float start, float end, float offset)
		{
			UnityEngine.Random.InitState(0);
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar> list = cloneAvatars;
			for (int num = 0; num < list.Count; num++)
			{
				float value = UnityEngine.Random.value;
				if (value >= start && value <= end)
				{
					CloneAvatar avatar = cloneAvatars[num];
					DG.Tweening.Tween tween = global::DG.Tweening.DOVirtual.DelayedCall(UnityEngine.Random.Range(0f, offset), () =>
					{
						avatar?.ChangeColor(colorData);
					});
				}
				list = cloneAvatars;
			}
		}

		public void ChangePenlightRandomColor(global::Sekai.UnitType unitType, float start, float end, float offset)
		{
			UnityEngine.Random.InitState(0);
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar> list = cloneAvatars;
			for (int num = 0; num < list.Count; num++)
			{
				float value = UnityEngine.Random.value;
				if (value >= start && value <= end)
				{
					CloneAvatar avatar = cloneAvatars[num];
					DG.Tweening.Tween tween = global::DG.Tweening.DOVirtual.DelayedCall(UnityEngine.Random.Range(0f, offset), () =>
					{
						avatar?.ChangeColor(PenlightColorData.GetRandom(unitType));
					});
				}
				list = cloneAvatars;
			}
		}

		private global::UnityEngine.GameObject GetRandomActiveAvatar()
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar> list = activeAvatars;
			int count = list.Count;
			if (count >= 1)
			{
				return list[UnityEngine.Random.Range(0, count)].Avatar;
			}
			return null;
		}
	}
}
