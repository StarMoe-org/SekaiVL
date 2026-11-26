using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	[global::System.SerializableAttribute]
	public class BoneClothTarget : IDataHash, IBoneReplace
	{
		public enum ConnectionMode
		{
			Line,
			MeshAutomatic,
			MeshSequentialLoop,
			MeshSequentialNoLoop
		}

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Transform> rootList = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();

		[global::UnityEngine.SerializeField]
		private ConnectionMode connection;

		[global::UnityEngine.RangeAttribute(10f, 90f)]
		[global::UnityEngine.SerializeField]
		private float sameSurfaceAngle = 80f;

		private int[] parentIndexList;

		public int RootCount => rootList.Count;

		public ConnectionMode Connection => connection;

		public float SameSurfaceAngle => sameSurfaceAngle;

		public bool IsMeshConnection => (uint)(connection + -1) < 3u;

		public int GetDataHash()
		{
			return rootList.GetDataHash();
		}

		public void AddRoot(global::UnityEngine.Transform t)
		{
			rootList.Add(t);
		}

		public void ClearRoot()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = rootList;
			int count = list.Count;
			list.Clear();
		}

		public global::UnityEngine.Transform GetRoot(int index)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = rootList;
			if (list.Count > index)
			{
				return list[index];
			}
			return null;
		}

		public int GetRootIndex(global::UnityEngine.Transform root)
		{
			return rootList.IndexOf(root);
		}

		public void AddParentTransform()
		{
			if (rootList.Count < 1)
			{
				return;
			}
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> hashSet = new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>();
			foreach (global::UnityEngine.Transform root in rootList)
			{
				if ((bool)root && (bool)root.parent)
				{
					bool flag = hashSet.Add(root.parent);
				}
			}
			parentIndexList = new int[hashSet.Count];
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>.Enumerator enumerator2 = hashSet.GetEnumerator();
			int num = 0;
			long num2 = 0L;
			try
			{
				while (enumerator2.MoveNext())
				{
					global::UnityEngine.Transform current2 = enumerator2.Current;
					int num3 = ((!current2) ? (-1) : CreateSingleton<MagicaPhysicsManager>.Instance.Bone.AddBone(current2));
					int[] array = parentIndexList;
					if ((uint)num >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num2] = num3;
					num2 = (uint)(num + 1);
					num++;
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
		}

		public void RemoveParentTransform()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				int[] array = parentIndexList;
				if (array == null)
				{
					parentIndexList = null;
					return;
				}
				int num = array.Length;
				if (num == 0)
				{
					parentIndexList = null;
					return;
				}
				if (num < 1)
				{
					parentIndexList = null;
					return;
				}
				long num2 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num3 = array[(nint)num2];
					if ((uint)num3 >> 31 << 31 == 0)
					{
						bool flag = CreateSingleton<MagicaPhysicsManager>.Instance.Bone.RemoveBone(num3);
						array = parentIndexList;
					}
					num = array.Length;
					if (num2 + 1L >= num)
					{
						break;
					}
					num2++;
				}
				parentIndexList = null;
			}
			else
			{
				parentIndexList = null;
			}
		}

		public void ResetFuturePredictionParentTransform()
		{
			int[] array = parentIndexList;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num == 0 || num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num3 = array[(nint)num2];
				if ((uint)num3 >> 31 << 31 == 0)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Bone.ResetFuturePrediction(num3);
					array = parentIndexList;
				}
				num = array.Length;
				if (num2 + 1L >= num)
				{
					break;
				}
				num2++;
			}
		}

		public void ChangeUnityPhysicsCount(bool sw)
		{
			int[] array = parentIndexList;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num == 0 || num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num3 = array[(nint)num2];
				if ((uint)num3 >> 31 << 31 == 0)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Bone.ChangeUnityPhysicsCount(num3, sw);
					array = parentIndexList;
				}
				num = array.Length;
				if (num2 + 1L >= num)
				{
					break;
				}
				num2++;
			}
		}

		public void ReplaceBone<T>(global::System.Collections.Generic.Dictionary<T, global::UnityEngine.Transform> boneReplaceDict) where T : class
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = rootList;
			for (int num = 0; num < list.Count; num++)
			{
				list[num] = MeshUtility.GetReplaceBone(list[num], boneReplaceDict);
				list = rootList;
			}
		}

		public global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> GetUsedBones()
		{
			return new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>(rootList);
		}
	}
}
