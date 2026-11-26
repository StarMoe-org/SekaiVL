using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class LivePerformanceData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private string id;

		[global::UnityEngine.SerializeField]
		private AvatarEvent[] avatarEvents;

		[global::UnityEngine.SerializeField]
		private PenlightEvent[] penlightEvents;

		[global::UnityEngine.SerializeField]
		private SoundEffectEvent[] soundEffectEvents;

		[global::UnityEngine.SerializeField]
		private AmbientLightEvent[] ambientLightEvents;

		[global::UnityEngine.SerializeField]
		private FogEvent[] fogEvents;

		[global::UnityEngine.SerializeField]
		private EffectEvent[] effectEvents;

		[global::UnityEngine.SerializeField]
		private StageEvent[] stageEvents;

		[global::UnityEngine.SerializeField]
		private ExtensionModelAnimationEvent[] extensionModelAnimationEvents;

		[global::UnityEngine.SerializeField]
		private JumpEvent[] jumpEvents;

		[global::UnityEngine.SerializeField]
		private ActionTimeEvent[] actionTimeEvents = new ActionTimeEvent[0];

		[global::UnityEngine.SerializeField]
		private PenlightTimeEvent[] penlightTimeEvents = new PenlightTimeEvent[0];

		public static LivePerformanceData Create(string id, AvatarEvent[] avatarEvents, PenlightEvent[] penlightEvents, SoundEffectEvent[] soundEffectEvents, EffectEvent[] effectEvents, StageEvent[] stageEvents, ExtensionModelAnimationEvent[] extensionModelAnimationEvents, FogEvent[] fogEvents, AmbientLightEvent[] ambientLightEvents, JumpEvent[] jumpEvents, ActionTimeEvent[] actionTimeEvents, PenlightTimeEvent[] penlightTimeEvents)
		{
			LivePerformanceData livePerformanceData = global::UnityEngine.ScriptableObject.CreateInstance<LivePerformanceData>();
			livePerformanceData.id = id;
			livePerformanceData.avatarEvents = avatarEvents;
			livePerformanceData.penlightEvents = penlightEvents;
			livePerformanceData.soundEffectEvents = soundEffectEvents;
			livePerformanceData.effectEvents = effectEvents;
			livePerformanceData.stageEvents = stageEvents;
			livePerformanceData.extensionModelAnimationEvents = extensionModelAnimationEvents;
			livePerformanceData.fogEvents = fogEvents;
			livePerformanceData.ambientLightEvents = ambientLightEvents;
			livePerformanceData.jumpEvents = jumpEvents;
			livePerformanceData.actionTimeEvents = actionTimeEvents;
			livePerformanceData.penlightTimeEvents = penlightTimeEvents;
			return livePerformanceData;
		}

		public PerformanceEvent[] GetPerformanceArray()
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.PerformanceEvent> list = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.PerformanceEvent>();
			list.AddRange(avatarEvents);
			list.AddRange(penlightEvents);
			list.AddRange(soundEffectEvents);
			list.AddRange(ambientLightEvents);
			list.AddRange(fogEvents);
			list.AddRange(effectEvents);
			list.AddRange(stageEvents);
			list.AddRange(extensionModelAnimationEvents);
			list.AddRange(jumpEvents);
			list.AddRange(actionTimeEvents);
			list.AddRange(penlightTimeEvents);
			return (from x in list
				orderby x.BarProgress
				orderby x.Bar
				select x).ToArray();
		}
	}
}
