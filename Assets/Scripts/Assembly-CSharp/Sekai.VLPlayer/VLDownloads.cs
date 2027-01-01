using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using ReSekai;
using D = ReSekai.ReSekaiDownloads;
using P = ReSekai.ReSekaiDownloadsPage;

namespace Sekai.VLPlayer
{
	/// <summary>What SekaiVL downloads ahead (<see cref="ReSekaiDownloads"/>): whole lives, with or without the audience's costumes.</summary>
	public static class VLDownloads
	{
		public const string Live = "live";

		private const string Audience = "audience=1", NoAudience = "audience=0";

		public static D.Item LiveItem(VLLive vl, bool audience)
		{
			return new D.Item { kind = Live, key = vl.Key.ToString(), title = vl.Name, note = audience ? "含观众席" : "不含观众席", options = audience ? Audience : NoAudience };
		}

		/// <summary>The bundles of a live, in the order and with the functions it is entered with (VLBootDashboard.PrepareAndEnterAsync).</summary>
		public static async UniTask<List<string>> List(D.Item item, Func<List<string>, UniTask> fetch, CancellationToken ct)
		{
			VLLive live = VLCatalog.Of(item.key) ?? throw new Exception($"已开启的区服没有演出 {item.key}");
			ReSekaiServer side = live.Side;
			await VLServers.ReadyAsync(side, ct);
			var boot = new VirtualLiveBootData { IncludeAudienceAvatars = item.options != NoAudience };
			List<string> first;
			using (VLServers.As(side))
			{
				if (!boot.PrepareSetlists(live.IdIn(side))) throw new Exception($"演出 {item.key} 的节目单读取失败");
				first = boot.GetPreDownloadAssetBundleNameList();
			}
			await fetch(first);
			await VLServers.ReadyAsync(side, ct);   // a live of another server may have begun meanwhile
			ct.ThrowIfCancellationRequested();
			using (VLServers.As(side))
			{
				boot.FinalizeAfterPreDownload();
				return first.Concat(boot.GetDownloadAssetBundleNameList()).Distinct().ToList();
			}
		}

		/// <summary>Whose files the list is of, and of which version.</summary>
		public static string ListKey(D.Item item) => VLCatalog.Of(item.key) is VLLive live ? VLServers.AssetVersionOf(live.Side) : string.Empty;

		/// <summary>The same for what is downloaded; one that no open server has stays as it is.</summary>
		public static string Version(D.Item item) => VLCatalog.Of(item.key) is VLLive live ? VLServers.AssetVersionOf(live.Side) : item.asset ?? string.Empty;

		/// <summary>It was downloaded from a server that is not open now, and would be played from another one's files.</summary>
		public static bool IsElsewhere(D.Item item) => item.bundles != null && item.bundles.Count > 0 && VLCatalog.Of(item.key) is VLLive live && VLServers.OfBundle(item.bundles[0]) != live.Side;

		public static D.Item Make(string kind, string key, bool audience)
		{
			VLLive vl = kind == Live ? VLCatalog.Of(key) : null;
			return vl == null ? null : LiveItem(vl, audience);
		}

		/// <summary>With the audience, a show is all there without it too.</summary>
		public static bool Covers(D.Item have, D.Item want) => have.options == Audience && want.options == NoAudience;

		/// <summary>批量下载's ranges; the list page says which lives it lists.</summary>
		public static P.Batch[] Batches(Func<IEnumerable<VLLive>> shown, Func<string> shownName)
		{
			var audience = new P.Choice { Title = "观众席", Labels = new[] { "加载", "不加载" } };
			List<D.Item> Lives(IEnumerable<VLLive> list) => list.Select(vl => LiveItem(vl, audience.Selected == 0)).ToList();
			return new[]
			{
				new P.Batch
				{
					Name = "演出", Unit = "场", Nothing = "这个范围里的演出都已下载或在队列里", Choices = new[] { audience },
					Ranges = new[]
					{
						new P.Range { Name = () => "收藏的演出", Empty = "还没有收藏演出，可在演出页点「收藏」", Items = () => Lives(VLCatalog.All.Where(vl => VLFavorites.Has(vl.Key))) },
						new P.Range { Name = () => "演出页当前列表" + shownName(), Items = () => Lives(shown()) },
						new P.Range { Name = () => "全部演出", Items = () => Lives(VLCatalog.All) }
					}
				}
			};
		}
	}
}
