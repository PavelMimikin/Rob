using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Game.Global.CustomizeScene;
using Game.Global.Dithering;
using Game.Global.SkinCenter.CharacterShadow;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.UI.Models
{
	public class SkinCenterSceneModel
	{
		[CompilerGenerated]
		private readonly AnimationModel _003CAnimationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterRotationModel _003CYawCharacterRotationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterRotationModel _003CRollCharacterRotationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShadowModel _003CShadowModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinCenterShopPackPreviewModel _003CShopPackPreviewModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DitheringModel _003CMaleDithering_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DitheringModel _003CFemaleDithering_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinLoadingModel<CustomizationMaleSnapshotModel> _003CMaleLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinLoadingModel<CustomizationFemaleSnapshotModel> _003CFemaleLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinLoadingModel<string> _003CCarLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinLoadingModel<string> _003CHelicopterLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinLoadingModel<ValueTuple<string, int>> _003CWeaponLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinLoadingModel<string> _003CEmotionLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinLoadingModel<SkinCenterCryptoCoinsViewDescription> _003CCryptoCoinsLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinLoadingModel<bool> _003CCrateLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterCustomizationModel _003CMaleCustomizationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterCustomizationModel _003CFemaleCustomizationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterShadowModel _003CMaleShadow_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterShadowModel _003CFemaleShadow_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ZoomModel _003CZoomModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizeSceneRotationModel _003CMaleRotationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizeSceneRotationModel _003CFemaleRotationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SceneRotationInputModel _003CSceneRotationInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizeSceneRotationModel _003CVehicleRotationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizeSceneRotationModel _003CWeaponRotationYawModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizeSceneRotationModel _003CWeaponRotationRollModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizeSceneRotationModel _003CCryptoCoinsRotationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizeSceneRotationModel _003CCrateRotationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SceneTattooInputModel _003CSceneTattooInputModel_003Ek__BackingField;

		public SkinCenterCameraType CameraType { get; set; }

		public AnimationModel AnimationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAnimationModel_003Ek__BackingField;
			}
		}

		public CharacterRotationModel YawCharacterRotationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CYawCharacterRotationModel_003Ek__BackingField;
			}
		}

		public CharacterRotationModel RollCharacterRotationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRollCharacterRotationModel_003Ek__BackingField;
			}
		}

		public ShadowModel ShadowModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShadowModel_003Ek__BackingField;
			}
		}

		public SkinCenterTemporaryModel TemporaryModel { get; set; }

		public SkinCenterShopPackPreviewModel ShopPackPreviewModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShopPackPreviewModel_003Ek__BackingField;
			}
		}

		public DitheringModel MaleDithering
		{
			[CompilerGenerated]
			get
			{
				return _003CMaleDithering_003Ek__BackingField;
			}
		}

		public DitheringModel FemaleDithering
		{
			[CompilerGenerated]
			get
			{
				return _003CFemaleDithering_003Ek__BackingField;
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

		public SkinLoadingModel<string> CarLoadingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCarLoadingModel_003Ek__BackingField;
			}
		}

		public SkinLoadingModel<string> HelicopterLoadingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterLoadingModel_003Ek__BackingField;
			}
		}

		public SkinLoadingModel<ValueTuple<string, int>> WeaponLoadingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponLoadingModel_003Ek__BackingField;
			}
		}

		public SkinLoadingModel<string> EmotionLoadingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionLoadingModel_003Ek__BackingField;
			}
		}

		public SkinLoadingModel<SkinCenterCryptoCoinsViewDescription> CryptoCoinsLoadingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsLoadingModel_003Ek__BackingField;
			}
		}

		public SkinLoadingModel<bool> CrateLoadingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCrateLoadingModel_003Ek__BackingField;
			}
		}

		public CancellationTokenSource LoadingSource { get; set; }

		public CancellationTokenSource UnloadingSource { get; set; }

		public bool Loaded { get; set; }

		public Task SkinCenterSpritesLoadingTask { get; set; }

		public CharacterCustomizationModel MaleCustomizationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMaleCustomizationModel_003Ek__BackingField;
			}
		}

		public CharacterCustomizationModel FemaleCustomizationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CFemaleCustomizationModel_003Ek__BackingField;
			}
		}

		public CharacterShadowModel MaleShadow
		{
			[CompilerGenerated]
			get
			{
				return _003CMaleShadow_003Ek__BackingField;
			}
		}

		public CharacterShadowModel FemaleShadow
		{
			[CompilerGenerated]
			get
			{
				return _003CFemaleShadow_003Ek__BackingField;
			}
		}

		public ZoomModel ZoomModel
		{
			[CompilerGenerated]
			get
			{
				return _003CZoomModel_003Ek__BackingField;
			}
		}

		public CustomizeSceneRotationModel MaleRotationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMaleRotationModel_003Ek__BackingField;
			}
		}

		public CustomizeSceneRotationModel FemaleRotationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CFemaleRotationModel_003Ek__BackingField;
			}
		}

		public SceneRotationInputModel SceneRotationInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSceneRotationInputModel_003Ek__BackingField;
			}
		}

		public CustomizeSceneRotationModel VehicleRotationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleRotationModel_003Ek__BackingField;
			}
		}

		public CustomizeSceneRotationModel WeaponRotationYawModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponRotationYawModel_003Ek__BackingField;
			}
		}

		public CustomizeSceneRotationModel WeaponRotationRollModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponRotationRollModel_003Ek__BackingField;
			}
		}

		public CustomizeSceneRotationModel CryptoCoinsRotationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsRotationModel_003Ek__BackingField;
			}
		}

		public CustomizeSceneRotationModel CrateRotationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCrateRotationModel_003Ek__BackingField;
			}
		}

		public SceneTattooInputModel SceneTattooInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSceneTattooInputModel_003Ek__BackingField;
			}
		}
	}
}
