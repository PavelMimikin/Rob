using System.Threading.Tasks;

namespace Game.Global.SkinCenter.Customization.Models
{
	public class SkinLoadingModel<T> : ISkinLoadingModel<T>, ISkinLoadingModel
	{
		public bool IsLoading
		{
			get
			{
				return false;
			}
		}

		public bool IsLoaded
		{
			get
			{
				return false;
			}
		}

		public Task LoadingTask { get; set; }

		public int LoadingVersion { get; set; }

		public SkinLoadingState State { get; set; }

		public CustomizationAwaitingMode Mode { get; set; }

		public T CurrentValue { get; set; }
	}
}
