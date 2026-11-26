using System.Text;

namespace MagicaCloth
{
	public static class Define
	{
		public static class Compute
		{
			public const float Epsilon = 1E-06f;

			public const float CollisionFrictionRange = 0.03f;

			public const float FrictionDampingRate = 0.6f;

			public const float FrictionMoveRatio = 0.5f;

			public const float FrictionPower = 4f;

			public const float ClampPositionMaxVelocity = 1f;

			public const float GlobalColliderMaxMoveDistance = 0.2f;

			public const float GlobalColliderMaxRotationAngle = 10f;

			public const float ColliderExtrusionMaxPower = 0.4f;

			public const float ColliderExtrusionDirectionPower = 0.3f;

			public const float ColliderExtrusionDistPower = 2f;

			public const float ColliderExtrusionVelocityInfluence = 0.25f;

			public const float MaxWindMain = 100f;

			public const float ClampRotationMaxVelocity = 1f;

			public const float ClampRotationMaxVelocity2 = 2f;

			public const float TriangleBendVelocityInfluence = 0.5f;
		}

		public enum Error
		{
			None = 0,
			Cancel = 1,
			EmptyData = 100,
			InvalidDataHash = 101,
			TooOldDataVersion = 102,
			HigherDataVersion = 103,
			MeshDataNull = 200,
			MeshDataHashMismatch = 201,
			MeshDataVersionMismatch = 202,
			ClothDataNull = 300,
			ClothDataHashMismatch = 301,
			ClothDataVersionMismatch = 302,
			ClothSelectionHashMismatch = 400,
			ClothSelectionVersionMismatch = 401,
			ClothTargetRootCountMismatch = 500,
			UseTransformNull = 600,
			UseTransformCountZero = 601,
			UseTransformCountMismatch = 602,
			DeformerNull = 700,
			DeformerHashMismatch = 701,
			DeformerVersionMismatch = 702,
			DeformerCountZero = 703,
			DeformerCountMismatch = 704,
			VertexCountZero = 800,
			VertexUseCountZero = 801,
			VertexCountMismatch = 802,
			RootListCountMismatch = 900,
			SelectionDataCountMismatch = 1000,
			SelectionCountZero = 1001,
			CenterTransformNull = 1100,
			SpringDataNull = 1200,
			SpringDataHashMismatch = 1201,
			SpringDataVersionMismatch = 1202,
			TargetObjectNull = 1300,
			SharedMeshNull = 1400,
			SharedMeshCannotRead = 1401,
			SharedMeshDifferent = 1402,
			SharedMeshDifferentVertexCount = 1403,
			MeshOptimizeMismatch = 1500,
			MeshVertexCount65535Over = 1501,
			MeshKeepQuads = 1502,
			BoneListZero = 1600,
			BoneListNull = 1601,
			RendererNotFound = 1700,
			MeshFilterNotFound = 1701,
			BuildNoTransformList = 8000,
			BuildReadOnlyPrefab = 8001,
			BuildFailedSaveAssets = 8002,
			BuildPrefabCannotSaved = 8003,
			BuildNotSceneObject = 8004,
			BuildInvalidComponent = 8100,
			BuildInvalidData = 8101,
			BuildInvalidMeshData = 8102,
			BuildInvalidGameObject = 8103,
			BuildInvalidPrefab = 8104,
			BuildInvalidRenderDeformer = 8105,
			BuildInvalidScene = 8106,
			BuildInvalidSelection = 8107,
			BuildMissingDeformer = 8200,
			BuildMissingSelection = 8201,
			BuildMissingMesh = 8202,
			BuildMissingScriptOnPrefab = 8203,
			OverlappingTransform = 20000,
			AddOverlappingTransform = 20001,
			OldDataVersion = 20002,
			OldAlgorithm = 20003
		}

		public static class OptimizeMesh
		{
			public const int Unknown = 0;

			public const int Nothing = 1;

			public const int Unity2018_On = 16;

			public const int Unity2019_PolygonOrder = 256;

			public const int Unity2019_VertexOrder = 512;
		}

		public static class RenderMesh
		{
			public const int WorkerMultiplesOfVertexCollection = 3;
		}

		public static bool IsNormal(Error err)
		{
			return err == Error.None;
		}

		public static bool IsError(Error err)
		{
			return (uint)(err + -100) < 19900u;
		}

		public static bool IsWarning(Error err)
		{
			return err > (Error)19999;
		}

		public static string GetErrorMessage(Error err)
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder(512);
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.AppendFormat("{0} ({1}) : {2}", ((uint)(err + -100) >= 19900u) ? "Warning" : "Error", (int)err, err.ToString());
			string value;
			if (err > Error.MeshKeepQuads)
			{
				if (err > Error.MeshFilterNotFound)
				{
					if (err != Error.OldDataVersion)
					{
						if (err != Error.OldAlgorithm)
						{
							return stringBuilder.ToString();
						}
						global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Clear();
						global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append("Old algorithms.");
						global::System.Text.StringBuilder stringBuilder5 = stringBuilder.AppendLine();
						global::System.Text.StringBuilder stringBuilder6 = stringBuilder.Append("Old algorithms will be removed in the future.");
						global::System.Text.StringBuilder stringBuilder7 = stringBuilder.AppendLine();
						global::System.Text.StringBuilder stringBuilder8 = stringBuilder.Append("Please use a more stable and up-to-date algorithm.");
						global::System.Text.StringBuilder stringBuilder9 = stringBuilder.AppendLine();
						value = "The settings can be made from the [Algorithm] panel.";
					}
					else
					{
						global::System.Text.StringBuilder stringBuilder10 = stringBuilder.Clear();
						global::System.Text.StringBuilder stringBuilder11 = stringBuilder.Append("Old data format!");
						global::System.Text.StringBuilder stringBuilder12 = stringBuilder.AppendLine();
						global::System.Text.StringBuilder stringBuilder13 = stringBuilder.Append("It may not work or the latest features may not be available.");
						global::System.Text.StringBuilder stringBuilder14 = stringBuilder.AppendLine();
						value = "It is recommended to press the [Create] button and rebuild the data.";
					}
				}
				else if (err != Error.RendererNotFound)
				{
					if (err != Error.MeshFilterNotFound)
					{
						return stringBuilder.ToString();
					}
					global::System.Text.StringBuilder stringBuilder15 = stringBuilder.AppendLine();
					value = "Creation failed. MeshFilter not found.";
				}
				else
				{
					global::System.Text.StringBuilder stringBuilder16 = stringBuilder.AppendLine();
					value = "Creation failed. Renderer not found.";
				}
			}
			else if (err != Error.EmptyData)
			{
				if (err != Error.SharedMeshCannotRead)
				{
					if (err != Error.MeshKeepQuads)
					{
						return stringBuilder.ToString();
					}
					global::System.Text.StringBuilder stringBuilder17 = stringBuilder.AppendLine();
					global::System.Text.StringBuilder stringBuilder18 = stringBuilder.Append("Keep Quads configuration is not supported.");
					global::System.Text.StringBuilder stringBuilder19 = stringBuilder.AppendLine();
					value = "Please turn Off the [Keep Quads] flag of the model importer.";
				}
				else
				{
					global::System.Text.StringBuilder stringBuilder20 = stringBuilder.AppendLine();
					value = "Please turn On the [Read/Write Enabled] flag of the model importer.";
				}
			}
			else
			{
				global::System.Text.StringBuilder stringBuilder21 = stringBuilder.Clear();
				value = "No Data.";
			}
			global::System.Text.StringBuilder stringBuilder22 = stringBuilder.Append(value);
			return stringBuilder.ToString();
		}
	}
}
