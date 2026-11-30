using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Game.Global.Codex.Views
{
	public class CodexDialogView : MonoBehaviour
	{
		public enum CodexTabs
		{
			Hints = 0,
			Buffs = 1
		}

		[SerializeField]
		private LocalizeStringEvent _mainHeader;

		[SerializeField]
		private LocalizeStringEvent _mainDescription;

		[field: SerializeField]
		public ScrollRect LabelScroll { get; private set; }

		[field: SerializeField]
		public RectTransform LabelContainer { get; private set; }

		[field: SerializeField]
		public GameObject ContainerView { get; private set; }

		[field: SerializeField]
		public GameObject EmptyContainerView { get; private set; }

		[field: SerializeField]
		public GameObject DescriptionContainer { get; private set; }

		[field: SerializeField]
		public List<TabView<CodexTabs>> Tabs { get; private set; }

		[field: SerializeField]
		public CodexPageView PageView { get; private set; }

		[field: SerializeField]
		public ClickButtonView CloseButton { get; private set; }

		public void SetHeaderAndDescription(IText header, IText description)
		{
		}
	}
}
