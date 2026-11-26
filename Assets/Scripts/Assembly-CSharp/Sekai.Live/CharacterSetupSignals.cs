using Sekai.Core;

namespace Sekai.Live
{
	public class CharacterSetupSignals
	{
		public readonly bool isHeelOffset;

		public CharacterSetupSignals(global::Sekai.Core.CharacterInfo info)
		{
			isHeelOffset = info.IsHeelOffset;
		}

		public CharacterSetupSignals(bool isHeelOffset)
		{
			this.isHeelOffset = isHeelOffset;
		}
	}
}
