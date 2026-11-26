using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Core;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.15f, 0.5f, 1f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(CharacterMonitorCamera))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterMonitorClip))]
	public class CharacterMonitorTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public class MeshInfo
		{
			public global::UnityEngine.Renderer Renderer;

			public global::Sekai.Core.ShaderProperty ShaderProperty;

			public global::UnityEngine.Material OriginalMaterial;

			private bool isCopyMaterial;

			public MeshInfo(global::UnityEngine.Material sourceMaterial, bool isCopy = false)
			{
				isCopyMaterial = isCopy;
				OriginalMaterial = (isCopy ? new global::UnityEngine.Material(sourceMaterial) : sourceMaterial);
			}

			public void Dispose()
			{
				if (isCopyMaterial && OriginalMaterial != null)
				{
					UnityEngine.Object.DestroyImmediate(OriginalMaterial);
					OriginalMaterial = null;
				}
			}
		}

		[global::System.SerializableAttribute]
		public class TargetMeshData
		{
			public enum MeshType
			{
				Base,
				Decoration
			}

			public MeshType meshType;

			public int decorationIndex;

			public string[] meshPaths;
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color Color = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private float Intensity = 1f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture2D FilterTexture;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("フィルタ(グリッド/ドット)テクスチャのタイリング(繰り返し)回数。大きいメッシュのモニターほど値を上げるとドットの大きさを一定に保てる。(1,1)で従来どおり。")]
		private global::UnityEngine.Vector2 FilterTiling;

		[global::UnityEngine.SerializeField]
		private float AspectRatio;

		[global::UnityEngine.SerializeField]
		private float NearClip;

		[global::UnityEngine.SerializeField]
		private float FarClip;

		[global::UnityEngine.SerializeField]
		private TargetMeshData[] TargetMeshDatas;

		private CharacterMonitorCamera _characterMonitorCamera;

		private global::UnityEngine.Material _material;

		private global::System.Collections.Generic.List<global::Sekai.LivePerformance.CharacterMonitorTrack.MeshInfo> _meshInfos;

		private float _prevClipIntensity;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.Playable playable = base.CreateTrackMixer(graph, go, inputCount);
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.CharacterMonitorMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.CharacterMonitorMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			if (component != null)
			{
				_material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Sekai/SekaiRP/Default/CharacterMonitor"));
				global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
				if (enumerable != null)
				{
					UnityEngine.Object genericBinding = component.GetGenericBinding(this);
					if (genericBinding is not null)
					{
						_characterMonitorCamera = genericBinding as CharacterMonitorCamera;
						if (genericBinding is CharacterMonitorCamera)
						{
							CharacterMonitorCamera characterMonitorCamera = genericBinding as CharacterMonitorCamera;
						}
					}
					else
					{
						_characterMonitorCamera = null;
					}
					CharacterMonitorCamera characterMonitorCamera2 = _characterMonitorCamera;
					float nearClip = NearClip;
					float farClip = FarClip;
					characterMonitorCamera2.NearClipPlane = nearClip;
					characterMonitorCamera2.FarClipPlane = farClip;
					characterMonitorCamera2.Aspect = AspectRatio;
					CharacterMonitorMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
					behaviour.Clips = GetClips().ToArray();
					behaviour.Director = component;
					behaviour.Setup(this, _characterMonitorCamera);
					foreach (global::UnityEngine.Timeline.TimelineClip item in enumerable)
					{
						(item.asset as CharacterMonitorClip).Setup();
					}
					_material.SetTexture(value: (global::UnityEngine.RenderTexture)_characterMonitorCamera.Texture, nameID: global::Sekai.ShaderPropertyID.MAIN_TEX_ID);
					_material.SetTexture(global::Sekai.ShaderPropertyID.FILTER_TEX_ID, FilterTexture);
					float x = FilterTiling.x;
					float y = FilterTiling.y;
					_material.SetTextureScale(global::Sekai.ShaderPropertyID.FILTER_TEX_ID, new global::UnityEngine.Vector2
					{
						x = ((x <= 0f) ? 1f : x),
						y = ((y <= 0f) ? 1f : y)
					});
					global::UnityEngine.Transform stageRoot = _characterMonitorCamera.StageRoot;
					_meshInfos = new global::System.Collections.Generic.List<global::Sekai.LivePerformance.CharacterMonitorTrack.MeshInfo>();
					global::UnityEngine.Timeline.TimelineClip timelineClip = enumerable.FirstOrDefault();
					float num;
					if (timelineClip == null)
					{
						num = 1f;
					}
					else
					{
						UnityEngine.Object asset = timelineClip.asset;
						CharacterMonitorClip characterMonitorClip = ((asset is null) ? null : (asset as CharacterMonitorClip));
						num = ((characterMonitorClip != null) ? characterMonitorClip.Intensity : 1f);
					}
					TargetMeshData[] targetMeshDatas = TargetMeshDatas;
					if (targetMeshDatas.Length >= 1)
					{
						long num2 = 0L;
						int num3 = 0;
						while (true)
						{
							TargetMeshData targetMeshData = targetMeshDatas[(nint)num2];
							string[] meshPaths = targetMeshData.meshPaths;
							if (meshPaths.Length >= 1)
							{
								long num4 = 0L;
								while (true)
								{
									MeshInfo meshInfo = CreateMeshInfo(path: meshPaths[(nint)num4], meshType: targetMeshData.meshType, decorationIndex: targetMeshData.decorationIndex, stage: stageRoot);
									if (meshInfo != null)
									{
										meshInfo.Renderer.sharedMaterial = _material;
										meshInfo.ShaderProperty.Color = Color;
										global::Sekai.Core.ShaderProperty shaderProperty = meshInfo.ShaderProperty;
										shaderProperty.Intensity = num * Intensity;
										shaderProperty.OnUpdate();
										_meshInfos.Add(meshInfo);
									}
									if (num4 + 1L >= meshPaths.Length)
									{
										break;
									}
									num4++;
								}
							}
							if (num3 + 1 >= targetMeshDatas.Length)
							{
								break;
							}
							num2 = (uint)(num3 + 1);
							num3++;
						}
						_prevClipIntensity = num;
					}
					else
					{
						_prevClipIntensity = num;
					}
				}
			}
			return scriptPlayable;
		}

		public void SetActiveTargetMesh(bool active)
		{
			foreach (MeshInfo meshInfo in _meshInfos)
			{
				if (meshInfo.Renderer.gameObject.activeSelf != active)
				{
					meshInfo.Renderer.gameObject.SetActive(active);
				}
			}
		}

		public void SetActiveTargetMesh(int[] activeMonitors)
		{
			global::System.Collections.Generic.List<global::Sekai.LivePerformance.CharacterMonitorTrack.MeshInfo> meshInfos = _meshInfos;
			for (int num = 0; num < meshInfos.Count; num++)
			{
				MeshInfo meshInfo = meshInfos[num];
				bool flag = activeMonitors.Contains(num);
				if (flag != meshInfo.Renderer.gameObject.activeSelf)
				{
					meshInfo.Renderer.gameObject.SetActive(flag);
				}
				meshInfos = _meshInfos;
			}
		}

		public void SetMeshIntensity(float clipIntensity)
		{
			float prevClipIntensity = _prevClipIntensity;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			if (global::System.Math.Abs(clipIntensity - prevClipIntensity) < ((!(((!(global::System.Math.Abs(prevClipIntensity) > global::System.Math.Abs(clipIntensity))) ? global::System.Math.Abs(clipIntensity) : global::System.Math.Abs(prevClipIntensity)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(prevClipIntensity) > global::System.Math.Abs(clipIntensity))) ? global::System.Math.Abs(clipIntensity) : global::System.Math.Abs(prevClipIntensity)) * 1E-06f)))
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.LivePerformance.CharacterMonitorTrack.MeshInfo> meshInfos = _meshInfos;
			_prevClipIntensity = clipIntensity;
			float intensity = Intensity;
			foreach (MeshInfo item in meshInfos)
			{
				if (item.ShaderProperty != null)
				{
					global::Sekai.Core.ShaderProperty shaderProperty = item.ShaderProperty;
					shaderProperty.Intensity = intensity * clipIntensity;
					shaderProperty.OnUpdate();
				}
			}
		}

		private MeshInfo CreateMeshInfo(string targetName, global::UnityEngine.Transform stage)
		{
			global::UnityEngine.Transform transform = stage.Find(targetName);
			MeshInfo meshInfo;
			if (transform == null)
			{
				global::UnityEngine.Debug.LogWarning("[CharacterMonitorTrack] Target Mesh Names に不正なメッシュ名が含まれています : " + targetName);
				meshInfo = null;
			}
			else
			{
				global::UnityEngine.Renderer component = transform.GetComponent<global::UnityEngine.Renderer>();
				global::Sekai.Core.ShaderProperty component2 = transform.GetComponent<global::Sekai.Core.ShaderProperty>();
				meshInfo = new MeshInfo(component.sharedMaterial);
				meshInfo.Renderer = component;
				meshInfo.ShaderProperty = component2;
			}
			return meshInfo;
		}

		private MeshInfo CreateMeshInfo(TargetMeshData.MeshType meshType, int decorationIndex, string path, global::UnityEngine.Transform stage)
		{
			string targetName;
			switch (meshType)
			{
			case TargetMeshData.MeshType.Base:
				targetName = "Base/" + path;
				break;
			default:
				targetName = string.Empty;
				break;
			case TargetMeshData.MeshType.Decoration:
			{
				string text = $"StageDecoration{decorationIndex}";
				global::UnityEngine.Transform transform = stage.Find(text);
				if (!(transform == null))
				{
					if (!transform.gameObject.activeSelf)
					{
						text = $"StageDecoration{GetCurrentActiveDecorationIndex(stage)}";
					}
				}
				else
				{
					text = $"StageDecoration{GetCurrentActiveDecorationIndex(stage)}";
				}
				targetName = text + "/" + path;
				break;
			}
			}
			return CreateMeshInfo(targetName, stage);
		}

		private int GetCurrentActiveDecorationIndex(global::UnityEngine.Transform stage)
		{
			if (stage.childCount >= 1)
			{
				int num = 0;
				while (true)
				{
					global::UnityEngine.Transform child = stage.GetChild(num);
					if (child.gameObject.activeSelf && child.name.StartsWith("StageDecoration"))
					{
						return int.Parse(child.name.Substring("StageDecoration".Length));
					}
					if (num + 1 >= stage.childCount)
					{
						break;
					}
					num++;
				}
				return 0;
			}
			return 0;
		}

		public CharacterMonitorTrack()
		{
			global::UnityEngine.Vector2 one = global::UnityEngine.Vector2.one;
			FarClip = 1000f;
			_prevClipIntensity = -1f;
			FilterTiling = one;
			AspectRatio = 1.7777778f;
			NearClip = 0.3f;
		}
	}
}
