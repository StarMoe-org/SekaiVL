using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.Universal
{
	internal struct Fixed2<T> where T : struct
	{
		public T item1;

		public T item2;

		public unsafe T this[int index]
		{
			get
			{
				return System.Runtime.CompilerServices.Unsafe.Read<T>((byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref item1) + index * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>());
			}
			set
			{
				System.Runtime.CompilerServices.Unsafe.Write((byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref item1) + index * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>(), value);
			}
		}

		public Fixed2(T item1)
		{
			this.item1 = item1;
			this.item2 = item1;
		}

		public Fixed2(T item1, T item2)
		{
			this.item1 = item1;
			this.item2 = item2;
		}

		[global::System.Diagnostics.ConditionalAttribute("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private static void CheckRange(int index)
		{
		}
	}
}
