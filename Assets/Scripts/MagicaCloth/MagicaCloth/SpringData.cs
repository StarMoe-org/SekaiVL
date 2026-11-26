using System;
using UnityEngine;

namespace MagicaCloth
{
	[global::System.SerializableAttribute]
	public class SpringData : ShareDataObject
	{
		[global::System.SerializableAttribute]
		public class DeformerData : IDataHash
		{
			public int deformerDataHash;

			public int vertexCount;

			public int[] useVertexIndexList;

			public float[] weightList;

			public int UseVertexCount => useVertexIndexList?.Length ?? 0;

			public int GetDataHash()
			{
				int num = deformerDataHash;
				return vertexCount.GetDataHash() + num + (useVertexIndexList?.Length ?? 0).GetDataHash();
			}
		}

		private const int DATA_VERSION = 2;

		public DeformerData deformerData;

		public global::UnityEngine.Vector3 initScale;

		public int UseVertexCount
		{
			get
			{
				DeformerData deformerData = this.deformerData;
				if (deformerData != null)
				{
					return deformerData.useVertexIndexList?.Length ?? 0;
				}
				return 0;
			}
		}

		public override int GetDataHash()
		{
			return deformerData?.GetDataHash() ?? 0;
		}

		public override int GetVersion()
		{
			return 2;
		}

		public override Define.Error VerifyData()
		{
			if (dataHash != 0)
			{
				return (deformerData == null) ? Define.Error.DeformerNull : Define.Error.None;
			}
			return Define.Error.InvalidDataHash;
		}
	}
}
