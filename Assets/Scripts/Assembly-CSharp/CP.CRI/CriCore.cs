using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CriWare;
using UnityEngine;

namespace CP.CRI
{
	public class CriCore<T> : global::CP.SingletonMonoBehaviour<T> where T : global::CP.SingletonMonoBehaviour<T>
	{
		private global::System.Collections.Generic.Dictionary<string, global::CriWare.CriAtomExPlayer> players;

		protected global::System.Collections.Generic.Dictionary<string, global::CP.CRI.CueInfo> cueSheetDictionary = new global::System.Collections.Generic.Dictionary<string, global::CP.CRI.CueInfo>();

		public global::CriWare.CriWareInitializer CriInitalizer { get; private set; }

		protected void Setup(string acfFileName)
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("CRIWARE");
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			gameObject.SetActive(value: false);
			CriInitalizer = gameObject.AddComponent<global::CriWare.CriWareInitializer>();
			global::CriWare.CriWareInitializer criWareInitializer = CriInitalizer;
			global::CriWare.CriFsConfig fileSystemConfig = criWareInitializer.fileSystemConfig;
			criWareInitializer.dontDestroyOnLoad = true;
			fileSystemConfig.numberOfLoaders = 64;
			global::CriWare.CriAtomConfig atomConfig = criWareInitializer.atomConfig;
			atomConfig.serverFrequency = 120f;
			global::CriWare.CriManaConfig manaConfig = criWareInitializer.manaConfig;
			manaConfig.numberOfDecoders = 32;
			manaConfig.numberOfMaxEntries = 8;
			atomConfig.iosOverrideIPodMusic = true;
			gameObject.SetActive(value: true);
			global::CriWare.CriAtom criAtom = gameObject.AddComponent<global::CriWare.CriAtom>();
			global::CriWare.CriWareErrorHandler criWareErrorHandler = gameObject.AddComponent<global::CriWare.CriWareErrorHandler>();
			bool flag = global::CriWare.CriAtomEx.RegisterAcf(null, global::System.IO.Path.Combine(global::CriWare.Common.streamingAssetsPath, acfFileName));
			players = new global::System.Collections.Generic.Dictionary<string, global::CriWare.CriAtomExPlayer>();
			AddPlayer(string.Empty, new global::CriWare.CriAtomExPlayer(enableAudioSyncedTimer: false));
		}

		protected void AddPlayer(string category, global::CriWare.CriAtomExPlayer player)
		{
			if (players.ContainsKey(category))
			{
				DestroyPlayer(category);
				players[category] = player;
			}
			else
			{
				players.Add(category, player);
			}
		}

		protected void DestroyPlayer(string category)
		{
			if (players.ContainsKey(category))
			{
				players[category].Dispose();
				players.Remove(category);
			}
		}

		public virtual void Load(string cueSheetName, string acbFileName)
		{
			if (!HasLoad(cueSheetName))
			{
				AddCueSheet(cueSheetName, acbFileName);
			}
		}

		protected void Load(string cueSheetName, byte[] acbBytes)
		{
			if (!HasLoad(cueSheetName))
			{
				AddCueSheet(cueSheetName, acbBytes);
			}
		}

		protected void AddCueSheet(string cueSheetName, byte[] acbBytes)
		{
			try
			{
				global::CriWare.CriAtomCueSheet criAtomCueSheet = global::CriWare.CriAtom.AddCueSheet(cueSheetName, acbBytes, null);
				AddQueSheetDictionary(cueSheetName, string.Empty);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected virtual void AddCueSheet(string cueSheetName, string acbFileName)
		{
			try
			{
				global::CriWare.CriAtomCueSheet criAtomCueSheet = global::CriWare.CriAtom.AddCueSheet(cueSheetName, acbFileName, null);
				AddQueSheetDictionary(cueSheetName, acbFileName);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected void AddQueSheetDictionary(string cueSheetName, string acbFileName)
		{
			global::CriWare.CriAtomCueSheet cueSheet = global::CriWare.CriAtom.GetCueSheet(cueSheetName);
			global::CriWare.CriAtomEx.CueInfo[] cueInfoList = cueSheet.acb.GetCueInfoList();
			int num = cueInfoList.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::CriWare.CriAtomEx.CueInfo atomExInfo = cueInfoList[(nint)num2];
				string text = cueInfoList[(nint)num2].name;
				if (text != null)
				{
					if (!cueSheetDictionary.ContainsKey(text))
					{
						CueInfo cueInfo = new CueInfo();
						cueInfo.CueSheetName = cueSheetName;
						cueInfo.AcbFileName = acbFileName;
						cueInfo.AtomExInfo = atomExInfo;
						cueInfo.CueSheet = cueSheet;
						cueSheetDictionary.Add(text, cueInfo);
					}
				}
				else
				{
					global::CP.LogUtility.LogError("info.name is null");
				}
				int num4 = cueInfoList.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		public global::CriWare.CriAtomEx.CueInfo[] GetCueInfos(string cueSheetName)
		{
			global::CriWare.CriAtomCueSheet cueSheet = global::CriWare.CriAtom.GetCueSheet(cueSheetName);
			if (cueSheet != null)
			{
				return cueSheet.acb.GetCueInfoList();
			}
			global::CP.LogUtility.LogError("サウンドのキューシートが見つかりません [" + cueSheetName + "]");
			return new global::CriWare.CriAtomEx.CueInfo[0];
		}

		protected virtual void RemoveCueSheet(string cueSheetName)
		{
			try
			{
				global::CriWare.CriAtomExAcb acb = global::CriWare.CriAtom.GetAcb(cueSheetName);
				if (acb == null)
				{
					return;
				}
				global::CriWare.CriAtomEx.CueInfo[] cueInfoList = acb.GetCueInfoList();
				int num = cueInfoList.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::System.Collections.Generic.Dictionary<string, global::CP.CRI.CueInfo> dictionary = cueSheetDictionary;
						if (dictionary == null)
						{
							throw new global::System.NullReferenceException();
						}
						string key = cueInfoList[(nint)num2].name;
						if (dictionary.ContainsKey(key))
						{
							bool flag = cueSheetDictionary.Remove(key);
						}
						int num4 = cueInfoList.Length;
						if (num2 + 1L >= num4)
						{
							break;
						}
						num2++;
						num3 = (uint)num4;
					}
					global::CriWare.CriAtom.RemoveCueSheet(cueSheetName);
				}
				else
				{
					global::CriWare.CriAtom.RemoveCueSheet(cueSheetName);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public virtual void Unload(string cueSheetName)
		{
			if (HasLoad(cueSheetName))
			{
				RemoveCueSheet(cueSheetName);
			}
		}

		protected void UnloadAll(string[] ignoreSheetNames = null)
		{
			string[] array = cueSheetDictionary.Values.Select((CueInfo x) => x.CueSheetName).ToArray();
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if (ignoreSheetNames != null)
				{
					if (ignoreSheetNames.Contains(array[(nint)num2]))
					{
						goto IL_016c;
					}
					num3 = (uint)array.Length;
				}
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				Unload(array[(nint)num2]);
				IL_016c:
				int num4 = array.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		protected global::CriWare.CriAtomExPlayer GetPlayer(string category)
		{
			string key = ((category == null) ? string.Empty : category);
			global::System.Collections.Generic.Dictionary<string, global::CriWare.CriAtomExPlayer> dictionary;
			if (players.ContainsKey(key))
			{
				dictionary = players;
			}
			else
			{
				global::CP.LogUtility.LogError("CriAtomExPlayerが見つかりません¥nデフォルトのプレイヤーを利用します.");
				dictionary = players;
				key = string.Empty;
			}
			return dictionary[key];
		}

		private bool HasLoad(string cueSheetName)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.Dictionary<string, global::CP.CRI.CueInfo>.ValueCollection.Enumerator enumerator = cueSheetDictionary.Values.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					if (!(enumerator.Current.CueSheetName == cueSheetName))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		public bool ExistsCueName(string cueName)
		{
			return cueSheetDictionary?.ContainsKey(cueName) ?? false;
		}
	}
}
