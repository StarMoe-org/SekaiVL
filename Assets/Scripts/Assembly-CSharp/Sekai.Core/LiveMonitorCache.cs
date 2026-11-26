using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteAlways]
	public static class LiveMonitorCache
	{
		private static readonly global::System.Collections.Generic.List<global::Sekai.Core.LiveMonitor> instances = new global::System.Collections.Generic.List<global::Sekai.Core.LiveMonitor>();

		public static global::System.Collections.Generic.List<global::Sekai.Core.LiveMonitor> Instances => instances;

		public static void Add(LiveMonitor liveMonitor)
		{
			instances.Add(liveMonitor);
		}

		public static void Remove(LiveMonitor liveMonitor)
		{
			instances.Remove(liveMonitor);
		}
	}
}
