using System;

namespace UnityEngine.UIElements
{
	public class FilteredEnumField : FilteredField
	{
		public class UxmlFactory : UxmlFactory<FilteredEnumField, UxmlTraits>
		{
		}

		public class UxmlTraits : UxmlTraits
		{
			private readonly UxmlTypeAttributeDescription<Enum> type;

			private readonly UxmlStringAttributeDescription value;

			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
			}
		}

		private Type _enumType;

		public Enum value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool TryGetValue(out Enum result)
		{
			result = null;
			return false;
		}

		public FilteredEnumField(string label, Enum defaultValue)
		{
		}

		public FilteredEnumField(Enum defaultValue)
		{
		}

		public FilteredEnumField()
		{
		}

		public void Init(Enum value)
		{
		}

		private void Init(Type enumType, string defaultValue)
		{
		}
	}
}
