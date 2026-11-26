using System;
using CP;
using Sekai.Core;
using Sekai.SUS;
using UnityEngine;

namespace Sekai.Live
{
	public class MusicScoreFactory
	{
		public static MusicScore Create(global::Sekai.LiveBootDataBase bootData)
		{
			global::Sekai.LiveMusicData musicData = bootData.MusicData;
			global::Sekai.MasterMusicVocal vocal = musicData.Vocal;
			if (vocal == null)
			{
				throw new global::System.NullReferenceException();
			}
			MusicScore musicScore = musicData.MusicScore;
			if (musicScore != null)
			{
				musicScore.ResetNote();
				bootData.MusicData.MusicScore.ResetEvent();
				return bootData.MusicData.MusicScore;
			}
			return Create(vocal.musicId, musicData.DifficultyString);
		}

		public static MusicScore Create(int musicId, string musicDifficulty, bool isNeedComboNote = true, bool? overrideMirror = null)
		{
			global::Sekai.SUS.Converter converter = new global::Sekai.SUS.Converter();
			int num;
			string bundleName;
			if (global::Sekai.Core.EntryPoint.PlayMode == Sekai.Core.PlayMode.TutorialLive)
			{
				num = musicId;
				bundleName = "tutorial";
			}
			else
			{
				num = musicId;
				bundleName = num.ToString("0000") + "_01";
			}
			global::UnityEngine.TextAsset textAsset = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.TextAsset>(global::Sekai.AssetBundleNames.GetLiveMusicScoreName(bundleName), musicDifficulty);
			if (textAsset == null)
			{
				global::CP.LogUtility.LogError($"譜面データが見つかりませんでした. musicId:{num} musicDifficulty:{musicDifficulty}");
				return null;
			}
			return converter.Convert(textAsset.text, isNeedComboNote, overrideMirror);
		}

		public static MusicScore CreateDifficultyOnly(int musicId, string loadDifficulty, bool isNeedComboNote = false, bool? overrideMirror = null)
		{
			return Create(musicId, loadDifficulty, isNeedComboNote, overrideMirror);
		}

		public static string GetInfoSusText(string abName, string loadDifficulty)
		{
			return global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.TextAsset>(abName, "info")?.text;
		}

		public static void InjectSkillFeverFromInfoScore(int musicId, string feverDifficulty, MusicScore musicScore)
		{
		}

		public static MusicScore Create(string assetBundleName)
		{
			return new global::Sekai.SUS.Converter().Convert(global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.TextAsset>(global::Sekai.AssetBundleNames.GetLiveMusicScoreName(assetBundleName), "normal").text);
		}
	}
}
