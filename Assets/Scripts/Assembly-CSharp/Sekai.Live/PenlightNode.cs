using System;
using System.Collections.Generic;
using CP;
using Sekai.Core;
using Sekai.Live.Model;
using UnityEngine;

namespace Sekai.Live
{
	public class PenlightNode : NodeBase
	{
		public override string NodeName { get; } = "Penlight";

		protected override global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> TimelineBindingObject { get; set; }

		public override void OnLoad(global::Sekai.Core.RuntimeMusicVideoData runtimeMvData, global::Sekai.Core.MusicVideoData mvData)
		{
			global::UnityEngine.GameObject gameObject = global::Sekai.Core.StageFactory.CreatePenlight(mvData.StageInfo.PenlightInfo, Transform);
			if (gameObject == null)
			{
				return;
			}
			PenlightParameter component = gameObject.GetComponent<PenlightParameter>();
			if (component != null)
			{
				component.Initialize();
			}
			global::UnityEngine.Transform[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.Transform>();
			int num = componentsInChildren.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Transform transform = componentsInChildren[(nint)num3];
					TimelineBindingObject[transform.name] = transform.gameObject;
					num = componentsInChildren.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			global::CP.GameObjectUtility.ChangeLayer(gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
			global::Sekai.Live.Model.MusicVideoPenlightModel musicVideoPenlightModel = new global::Sekai.Live.Model.MusicVideoPenlightModel(gameObject);
			global::Sekai.Live.Model.MusicVideoModel instance = global::Sekai.Live.Model.MusicVideoModel.Instance;
			if (!runtimeMvData.isCutIn)
			{
				instance.RegisterMainPenlightModel(musicVideoPenlightModel);
			}
			else
			{
				instance.RegisterCutInPenlightModel(musicVideoPenlightModel, runtimeMvData.cutInOrder);
			}
		}
	}
}
