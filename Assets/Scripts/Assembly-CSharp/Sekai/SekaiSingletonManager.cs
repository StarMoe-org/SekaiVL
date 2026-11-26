using CP;
using Cysharp.Threading.Tasks;
using MessagePack.Resolvers;
using MessagePack.Unity;
using Sekai.Core.Rendering;
using Sekai.Movie;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai
{
	public class SekaiSingletonManager : global::CP.SingletonManager
	{
		private const string EVENTSYSTEM_PREFAB_PATH = "Common/Input/EventSystem";
		private static float deltaK;
		private EventSystem eventSystem;

		public static float DeltaTimeK => deltaK;

		internal static void RegisterFormatters()
		{
			if (ReferenceEquals(global::MessagePack.MessagePackSerializer.DefaultResolver, CompositeResolver.Instance)) return;
			CompositeResolver.RegisterAndSetAsDefault(
				GeneratedResolver.Instance,
				UnityResolver.Instance,
				BuiltinResolver.Instance,
				AttributeFormatterResolver.Instance,
				PrimitiveObjectResolver.Instance);
		}

		public override void OnInitialize()
		{
			RegisterFormatters();
			global::CP.FramerateUtility.SetFrameRate(60);
			if (eventSystem == null)
			{
				eventSystem = Object.FindObjectOfType<EventSystem>();
				if (eventSystem == null)
				{
					var prefab = Resources.Load<GameObject>(EVENTSYSTEM_PREFAB_PATH);
					if (prefab != null)
					{
						eventSystem = global::CP.GameObjectUtility.Instantiate<EventSystem>(prefab, transform);
						eventSystem.name = "EventSystem";
					}
				}
			}

			UniTaskScheduler.UnobservedExceptionWriteLogType = LogType.Exception;
			var logUtilityIO = new global::CP.LogUtilityIO();
			logUtilityIO.LoadLogSettings();
			global::CP.LogUtility.Initialize(logUtilityIO, new LogTimeGetter());

			base.OnInitialize();
			Create<SoundManager>();
			Create<APIManager>();
			Create<MasterDataManager>();
			Create<AssetBundleManager>();
			Create<AssetBundleMetaManager>();
			Create<AssetManager>();
			Create<SceneManager>();
			Create<MovieManager>();

			var fontMgr = global::CP.SingletonMonoBehaviour<FontAssetManager>.Instance;
			if (fontMgr != null) fontMgr.SetupBuiltinFontAsset();

			EnvironmentConfig.VersionData = ApplicationLocalVersionData.LoadFromStorage();
			RenderConfig.ApplyURP((global::CP.LogFilterType)0);
			Canvas.GetDefaultCanvasMaterial().shader = Shader.Find("UI/Default");
		}

		protected void Update()
		{
			float deltaTime = Time.deltaTime;
			int targetFrameRate = Application.targetFrameRate > 0 ? Application.targetFrameRate : 60;
			deltaK = Time.timeScale * (deltaTime * (float)targetFrameRate);
		}

		public override void OnFinalize()
		{
			base.OnFinalize();
		}

		private void OnApplicationQuit()
		{
			Canvas.GetDefaultCanvasMaterial().shader = Shader.Find("UI/Default");
			DestroyAll();
		}
	}
}
