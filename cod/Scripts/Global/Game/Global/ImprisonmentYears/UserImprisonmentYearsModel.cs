using Game.Global.UserInited;
using Models.Data;

namespace Game.Global.ImprisonmentYears
{
	public class UserImprisonmentYearsModel : IImprisonmentYearsReadonlyModel
	{
		private readonly IInitedModel _regionUserInitedModel;

		private readonly RegionUserClientData _regionUserData;

		private readonly UserClientData _userData;

		public int Value
		{
			get
			{
				return 0;
			}
		}

		public UserImprisonmentYearsModel(IInitedModel regionUserInitedModel, RegionUserClientData regionUserData, UserClientData userData)
		{
		}
	}
}
