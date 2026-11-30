namespace UI
{
	public interface INotificationView
	{
		bool IsActive { get; }

		void Reset();
	}
}
