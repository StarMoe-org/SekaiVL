using UnityEngine;

namespace MagicaCloth
{
	public class StopWatch
	{
		private float startTime;

		private float endTime;

		public float ElapsedSeconds
		{
			get
			{
				float num = startTime;
				return endTime - num;
			}
		}

		public float ElapsedMilliseconds
		{
			get
			{
				float num = startTime;
				return (endTime - num) * 1000f;
			}
		}

		public StopWatch Start()
		{
			startTime = global::UnityEngine.Time.realtimeSinceStartup;
			return this;
		}

		public StopWatch Stop()
		{
			endTime = global::UnityEngine.Time.realtimeSinceStartup;
			return this;
		}
	}
}
