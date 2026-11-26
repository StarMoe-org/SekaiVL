using CriWare;

public class AudioSyncedUnityTimer
{
	private global::CriWare.CriAtomExPlayback playback;

	private long playbackTimeMs = -1L;

	private long debugAudioSyncedTime = -1L;

	private long referenceAudioTimeMs = -1L;

	private float referenceUnityTime = -1f;

	private bool isWaitingForAudioTimeUpdate;

	private const long maximumDiffMs = 62L;

	private const long startTimeForUnityBasedUpdate = 100L;

	public long PlaybackTime => playbackTimeMs;

	public long DebugAudioSyncedTime => debugAudioSyncedTime;

	public AudioSyncedUnityTimer(global::CriWare.CriAtomExPlayback playback)
	{
		this.playback = playback;
	}

	public void Execute(float unityTime)
	{
#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
		playbackTimeMs = debugAudioSyncedTime = playback.GetTimeSyncedWithAudio();
#else
		long playbackTime = -1L;
		float timeScale = 1f;
		playback.GetTimeAndScaleSyncedWithAudio(ref playbackTime, ref timeScale);
		debugAudioSyncedTime = playbackTime;
		if (playbackTime > 99L)
		{
			long num = referenceAudioTimeMs;
			if ((ulong)num >> 63 << 63 != 0L)
			{
				referenceAudioTimeMs = playbackTime;
				referenceUnityTime = unityTime;
				num = playbackTime;
			}
			if (isWaitingForAudioTimeUpdate)
			{
				long num2 = playbackTimeMs;
				referenceAudioTimeMs = playbackTime;
				referenceUnityTime = unityTime;
				if (playbackTime > num2)
				{
					playbackTimeMs = playbackTime;
					isWaitingForAudioTimeUpdate = false;
				}
				return;
			}
			float num3 = referenceUnityTime;
			long num4;
			if ((unityTime - num3) * timeScale * 1000f == float.PositiveInfinity)
			{
				num4 = long.MinValue;
			}
			else
			{
				float num5 = (unityTime - num3) * timeScale * 1000f;
				num4 = ((num5 != num5) ? 0L : ((!(num5 < 9.223372E+18f)) ? long.MaxValue : ((num5 > -9.223372E+18f) ? ((long)num5) : long.MinValue)));
			}
			if (num4 + num - playbackTime < 63L)
			{
				long num6 = playbackTime;
				long num7;
				if ((unityTime - num3) * timeScale * 1000f == float.PositiveInfinity)
				{
					num7 = long.MinValue;
				}
				else
				{
					float num8 = (unityTime - num3) * timeScale * 1000f;
					num7 = ((num8 != num8) ? 0L : ((!(num8 < 9.223372E+18f)) ? long.MaxValue : ((num8 > -9.223372E+18f) ? ((long)num8) : long.MinValue)));
				}
				if (num6 - (num7 + num) < 63L)
				{
					long num9;
					if ((unityTime - num3) * timeScale * 1000f == float.PositiveInfinity)
					{
						num9 = long.MinValue;
					}
					else
					{
						float num10 = (unityTime - num3) * timeScale * 1000f;
						num9 = ((num10 != num10) ? 0L : ((!(num10 < 9.223372E+18f)) ? long.MaxValue : ((num10 > -9.223372E+18f) ? ((long)num10) : long.MinValue)));
					}
					playbackTimeMs = num9 + num;
				}
				else
				{
					playbackTimeMs = playbackTime;
					referenceAudioTimeMs = playbackTime;
					referenceUnityTime = unityTime;
				}
			}
			else
			{
				playbackTimeMs = playbackTime + 62L;
				isWaitingForAudioTimeUpdate = true;
			}
		}
		else
		{
			playbackTimeMs = playbackTime;
		}
#endif
	}
}
