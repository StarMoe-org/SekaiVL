using System;
using System.Collections.Generic;
using NaughtyAttributes;
using Sekai.Rendering.Utility.System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteAlways]
	public class LiveMonitorManager : global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>
	{
		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private bool isActive;

		public global::UnityEngine.RenderTexture mainCameraRenderTexture;

		public global::UnityEngine.RenderTexture subCameraRenderTexture;

		public global::System.Action OnChangedMonitorStatus;

		private bool _isUpdateLocalTime;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private float time;

		public bool isForceUseAnotherCutSubCamera;

		public void Begin()
		{
			isActive = true;
		}

		public void End()
		{
			isActive = false;
		}

		public void SetTime(float time)
		{
			this.time = time;
			_isUpdateLocalTime = true;
		}

		public bool GetIsUpdateLocalTime()
		{
			return _isUpdateLocalTime;
		}

		private void LateUpdate()
		{
			if (!isActive)
			{
				return;
			}
			foreach (LiveMonitor instance in LiveMonitorCache.Instances)
			{
				if (instance == null)
				{
					return;
				}
				instance.time = time;
				instance.Execute();
			}
			_isUpdateLocalTime = false;
		}

		public bool IsMonitorExist(LiveMonitor.ImageType type)
		{
			return LiveMonitorCache.Instances.Any((LiveMonitor x) => x != null && x.gameObject.activeInHierarchy && x.Type == type);
		}

		public bool IsRequestSubCameraRendering()
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Core.LiveMonitor>.Enumerator enumerator = LiveMonitorCache.Instances.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					LiveMonitor current = enumerator.Current;
					if (current == null || !current.gameObject.activeInHierarchy || current.Type != LiveMonitor.ImageType.SubCamera)
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		public bool IsUpdateMainCameraRenderTexture()
		{
			if (!(mainCameraRenderTexture == null))
			{
				if (mainCameraRenderTexture.width != global::UnityEngine.Screen.width)
				{
					return true;
				}
				return mainCameraRenderTexture.height != global::UnityEngine.Screen.height;
			}
			return true;
		}

		public bool IsUpdateSubCameraRenderTexture()
		{
			return subCameraRenderTexture == null;
		}

		public global::UnityEngine.RenderTexture CreateMainCameraRenderTexture(int width, int height, int depth)
		{
			ReleaseMainCameraRenderTexture();
			mainCameraRenderTexture = new global::UnityEngine.RenderTexture(width, height, depth);
			bool flag = mainCameraRenderTexture.Create();
			return mainCameraRenderTexture;
		}

		public void ReleaseMainCameraRenderTexture()
		{
			if (!(mainCameraRenderTexture == null))
			{
				mainCameraRenderTexture.Release();
				mainCameraRenderTexture = null;
			}
		}

		public global::UnityEngine.RenderTexture CreateSubCameraRenderTexture(SubCameraResolution resolution, int width = 256, int height = 128)
		{
			ReleaseSubCameraRenderTexture();
			subCameraRenderTexture = new global::UnityEngine.RenderTexture((resolution != SubCameraResolution.Custom) ? 256 : width, (resolution != SubCameraResolution.Custom) ? 128 : height, 24);
			bool flag = subCameraRenderTexture.Create();
			return subCameraRenderTexture;
		}

		public void ReleaseSubCameraRenderTexture()
		{
			if (!(subCameraRenderTexture == null))
			{
				subCameraRenderTexture.Release();
				subCameraRenderTexture = null;
			}
		}

		public void Refresh()
		{
			foreach (LiveMonitor instance in LiveMonitorCache.Instances)
			{
				if (!(instance == null))
				{
					instance.Execute();
				}
			}
		}

		public override bool IsDontDestroy()
		{
			return false;
		}

		public void Destroy()
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(this);
		}
	}
}
