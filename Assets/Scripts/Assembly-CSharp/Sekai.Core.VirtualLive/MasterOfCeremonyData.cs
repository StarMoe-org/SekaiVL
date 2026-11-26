using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class MasterOfCeremonyData : global::UnityEngine.ScriptableObject
	{
		public string Id;

		public CharacterSpawnEvent[] characterSpawnEvents;

		public CharacterUnspawnEvent[] characterUnspawnEvents;

		public CharacterMoveEvent[] characterMoveEvents;

		public CharacterRotateEvent[] characterRotateEvents;

		public CharacterMotionEvent[] characterMotionEvents;

		public CharacterTalkEvent[] characterTalkEvents;

		public CharacterIntaractionEvent[] characterIntaractionEvents;

		public EffectMCEvent[] effectMCEvents;

		public LightEvent[] lightEvents;

		public SoundEvent[] soundEvents;

		public BGMEvent[] bgmEvents;

		public AudienceEvent[] audienceEvents;

		public StageObjectSpawnEvent[] stageObjectSpawnEvents;

		public GlobalSpotlightEvent[] globalSpotlightEvents;

		public AisacEvent[] aisacEvents;

		public ScreenFadeEvent[] screenFadeEvents;

		public StartLookAtByPosEvent[] startLookAtByPosEvents;

		public StartLookAtByAngleEvent[] startLookAtByAngleEvents;

		public StartLookAtByCharaEvent[] startLookAtByCharaEvents;

		public StartLookAtByPlayerEvent[] startLookAtByPlayerEvents;

		public StopLookAtEvent[] stopLookAtEvents;

		public static MasterOfCeremonyData Create(string id)
		{
			MasterOfCeremonyData masterOfCeremonyData = global::UnityEngine.ScriptableObject.CreateInstance<MasterOfCeremonyData>();
			masterOfCeremonyData.Id = id;
			return masterOfCeremonyData;
		}

		public BaseEvent[] GetEventArray()
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.BaseEvent> list = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.BaseEvent>();
			AddList(list, characterSpawnEvents);
			AddList(list, characterUnspawnEvents);
			AddList(list, characterMoveEvents);
			AddList(list, characterRotateEvents);
			AddList(list, characterMotionEvents);
			AddList(list, characterTalkEvents);
			AddList(list, characterIntaractionEvents);
			AddList(list, effectMCEvents);
			AddList(list, lightEvents);
			AddList(list, soundEvents);
			AddList(list, bgmEvents);
			AddList(list, audienceEvents);
			AddList(list, stageObjectSpawnEvents);
			AddList(list, globalSpotlightEvents);
			AddList(list, aisacEvents);
			AddList(list, screenFadeEvents);
			AddList(list, startLookAtByPosEvents);
			AddList(list, startLookAtByAngleEvents);
			AddList(list, startLookAtByCharaEvents);
			AddList(list, startLookAtByPlayerEvents);
			AddList(list, stopLookAtEvents);
			return (from x in list
				orderby x.Time, x.Id
				select x).ToArray();
		}

		private void AddList(global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.BaseEvent> list, BaseEvent[] baseEvents)
		{
			if (list != null && baseEvents != null)
			{
				list.AddRange(baseEvents);
			}
		}
	}
}
