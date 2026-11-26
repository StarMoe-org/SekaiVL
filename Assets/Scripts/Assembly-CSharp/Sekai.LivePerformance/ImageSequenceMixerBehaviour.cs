using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class ImageSequenceMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private ImageSequenceTextureBuffer _imageSequenceTextureBuffer;

		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public void Setup(ImageSequenceTextureBuffer imageSequenceTextureBuffer)
		{
			_imageSequenceTextureBuffer = imageSequenceTextureBuffer;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			int inputCount = playable.GetInputCount();
			if (playerData != null && inputCount >= 1)
			{
				double time = Director.time;
				int currentClipIndex = global::Sekai.Timeline.Common.PlayableUtil.GetCurrentClipIndex(Clips, time);
				if (currentClipIndex != -1)
				{
					global::UnityEngine.Timeline.TimelineClip timelineClip = Clips[currentClipIndex];
					global::UnityEngine.Texture2D texture = _imageSequenceTextureBuffer.GetTexture((float)(time - timelineClip.start));
					(timelineClip.asset as ImageSequenceClip).SetTexture(texture);
				}
			}
		}
	}
}
