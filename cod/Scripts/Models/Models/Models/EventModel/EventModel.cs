namespace Models.Models.EventModel
{
	public class EventModel : IEventModel
	{
		private bool _invoked;

		public bool Invoked
		{
			get
			{
				return false;
			}
		}

		public void Invoke()
		{
		}

		public void Clear()
		{
		}
	}
}
