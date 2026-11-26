using System.Collections.Generic;
using System.Linq;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// A song and the MC stage after it mute tracks of the same timeline asset. The game never plays that song
	/// again; a replay does, so every binding starts from the mute flags the asset was loaded with.
	/// </summary>
	public static class VLTimelineMutes
	{
		private static readonly Dictionary<TrackAsset, bool> loaded = new Dictionary<TrackAsset, bool>();

		public static void Restore(IEnumerable<PlayableDirector> directors)
		{
			foreach (TrackAsset gone in loaded.Keys.Where(x => x == null).ToList())
			{
				loaded.Remove(gone);
			}
			foreach (PlayableDirector director in directors)
			{
				if (!(director.playableAsset is TimelineAsset timeline)) continue;
				foreach (TrackAsset track in timeline.GetRootTracks())
				{
					Restore(track);
				}
			}
		}

		private static void Restore(TrackAsset track)
		{
			if (track == null) return;
			if (!loaded.TryGetValue(track, out bool muted))
			{
				loaded.Add(track, track.muted);
			}
			else if (track.muted != muted)
			{
				track.muted = muted;
			}
			foreach (TrackAsset child in track.GetChildTracks())
			{
				Restore(child);
			}
		}
	}
}
