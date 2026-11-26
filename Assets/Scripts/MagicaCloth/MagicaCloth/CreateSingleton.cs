using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace MagicaCloth
{
	public abstract class CreateSingleton<T> : global::UnityEngine.MonoBehaviour where T : global::UnityEngine.MonoBehaviour
	{
		private static T instance;

		private static T initInstance;

		private static bool isDestroy;

		public static T Instance
		{
			get
			{
				if (instance == null)
				{
					instance = UnityEngine.Object.FindObjectOfType<T>();
					if (!(instance == null))
					{
						InitInstance();
						return instance;
					}
					if (!global::UnityEngine.Application.isPlaying)
					{
						InitInstance();
						return instance;
					}
					instance = new global::UnityEngine.GameObject(typeof(T).Name).AddComponent<T>();
				}
				InitInstance();
				return instance;
			}
		}

		protected static void InitMember()
		{
			instance = null;
			initInstance = null;
			isDestroy = false;
		}

		private static void InitInstance()
		{
			if (initInstance == null && instance != null && global::UnityEngine.Application.isPlaying)
			{
				T val = instance;
				UnityEngine.Object.DontDestroyOnLoad(val.gameObject);
				T val2 = instance;
				if (val2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(val2 is CreateSingleton<T>))
				{
					throw new global::System.NullReferenceException();
				}
				CreateSingleton<T> createSingleton = val2 as CreateSingleton<T>;
				bool flag = val2 is CreateSingleton<T>;
				if (!flag)
				{
					global::ReSekai.Decompiler.Unrecovered.At(165795960uL);
				}
				else
				{
					CreateSingleton<T> createSingleton2 = val2 as CreateSingleton<T>;
					((!flag) ? null : createSingleton).InitSingleton();
				}
				initInstance = instance;
			}
		}

		public static bool IsInstance()
		{
			if (instance != null)
			{
				return !isDestroy;
			}
			return false;
		}

		protected virtual void Awake()
		{
			if (instance == null)
			{
				T val2;
				if (this is T val)
				{
					val2 = val;
					if (val2 is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val2 = null;
				}
				instance = val2;
				if (this is T val3 && val3 is null)
				{
					throw new global::System.InvalidCastException();
				}
				InitInstance();
			}
			else
			{
				if (!(instance != this))
				{
					return;
				}
				T val4 = instance;
				if (!(val4 is CreateSingleton<T>))
				{
					throw new global::System.NullReferenceException();
				}
				CreateSingleton<T> createSingleton = val4 as CreateSingleton<T>;
				bool flag = val4 is CreateSingleton<T>;
				CreateSingleton<T> createSingleton2;
				if (!flag)
				{
					createSingleton2 = null;
				}
				else
				{
					CreateSingleton<T> createSingleton3 = val4 as CreateSingleton<T>;
					createSingleton2 = ((!flag) ? null : createSingleton);
				}
				T val6;
				if (this is T val5)
				{
					val6 = val5;
					if (val6 is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val6 = null;
				}
				createSingleton2.DuplicateDetection(val6);
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		protected virtual void OnDestroy()
		{
			if (instance == this)
			{
				isDestroy = true;
			}
		}

		protected virtual void DuplicateDetection(T duplicate)
		{
		}

		public abstract void InitSingleton();
	}
}
