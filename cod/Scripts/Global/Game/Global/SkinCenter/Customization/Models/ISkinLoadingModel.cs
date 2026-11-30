using System.Threading.Tasks;

namespace Game.Global.SkinCenter.Customization.Models
{
	public interface ISkinLoadingModel
	{
		bool IsLoading { get; }

		bool IsLoaded { get; }

		SkinLoadingState State { get; set; }

		Task LoadingTask { get; set; }

		int LoadingVersion { get; set; }

		CustomizationAwaitingMode Mode { get; set; }
	}
	public interface ISkinLoadingModel<out T> : ISkinLoadingModel
	{
		T CurrentValue { get; }
	}
}
