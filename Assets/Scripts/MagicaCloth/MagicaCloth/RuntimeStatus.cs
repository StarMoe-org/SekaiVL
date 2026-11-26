using System;
using System.Collections.Generic;

namespace MagicaCloth
{
	public class RuntimeStatus
	{
		private bool initStart;

		private bool init;

		private bool initError;

		private bool enable;

		private bool userEnable = true;

		private bool runtimeError;

		private bool dispose;

		private bool isActive;

		private bool isDirty;

		internal global::System.Action UpdateStatusAction;

		internal global::System.Action DisconnectedAction;

		internal global::System.Func<object> OwnerFunc;

		internal global::System.Collections.Generic.HashSet<global::MagicaCloth.RuntimeStatus> parentStatusSet { get; private set; } = new global::System.Collections.Generic.HashSet<global::MagicaCloth.RuntimeStatus>();

		internal global::System.Collections.Generic.HashSet<global::MagicaCloth.RuntimeStatus> childStatusSet { get; private set; } = new global::System.Collections.Generic.HashSet<global::MagicaCloth.RuntimeStatus>();

		public bool IsActive
		{
			get
			{
				if (isActive)
				{
					return !dispose;
				}
				return false;
			}
		}

		public bool IsInitStart => initStart;

		public bool IsInitComplete => init;

		public bool IsInitSuccess
		{
			get
			{
				if (init)
				{
					return !initError;
				}
				return false;
			}
		}

		public bool IsInitError
		{
			get
			{
				if (init)
				{
					return initError;
				}
				return false;
			}
		}

		public bool IsDispose => dispose;

		public bool IsDirty => isDirty;

		public void SetInitStart()
		{
			initStart = true;
		}

		public void SetInitComplete()
		{
			init = true;
		}

		public void SetInitError()
		{
			initError = true;
		}

		public bool SetEnable(bool sw)
		{
			bool flag = enable;
			enable = sw;
			return flag != sw;
		}

		public bool SetUserEnable(bool sw)
		{
			bool flag = userEnable;
			userEnable = sw;
			return flag != sw;
		}

		public bool SetRuntimeError(bool sw)
		{
			bool flag = runtimeError;
			runtimeError = sw;
			return flag != sw;
		}

		public void SetDispose()
		{
			dispose = true;
		}

		public void SetDirty()
		{
			isDirty = true;
		}

		public void ClearDirty()
		{
			isDirty = false;
		}

		public bool UpdateStatus()
		{
			if (!dispose)
			{
				int num = ((init && !initError && enable && userEnable && !runtimeError && IsParentStatusActive()) ? 1 : 0);
				bool flag = CreateSingleton<MagicaPhysicsManager>.IsInstance();
				int num2 = ((num != 0) ? (flag ? (CreateSingleton<MagicaPhysicsManager>.Instance.IsActive ? 1 : 0) : ((!flag) ? num : 0)) : ((!flag) ? num : 0));
				if (isActive == (num2 != 0))
				{
					return false;
				}
				global::System.Action updateStatusAction = UpdateStatusAction;
				isActive = num2 != 0;
				updateStatusAction?.Invoke();
				{
					foreach (RuntimeStatus item in childStatusSet)
					{
						if (item != null)
						{
							bool flag2 = item.UpdateStatus();
						}
					}
					return true;
				}
			}
			return false;
		}

		public void AddParentStatus(RuntimeStatus status)
		{
			parentStatusSet.Add(status);
		}

		public void RemoveParentStatus(RuntimeStatus status)
		{
			bool flag = parentStatusSet.Remove(status);
			bool flag2 = parentStatusSet.Remove(null);
			if (parentStatusSet.Count == 0 && childStatusSet.Count == 0)
			{
				DisconnectedAction?.Invoke();
			}
		}

		public void AddChildStatus(RuntimeStatus status)
		{
			childStatusSet.Add(status);
		}

		public void RemoveChildStatus(RuntimeStatus status)
		{
			bool flag = childStatusSet.Remove(status);
			bool flag2 = childStatusSet.Remove(null);
			if (parentStatusSet.Count == 0 && childStatusSet.Count == 0)
			{
				DisconnectedAction?.Invoke();
			}
		}

		public void LinkParentStatus(RuntimeStatus parent)
		{
			AddParentStatus(parent);
			parent.AddChildStatus(this);
		}

		public void UnlinkParentStatus(RuntimeStatus parent)
		{
			RemoveParentStatus(parent);
			parent.RemoveChildStatus(this);
		}

		private bool IsParentStatusActive()
		{
			global::System.Collections.Generic.HashSet<global::MagicaCloth.RuntimeStatus> hashSet = parentStatusSet;
			if (hashSet.Count != 0)
			{
				global::System.Collections.Generic.HashSet<global::MagicaCloth.RuntimeStatus>.Enumerator enumerator = hashSet.GetEnumerator();
				bool flag;
				int num;
				while (true)
				{
					try
					{
						flag = enumerator.MoveNext();
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							flag = false;
							num = 0;
							break;
						}
						throw;
					}
					if (flag)
					{
						if (enumerator.Current == null || !enumerator.Current.isActive || enumerator.Current.dispose)
						{
							continue;
						}
						num = 5;
					}
					else
					{
						num = 6;
					}
					enumerator.Dispose();
					break;
				}
				return flag && num == 5;
			}
			return true;
		}
	}
}
