using UI;
using UnityEngine;

namespace Game.Battle.Laptop
{
	public class TouchLaptopDialogView : LaptopDialogView
	{
		[field: SerializeField]
		public ClickButtonView CloseButton { get; private set; }
	}
}
