using System;
using System.Collections.Generic;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class ImageSequenceClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public class MeshInfo
		{
			public global::UnityEngine.Renderer Renderer;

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

		private global::UnityEngine.Material _material;

		private global::System.Collections.Generic.List<global::Sekai.LivePerformance.ImageSequenceClip.MeshInfo> _meshInfos;

		[global::UnityEngine.SerializeField]
		public TargetMeshData[] TargetMeshDatas;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Looping;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.EmptyPlayableBehaviour>.Create(graph);
		}

		public void Setup()
		{
			global::UnityEngine.Transform stageParent = GetStageParent();
			_material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Sekai/SekaiRP/Default/Transparent"));
			_meshInfos = new global::System.Collections.Generic.List<global::Sekai.LivePerformance.ImageSequenceClip.MeshInfo>();
			TargetMeshData[] targetMeshDatas = TargetMeshDatas;
			if (targetMeshDatas.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				TargetMeshData targetMeshData = targetMeshDatas[(nint)num];
				string[] meshPaths = targetMeshData.meshPaths;
				if (meshPaths.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						MeshInfo meshInfo = CreateMeshInfo(path: meshPaths[(nint)num3], meshType: targetMeshData.meshType, decorationIndex: targetMeshData.decorationIndex, stage: stageParent);
						meshInfo.Renderer.sharedMaterial = _material;
						_meshInfos.Add(meshInfo);
						if (num3 + 1L >= meshPaths.Length)
						{
							break;
						}
						num3++;
					}
				}
				if (num2 + 1 >= targetMeshDatas.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void OnDestroy()
		{
			global::System.Collections.Generic.List<global::Sekai.LivePerformance.ImageSequenceClip.MeshInfo> meshInfos = _meshInfos;
			if (meshInfos != null)
			{
				foreach (MeshInfo item in meshInfos)
				{
					item.Dispose();
				}
				_meshInfos = null;
			}
			if (_material != null)
			{
				UnityEngine.Object.DestroyImmediate(_material);
			}
		}

		public void SetTexture(global::UnityEngine.Texture2D texture)
		{
			_material.mainTexture = texture;
		}

		public MeshInfo CreateMeshInfo(string targetName, global::UnityEngine.Transform stage)
		{
			global::UnityEngine.Transform transform = stage.Find(targetName);
			MeshInfo meshInfo;
			if (transform == null)
			{
				global::UnityEngine.Debug.LogWarning("[ImageSequenceClip] Target Mesh Names に不正なメッシュ名が含まれています : " + targetName);
				meshInfo = null;
			}
			else
			{
				global::UnityEngine.Renderer component = transform.GetComponent<global::UnityEngine.Renderer>();
				meshInfo = new MeshInfo(component.sharedMaterial);
				meshInfo.Renderer = component;
			}
			return meshInfo;
		}

		private MeshInfo CreateMeshInfo(TargetMeshData.MeshType meshType, int decorationIndex, string path, global::UnityEngine.Transform stage)
		{
			return CreateMeshInfo(meshType switch
			{
				TargetMeshData.MeshType.Base => "Base/" + path, 
				TargetMeshData.MeshType.Decoration => $"StageDecoration{decorationIndex}/{path}", 
				_ => string.Empty, 
			}, stage);
		}

		private global::UnityEngine.Transform GetStageParent()
		{
			global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.Find("Stage");
			if (gameObject == null)
			{
				global::UnityEngine.Debug.LogError("[ImageSequenceClip] Not Found Stage");
				return null;
			}
			return gameObject.transform;
		}
	}
}
