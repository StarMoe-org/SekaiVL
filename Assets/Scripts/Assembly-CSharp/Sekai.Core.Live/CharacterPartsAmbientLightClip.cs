using System;
using Sekai.Timeline.Common;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class CharacterPartsAmbientLightClip : CharacterClip
	{
		[global::System.SerializableAttribute]
		public enum BlendMode
		{
			Screen,
			Multiply
		}

		public const int FlagCount = 9;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceColorBlend color = new global::Sekai.Timeline.Common.ReferenceColorBlend();

		[global::UnityEngine.SerializeField]
		private BlendMode blendMode;

		[global::UnityEngine.SerializeField]
		private bool face = true;

		[global::UnityEngine.SerializeField]
		private bool eye = true;

		[global::UnityEngine.SerializeField]
		private bool eyebrow = true;

		[global::UnityEngine.SerializeField]
		private bool eyelash = true;

		[global::UnityEngine.SerializeField]
		private bool eyehighlight = true;

		[global::UnityEngine.SerializeField]
		private bool hair = true;

		[global::UnityEngine.SerializeField]
		private bool body = true;

		[global::UnityEngine.SerializeField]
		private bool acc = true;

		[global::UnityEngine.SerializeField]
		private bool other = true;

		private bool[] _flags = new bool[9];

		public global::Sekai.Timeline.Common.ReferenceColorBlend Color => color;

		public BlendMode Mode => blendMode;

		public bool[] flags
		{
			get
			{
				bool[] array = _flags;
				int num = array.Length;
				array[0] = face;
				array[1] = eye;
				array[2] = eyebrow;
				array[3] = eyelash;
				array[4] = eyehighlight;
				array[5] = hair;
				array[6] = body;
				array[7] = acc;
				array[8] = other;
				return array;
			}
		}
	}
}
