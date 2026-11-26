using System;
using System.Collections.Generic;
using CP;
using CriWare;
using JetBrains.Annotations;
using UnityEngine;

namespace Sekai.Core.Model
{
	public class MotionController : global::UnityEngine.MonoBehaviour
	{
		public enum BlinkFacialControllType
		{
			None,
			EyeBsWeightDown
		}

		[global::System.SerializableAttribute]
		public class BlinkFacialControllSetting
		{
			[global::UnityEngine.HeaderAttribute("瞬き時のフェイシャル制御タイプ")]
			public BlinkFacialControllType type;

			[global::UnityEngine.HeaderAttribute("ブレンドシェイプ名")]
			public string bsName;
		}

		private struct ANIMATION_CHANGE_INFO
		{
			public string bundleName;

			public string motionName;

			public float fadeTime;

			public float startTime;
		}

		public enum PLAYABLE_LAYER
		{
			BREATH,
			MOTION,
			MOTION_OVERRIDE,
			FACIAL,
			LIPSYNC,
			BLINK
		}

		public enum ChangeMotionResult
		{
			Success,
			Failure,
			BlinkEndWait
		}

		public enum BlinkState
		{
			Idle,
			Playing,
			AfterInterval
		}

		public enum EyeballControlState
		{
			Normal,
			EnteringControl,
			EyeballControlled
		}

		private enum LIPSYNC
		{
			A,
			U,
			E,
			O,
			N
		}

		public enum BLINK_DISABLE_BIT_FLAG
		{
			FACE = 1
		}

		public class EyeMoveParam
		{
			[global::System.SerializableAttribute]
			public struct FacialSetting
			{
				[global::UnityEngine.RangeAttribute(0f, 1f)]
				[global::UnityEngine.HeaderAttribute("移動制限")]
				public float maxValue;

				[global::UnityEngine.RangeAttribute(0f, 1f)]
				[global::UnityEngine.HeaderAttribute("移動制限に戻す時間")]
				public float changeTime;
			}

			public enum EyeMoveLimitState
			{
				Idle,
				Changing
			}

			private const float DEFAULT_MOVE_LIMIT = 1f;

			private const float DEFAULT_MOVE_LIMIT_TIME = 0.25f;

			private EyeMoveLimitState limitState;

			private float limitValue = 1f;

			private float limitChangingTime;

			private float limitChangeTime;

			private float limitChangeStartValue;

			private float limitChangeEndValue;

			public global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.Model.MotionController.EyeMoveParam.FacialSetting> FacialSettingList { get; set; }

			public float LimitValue => limitValue;

			public bool EyeMoveLimitEnabled { get; set; }

			public EyeMoveParam()
			{
				EyeMoveLimitEnabled = true;
			}

			public void Update()
			{
				if (limitState == EyeMoveLimitState.Changing)
				{
					float num = limitChangingTime;
					float deltaTime = global::UnityEngine.Time.deltaTime;
					float num2 = limitChangeTime;
					limitChangingTime = num + deltaTime;
					float num5;
					if (!(num + deltaTime >= num2))
					{
						float num3 = limitChangeStartValue;
						float num4 = limitChangeEndValue;
						num5 = num3 + (num + deltaTime) / num2 * (num4 - num3);
					}
					else
					{
						num5 = limitChangeEndValue;
						limitState = EyeMoveLimitState.Idle;
					}
					limitValue = num5;
				}
			}

			public void CalcMoveLimit(in global::UnityEngine.Vector2 src, out global::UnityEngine.Vector2 dest)
			{
				float x = src.x;
				float y = src.y;
				if (EyeMoveLimitEnabled)
				{
					float num = limitValue;
					if ((float)global::System.Math.Sqrt(x * x + y * y) < num)
					{
						dest = src;
						return;
					}
					global::UnityEngine.Vector2 vector = src;
					dest = new global::UnityEngine.Vector2
					{
						x = vector.x / (float)global::System.Math.Sqrt(x * x + y * y) * num,
						y = vector.y / (float)global::System.Math.Sqrt(x * x + y * y) * num
					};
				}
				else
				{
					dest = src;
				}
			}

			public void ChangeFace(string name)
			{
				global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.Model.MotionController.EyeMoveParam.FacialSetting> dictionary = FacialSettingList;
				float num;
				if (dictionary != null && dictionary.TryGetValue(name, out var value))
				{
					num = limitValue;
					limitChangingTime = 0f;
					limitChangeEndValue = value.maxValue;
					limitChangeTime = value.changeTime;
					limitChangeStartValue = num;
					limitState = EyeMoveLimitState.Changing;
					return;
				}
				num = limitValue;
				if (num == 1f)
				{
					if (limitState != EyeMoveLimitState.Idle)
					{
						limitChangeEndValue = 1f;
						limitChangingTime = 0f;
						limitChangeTime = 0.25f;
						limitChangeStartValue = num;
						limitState = EyeMoveLimitState.Changing;
					}
				}
				else
				{
					limitChangeEndValue = 1f;
					limitChangingTime = 0f;
					limitChangeTime = 0.25f;
					limitChangeStartValue = num;
					limitState = EyeMoveLimitState.Changing;
				}
			}

			private void ChangeLimit(float value, float time)
			{
				limitChangeEndValue = value;
				float num = limitValue;
				limitChangingTime = 0f;
				limitState = EyeMoveLimitState.Changing;
				limitChangeTime = time;
				limitChangeStartValue = num;
			}
		}

		public struct SetupDescription
		{
			public bool isSetupBlinkAnimation;

			public bool isAutoBlinkEnable;

			public global::UnityEngine.GameObject objCharacterModelTop;

			public bool isSetupEyeMove;
		}

		private const int RECYCLE_SLOT = 24;

		private global::CP.PlayableAnimator playableAnimator;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER, string> loopAnimationNameDict = new global::System.Collections.Generic.Dictionary<global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER, string>
		{
			{
				PLAYABLE_LAYER.MOTION,
				null
			},
			{
				PLAYABLE_LAYER.FACIAL,
				null
			}
		};

		private global::System.Collections.Generic.Dictionary<global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER, string> currentMotionAssetBundleNameDict = new global::System.Collections.Generic.Dictionary<global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER, string>();

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleLoader> motionBundleLoaderDict = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleLoader>();

		private global::CriWare.CriAtomExOutputAnalyzer analyzer;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Core.Model.MotionController.LIPSYNC, global::UnityEngine.AnimationClip> lipsyncMotionDict = new global::System.Collections.Generic.Dictionary<global::Sekai.Core.Model.MotionController.LIPSYNC, global::UnityEngine.AnimationClip>();

		private global::UnityEngine.SkinnedMeshRenderer faceSkinnedMeshRenderer;

		private const float EyeBlinkMinTime = 0.75f;

		private const float EyeBlinkMaxTime = 7f;

		private const float EyeBlinkAfterIntervalTime = 0.4f;

		private global::UnityEngine.AnimationClip blinkMotion;

		public float BlinkFacialWeightDownBlendTime = 0.225f;

		public int blinkFacialWeightDownBlendShapeIndex;

		public float BlinkFacialResumeTime = 0.2f;

		public float BlinkFacialResumeBlendTime = 0.2f;

		private BlinkFacialControllType blinkFacialControllType;

		private float blinkTime;

		private BLINK_DISABLE_BIT_FLAG blinkDisableBitFlag;

		private bool isBlinkSetupComplete;

		private bool isAutoBlinkEnabled;

		private BlinkState blinkState;

		private float latestBlinkTime;

		private float blinkInterval;

		private global::System.Collections.Generic.List<string> blinkDisableFaceList;

		private ANIMATION_CHANGE_INFO? blinkAfterFacialChangeReq;

		private float blinkAfterIntervalTimeCount;

		private static readonly string[] EyeBsNameList = new string[4] { "BS_look.look_up", "BS_look.look_down", "BS_look.look_left", "BS_look.look_right" };

		private const float EYE_BS_WEIGHT_MAX = 100f;

		private const float EYEBALL_CONTROL_BLEND_TIME = 0.5f;

		private bool isEyeMoveSetupComplete;

		private bool isEnableEyeMove;

		private global::UnityEngine.Vector2 eyeMoveLate;

		private EyeballControlState eyeballControlState;

		private global::UnityEngine.Vector2 eyeballControlBlendFromPosition = global::UnityEngine.Vector2.zero;

		private float eyeballControlBlendRemainTime;

		private global::System.Collections.Generic.List<string> eyeballControlFaceList;

		public EyeMoveParam eyeMoveParam = new EyeMoveParam();

		public global::System.Action OnUpdateLipSync { get; set; }

		public bool IsBlinkDisableFlag => blinkDisableBitFlag != 0;

		public global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.Model.MotionController.BlinkFacialControllSetting> BlinkFacialControllSettingList { get; set; }

		public bool AutoBlinkEnabled
		{
			get
			{
				return isAutoBlinkEnabled;
			}
			set
			{
				if (isBlinkSetupComplete)
				{
					if (isAutoBlinkEnabled != value)
					{
						isAutoBlinkEnabled = value;
						if (value && blinkDisableBitFlag == 0)
						{
							latestBlinkTime = global::UnityEngine.Time.time;
							blinkInterval = UnityEngine.Random.Range(0.75f, 7f);
						}
					}
				}
				else
				{
					isAutoBlinkEnabled = value;
				}
			}
		}

		private bool IsBlinkPlaying => blinkState != BlinkState.Idle;

		public global::System.Collections.Generic.Dictionary<string, int> EyeBlendShapeIndex { get; private set; }

		public bool EyeMoveEnabled
		{
			get
			{
				return isEnableEyeMove;
			}
			set
			{
				if (isEnableEyeMove != value)
				{
					isEnableEyeMove = value;
					if (!value)
					{
						ClearMoveEye();
					}
				}
			}
		}

		public void Setup()
		{
			Setup(default(SetupDescription));
		}

		public void Setup(in SetupDescription desc)
		{
			global::UnityEngine.Animator componentInChildren = gameObject.GetComponentInChildren<global::UnityEngine.Animator>(includeInactive: true);
			if (playableAnimator == null)
			{
				playableAnimator = gameObject.AddComponent<global::CP.PlayableAnimator>();
				playableAnimator.Initialize("AvatarGraph", global::System.Enum.GetNames(typeof(PLAYABLE_LAYER)).Length, global::CP.PlayableAnimator.InputPlayableUseType.Recycle, 24);
				playableAnimator.FinalizeSetup(componentInChildren);
				playableAnimator.RegisterAnimationFinishCallBack(1, (string n, int l) =>
				{
					OnFinishMotion(PLAYABLE_LAYER.MOTION, null, 0);
				});
				playableAnimator.RegisterAnimationFinishCallBack(3, (string n, int l) =>
				{
					OnFinishMotion(PLAYABLE_LAYER.FACIAL, null, 0);
				});
				SetupBreath();
				SetupLipSync();
				if (desc.isSetupBlinkAnimation || desc.isSetupEyeMove)
				{
					SetupFaceSkinnedMeshRenderer(desc.objCharacterModelTop);
					if (desc.isSetupBlinkAnimation)
					{
						SetupBlink(desc.isAutoBlinkEnable);
					}
				}
				if (!desc.isSetupEyeMove)
				{
					return;
				}
			}
			else
			{
				playableAnimator.FinalizeSetup(componentInChildren, reSetup: true);
				if (desc.isSetupBlinkAnimation || desc.isSetupEyeMove)
				{
					SetupFaceSkinnedMeshRenderer(desc.objCharacterModelTop);
					if (desc.isSetupBlinkAnimation)
					{
						bool isAutoBlinkEnable = desc.isAutoBlinkEnable;
						if (isBlinkSetupComplete)
						{
							AutoBlinkEnabled = isAutoBlinkEnable;
						}
						else
						{
							SetupBlink(isAutoBlinkEnable);
						}
					}
				}
				if (!desc.isSetupEyeMove || isEyeMoveSetupComplete)
				{
					return;
				}
			}
			SetupEyeMove();
		}

		private void SetupBreath()
		{
			global::UnityEngine.AnimationClip animationClip = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.AnimationClip>(global::Sekai.AssetBundleNames.GetModel3DCommonMotionBundleName("default"), "breath_loop");
			if (animationClip == null)
			{
				return;
			}
			playableAnimator.RegisterAnimationClip(0, animationClip, animationClip.name, isAddMixer: true);
			playableAnimator.ChangeAnimation(0, animationClip.name, 0f).Update();
		}

		private void SetupLipSync()
		{
			var clipA = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.AnimationClip>(global::Sekai.AssetBundleNames.GetModel3DCommonMotionBundleName("default"), "lipsync_a_01");
			var clipU = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.AnimationClip>(global::Sekai.AssetBundleNames.GetModel3DCommonMotionBundleName("default"), "lipsync_u_01");
			var clipE = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.AnimationClip>(global::Sekai.AssetBundleNames.GetModel3DCommonMotionBundleName("default"), "lipsync_e_01");
			var clipO = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.AnimationClip>(global::Sekai.AssetBundleNames.GetModel3DCommonMotionBundleName("default"), "lipsync_o_01");
			var clipN = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.AnimationClip>(global::Sekai.AssetBundleNames.GetModel3DCommonMotionBundleName("default"), "lipsync_n_01");
			if (clipA == null || clipU == null || clipE == null || clipO == null || clipN == null)
			{
				return;
			}
			lipsyncMotionDict[LIPSYNC.A] = clipA;
			lipsyncMotionDict[LIPSYNC.U] = clipU;
			lipsyncMotionDict[LIPSYNC.E] = clipE;
			lipsyncMotionDict[LIPSYNC.O] = clipO;
			lipsyncMotionDict[LIPSYNC.N] = clipN;
			playableAnimator.RegisterAnimationClip(4, clipA, clipA.name, isAddMixer: true);
			playableAnimator.RegisterAnimationClip(4, clipU, clipU.name, isAddMixer: true);
			playableAnimator.RegisterAnimationClip(4, clipE, clipE.name, isAddMixer: true);
			playableAnimator.RegisterAnimationClip(4, clipO, clipO.name, isAddMixer: true);
			playableAnimator.RegisterAnimationClip(4, clipN, clipN.name, isAddMixer: true);
		}

		private void SetupFaceSkinnedMeshRenderer(global::UnityEngine.GameObject objCharacterModelTop)
		{
			if (faceSkinnedMeshRenderer != null)
			{
				return;
			}
			object[] args;
			string formatMessage;
			if (objCharacterModelTop == null)
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "瞬きの初期化にはモデル構造の頂点のGameObjectが必要.";
			}
			else
			{
				global::UnityEngine.Transform transform = objCharacterModelTop.transform.Find("Face");
				if ((bool)transform)
				{
					faceSkinnedMeshRenderer = transform.GetComponent<global::UnityEngine.SkinnedMeshRenderer>();
					if (!(faceSkinnedMeshRenderer == null))
					{
						return;
					}
					args = global::System.Array.Empty<object>();
					formatMessage = "FaceにSkinnedMeshRendererがついていないのは想定外.";
				}
				else
				{
					args = global::System.Array.Empty<object>();
					formatMessage = "Faceが想定の位置に見当たらない.";
				}
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		private void SetupBlink(bool isAutoBlinkEnable)
		{
			playableAnimator.RegisterAnimationFinishCallBack(5, (string n, int l) =>
			{
				OnFinishMotion(PLAYABLE_LAYER.BLINK, null, 0);
			});
			blinkMotion = new global::UnityEngine.AnimationClip();
			blinkMotion = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.AnimationClip>(global::Sekai.AssetBundleNames.GetModel3DCommonMotionBundleName("default"), "blink");
			global::UnityEngine.AnimationClip animationClip = blinkMotion;
			playableAnimator.RegisterAnimationClip(5, animationClip, animationClip.name, isAddMixer: true);
			isBlinkSetupComplete = true;
			AutoBlinkEnabled = isAutoBlinkEnable;
		}

		private void SetupEyeMove()
		{
			if (faceSkinnedMeshRenderer == null)
			{
				return;
			}
			EyeBlendShapeIndex = new global::System.Collections.Generic.Dictionary<string, int>();
			string[] eyeBsNameList = EyeBsNameList;
			int num = eyeBsNameList.Length;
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
					global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = faceSkinnedMeshRenderer;
					if (skinnedMeshRenderer is null)
					{
						throw new global::System.NullReferenceException();
					}
					string text = eyeBsNameList[(nint)num2];
					int blendShapeIndex = skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex(text);
					if (blendShapeIndex == -1)
					{
						return;
					}
					EyeBlendShapeIndex[text] = blendShapeIndex;
					int num4 = eyeBsNameList.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
				isEyeMoveSetupComplete = true;
				isEnableEyeMove = true;
			}
			else
			{
				isEyeMoveSetupComplete = true;
				isEnableEyeMove = true;
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::UnityEngine.AnimationClip LoadMotionClip(string bundleName, string motionName)
		{
			if (!motionBundleLoaderDict.TryGetValue(bundleName, out var value))
			{
				global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName);
				if (assetBundleLoader != null)
				{
					motionBundleLoaderDict[bundleName] = assetBundleLoader;
					return assetBundleLoader.LoadResource<global::UnityEngine.AnimationClip>(motionName);
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(bundleName);
				return null;
			}
			return value.LoadResource<global::UnityEngine.AnimationClip>(motionName);
		}

		public void CreateMotion(PLAYABLE_LAYER layer, string bundleName, string motionName, bool isAddMixer)
		{
			global::UnityEngine.AnimationClip animationClip = LoadMotionClip(bundleName, motionName);
			if (!(animationClip == null))
			{
				string animationName = bundleName + "/" + motionName;
				playableAnimator.RegisterAnimationClip((int)layer, animationClip, animationName, isAddMixer: true);
			}
		}

		public void ChangeMotion(PLAYABLE_LAYER layer, string bundleName, string motionName, string loopMotionName, float fadeTime = 0f, float startTime = 0f)
		{
			bool flag = SetLoopMotion(layer, bundleName, loopMotionName, fadeTime);
			if (ChangeMotion(layer, bundleName, motionName, fadeTime, startTime) == ChangeMotionResult.Failure)
			{
				ChangeMotion(layer, bundleName, loopMotionName, fadeTime, startTime);
			}
		}

		public ChangeMotionResult ChangeMotion(PLAYABLE_LAYER layer, string bundleName, string motionName, float fadeTime = 0f, float startTime = 0f)
		{
			if (layer == PLAYABLE_LAYER.FACIAL && blinkState != BlinkState.Idle)
			{
				ANIMATION_CHANGE_INFO? aNIMATION_CHANGE_INFO = null;
				aNIMATION_CHANGE_INFO = new ANIMATION_CHANGE_INFO
				{
					bundleName = bundleName,
					motionName = motionName,
					fadeTime = fadeTime,
					startTime = startTime
				};
				blinkAfterFacialChangeReq = aNIMATION_CHANGE_INFO;
				return ChangeMotionResult.BlinkEndWait;
			}
			string animationName = bundleName + "/" + motionName;
			if (!playableAnimator.ExistsAnimation(animationName))
			{
				global::UnityEngine.AnimationClip animationClip = LoadMotionClip(bundleName, motionName);
				if (animationClip == null)
				{
					return ChangeMotionResult.Failure;
				}
				playableAnimator.RegisterAnimationClip((int)layer, animationClip, animationName);
			}
			playableAnimator.ChangeAnimation((int)layer, animationName, fadeTime, global::CP.PlayableAnimatorLoopType.FollowAnimationClip, startTime).Update();
			UpdateBlinkDisableFlagByMotion(layer, animationName);
			UpdateEyeMoveSettingByMotion(layer, animationName);
			currentMotionAssetBundleNameDict[layer] = bundleName;
			return ChangeMotionResult.Success;
		}

		public bool SetLoopMotion(PLAYABLE_LAYER layer, string bundleName, string motionName, float fadeTime = 0f)
		{
			string text = bundleName + "/" + motionName;
			if (!playableAnimator.ExistsAnimation(text))
			{
				global::UnityEngine.AnimationClip animationClip = LoadMotionClip(bundleName, motionName);
				if (animationClip == null)
				{
					loopAnimationNameDict[layer] = null;
					return false;
				}
				playableAnimator.RegisterAnimationClip((int)layer, animationClip, text);
				loopAnimationNameDict[layer] = text;
				return true;
			}
			loopAnimationNameDict[layer] = text;
			return true;
		}

		public void SetLayerMask(PLAYABLE_LAYER layer, global::UnityEngine.AvatarMask mask)
		{
			playableAnimator.SetLayerMask((int)layer, mask);
		}

		public float GetLayerWeight(PLAYABLE_LAYER layer)
		{
			return playableAnimator.GetLayerWeight((int)layer);
		}

		public string GetCurrentMotionBundleName(PLAYABLE_LAYER layer)
		{
			if (currentMotionAssetBundleNameDict.ContainsKey(layer))
			{
				return currentMotionAssetBundleNameDict[layer];
			}
			return string.Empty;
		}

		public string GetCurrentMotionName(PLAYABLE_LAYER layer)
		{
			return playableAnimator.GetCurrentAnimationName((int)layer);
		}

		public void SetLayerWeight(PLAYABLE_LAYER layer, float weight)
		{
			playableAnimator.SetLayerWeight((int)layer, weight);
		}

		public void SetSpeed(PLAYABLE_LAYER layer, float speed)
		{
			playableAnimator.SetSpeed((int)layer, speed);
		}

		private void OnFinishMotion(PLAYABLE_LAYER layer, string motionName, int loopCount)
		{
			if (layer == PLAYABLE_LAYER.BLINK)
			{
				BlinkState blinkState = this.blinkState;
				if (blinkState == BlinkState.Playing)
				{
					this.blinkState = BlinkState.AfterInterval;
					blinkAfterIntervalTimeCount = 0f;
				}
				else
				{
					global::CP.LogUtility.LogError($"瞬きモーション終了時に内部ステートが{blinkState}になるのはおかしい。");
				}
			}
			else if (!playableAnimator.GetCurrentAnimationClip((int)layer).isLooping)
			{
				string text = loopAnimationNameDict[layer];
				if (!string.IsNullOrEmpty(text) && playableAnimator.ExistsAnimation(text))
				{
					playableAnimator.ChangeAnimation((int)layer, text, 2f).Update();
				}
			}
		}

		private void OnFinishBlink()
		{
			global::CP.PlayableAnimator playableAnimator = this.playableAnimator;
			blinkFacialControllType = BlinkFacialControllType.None;
			blinkTime = 0f;
			global::CP.PlayableAnimator.PlayableBlender playableBlender = playableAnimator.ChangeAnimationOff(5, 0f);
			if (blinkFacialControllType == BlinkFacialControllType.EyeBsWeightDown)
			{
				if (!(faceSkinnedMeshRenderer == null))
				{
					int num = blinkFacialWeightDownBlendShapeIndex;
					if (num == -1)
					{
						blinkFacialControllType = BlinkFacialControllType.None;
					}
					else
					{
						faceSkinnedMeshRenderer.SetBlendShapeWeight(num, 1f);
						blinkFacialControllType = BlinkFacialControllType.None;
					}
				}
				else
				{
					blinkFacialControllType = BlinkFacialControllType.None;
				}
			}
			if (isAutoBlinkEnabled && blinkDisableBitFlag == 0)
			{
				latestBlinkTime = global::UnityEngine.Time.time;
				blinkInterval = UnityEngine.Random.Range(0.75f, 7f);
			}
			if (((ANIMATION_CHANGE_INFO?)blinkAfterFacialChangeReq).HasValue)
			{
				ANIMATION_CHANGE_INFO value = blinkAfterFacialChangeReq.Value;
				ANIMATION_CHANGE_INFO value2 = blinkAfterFacialChangeReq.Value;
				ANIMATION_CHANGE_INFO value3 = blinkAfterFacialChangeReq.Value;
				ANIMATION_CHANGE_INFO value4 = blinkAfterFacialChangeReq.Value;
				ChangeMotionResult changeMotionResult = ChangeMotion(PLAYABLE_LAYER.FACIAL, value.bundleName, value2.motionName, value3.fadeTime, value4.startTime);
				blinkAfterFacialChangeReq = null;
			}
		}

		/// <summary>Lets the video renderer store the voice level during playback and feed it back while rendering silently.</summary>
		public static global::System.Func<global::Sekai.Core.Model.MotionController, float?, float?> LipSyncRmsFilter { get; set; }

		public void SetLipSync(global::CriWare.CriAtomExOutputAnalyzer analyzer)
		{
			this.analyzer = analyzer;
		}

		private void LateUpdate()
		{
			UpdateLipSync();
			UpdateAutoBlink();
			UpdateBlink();
			UpdateMoveEye();
		}

		private void OnDestroy()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.ExistsInstance)
			{
				foreach (string key in motionBundleLoaderDict.Keys)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(key);
				}
			}
			motionBundleLoaderDict.Clear();
		}

		private void UpdateLipSync()
		{
			if (lipsyncMotionDict == null || !lipsyncMotionDict.ContainsKey(LIPSYNC.N))
			{
				return;
			}
			global::CriWare.CriAtomExOutputAnalyzer criAtomExOutputAnalyzer = analyzer;
			global::CP.PlayableAnimator playableAnimator;
			string animationName;
			bool flag;
			int num3;
			float num4;
			global::System.Collections.Generic.Dictionary<global::Sekai.Core.Model.MotionController.LIPSYNC, global::UnityEngine.AnimationClip> dictionary;
			float? measuredRms = null;
			if (criAtomExOutputAnalyzer != null)
			{
				measuredRms = criAtomExOutputAnalyzer.GetRms(0);
			}
			if (LipSyncRmsFilter != null)
			{
				measuredRms = LipSyncRmsFilter(this, measuredRms);
			}
			if (measuredRms.HasValue)
			{
				float? num = measuredRms;
				if (num.GetValueOrDefault() > 0.3f && num.HasValue)
				{
					dictionary = lipsyncMotionDict;
					playableAnimator = this.playableAnimator;
					animationName = dictionary[LIPSYNC.A].name;
					goto IL_031a;
				}
				if (!(num.GetValueOrDefault() > 0.24f))
				{
					float valueOrDefault = num.GetValueOrDefault();
					uint num2 = (num.HasValue ? 1u : 0u) & 1u;
					flag = num.HasValue;
					num3 = (int)num2;
					num4 = valueOrDefault;
				}
				else
				{
					if (num.HasValue)
					{
						dictionary = lipsyncMotionDict;
						playableAnimator = this.playableAnimator;
						animationName = dictionary[LIPSYNC.O].name;
						goto IL_031a;
					}
					float valueOrDefault2 = num.GetValueOrDefault();
					uint num5 = (num.HasValue ? 1u : 0u) & 1u;
					flag = num.HasValue;
					num3 = (int)num5;
					num4 = valueOrDefault2;
				}
			}
			else
			{
				num4 = 0f;
				num3 = 0;
				flag = false;
			}
			playableAnimator = this.playableAnimator;
			dictionary = lipsyncMotionDict;
			animationName = ((!(num4 > 0.17f) || num3 == 0) ? dictionary[(!(num4 > 0.1f) || !flag) ? LIPSYNC.N : LIPSYNC.E].name : dictionary[LIPSYNC.U].name);
			IL_031a:
			playableAnimator.ChangeAnimation(4, animationName, 0.1f).Update();
			OnUpdateLipSync?.Invoke();
		}

		private void PlayBlinkImpl()
		{
			if (blinkState != BlinkState.Idle)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.Model.MotionController.BlinkFacialControllSetting> dictionary = BlinkFacialControllSettingList;
			if (dictionary != null && dictionary.TryGetValue(playableAnimator.GetCurrentAnimationName(3), out var value))
			{
				if (faceSkinnedMeshRenderer == null || (blinkFacialWeightDownBlendShapeIndex = faceSkinnedMeshRenderer.sharedMesh.GetBlendShapeIndex(value.bsName)) == -1)
				{
					return;
				}
				blinkFacialControllType = value.type;
			}
			global::UnityEngine.AnimationClip animationClip = blinkMotion;
			blinkState = BlinkState.Playing;
			playableAnimator.ChangeAnimation(5, animationClip.name, 0.1f).Update();
			blinkTime = 0f;
		}

		public void PlayBlink()
		{
			if (isBlinkSetupComplete && blinkState == BlinkState.Idle && blinkDisableBitFlag == 0)
			{
				PlayBlinkImpl();
			}
		}

		private void UpdateAutoBlink()
		{
			if (isBlinkSetupComplete && isAutoBlinkEnabled && blinkState == BlinkState.Idle && blinkDisableBitFlag == 0)
			{
				float realtimeSinceStartup = global::UnityEngine.Time.time;
				float num = latestBlinkTime;
				if (blinkInterval < realtimeSinceStartup - num)
				{
					PlayBlinkImpl();
				}
			}
		}

		private void UpdateBlink()
		{
			switch (blinkState)
			{
			case BlinkState.Playing:
				blinkTime += global::UnityEngine.Time.deltaTime;
				UpdateFacialControll();
				break;
			case BlinkState.AfterInterval:
			{
				blinkTime += global::UnityEngine.Time.deltaTime;
				UpdateFacialControll();
				float num = blinkAfterIntervalTimeCount;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				blinkAfterIntervalTimeCount = num + deltaTime;
				if (num + deltaTime >= 0.4f)
				{
					blinkState = BlinkState.Idle;
					OnFinishBlink();
				}
				break;
			}
			}
			void UpdateFacialControll()
			{
				if (blinkFacialControllType == BlinkFacialControllType.EyeBsWeightDown)
				{
					if (!(faceSkinnedMeshRenderer == null))
					{
						int num2 = blinkFacialWeightDownBlendShapeIndex;
						if (num2 == -1)
						{
							blinkFacialControllType = BlinkFacialControllType.None;
						}
						else
						{
							float blinkFacialResumeTime = BlinkFacialResumeTime;
							float blinkFacialWeightDownBlendTime = BlinkFacialWeightDownBlendTime;
							float num3 = ((!(blinkFacialResumeTime >= blinkFacialWeightDownBlendTime)) ? (1f - blinkFacialResumeTime / blinkFacialWeightDownBlendTime) : 0f);
							float blinkFacialResumeBlendTime = BlinkFacialResumeBlendTime;
							float num4 = blinkTime;
							if (!(num4 >= blinkFacialResumeTime + blinkFacialResumeBlendTime))
							{
								faceSkinnedMeshRenderer.SetBlendShapeWeight(num2, (num4 >= blinkFacialResumeTime) ? (num3 + (1f - num3) * (num4 - blinkFacialResumeTime) / blinkFacialResumeBlendTime) : (1f - num4 / blinkFacialWeightDownBlendTime));
							}
							else
							{
								faceSkinnedMeshRenderer.SetBlendShapeWeight(num2, 1f);
								blinkFacialControllType = BlinkFacialControllType.None;
							}
						}
					}
					else
					{
						blinkFacialControllType = BlinkFacialControllType.None;
					}
				}
			}
		}

		private void SetupAutoBlinkInterval()
		{
			latestBlinkTime = global::UnityEngine.Time.time;
			blinkInterval = UnityEngine.Random.Range(0.75f, 7f);
		}

		public void SetBlinkDisableFaceList(global::System.Collections.Generic.List<string> list)
		{
			bool flag;
			if (list != null)
			{
				blinkDisableFaceList = list;
				global::CP.PlayableAnimator playableAnimator = this.playableAnimator;
				flag = blinkDisableFaceList.Contains(playableAnimator.GetCurrentAnimationName(3));
			}
			else
			{
				blinkDisableFaceList = null;
				flag = false;
			}
			ChangeBlinkDisableFlagImpl(BLINK_DISABLE_BIT_FLAG.FACE, flag);
		}

		public void ClearBlinkDisableFaceList()
		{
			blinkDisableFaceList = null;
			ChangeBlinkDisableFlagImpl(BLINK_DISABLE_BIT_FLAG.FACE, flag: false);
		}

		private void UpdateBlinkDisableFlagByMotion(PLAYABLE_LAYER layer, string animationName)
		{
			if (layer == PLAYABLE_LAYER.FACIAL)
			{
				global::System.Collections.Generic.List<string> list = blinkDisableFaceList;
				if (list != null)
				{
					ChangeBlinkDisableFlagImpl(BLINK_DISABLE_BIT_FLAG.FACE, list.Contains(animationName));
				}
			}
		}

		private void UpdateEyeMoveSettingByMotion(PLAYABLE_LAYER layer, string animationName)
		{
			if (layer == PLAYABLE_LAYER.FACIAL)
			{
				eyeMoveParam.ChangeFace(animationName);
			}
		}

		public void SetEyeballControlFaceList(global::System.Collections.Generic.List<string> list)
		{
			eyeballControlFaceList = list;
		}

		public bool IsEyeballControlFace(string animationName)
		{
			return eyeballControlFaceList?.Contains(animationName) ?? false;
		}

		private void ChangeBlinkDisableFlagImpl(BLINK_DISABLE_BIT_FLAG type, bool flag)
		{
			BLINK_DISABLE_BIT_FLAG bLINK_DISABLE_BIT_FLAG = blinkDisableBitFlag;
			BlinkState blinkState = this.blinkState;
			blinkDisableBitFlag = ((!flag) ? (bLINK_DISABLE_BIT_FLAG & ~type) : (bLINK_DISABLE_BIT_FLAG | type));
			if (blinkState == BlinkState.Idle && ((!flag) ? (bLINK_DISABLE_BIT_FLAG & ~type) : (bLINK_DISABLE_BIT_FLAG | type)) == 0 && bLINK_DISABLE_BIT_FLAG != 0 && isAutoBlinkEnabled)
			{
				latestBlinkTime = global::UnityEngine.Time.time;
				blinkInterval = UnityEngine.Random.Range(0.75f, 7f);
			}
		}

		private void UpdateMoveEye()
		{
			if (!isEyeMoveSetupComplete)
			{
				return;
			}
			float y2;
			float x2;
			switch (eyeballControlState)
			{
			case EyeballControlState.EyeballControlled:
				return;
			case EyeballControlState.EnteringControl:
			{
				float num = eyeballControlBlendRemainTime;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				eyeballControlBlendRemainTime = num - deltaTime;
				if (!(num - deltaTime <= 0f))
				{
					if (isEnableEyeMove)
					{
						global::UnityEngine.Vector2 currentEyePosition = GetCurrentEyePosition();
						float x = eyeballControlBlendFromPosition.x;
						float y = eyeballControlBlendFromPosition.y;
						float num7;
						if (!(1f - (num - deltaTime + (num - deltaTime)) < 0f))
						{
							float num2 = 1f - (num - deltaTime + (num - deltaTime));
							float num3 = 1f;
							float num4 = num2;
							uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
							uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
							num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
						}
						else
						{
							num7 = 0f;
						}
						float num8 = x + num7 * (currentEyePosition.x - x);
						float num14;
						if (!(1f - (num - deltaTime + (num - deltaTime)) < 0f))
						{
							float num9 = 1f - (num - deltaTime + (num - deltaTime));
							float num10 = 1f;
							float num11 = num9;
							uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
							uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
							num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
						}
						else
						{
							num14 = 0f;
						}
						y2 = y + num14 * (currentEyePosition.y - y);
						x2 = num8;
						WriteEyeBlendShape(new global::UnityEngine.Vector2
						{
							x = x2,
							y = y2
						});
					}
				}
				else
				{
					eyeballControlState = EyeballControlState.EyeballControlled;
				}
				return;
			}
			}
			eyeMoveParam.Update();
			eyeMoveParam.CalcMoveLimit(in eyeMoveLate, out var dest);
			float num15 = eyeballControlBlendRemainTime;
			if (!(num15 > 0f))
			{
				float x3 = dest.x;
				y2 = dest.y;
				x2 = x3;
			}
			else
			{
				float deltaTime2 = global::UnityEngine.Time.deltaTime;
				eyeballControlBlendRemainTime = num15 - deltaTime2;
				global::UnityEngine.Vector2 vector = eyeballControlBlendFromPosition;
				float x4 = vector.x;
				float num16 = dest.x - vector.x;
				float num17 = num15 - deltaTime2;
				float num18 = 0f;
				float num19 = num17;
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				float num22 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 & num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 > num18)) ? num18 : num19))))));
				float num23 = num15 - deltaTime2;
				float num24 = 0f;
				float num25 = num23;
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
				uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
				float num44;
				if (!(1f - (num22 + ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 & num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 > num24)) ? num24 : num25))))))) < 0f))
				{
					float num28 = num15 - deltaTime2;
					float num29 = 0f;
					float num30 = num28;
					uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
					float num33 = ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 & num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 > num29)) ? num29 : num30))))));
					float num34 = num15 - deltaTime2;
					float num35 = 0f;
					float num36 = num34;
					uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
					uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
					float num39 = 1f - (num33 + ((num36 == num35) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 & num38)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : ((!(num36 > num35)) ? num35 : num36)))))));
					float num40 = 1f;
					float num41 = num39;
					uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
					uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
					num44 = ((num41 == num40) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | num43)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : ((!(num41 < num40)) ? num40 : num41))))));
				}
				else
				{
					num44 = 0f;
				}
				float num45 = x4 + num16 * num44;
				float y3 = vector.y;
				float num46 = dest.y - vector.y;
				float num47 = num15 - deltaTime2;
				float num48 = 0f;
				float num49 = num47;
				uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
				uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
				float num52 = ((num49 == num48) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 & num51)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : ((!(num49 > num48)) ? num48 : num49))))));
				float num53 = num15 - deltaTime2;
				float num54 = 0f;
				float num55 = num53;
				uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
				uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num54);
				float num74;
				if (!(1f - (num52 + ((num55 == num54) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 & num57)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : ((!(num55 > num54)) ? num54 : num55))))))) < 0f))
				{
					float num58 = num15 - deltaTime2;
					float num59 = 0f;
					float num60 = num58;
					uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
					uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
					float num63 = ((num60 == num59) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 & num62)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : ((!(num60 > num59)) ? num59 : num60))))));
					float num64 = num15 - deltaTime2;
					float num65 = 0f;
					float num66 = num64;
					uint num67 = (uint)global::System.BitConverter.SingleToInt32Bits(num66);
					uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(num65);
					float num69 = 1f - (num63 + ((num66 == num65) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 & num68)) : (((num67 & 0x7FFFFFFF) > 2139095040 && (num67 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : ((!(num66 > num65)) ? num65 : num66)))))));
					float num70 = 1f;
					float num71 = num69;
					uint num72 = (uint)global::System.BitConverter.SingleToInt32Bits(num71);
					uint num73 = (uint)global::System.BitConverter.SingleToInt32Bits(num70);
					num74 = ((num71 == num70) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | num73)) : (((num72 & 0x7FFFFFFF) > 2139095040 && (num72 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040 && (num73 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : ((!(num71 < num70)) ? num70 : num71))))));
				}
				else
				{
					num74 = 0f;
				}
				y2 = y3 + num46 * num74;
				x2 = num45;
			}
			if (isEnableEyeMove)
			{
				WriteEyeBlendShape(new global::UnityEngine.Vector2
				{
					x = x2,
					y = y2
				});
			}
		}

		private void WriteEyeBlendShape(global::UnityEngine.Vector2 eyeMove)
		{
			int index = EyeBlendShapeIndex["BS_look.look_up"];
			int index2 = EyeBlendShapeIndex["BS_look.look_down"];
			int index3 = EyeBlendShapeIndex["BS_look.look_right"];
			int index4 = EyeBlendShapeIndex["BS_look.look_left"];
			global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = faceSkinnedMeshRenderer;
			global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer2;
			float value;
			if (eyeMove.y > 0f)
			{
				skinnedMeshRenderer.SetBlendShapeWeight(index, eyeMove.y * 100f);
				skinnedMeshRenderer2 = faceSkinnedMeshRenderer;
				value = 0f;
			}
			else
			{
				skinnedMeshRenderer.SetBlendShapeWeight(index, 0f);
				skinnedMeshRenderer2 = faceSkinnedMeshRenderer;
				value = eyeMove.y * -100f;
			}
			skinnedMeshRenderer2.SetBlendShapeWeight(index2, value);
			global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer3 = faceSkinnedMeshRenderer;
			global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer4;
			float value2;
			if (eyeMove.x > 0f)
			{
				skinnedMeshRenderer3.SetBlendShapeWeight(index3, eyeMove.x * 100f);
				skinnedMeshRenderer4 = faceSkinnedMeshRenderer;
				value2 = 0f;
			}
			else
			{
				skinnedMeshRenderer3.SetBlendShapeWeight(index3, 0f);
				skinnedMeshRenderer4 = faceSkinnedMeshRenderer;
				value2 = eyeMove.x * -100f;
			}
			skinnedMeshRenderer4.SetBlendShapeWeight(index4, value2);
		}

		private void ClearMoveEye()
		{
			if (isEyeMoveSetupComplete)
			{
				int index = EyeBlendShapeIndex["BS_look.look_up"];
				int index2 = EyeBlendShapeIndex["BS_look.look_down"];
				int index3 = EyeBlendShapeIndex["BS_look.look_right"];
				int index4 = EyeBlendShapeIndex["BS_look.look_left"];
				faceSkinnedMeshRenderer.SetBlendShapeWeight(index, 0f);
				faceSkinnedMeshRenderer.SetBlendShapeWeight(index2, 0f);
				faceSkinnedMeshRenderer.SetBlendShapeWeight(index3, 0f);
				faceSkinnedMeshRenderer.SetBlendShapeWeight(index4, 0f);
			}
		}

		private global::UnityEngine.Vector2 GetCurrentEyePosition()
		{
			int index = EyeBlendShapeIndex["BS_look.look_up"];
			int index2 = EyeBlendShapeIndex["BS_look.look_down"];
			int index3 = EyeBlendShapeIndex["BS_look.look_right"];
			int index4 = EyeBlendShapeIndex["BS_look.look_left"];
			float blendShapeWeight = faceSkinnedMeshRenderer.GetBlendShapeWeight(index);
			float blendShapeWeight2 = faceSkinnedMeshRenderer.GetBlendShapeWeight(index2);
			float blendShapeWeight3 = faceSkinnedMeshRenderer.GetBlendShapeWeight(index3);
			float blendShapeWeight4 = faceSkinnedMeshRenderer.GetBlendShapeWeight(index4);
			return new global::UnityEngine.Vector2
			{
				x = (blendShapeWeight3 - blendShapeWeight4) / 100f,
				y = (blendShapeWeight - blendShapeWeight2) / 100f
			};
		}

		public void EnableEyeballControl()
		{
			if (eyeballControlState == EyeballControlState.Normal)
			{
				eyeballControlBlendFromPosition = GetCurrentEyePosition();
				eyeballControlBlendRemainTime = 0.5f;
				eyeballControlState = EyeballControlState.EnteringControl;
			}
		}

		public void DisableEyeballControl()
		{
			if (eyeballControlState != EyeballControlState.Normal)
			{
				eyeballControlBlendFromPosition = GetCurrentEyePosition();
				eyeballControlBlendRemainTime = 0.5f;
				eyeballControlState = EyeballControlState.Normal;
			}
		}

		public void MoveEye(global::UnityEngine.Vector2 late)
		{
			if (isEyeMoveSetupComplete)
			{
				eyeMoveLate = late;
			}
		}
	}
}
