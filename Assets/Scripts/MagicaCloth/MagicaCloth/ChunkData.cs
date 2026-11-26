namespace MagicaCloth
{
	public struct ChunkData
	{
		public int chunkNo;

		public int startIndex;

		public int dataLength;

		public int useLength;

		public void Clear()
		{
			this = default;
		}

		public bool IsValid()
		{
			return dataLength > 0;
		}

		public override string ToString()
		{
			string empty = string.Empty;
			return empty + "[chunkNo=" + this.chunkNo + ",startIndex=" + startIndex + ",dataLength=" + dataLength + ",useLength=" + useLength + "\n";
		}
	}
}
