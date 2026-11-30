using UI;

namespace Game.Global.ModalDialog
{
	public class NotificationValidationModel
	{
		private readonly NotifyValidator _validator;

		public NotificationValidationModel(NotifyValidator validator)
		{
		}

		public bool Validate(string value, out IText error)
		{
			error = null;
			return false;
		}
	}
}
