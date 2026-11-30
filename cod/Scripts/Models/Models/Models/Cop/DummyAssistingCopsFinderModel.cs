using Models.Models.Arrest;
using Models.Utils.Collections.EventsSet;

namespace Models.Models.Cop
{
	public class DummyAssistingCopsFinderModel : IAssistingCopsFinderModel
	{
		public void Find(float x, float z, IEventsSet<FoundCopData> copsResult, long now)
		{
		}
	}
}
