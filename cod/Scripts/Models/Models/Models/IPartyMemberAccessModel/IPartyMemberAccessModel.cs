using Models.Models.Plot;

namespace Models.Models.IPartyMemberAccessModel
{
	public interface IPartyMemberAccessModel
	{
		bool HasPlotAccess(int characterId, int targetEntityId);

		bool HasPlotAccess(int characterId, PlotModel plotModel);

		bool HasSettlementLocationEntityAccess(int characterId);

		bool IsSameParty(long firstPublicId, long secondPublicId);
	}
}
