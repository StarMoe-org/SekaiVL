using System;
using System.Linq;
using CP;
using Sekai.Live;

namespace Sekai
{
	public class LiveMusicData
	{
		public enum CollaborationModeState
		{
			Off,
			On
		}

		private global::Sekai.Live.MusicScore musicScore;
		private int cachedCustomTotalNoteCount;

		public MasterMusic Music { get; set; }
		public bool IsCollaboration => false;
		public MasterMusicDifficulty Difficulty { get; }
		public MusicDifficulty DifficultyEnum { get; }
		public string DifficultyString { get; }
		public MasterMusicVocal Vocal { get; set; }
		public bool IsTestPlay { get; set; }
		public long StartMusicTimeMs { get; set; }
		public bool PlayStartEffectEnabled { get; set; } = true;
		public CollaborationModeState CollaboModeState { get; private set; }
		public bool IsUseCustomScore { get; set; }
		public int CustomPlayLevel { get; set; }

		public global::Sekai.Live.MusicScore MusicScore
		{
			get => musicScore;
			set
			{
				musicScore = value;
				if (musicScore?.NoteArray != null)
					cachedCustomTotalNoteCount = musicScore.NoteArray.SelectMany(x => x.NoteList.Where(y => y.HasJudgment)).Count();
				else
					cachedCustomTotalNoteCount = 0;
			}
		}

		public int PlayLevel => IsUseCustomScore ? CustomPlayLevel : (Difficulty?.playLevel ?? 0);
		public int TotalNoteCount => IsUseCustomScore ? cachedCustomTotalNoteCount : (Difficulty?.totalNoteCount ?? 0);

		public LiveMusicData(int musicId, string difficulty, int vocalId, string liveType, CollaborationModeState collaboModeState)
		{
			try
			{
				MasterMusicAll all = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
				if (all != null)
				{
					Music = all.music;
					Difficulty = all.musicDifficulties?.FirstOrDefault(x => x.musicDifficulty == difficulty);
					DifficultyString = difficulty;
					DifficultyEnum = global::CP.TextUtility.StringToEnum(DifficultyString, MusicDifficulty.none);
					Vocal = all.musicVocals?.FirstOrDefault(x => x.id == vocalId);
				}
			}
			catch (Exception ex)
			{
				global::CP.LogUtility.LogException(ex);
			}
			CollaboModeState = collaboModeState;
		}
	}
}
