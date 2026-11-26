using System.Collections.Generic;
using Sekai.Core.Model;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "UniqueControlFaceData")]
	public class UniqueControlFaceData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.HeaderAttribute("目パチ禁止顔リスト")]
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<string> blinkDisableFaceList = new global::System.Collections.Generic.List<string>();

		[global::UnityEngine.HeaderAttribute("まばたき時に特殊制御をする顔データのリスト")]
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Extensions.SerializableKeyPair<string, global::Sekai.Core.Model.MotionController.BlinkFacialControllSetting>> blinkFacialControllList = new global::System.Collections.Generic.List<global::Sekai.Extensions.SerializableKeyPair<string, global::Sekai.Core.Model.MotionController.BlinkFacialControllSetting>>();

		[global::UnityEngine.HeaderAttribute("黒目移動の特殊制御をする顔データのリスト")]
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Extensions.SerializableKeyPair<string, global::Sekai.Core.Model.MotionController.EyeMoveParam.FacialSetting>> eyeMoveFacialControllList = new global::System.Collections.Generic.List<global::Sekai.Extensions.SerializableKeyPair<string, global::Sekai.Core.Model.MotionController.EyeMoveParam.FacialSetting>>();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("黒目制御を行う顔リスト")]
		private global::System.Collections.Generic.List<string> eyeballControlFaceList = new global::System.Collections.Generic.List<string>();

		public global::System.Collections.Generic.List<string> EyeballControlFaceList => eyeballControlFaceList;

		public global::System.Collections.Generic.List<string> GetAnimationNameBlinkDisableFaceList()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (string blinkDisableFace in blinkDisableFaceList)
			{
				list.Add(global::Sekai.AssetBundleNames.GetVirtualLivePerformerFacialAnimationName(blinkDisableFace));
			}
			return list;
		}

		public global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.Model.MotionController.BlinkFacialControllSetting> GetAnimationNameBlinkFacialControllDict()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.Model.MotionController.BlinkFacialControllSetting> dictionary = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.Model.MotionController.BlinkFacialControllSetting>();
			foreach (global::Sekai.Extensions.SerializableKeyPair<string, global::Sekai.Core.Model.MotionController.BlinkFacialControllSetting> blinkFacialControll in blinkFacialControllList)
			{
				string virtualLivePerformerFacialAnimationName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerFacialAnimationName(blinkFacialControll.Key);
				if (!dictionary.ContainsKey(virtualLivePerformerFacialAnimationName))
				{
					dictionary.Add(virtualLivePerformerFacialAnimationName, blinkFacialControll.Value);
				}
			}
			return dictionary;
		}

		public global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.Model.MotionController.EyeMoveParam.FacialSetting> GetAnimationNameEyeMoveFacialControllDict()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.Model.MotionController.EyeMoveParam.FacialSetting> dictionary = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.Model.MotionController.EyeMoveParam.FacialSetting>();
			foreach (global::Sekai.Extensions.SerializableKeyPair<string, global::Sekai.Core.Model.MotionController.EyeMoveParam.FacialSetting> eyeMoveFacialControll in eyeMoveFacialControllList)
			{
				string virtualLivePerformerFacialAnimationName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerFacialAnimationName(eyeMoveFacialControll.Key);
				if (!dictionary.ContainsKey(virtualLivePerformerFacialAnimationName))
				{
					dictionary.Add(virtualLivePerformerFacialAnimationName, eyeMoveFacialControll.Value);
				}
			}
			return dictionary;
		}
	}
}
