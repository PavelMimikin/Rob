using Models.References.Input;

namespace Models.Models.OpenCloseRequest
{
	public class OpenCloseRequestModel
	{
		public bool IsRequested { get; private set; }

		public OpenCloseInputDescription Request { get; private set; }

		public int SourceEntityId { get; private set; }

		public void SetRequest(OpenCloseInputDescription request, int sourceEntityId)
		{
		}

		public void Clear()
		{
		}
	}
}
