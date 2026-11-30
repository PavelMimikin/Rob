using System.Runtime.CompilerServices;
using Game.Global.CharacterCustomization;
using Game.Global.SkinCenter;
using Models.Data;
using Models.References.Location;

namespace Game.Battle
{
	public class StartGameModel
	{
		[CompilerGenerated]
		private readonly SkinCenterModel _003CUserSkinCenterModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterCustomizationDialogActivityModel _003CCustomizationDialogActivityModel_003Ek__BackingField;

		public SkinCenterModel UserSkinCenterModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUserSkinCenterModel_003Ek__BackingField;
			}
		}

		public LocationDescription StartGameLocation { get; set; }

		public bool IsActive { get; set; }

		public bool IsBattleLoadingCompleted { get; set; }

		public CharacterCustomizationDialogActivityModel CustomizationDialogActivityModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomizationDialogActivityModel_003Ek__BackingField;
			}
		}

		public StartGameModel(UserClientData userData)
		{
		}
	}
}
