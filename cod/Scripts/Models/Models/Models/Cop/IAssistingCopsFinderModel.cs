using Models.Models.Arrest;
using Models.Utils.Collections.EventsSet;

namespace Models.Models.Cop
{
	public interface IAssistingCopsFinderModel
	{
		void Find(float x, float z, IEventsSet<FoundCopData> copsResult, long now);
	}
}
