using System;
using CP;
using CriWare;

namespace Sekai.LivePerformance
{
	public class SekaiAtomResolver : IAtomResolver
	{
		public enum AtomSourceType
		{
			Bgm,
			Se
		}

		private AtomSourceType _type;

		public SekaiAtomResolver(AtomSourceType type)
		{
			_type = type;
		}

		public float GetBaseVolume()
		{
			switch (_type)
			{
			default:
				return 1f;
			case AtomSourceType.Bgm:
			{
				global::Sekai.BGMPlayer bGMPlayer = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.BGMPlayer;
				if (bGMPlayer != null)
				{
					return bGMPlayer.PlayerVolume;
				}
				throw new global::System.NullReferenceException();
			}
			case AtomSourceType.Se:
				return global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SoundEffectPlayer.PlayerVolume;
			}
		}

		public global::CriWare.CriAtomExAcb GetAcbForPreview(string fileName)
		{
			return null;
		}
	}
}
