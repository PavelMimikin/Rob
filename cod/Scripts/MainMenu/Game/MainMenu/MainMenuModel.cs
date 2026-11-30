using System.Runtime.CompilerServices;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.UI.Models;
using Game.MainMenu.EditNickname;
using Game.MainMenu.FutureUpdates;

namespace Game.MainMenu
{
	public class MainMenuModel
	{
		[CompilerGenerated]
		private readonly MainMenuDialogModel _003CMainMenuDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinLoadingModel<CustomizationMaleSnapshotModel> _003CMaleLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinLoadingModel<CustomizationFemaleSnapshotModel> _003CFemaleLoadingModel_003Ek__BackingField;

		public PlayerInfoModel PlayerInfoModel;

		[CompilerGenerated]
		private readonly FutureUpdatesDialogModel _003CFutureUpdatesDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinCenterShopPacksModel _003CShopPacksModel_003Ek__BackingField;

		public MainMenuDialogModel MainMenuDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMainMenuDialogModel_003Ek__BackingField;
			}
		}

		public SkinLoadingModel<CustomizationMaleSnapshotModel> MaleLoadingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMaleLoadingModel_003Ek__BackingField;
			}
		}

		public SkinLoadingModel<CustomizationFemaleSnapshotModel> FemaleLoadingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CFemaleLoadingModel_003Ek__BackingField;
			}
		}

		public bool IsCharacterVisible { get; set; }

		public FutureUpdatesDialogModel FutureUpdatesDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CFutureUpdatesDialogModel_003Ek__BackingField;
			}
		}

		public SkinCenterShopPacksModel ShopPacksModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShopPacksModel_003Ek__BackingField;
			}
		}
	}
}
