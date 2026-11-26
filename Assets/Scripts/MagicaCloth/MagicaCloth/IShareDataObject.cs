using System.Collections.Generic;

namespace MagicaCloth
{
	public interface IShareDataObject
	{
		global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject> GetAllShareDataObject();

		ShareDataObject DuplicateShareDataObject(ShareDataObject source);
	}
}
