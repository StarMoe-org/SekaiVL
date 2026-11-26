using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Core.Model
{
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "Sekai/Model/LipSyncExclude")]
	public class LipSyncExcludeShape : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private string[] lipSyncShapeNames;

		[global::UnityEngine.SerializeField]
		private string[] excludeShapeNames;

		private global::System.Collections.Generic.List<int> lipSyncMap;

		private global::System.Collections.Generic.List<int> excludeMap;

		private global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer;

		public LipSyncExcludeShape CreateInstance()
		{
			return UnityEngine.Object.Instantiate(this);
		}

		public void SetupShapeMap(global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer)
		{
			this.skinnedMeshRenderer = skinnedMeshRenderer;
			lipSyncMap = new global::System.Collections.Generic.List<int>();
			string[] array = lipSyncShapeNames;
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (skinnedMeshRenderer is null)
					{
						throw new global::System.NullReferenceException();
					}
					string blendShapeName = array[(nint)num2];
					int blendShapeIndex = skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex(blendShapeName);
					if (blendShapeIndex != -1)
					{
						lipSyncMap.Add(blendShapeIndex);
					}
					int num4 = array.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			excludeMap = new global::System.Collections.Generic.List<int>();
			string[] array2 = excludeShapeNames;
			int num5 = array2.Length;
			if (num5 < 1)
			{
				return;
			}
			long num6 = 0L;
			uint num7 = (uint)num5;
			while (true)
			{
				if ((uint)num6 >= num7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (skinnedMeshRenderer is null)
				{
					throw new global::System.NullReferenceException();
				}
				string blendShapeName2 = array2[(nint)num6];
				int blendShapeIndex2 = skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex(blendShapeName2);
				if (blendShapeIndex2 != -1)
				{
					excludeMap.Add(blendShapeIndex2);
				}
				int num8 = array2.Length;
				if (num6 + 1L >= num8)
				{
					break;
				}
				num6++;
				num7 = (uint)num8;
			}
		}

		private float GetMaxWeight(global::System.Collections.Generic.List<int> shapeList)
		{
			global::System.Collections.Generic.List<int>.Enumerator enumerator = shapeList.GetEnumerator();
			float num = 0f;
			try
			{
				while (enumerator.MoveNext())
				{
					int current = enumerator.Current;
					float blendShapeWeight = skinnedMeshRenderer.GetBlendShapeWeight(current);
					if (blendShapeWeight > num)
					{
						num = blendShapeWeight;
					}
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public void UpdateExclude()
		{
			float maxWeight = GetMaxWeight(lipSyncMap);
			if (maxWeight <= 0f)
			{
				return;
			}
			foreach (int item in excludeMap)
			{
				float blendShapeWeight = skinnedMeshRenderer.GetBlendShapeWeight(item);
				if (!(blendShapeWeight <= 0f))
				{
					skinnedMeshRenderer.SetBlendShapeWeight(item, (maxWeight / -100f + 1f) * (maxWeight / -100f + 1f) * blendShapeWeight);
				}
			}
		}
	}
}
