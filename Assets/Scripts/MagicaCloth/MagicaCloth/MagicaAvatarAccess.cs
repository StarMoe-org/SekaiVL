using System;

namespace MagicaCloth
{
	public abstract class MagicaAvatarAccess : global::System.IDisposable
	{
		protected MagicaAvatar owner;

		protected MagicaAvatarRuntime Runtime => owner.Runtime;

		public void SetParent(MagicaAvatar avatar)
		{
			owner = avatar;
		}

		public abstract void Create();

		public abstract void Dispose();

		public abstract void Active();

		public abstract void Inactive();
	}
}
