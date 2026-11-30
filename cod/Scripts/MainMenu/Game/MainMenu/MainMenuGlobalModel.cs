using System.Runtime.CompilerServices;
using Game.Global.SkinCenter;
using Models.Data;
using Models.Models.CustomizationVersionModel;

namespace Game.MainMenu
{
	public class MainMenuGlobalModel
	{
		private readonly RegionUserClientData _regionUserData;

		[CompilerGenerated]
		private readonly ICustomizationVersionModel _003CUserCustomizationVersionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinCenterModel _003CUserSkinCenterModel_003Ek__BackingField;

		public bool IsInRegion
		{
			get
			{
				return false;
			}
		}

		public ICustomizationVersionModel UserCustomizationVersionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUserCustomizationVersionModel_003Ek__BackingField;
			}
		}

		public SkinCenterModel UserSkinCenterModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUserSkinCenterModel_003Ek__BackingField;
			}
		}

		public MainMenuGlobalModel(UserClientData userData, RegionUserClientData regionUserData)
		{
		}
	}
}
