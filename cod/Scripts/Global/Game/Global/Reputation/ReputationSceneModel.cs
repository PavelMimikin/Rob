using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Game.Global.CustomizeScene;
using Game.Global.Dithering;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.UI.Models;

namespace Game.Global.Reputation
{
	public class ReputationSceneModel
	{
		[CompilerGenerated]
		private readonly AnimationModel _003CAnimationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterRotationModel _003CYawCharacterRotationModel_003Ek__BackingField;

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
		private readonly SkinLoadingModel<string> _003CWeaponLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinLoadingModel<string> _003CEmotionLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterCustomizationModel _003CMaleCustomizationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterCustomizationModel _003CFemaleCustomizationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ZoomModel _003CZoomModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizeSceneRotationModel _003CMaleRotationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizeSceneRotationModel _003CFemaleRotationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SceneRotationInputModel _003CSceneRotationInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SceneTattooInputModel _003CSceneTattooInputModel_003Ek__BackingField;

		public ReputationCameraType CameraType { get; set; }

		public bool NeedUseResetRotation { get; set; }

		public float ResetRotation { get; set; }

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

		public CharacterTemporaryModel Character { get; set; }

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

		public SkinLoadingModel<string> WeaponLoadingModel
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

		public SceneTattooInputModel SceneTattooInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSceneTattooInputModel_003Ek__BackingField;
			}
		}

		public bool IsWeaponVisible { get; set; }

		public bool IsCarVisible { get; set; }

		public bool IsHelicopterVisible { get; set; }
	}
}
