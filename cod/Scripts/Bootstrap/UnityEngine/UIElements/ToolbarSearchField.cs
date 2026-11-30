namespace UnityEngine.UIElements
{
	public class ToolbarSearchField : SearchFieldBase<TextField, string>
	{
		public class UxmlFactory : UxmlFactory<ToolbarSearchField, UxmlTraits>
		{
		}

		public new class UxmlTraits : SearchFieldBase<TextField, string>.UxmlTraits
		{
		}

		protected override void ClearTextField()
		{
		}

		protected override bool FieldIsEmpty(string fieldValue)
		{
			return false;
		}
	}
}
