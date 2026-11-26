using Cysharp.Threading.Tasks;
using Sekai.VLPlayer;
using UnityEngine;

namespace Sekai.Core
{
	public class EntryPoint : MonoBehaviour
	{
		private static PlayMode playMode = PlayMode.SuperVirtualLive;

		public static PlayMode PlayMode
		{
			get => playMode;
			set => playMode = value;
		}

		private void Awake()
		{
			CreateController().Forget();
		}

		private async UniTask<BaseController> CreateController()
		{
			await UniTask.WaitUntil(() => (uint)(ShaderPreloader.Status + -1) > 1u);
			ShaderPreloader.SetupLoadingStatus(ShaderPreloader.PreloadStatus.None);
			return gameObject.AddComponent<VLPlayerController>();
		}
	}
}
