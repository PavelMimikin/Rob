using Models.References;

namespace Models.Models.SettlementHelperModel
{
	public interface ISettlementHelperModel
	{
		bool IsOwnerByEntityId(PlotSlotDescription plotSlotDescription, int characterEntityId);

		bool HaveAccessEntity(int entityId, long publicId);

		bool IsSettlementPlotOwner(long publicId);

		bool IsSettlementHasOwner();

		bool IsSettlementOwner(int characterEntityId);

		bool IsSettlementOwner(long publicId);

		bool IsSettlementOwnerOrPlotOwner(int characterEntityId);

		bool IsSettlementOwnerOrPlotOwner(long publicId);

		bool IsSectorHasOwner();

		bool IsCentralSectorHasOwner();
	}
}
