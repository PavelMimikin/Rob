using UnityEngine;

namespace Game.Battle.Inventory
{
	public interface IItemCompositeView
	{
		RectTransform CompositeParent { get; }
	}
}
