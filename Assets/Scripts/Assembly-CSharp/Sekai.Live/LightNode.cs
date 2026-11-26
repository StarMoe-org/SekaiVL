using System;
using System.Collections.Generic;
using Sekai.Core;
using Sekai.Core.Setup3DUtility;
using Sekai.Rendering.Setup3DUtility;
using Sekai.Scripts.Core.Common.Setup3D;
using UnityEngine;

namespace Sekai.Live
{
	public class LightNode : NodeBase
	{
		public static global::Sekai.Core.Setup3DUtility.SetupLightUtility.LightCategory[] MusicVideoLightCategories = new global::Sekai.Core.Setup3DUtility.SetupLightUtility.LightCategory[7]
		{
			global::Sekai.Core.Setup3DUtility.SetupLightUtility.LightCategory.GlobalSettings,
			global::Sekai.Core.Setup3DUtility.SetupLightUtility.LightCategory.AmbientLight,
			global::Sekai.Core.Setup3DUtility.SetupLightUtility.LightCategory.DirectionalLight,
			global::Sekai.Core.Setup3DUtility.SetupLightUtility.LightCategory.SpotLight,
			global::Sekai.Core.Setup3DUtility.SetupLightUtility.LightCategory.CharacterRimLight,
			global::Sekai.Core.Setup3DUtility.SetupLightUtility.LightCategory.CharacterAmbientLight,
			global::Sekai.Core.Setup3DUtility.SetupLightUtility.LightCategory.ShadowLight
		};

		public override string NodeName { get; } = "Light";

		protected override global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> TimelineBindingObject { get; set; }

		public override void OnLoad(global::Sekai.Core.RuntimeMusicVideoData runtimeMvData, global::Sekai.Core.MusicVideoData mvData)
		{
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> timelineBindingObject = TimelineBindingObject;
			global::Sekai.Core.CharacterInfo[] characterInfos = mvData.CharacterInfos;
			if (characterInfos == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Sekai.Core.Setup3DUtility.SetupLightUtility.SetupAndBindLights(root: Transform, lightCategories: MusicVideoLightCategories, mvData: mvData, runtimeMusicVideoData: runtimeMvData, timelineBindingObj: timelineBindingObject, characterLength: characterInfos.Length, setupType: global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.MusicVideo);
			global::Sekai.Scripts.Core.Common.Setup3D.SetupFlipBookProjectorUtility.SetupFlipBook(TimelineBindingObject, Transform, mvData.StageInfo.EnableWaterCaustics);
		}
	}
}
