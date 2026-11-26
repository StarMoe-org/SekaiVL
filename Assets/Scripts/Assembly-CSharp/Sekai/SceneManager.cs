using System;
using CP;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sekai
{
	public class SceneManager : global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>
	{
		public enum Scene
		{
			VLBoot,
			Core
		}

		public Scene CurrentScene { get; private set; }
		public Scene PrevScene { get; private set; }
		public Scene NextScene { get; private set; }
		public event Action OnExitScene;

		public override void OnInitialize()
		{
			string active = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
			CurrentScene = active == nameof(Scene.Core) ? Scene.Core : Scene.VLBoot;
			PrevScene = CurrentScene;
		}

		public void RequestScene(Scene scene)
		{
			NextScene = scene;
			OnExitScene?.Invoke();
			PrevScene = CurrentScene;
			CurrentScene = scene;
			UnityEngine.SceneManagement.SceneManager.LoadScene(scene.ToString());
		}
	}
}
