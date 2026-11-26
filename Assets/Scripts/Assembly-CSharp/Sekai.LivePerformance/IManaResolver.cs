using System.Collections.Generic;
using CriWare;
using UnityEngine;

namespace Sekai.Streaming
{
	public enum MovieType
	{
		None = 0,
		Main = 1,
		Sub = 2
	}
}

namespace Sekai.LivePerformance
{
	public interface IManaResolver
	{
		string GetFilePath(string fileName, global::Sekai.Streaming.MovieType movieType);
		void SetupMovieMaterial(global::System.Collections.Generic.List<global::Sekai.LivePerformance.ManaMeshInfo> targetMeshInfos, global::CriWare.CriManaMovieMaterial movieMaterial);
		void ReleaseMovieMaterial(global::System.Collections.Generic.List<global::Sekai.LivePerformance.ManaMeshInfo> targetMeshInfos);
		void AllReleaseMovieMaterials();
		global::System.Collections.Generic.List<global::Sekai.LivePerformance.ManaMeshInfo> CreateMeshInfos(SekaiManaClip.TargetMeshData[] targetMeshData);
		ManaMeshInfo CreateMeshInfo(string targetName, global::UnityEngine.Transform stage);
		global::UnityEngine.Transform GetStageParent();
	}
}
