using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	[global::System.SerializableAttribute]
	public abstract class ShareDataObject : global::UnityEngine.ScriptableObject, IDataVerify, IDataHash
	{
		[global::UnityEngine.SerializeField]
		protected int dataHash;

		[global::UnityEngine.SerializeField]
		protected int dataVersion;

		public int SaveDataHash
		{
			get
			{
				return dataHash;
			}
			set
			{
				dataHash = value;
			}
		}

		public int SaveDataVersion
		{
			get
			{
				return dataVersion;
			}
			set
			{
				dataVersion = value;
			}
		}

		public abstract int GetDataHash();

		public abstract int GetVersion();

		public abstract Define.Error VerifyData();

		public virtual void CreateVerifyData()
		{
			dataHash = GetDataHash();
			dataVersion = GetVersion();
		}

		public virtual string GetInformation()
		{
			return "No information.";
		}

		public static T CreateShareData<T>(string dataName) where T : ShareDataObject
		{
			T result = global::UnityEngine.ScriptableObject.CreateInstance<T>();
			result.name = dataName;
			return result;
		}

		public static bool RemoveNullAndDuplication<T>(global::System.Collections.Generic.List<T> data)
		{
			bool result;
			if (data.Count >= 1)
			{
				int num = 0;
				result = false;
				while (true)
				{
					T val = data[num];
					if (val != null && data.IndexOf(val) >= num)
					{
						if (num + 1 >= data.Count)
						{
							break;
						}
						num++;
						continue;
					}
					data.RemoveAt(num);
					if (num < data.Count)
					{
						result = true;
						continue;
					}
					result = true;
					break;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		public static T Clone<T>(T source) where T : ShareDataObject
		{
			T result;
			if (source == null)
			{
				result = null;
			}
			else
			{
				result = UnityEngine.Object.Instantiate(source);
				string text = source.name;
				result.name = text;
			}
			return result;
		}
	}
}
