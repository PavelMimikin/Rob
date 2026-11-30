using System.Collections.Generic;
using Content.ContentWrappers;

namespace Content
{
	public interface IListLoadedContent
	{
		IEnumerable<ILoadedContent> List();
	}
}
