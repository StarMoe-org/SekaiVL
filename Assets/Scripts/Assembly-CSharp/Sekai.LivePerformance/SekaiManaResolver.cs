using System;
using System.Collections.Generic;
using CriWare;
using UnityEngine;

namespace Sekai.LivePerformance
{
	public class SekaiManaResolver : IManaResolver
	{
		public string GetFilePath(string fileName, global::Sekai.Streaming.MovieType movieType) => string.Empty;
		public void SetupMovieMaterial(global::System.Collections.Generic.List<global::Sekai.LivePerformance.ManaMeshInfo> targetMeshInfos, global::CriWare.CriManaMovieMaterial movieMaterial) { }
		public void ReleaseMovieMaterial(global::System.Collections.Generic.List<global::Sekai.LivePerformance.ManaMeshInfo> targetMeshInfos) { }
		public void AllReleaseMovieMaterials() { }
		public global::System.Collections.Generic.List<global::Sekai.LivePerformance.ManaMeshInfo> CreateMeshInfos(SekaiManaClip.TargetMeshData[] targetMeshData) => new global::System.Collections.Generic.List<ManaMeshInfo>();
		public ManaMeshInfo CreateMeshInfo(string targetName, global::UnityEngine.Transform stage) => null;
		public global::UnityEngine.Transform GetStageParent() => null;
	}
}
