namespace UnityEngine.UIElements
{
	public abstract class SearchFieldBase<TextInputType, T> : VisualElement, INotifyValueChanged<T> where TextInputType : TextInputBaseField<T>, new()
	{
		public class UxmlTraits : UxmlTraits
		{
		}

		private readonly VisualElement _searchElement;

		private readonly VisualElement _cancelButton;

		private readonly TextInputType _textInput;

		public static readonly string ussClassName;

		public static readonly string textUssClassName;

		public static readonly string searchButtonUssClassName;

		public static readonly string cancelButtonUssClassName;

		public static readonly string cancelButtonOffVariantUssClassName;

		public T value
		{
			get
			{
				return default(T);
			}
			set
			{
			}
		}

		private void OnAttachToPanelEvent(AttachToPanelEvent evt)
		{
		}

		private void OnValueChanged(ChangeEvent<T> change)
		{
		}

		protected abstract void ClearTextField();

		private void OnTextFieldKeyDown(KeyDownEvent evt)
		{
		}

		private void OnCancelButtonClick(ClickEvent evt)
		{
		}

		public virtual void SetValueWithoutNotify(T newValue)
		{
		}

		protected abstract bool FieldIsEmpty(T fieldValue);

		private void UpdateCancelButton()
		{
		}
	}
}
