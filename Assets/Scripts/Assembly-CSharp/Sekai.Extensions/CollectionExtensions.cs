using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;

namespace Sekai.Extensions
{
	public static class CollectionExtensions
	{
		[global::JetBrains.Annotations.ContractAnnotationAttribute("ie:null => true; ie:notnull => false")]
		public static bool IsNullOrEmpty<T>(this global::System.Collections.Generic.ICollection<T> ie)
		{
			if (ie != null)
			{
				return ie.Count == 0;
			}
			return true;
		}

		[global::JetBrains.Annotations.ContractAnnotationAttribute("ie:null => true; ie:notnull => false")]
		public static bool IsNullOrEmpty<T>(this global::System.Collections.Generic.IEnumerable<T> ie)
		{
			if (ie != null)
			{
				return !ie.Any();
			}
			return true;
		}

		public static void ForEach<T>(this global::System.Collections.Generic.IEnumerable<T> ie, global::System.Action<T, int> action)
		{
			//IL_00dc: Expected VT, but got Obj
			foreach (var item in ie.Select((T x, int i) => new
			{
				X = x,
				Index = i
			}))
			{
				action(arg2: item.Index, arg1: item.X);
			}
		}

		public static void ForEach<T>(this global::System.Collections.Generic.IEnumerable<T> ie, global::System.Action<T> action)
		{
			ie.ForEach((T x, int _) =>
			{
				//IL_001d: Expected VT, but got Obj
				action(x);
			});
		}

		public static T RandomPick<T>(this global::System.Collections.Generic.List<T> ie)
		{
			if (ie.IsNullOrEmpty())
			{
				return default;
			}
			return ie[UnityEngine.Random.Range(0, ie.Count)];
		}

		public static T RandomPick<T>(this T[] ie)
		{
			if (ie.IsNullOrEmpty())
			{
				return default;
			}
			return ie[UnityEngine.Random.Range(0, ie.Length)];
		}

		public static T RandomPick<T>(this global::System.Collections.Generic.IEnumerable<T> source)
		{
			System.Random random = new System.Random();
			int num = source.Count();
			if (num != 0)
			{
				return source.ElementAt(random.Next(num));
			}
			throw new global::System.InvalidOperationException("Sequence contains no elements");
		}

		public static global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.IEnumerable<T>> Chunk<T>(this global::System.Collections.Generic.IReadOnlyCollection<T> source, int size)
		{
			global::System.Collections.Generic.IReadOnlyCollection<T> readOnlyCollection = default;
			int num = readOnlyCollection.Count;
			int num2 = num;
			int i = 0;
			int num3 = 0;
			int num4 = default;
			while (num3 < num)
			{
				yield return readOnlyCollection.Skip(num3).Take(num4);
				int num5 = num4;
				num = num2;
				int num6 = i;
				i = num5 + num6;
				num3 = num5 + num6;
			}
		}
	}
}
