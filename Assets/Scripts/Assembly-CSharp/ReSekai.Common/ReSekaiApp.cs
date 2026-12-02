using System;
using UnityEngine;

namespace ReSekai
{
	/// <summary>
	/// The ReSekai apps. This folder (ReSekai.Common) is the same on every app branch; which app is running comes
	/// from the product name in ProjectSettings (company "ReSekai", product = the app's product name).
	/// </summary>
	public static class ReSekaiApp
	{
		public const string Company = "ReSekai";

		public sealed class Info
		{
			/// <summary>Short code, e.g. VL.</summary>
			public readonly string Code;

			/// <summary>Product name, e.g. SekaiVL: exe, window title, folder names.</summary>
			public readonly string Product;

			/// <summary>The game's own name for the feature, e.g. VirtualLive.</summary>
			public readonly string FullName;

			public readonly string AndroidId;

			/// <summary>Default port of the HTTP remote control.</summary>
			public readonly int RemotePort;

			public Info(string code, string product, string fullName, int remotePort)
			{
				Code = code;
				Product = product;
				FullName = fullName;
				RemotePort = remotePort;
				AndroidId = "com.metamiku.resekai." + fullName.ToLowerInvariant();
			}
		}

		public static readonly Info[] All =
		{
			new Info("VL", "SekaiVL", "VirtualLive", 8765),
			new Info("CP", "SekaiCP", "CustomProfile", 8766),
			new Info("MV", "SekaiMV", "MusicVideo", 8767),
		};

		public static Info Find(string product)
		{
			foreach (Info app in All)
			{
				if (app.Product == product) return app;
			}
			return null;
		}

		private static Info current;

		/// <summary>The running app. First read on the main thread (done at startup), cached after.</summary>
		public static Info Current => current ?? (current = Find(Application.productName)
			?? throw new InvalidOperationException($"ProjectSettings productName '{Application.productName}' is not a ReSekai app"));

		public static string Product => Current.Product;

		public static int RemotePort => Current.RemotePort;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Init()
		{
			current = null;
			_ = Current;
		}
	}
}
