using System;
using System.Collections.Generic;
using MessagePack.Formatters;
using MessagePack.Formatters.Sekai;
using Sekai;

namespace MessagePack.Resolvers
{
	internal static class GeneratedResolverGetFormatterHelper
	{
		private static readonly global::System.Collections.Generic.Dictionary<global::System.Type, int> lookup;

		static GeneratedResolverGetFormatterHelper()
		{
			lookup = new global::System.Collections.Generic.Dictionary<global::System.Type, int>(8)
			{
				{ typeof(global::Sekai.AssetBundleInfo), 0 },
				{ typeof(global::Sekai.AssetBundleElement), 1 },
				{ typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleElement>), 2 },
				{ typeof(global::Sekai.AssetBundleClientMetaInfo), 3 },
				{ typeof(global::Sekai.AssetBundleClientMetaElement), 4 },
				{ typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleClientMetaElement>), 5 },
				{ typeof(global::Sekai.AppInfoResponse), 6 },
				{ typeof(global::Sekai.ApplicationLocalVersionData), 7 }
			};
		}

		internal static object GetFormatter(global::System.Type t)
		{
			if (!lookup.TryGetValue(t, out var value))
			{
				return null;
			}
			return value switch
			{
				0 => new global::MessagePack.Formatters.Sekai.AssetBundleInfoFormatter(),
				1 => new global::MessagePack.Formatters.Sekai.AssetBundleElementFormatter(),
				2 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.AssetBundleElement>(),
				3 => new global::MessagePack.Formatters.Sekai.AssetBundleClientMetaInfoFormatter(),
				4 => new global::MessagePack.Formatters.Sekai.AssetBundleClientMetaElementFormatter(),
				5 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.AssetBundleClientMetaElement>(),
				6 => new global::MessagePack.Formatters.Sekai.AppInfoResponseFormatter(),
				7 => new global::MessagePack.Formatters.Sekai.ApplicationLocalVersionDataFormatter(),
				_ => null
			};
		}
	}
}
