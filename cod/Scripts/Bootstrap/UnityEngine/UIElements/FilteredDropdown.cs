using System.Collections.Generic;
using Common.ReactCore;

namespace UnityEngine.UIElements
{
	public class FilteredDropdown : FilteredField
	{
		public class UxmlFactory : UxmlFactory<FilteredDropdown, UxmlTraits>
		{
		}

		public class UxmlTraits : UxmlTraits
		{
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
			}
		}

		public ReactiveList<string> MenuItems
		{
			get
			{
				return null;
			}
		}

		public void SetItems(IEnumerable<string> choices)
		{
		}

		public FilteredDropdown()
		{
		}

		public FilteredDropdown(string label)
		{
		}

		public FilteredDropdown(List<string> choices)
		{
		}

		public FilteredDropdown(string label, List<string> choices)
		{
		}
	}
}
