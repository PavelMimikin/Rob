namespace UnityEngine.UIElements
{
	public class TooltipIcon : VisualElement
	{
		public class UxmlFactory : UxmlFactory<TooltipIcon, UxmlTraits>
		{
		}

		public class UxmlTraits : UxmlTraits
		{
			private UxmlStringAttributeDescription _url;

			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
			}
		}

		private string _url;

		public string Url
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public TooltipIcon()
		{
		}

		public TooltipIcon(string tooltip)
		{
		}

		public TooltipIcon(string tooltip, string url)
		{
		}

		private void OnClick(ClickEvent evt)
		{
		}
	}
}
