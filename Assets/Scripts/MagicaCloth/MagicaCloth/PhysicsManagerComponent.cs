using System;
using System.Collections.Generic;

namespace MagicaCloth
{
	public class PhysicsManagerComponent : PhysicsManagerAccess
	{
		private readonly global::System.Collections.Generic.HashSet<global::MagicaCloth.CoreComponent> componentSet = new global::System.Collections.Generic.HashSet<global::MagicaCloth.CoreComponent>();

		private global::System.Collections.Generic.HashSet<global::MagicaCloth.ParticleComponent> dataUpdateParticleSet = new global::System.Collections.Generic.HashSet<global::MagicaCloth.ParticleComponent>();

		public int ComponentCount => componentSet.Count;

		public override void Create()
		{
		}

		public override void Dispose()
		{
		}

		public global::System.Collections.Generic.List<global::MagicaCloth.CoreComponent> GetComponentList()
		{
			return new global::System.Collections.Generic.List<global::MagicaCloth.CoreComponent>(componentSet);
		}

		public void ComponentAction(global::System.Action<global::MagicaCloth.CoreComponent> act)
		{
			foreach (CoreComponent item in componentSet)
			{
				if (item != null)
				{
					act(item);
				}
			}
		}

		public void UpdateComponentStatus()
		{
			foreach (CoreComponent item in componentSet)
			{
				if (!(item == null) && item.Status.IsInitSuccess)
				{
					bool flag = item.Status.UpdateStatus();
				}
			}
		}

		public void AddComponent(CoreComponent comp)
		{
			componentSet.Add(comp);
		}

		public void RemoveComponent(CoreComponent comp)
		{
			if (componentSet.Contains(comp))
			{
				componentSet.Remove(comp);
			}
		}

		internal void ReserveDataUpdateParticleComponent(ParticleComponent comp)
		{
			dataUpdateParticleSet.Add(comp);
		}

		internal void DataUpdateParticleComponent()
		{
			global::System.Collections.Generic.HashSet<global::MagicaCloth.ParticleComponent> hashSet = dataUpdateParticleSet;
			if (hashSet.Count < 1)
			{
				return;
			}
			foreach (ParticleComponent item in hashSet)
			{
				item?.DataUpdate();
			}
			dataUpdateParticleSet.Clear();
		}
	}
}
