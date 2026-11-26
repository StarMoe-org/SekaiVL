using System;
using UnityEngine;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public struct CharacterWindVolumeParams
	{
		[global::UnityEngine.HeaderAttribute("―――― 全体 ――――")]
		[global::UnityEngine.HeaderAttribute("Weight (風全体のウェイト)")]
		[global::UnityEngine.TooltipAttribute("風全体の強さの倍率。0で無風になる")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float weight;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("根元の骨(〜_01)への風の効き。下げると形が崩れにくい")]
		[global::UnityEngine.HeaderAttribute("Root Bone Influence (揺れ骨01への影響度)")]
		public float rootBoneInfluence;

		[global::UnityEngine.RangeAttribute(0f, 100f)]
		[global::UnityEngine.TooltipAttribute("揺れる風の強さ。大きいほど激しくなびく")]
		[global::UnityEngine.HeaderAttribute("Strength (回転する風の強さ)")]
		[global::UnityEngine.HeaderAttribute("―――― メインの風 (揺らぐ風) ――――")]
		public float strength;

		[global::UnityEngine.RangeAttribute(0.1f, 350f)]
		[global::UnityEngine.HeaderAttribute("Period (風の周期)")]
		[global::UnityEngine.TooltipAttribute("揺れの周期(秒)。大きいほど穏やかに揺れる")]
		public float period;

		[global::UnityEngine.HeaderAttribute("Spin Period (風の回転の周期)")]
		[global::UnityEngine.TooltipAttribute("揺れ方向が回る周期(秒)。0で回転なし")]
		[global::UnityEngine.RangeAttribute(0f, 200f)]
		public float spinPeriod;

		[global::UnityEngine.HeaderAttribute("Period Randomness (周期の乱れ)")]
		[global::UnityEngine.TooltipAttribute("揺れの速さの不規則さ。0で一定、1で大きくばらつく")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float periodRandomness;

		[global::UnityEngine.HeaderAttribute("Amplitude (風の揺れ幅)")]
		[global::UnityEngine.TooltipAttribute("風向きのブレ幅。大きいほど暴れる")]
		[global::UnityEngine.RangeAttribute(0f, 30f)]
		public float amplitude;

		[global::UnityEngine.HeaderAttribute("Peak Distance (風の速度)")]
		[global::UnityEngine.TooltipAttribute("風の波の間隔。小さいほど細かく波打つ")]
		[global::UnityEngine.RangeAttribute(0.01f, 30f)]
		public float peakDistance;

		[global::UnityEngine.RangeAttribute(0f, 100f)]
		[global::UnityEngine.TooltipAttribute("一定方向へ流す風の強さ。風の流れを作る")]
		[global::UnityEngine.HeaderAttribute("Additional Wind Strength (追加の風の強さ)")]
		[global::UnityEngine.HeaderAttribute("―――― 追加の風 (一定方向の風) ――――")]
		public float additionalWindStrength;

		[global::UnityEngine.RangeAttribute(-180f, 180f)]
		[global::UnityEngine.TooltipAttribute("風の吹く向き(度)。0でワールド+Z方向")]
		[global::UnityEngine.HeaderAttribute("Additional Wind Angle (追加の風の角度)")]
		public float additionalWindAngle;

		public static CharacterWindVolumeParams Default => new CharacterWindVolumeParams
		{
			weight = 1f,
			rootBoneInfluence = 1f,
			strength = 100f,
			period = 2.8f,
			spinPeriod = 0.4f,
			amplitude = 0.4f,
			peakDistance = 0.4f,
			additionalWindStrength = 40.6f,
			additionalWindAngle = 75f
		};
	}
}
