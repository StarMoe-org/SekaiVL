using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	[global::System.SerializableAttribute]
	public class PhysicsTeamData : IDataHash
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::MagicaCloth.ColliderComponent> colliderList = new global::System.Collections.Generic.List<global::MagicaCloth.ColliderComponent>();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::MagicaCloth.ColliderComponent> penetrationIgnoreColliderList = new global::System.Collections.Generic.List<global::MagicaCloth.ColliderComponent>();

		[global::UnityEngine.SerializeField]
		private bool mergeAvatarCollider = true;

		private global::System.Collections.Generic.List<global::MagicaCloth.ColliderComponent> addColliderList = new global::System.Collections.Generic.List<global::MagicaCloth.ColliderComponent>();

		public int ColliderCount => colliderList.Count;

		public global::System.Collections.Generic.List<global::MagicaCloth.ColliderComponent> ColliderList => colliderList;

		public global::System.Collections.Generic.List<global::MagicaCloth.ColliderComponent> PenetrationIgnoreColliderList => penetrationIgnoreColliderList;

		public bool MergeAvatarCollider => mergeAvatarCollider;

		public int GetDataHash()
		{
			return colliderList.GetDataHash();
		}

		public void Init(int teamId)
		{
			foreach (ColliderComponent collider in colliderList)
			{
				if ((bool)collider)
				{
					ChunkData chunkData = collider.CreateColliderParticle(teamId);
				}
			}
		}

		public void Dispose(int teamId)
		{
			if (!CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				return;
			}
			foreach (ColliderComponent collider in colliderList)
			{
				if ((bool)collider)
				{
					collider.RemoveColliderParticle(teamId);
				}
			}
			foreach (ColliderComponent addCollider in addColliderList)
			{
				if ((bool)addCollider)
				{
					addCollider.RemoveColliderParticle(teamId);
				}
			}
			global::System.Collections.Generic.List<global::MagicaCloth.ColliderComponent> list = addColliderList;
			int count = list.Count;
			list.Clear();
		}

		public void AddCollider(ColliderComponent collider)
		{
			if ((bool)collider && !addColliderList.Contains(collider))
			{
				addColliderList.Add(collider);
			}
		}

		public void RemoveCollider(ColliderComponent collider)
		{
			if ((bool)collider)
			{
				if (addColliderList.Contains(collider))
				{
					bool flag = addColliderList.Remove(collider);
				}
				if (colliderList.Contains(collider))
				{
					global::System.Collections.Generic.List<global::MagicaCloth.ColliderComponent> list = colliderList;
					list[list.IndexOf(collider)] = null;
				}
			}
		}

		internal void UpdateStatus()
		{
			foreach (ColliderComponent collider in colliderList)
			{
				if (collider != null)
				{
					bool flag = collider.Status.UpdateStatus();
				}
			}
		}

		public void ValidateColliderList()
		{
			ShareDataObject.RemoveNullAndDuplication(colliderList);
		}
	}
}
