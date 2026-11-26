namespace Sekai.Core.Setup3DUtility
{
	public static class MusicVideoPathUtility
	{
		private static readonly string ASSET_BUNDLE_ROOT_NAME = "OnDemand/live_pv";

		public static string GetLensFlareManagerDataPath()
		{
			return "live_pv/model/sekai_lens_flare/presets/manager_preset/LensFlareManager";
		}

		public static string GetMeshFlareParaControllerPath()
		{
			return ASSET_BUNDLE_ROOT_NAME + "/model/mesh_flare_para/common/MeshFlarePara";
		}
	}
}
