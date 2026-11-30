using System.Collections.Generic;
using Game.Global.Settings;
using Game.Global.UI;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.SettingsDialog.Views
{
	public abstract class SettingsDialogView : MonoBehaviour
	{
		[field: Header("Dialog elements")]
		[field: SerializeField]
		public ScrollRect ScrollRect { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SetDefaultsButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView ConfirmButton { get; private set; }

		[field: SerializeField]
		public List<TabView<SettingsTabsModel.Tab>> Tabs { get; private set; }

		[field: SerializeField]
		public RectTransform ScrollView { get; private set; }

		[field: SerializeField]
		public CopyRealmIdView CopyRealmIdView { get; private set; }

		[field: SerializeField]
		public SettingsDescriptionTooltipView DescriptionTooltip { get; private set; }
	}
}
