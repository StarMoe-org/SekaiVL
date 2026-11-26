using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class WaterEyePresetTable : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class TableItem
		{
			public string PresetId;

			public string DisplayName;

			public WaterEyePreset Preset;
		}

		[global::UnityEngine.SerializeField]
		private TableItem[] items;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Core.Live.WaterEyePresetTable.TableItem> Items => items;

		public TableItem ElementAt(int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				TableItem[] array = items;
				if (array.Length <= index)
				{
					return null;
				}
				return array[index];
			}
			return null;
		}
	}
}
