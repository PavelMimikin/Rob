namespace Models.Models.EventModel
{
	public interface IEventModel
	{
		bool Invoked { get; }

		void Invoke();

		void Clear();
	}
}
