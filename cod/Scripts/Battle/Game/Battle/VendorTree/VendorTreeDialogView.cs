using Game.Global.UI.Map;
using Game.Global.Ui;
using UI;
using UnityEngine;

namespace Game.Battle.VendorTree
{
	public class VendorTreeDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public VendorTreeView VendorTreeView { get; private set; }

		[field: SerializeField]
		public MapView MapView { get; private set; }

		[field: SerializeField]
		public MoneyView DirtyCashView { get; private set; }
	}
}
