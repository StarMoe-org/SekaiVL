using System;
using System.Collections.Generic;
using System.IO;
using CriWare;
using UnityEngine;

namespace Sekai.LivePerformance
{
	public class CriAtomTimelinePreviewer : global::System.IDisposable
	{
		private struct PlayerSource
		{
			public readonly global::CriWare.CriAtomExPlayer player;

			public readonly global::CriWare.CriAtomEx3dSource source3d;

			public PlayerSource(global::CriWare.CriAtomEx3dListener listener)
			{
				player = new global::CriWare.CriAtomExPlayer();
				source3d = new global::CriWare.CriAtomEx3dSource();
				source3d.SetPosition(0f, 0f, 0f);
				source3d.Update();
				player.Set3dSource(source3d);
				player.Set3dListener(listener);
				player.UpdateAll();
			}
		}

		private static CriAtomTimelinePreviewer instance;

		private global::CriWare.CriAtom atom;

		private string lastAcfFile = "";

		private global::System.Collections.Generic.Dictionary<string, global::CriWare.CriAtomExAcb> acbTable;

		private global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.LivePerformance.CriAtomTimelinePreviewer.PlayerSource> playerTable;

		private global::CriWare.CriAtomEx3dListener listener3d;

		public static CriAtomTimelinePreviewer Instance
		{
			get
			{
				CriAtomTimelinePreviewer criAtomTimelinePreviewer = instance;
				if (criAtomTimelinePreviewer == null)
				{
					instance = new CriAtomTimelinePreviewer();
					criAtomTimelinePreviewer = instance;
				}
				return criAtomTimelinePreviewer;
			}
		}

		public static bool IsInitialized => instance != null;

		public static void InstanceDispose()
		{
			CriAtomTimelinePreviewer criAtomTimelinePreviewer = instance;
			if (criAtomTimelinePreviewer != null)
			{
				criAtomTimelinePreviewer.Dispose();
				instance = null;
			}
		}

		public CriAtomTimelinePreviewer()
		{
			acbTable = new global::System.Collections.Generic.Dictionary<string, global::CriWare.CriAtomExAcb>();
			playerTable = new global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.LivePerformance.CriAtomTimelinePreviewer.PlayerSource>();
			if (listener3d == null)
			{
				listener3d = new global::CriWare.CriAtomEx3dListener();
				listener3d.SetPosition(0f, 0f, 0f);
				listener3d.Update();
			}
		}

		public global::CriWare.CriAtomExPlayer GetPlayer(global::System.Guid trackId)
		{
			if (playerTable.ContainsKey(trackId))
			{
				return playerTable[trackId].player;
			}
			global::CriWare.CriAtomEx3dListener listener = listener3d;
			PlayerSource playerSource = default;
			playerSource = new PlayerSource(listener);
			try
			{
				playerTable.Add(trackId, playerSource);
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError("[CRIWARE] Timeline Previewer: Failed adding preview player (" + ex.Message + ")");
			}
			return playerSource.player;
		}

		public void SetCue(global::System.Guid trackId, global::CriWare.CriAtomExAcb acb, string cueName)
		{
			if (acb != null)
			{
				if (string.IsNullOrEmpty(cueName))
				{
					global::UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: insufficient ACB or cue name");
				}
				else
				{
					GetPlayer(trackId).SetCue(acb, cueName);
				}
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: insufficient ACB or cue name");
			}
		}

		public global::CriWare.CriAtomExAcb GetAcb(string cueSheetName, IAtomResolver resolver)
		{
			global::CriWare.CriAtomExAcb criAtomExAcb;
			if (string.IsNullOrEmpty(cueSheetName))
			{
				global::UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: cuesheet name is vacant");
				criAtomExAcb = null;
			}
			else
			{
				UnityEngine.Object obj = UnityEngine.Object.FindObjectOfType(typeof(global::CriWare.CriAtom));
				if (obj is not null)
				{
					if (!(obj is global::CriWare.CriAtom))
					{
						throw new global::System.InvalidCastException();
					}
					atom = obj as global::CriWare.CriAtom;
					bool flag = obj is global::CriWare.CriAtom;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::CriWare.CriAtom criAtom = obj as global::CriWare.CriAtom;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					atom = null;
				}
				global::CriWare.CriAtom criAtom2 = obj as global::CriWare.CriAtom;
				if (atom == null)
				{
					global::UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: CriAtom not set in the scene");
					criAtomExAcb = null;
				}
				else
				{
					global::CriWare.CriAtom criAtom3 = atom;
					if (lastAcfFile != criAtom3.acfFile)
					{
						global::CriWare.CriAtomEx.UnregisterAcf();
						bool flag2 = global::CriWare.CriAtomEx.RegisterAcf(null, global::System.IO.Path.Combine(global::CriWare.Common.streamingAssetsPath, atom.acfFile));
						lastAcfFile = atom.acfFile;
					}
					if (acbTable.ContainsKey(cueSheetName))
					{
						return acbTable[cueSheetName];
					}
					if (resolver != null)
					{
						return resolver.GetAcbForPreview(cueSheetName);
					}
					global::CriWare.CriAtomCueSheet[] cueSheets = atom.cueSheets;
					if (cueSheets.Length < 1)
					{
						criAtomExAcb = null;
					}
					else
					{
						long num = 0L;
						int num2 = 0;
						criAtomExAcb = null;
						while (true)
						{
							global::CriWare.CriAtomCueSheet criAtomCueSheet = cueSheets[(nint)num];
							if (criAtomCueSheet.name == cueSheetName)
							{
								criAtomExAcb = global::CriWare.CriAtomExAcb.LoadAcbFile(null, (!string.IsNullOrEmpty(criAtomCueSheet.acbFile)) ? global::System.IO.Path.Combine(global::CriWare.Common.streamingAssetsPath, criAtomCueSheet.acbFile) : null, (!string.IsNullOrEmpty(criAtomCueSheet.awbFile)) ? global::System.IO.Path.Combine(global::CriWare.Common.streamingAssetsPath, criAtomCueSheet.awbFile) : null);
								if (criAtomExAcb != null)
								{
									try
									{
										acbTable.Add(cueSheetName, criAtomExAcb);
									}
									catch (global::System.Exception ex)
									{
										if (ex == null)
										{
											throw new global::System.NullReferenceException();
										}
										global::UnityEngine.Debug.LogWarning((!(ex is global::System.ArgumentException)) ? ("[CRIWARE] Timeline Previewer: ACB Dictionary exception: " + ex.Message) : "[CRIWARE] Timeline Previewer: ACB already existing.");
									}
								}
								else
								{
									global::UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: Failed loading ACB/AWB file.");
									criAtomExAcb = null;
								}
							}
							if (num2 + 1 >= cueSheets.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
				}
			}
			return criAtomExAcb;
		}

		private global::CriWare.CriAtomExAcb GetAcbDefault(global::CriWare.CriAtomCueSheet cuesheet)
		{
			return global::CriWare.CriAtomExAcb.LoadAcbFile(null, (!string.IsNullOrEmpty(cuesheet.awbFile)) ? global::System.IO.Path.Combine(global::CriWare.Common.streamingAssetsPath, cuesheet.acbFile) : null, (!string.IsNullOrEmpty(cuesheet.awbFile)) ? global::System.IO.Path.Combine(global::CriWare.Common.streamingAssetsPath, cuesheet.awbFile) : null);
		}

		public global::CriWare.CriAtomExPlayback Play(global::System.Guid trackId)
		{
			return GetPlayer(trackId).Start();
		}

		public void StopTrack(global::System.Guid trackId, bool stopWithoutRelease = true)
		{
			global::CriWare.CriAtomExPlayer player = GetPlayer(trackId);
			if (stopWithoutRelease)
			{
				player.StopWithoutReleaseTime();
			}
			else
			{
				player.Stop();
			}
		}

		public void StopAllTracks(bool stopWithoutRelease = true)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::System.Guid, global::Sekai.LivePerformance.CriAtomTimelinePreviewer.PlayerSource> item in playerTable)
			{
				if (stopWithoutRelease)
				{
					item.Value.player.StopWithoutReleaseTime();
				}
				else
				{
					item.Value.player.Stop();
				}
			}
		}

		public void SetStartTime(global::System.Guid trackId, long startTimeMs)
		{
			GetPlayer(trackId).SetStartTime(startTimeMs);
		}

		public void SetLoop(global::System.Guid trackId, bool sw)
		{
			GetPlayer(trackId).Loop(sw);
		}

		public void SetVolume(global::System.Guid trackId, float volume)
		{
			GetPlayer(trackId).SetVolume(volume);
		}

		public void SetPitch(global::System.Guid trackId, float pitch)
		{
			GetPlayer(trackId).SetPitch(pitch);
		}

		public void SetAISAC(global::System.Guid trackId, string controlName, float value)
		{
			GetPlayer(trackId).SetAisacControl(controlName, value);
		}

		public void PlayerUpdateParameter(global::System.Guid trackId, global::CriWare.CriAtomExPlayback atomExPlayback)
		{
			GetPlayer(trackId).Update(atomExPlayback);
		}

		~CriAtomTimelinePreviewer()
		{
			Dispose(disposing: false);
		}

		public void Dispose()
		{
			Dispose(disposing: false);
			global::System.GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			foreach (PlayerSource value in playerTable.Values)
			{
				if (value.player != null)
				{
					value.player.Stop();
					value.player.Set3dListener(null);
					value.player.Set3dSource(null);
					value.player.Dispose();
				}
				if (value.source3d != null)
				{
					value.source3d.Dispose();
				}
			}
			playerTable.Clear();
			foreach (global::CriWare.CriAtomExAcb value2 in acbTable.Values)
			{
				value2.Dispose();
			}
			acbTable.Clear();
			global::CriWare.CriAtomEx3dListener criAtomEx3dListener = listener3d;
			if (criAtomEx3dListener != null)
			{
				criAtomEx3dListener.Dispose();
				listener3d = null;
			}
		}
	}
}
