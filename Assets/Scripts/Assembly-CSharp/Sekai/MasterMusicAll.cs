using System;
using System.Linq;
using MessagePack;

namespace Sekai
{
	[MessagePackObject(false)]
	public class MasterMusicAll
	{
		[Key("id")] public int id;
		[Key("music")] public MasterMusic music;
		[Key("musicDifficulties")] public MasterMusicDifficulty[] musicDifficulties;
		[Key("musicVocals")] public MasterMusicVocal[] musicVocals;
		[Key("isLimitedTimeMusic")] public bool isLimitedTimeMusic;

		[IgnoreMember] public string ArtistName => string.Empty;

		public bool ExistDifficulty(MusicDifficulty difficulty)
			=> musicDifficulties != null && musicDifficulties.Any(i => i.MusicDifficulty == difficulty);

		public MasterMusicDifficulty GetMasterMusicDifficulty(MusicDifficulty difficulty)
			=> musicDifficulties?.FirstOrDefault(x => x.MusicDifficulty == difficulty);

		public int GetPlayLevelByDifficulty(MusicDifficulty difficulty)
			=> musicDifficulties?.FirstOrDefault(x => x.MusicDifficulty == difficulty)?.playLevel ?? 0;
	}
}
