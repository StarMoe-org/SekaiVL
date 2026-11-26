using System;
using Sekai.Core.Live.CharacterWaterEye;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class WaterEyePreset : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class BaseEyeMaterialData : global::Sekai.Core.Live.CharacterWaterEye.IEyeMaterialPreset
		{
			[field: global::UnityEngine.SerializeField]
			public global::UnityEngine.Texture DistortionTex { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionTexTilingX { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionTexTilingY { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionScrollSpeed { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionScrollX { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionScrollY { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionFPS { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionIntensity { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionIntensityX { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionIntensityY { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionOffsetX { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionOffsetY { get; set; }

			public void CopyFrom(global::UnityEngine.Material material)
			{
				DistortionTex = material.GetTexture(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionTex);
				DistortionTexTilingX = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionTexTilingX);
				DistortionTexTilingY = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionTexTilingY);
				DistortionScrollSpeed = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionScrollSpeed);
				DistortionScrollX = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionScrollX);
				DistortionScrollY = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionScrollY);
				DistortionFPS = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionFPS);
				DistortionIntensity = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensity);
				DistortionIntensityX = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensityX);
				DistortionIntensityY = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensityY);
				DistortionOffsetX = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionOffsetX);
				DistortionOffsetY = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionOffsetY);
			}
		}

		[global::System.SerializableAttribute]
		public class HighlightEyeMaterialData : global::Sekai.Core.Live.CharacterWaterEye.IHighlightMaterialPreset
		{
			[field: global::UnityEngine.SerializeField]
			public global::UnityEngine.Texture DistortionTex { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionTexTilingX { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionTexTilingY { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionScrollSpeed { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionScrollX { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionScrollY { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionFPS { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionIntensity { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionIntensityX { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionIntensityY { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionOffsetX { get; set; }

			[field: global::UnityEngine.SerializeField]
			public float DistortionOffsetY { get; set; }

			public void CopyFrom(global::UnityEngine.Material material)
			{
				DistortionTex = material.GetTexture(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionTex);
				DistortionTexTilingX = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionTexTilingX);
				DistortionTexTilingY = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionTexTilingY);
				DistortionScrollSpeed = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionScrollSpeed);
				DistortionScrollX = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionScrollX);
				DistortionScrollY = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionScrollY);
				DistortionFPS = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionFPS);
				DistortionIntensity = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensity);
				DistortionIntensityX = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensityX);
				DistortionIntensityY = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensityY);
				DistortionOffsetX = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionOffsetX);
				DistortionOffsetY = material.GetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionOffsetY);
			}
		}

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private bool isReadOnly;

		[global::UnityEngine.SerializeField]
		private BaseEyeMaterialData baseEyeMaterial = new BaseEyeMaterialData();

		[global::UnityEngine.SerializeField]
		private HighlightEyeMaterialData highlightEyeMaterial = new HighlightEyeMaterialData();

		public BaseEyeMaterialData BaseEyeMaterial => baseEyeMaterial;

		public HighlightEyeMaterialData HighlightEyeMaterial => highlightEyeMaterial;

		public bool IsReadOnly => isReadOnly;

		public void CopyFrom(global::UnityEngine.Material baseMaterial, global::UnityEngine.Material highlightMaterial)
		{
			baseEyeMaterial.CopyFrom(baseMaterial);
			highlightEyeMaterial.CopyFrom(highlightMaterial);
		}
	}
}
