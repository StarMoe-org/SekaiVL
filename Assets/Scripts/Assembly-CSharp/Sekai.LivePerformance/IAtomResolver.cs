using CriWare;

namespace Sekai.LivePerformance
{
	public interface IAtomResolver
	{
		float GetBaseVolume();

		global::CriWare.CriAtomExAcb GetAcbForPreview(string fileName);
	}
}
