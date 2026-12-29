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

		public static D.Item LiveItem(MasterVirtualLive vl, bool audience)
		{
			return new D.Item { kind = Live, key = vl.id.ToString(), title = vl.name, note = audience ? "含观众席" : "不含观众席", options = audience ? Audience : NoAudience };
		}

		/// <summary>The bundles of a live, in the order and with the functions it is entered with (VLBootDashboard.PrepareAndEnterAsync).</summary>
		public static async UniTask<List<string>> List(D.Item item, Func<List<string>, UniTask> fetch, CancellationToken ct)
		{
			var boot = new VirtualLiveBootData { IncludeAudienceAvatars = item.options != NoAudience };
			if (!int.TryParse(item.key, out int id) || !boot.PrepareSetlists(id)) throw new Exception($"演出 {item.key} 的节目单读取失败");
			List<string> first = boot.GetPreDownloadAssetBundleNameList();
			await fetch(first);
			ct.ThrowIfCancellationRequested();
			boot.FinalizeAfterPreDownload();
			return first.Concat(boot.GetDownloadAssetBundleNameList()).Distinct().ToList();
		}

		public static D.Item Make(string kind, string key, bool audience)
		{
			MasterVirtualLive vl = kind == Live ? VLBootDashboard.FindLives(key).FirstOrDefault(x => x.id.ToString() == key) : null;
			return vl == null ? null : LiveItem(vl, audience);
		}

		/// <summary>With the audience, a show is all there without it too.</summary>
		public static bool Covers(D.Item have, D.Item want) => have.options == Audience && want.options == NoAudience;

		/// <summary>批量下载's ranges; the list page says which lives it lists.</summary>
		public static P.Batch[] Batches(Func<IEnumerable<MasterVirtualLive>> shown, Func<string> shownName)
		{
			var audience = new P.Choice { Title = "观众席", Labels = new[] { "加载", "不加载" } };
			List<D.Item> Lives(IEnumerable<MasterVirtualLive> list) => list.Select(vl => LiveItem(vl, audience.Selected == 0)).ToList();
			return new[]
			{
				new P.Batch
				{
					Name = "演出", Unit = "场", Nothing = "这个范围里的演出都已下载或在队列里", Choices = new[] { audience },
					Ranges = new[]
					{
						new P.Range { Name = () => "收藏的演出", Empty = "还没有收藏演出，可在演出页点「收藏」", Items = () => Lives(VLBootDashboard.FindLives(null).Where(vl => VLFavorites.Has(vl.id))) },
						new P.Range { Name = () => "演出页当前列表" + shownName(), Items = () => Lives(shown()) },
						new P.Range { Name = () => "全部演出", Items = () => Lives(VLBootDashboard.FindLives(null)) }
					}
				}
			};
		}
	}
}
