using System.Collections.Generic;

namespace UI
{
	public interface IClickableItemsModel
	{
		IReadOnlyCollection<CompositeButtonView> Values { get; }
	}
}
