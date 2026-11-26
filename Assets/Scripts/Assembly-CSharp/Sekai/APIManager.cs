using CP;

namespace Sekai
{
	public class APIManager : global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>
	{
		private static readonly byte[] dummydata = new byte[16]
		{
			103, 50, 102, 99, 67, 48, 90, 99, 122, 78,
			57, 77, 84, 74, 54, 49
		};

		private static readonly byte[] stab = new byte[16]
		{
			109, 115, 120, 51, 73, 86, 48, 105, 57, 88,
			69, 53, 117, 89, 90, 49
		};

		private global::CP.FastAESCrypt crypt;

		public global::CP.FastAESCrypt Crypt
		{
			get
			{
				if (crypt == null)
				{
					crypt = CreateCrypt();
				}
				return crypt;
			}
		}

		public string SignedCookieSignature { get; set; } = string.Empty;

		public static global::CP.FastAESCrypt CreateCrypt()
		{
			return new global::CP.FastAESCrypt(dummydata, stab);
		}

		public override void OnInitialize()
		{
			crypt = CreateCrypt();
		}
	}
}
