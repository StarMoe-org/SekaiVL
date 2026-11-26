namespace Sekai.LivePerformance
{
	public struct CriAtomClipPlayConfig
	{
		public string cueSheetName;

		public string cueName;

		public long startTimeMs;

		public double speedRate;

		public bool loop;

		public CriAtomClipPlayConfig(string cueSheetName, string cueName, long startTimeMs, double speedRate, bool loop)
		{
			this.cueSheetName = cueSheetName;
			this.cueName = cueName;
			this.startTimeMs = startTimeMs;
			this.speedRate = speedRate;
			this.loop = loop;
		}
	}
}
