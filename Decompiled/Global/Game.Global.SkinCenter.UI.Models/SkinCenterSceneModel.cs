using System.Threading;
using System.Threading.Tasks;
using Game.Global.CustomizeScene;
using Game.Global.Dithering;
using Game.Global.SkinCenter.CharacterShadow;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.UI.Models;

public class SkinCenterSceneModel
{
	public SkinCenterCameraType CameraType { get; set; }

	public AnimationModel AnimationModel { get; }

	public CharacterRotationModel YawCharacterRotationModel { get; }

	public CharacterRotationModel RollCharacterRotationModel { get; }

	public ShadowModel ShadowModel { get; }

	public SkinCenterTemporaryModel TemporaryModel { get; set; }

	public SkinCenterShopPackPreviewModel ShopPackPreviewModel { get; }

	public DitheringModel MaleDithering { get; }

	public DitheringModel FemaleDithering { get; }

	public SkinLoadingModel<CustomizationMaleSnapshotModel> MaleLoadingModel { get; }

	public SkinLoadingModel<CustomizationFemaleSnapshotModel> FemaleLoadingModel { get; }

	public SkinLoadingModel<string> CarLoadingModel { get; }

	public SkinLoadingModel<string> HelicopterLoadingModel { get; }

	public SkinLoadingModel<(string, int)> WeaponLoadingModel { get; }

	public SkinLoadingModel<string> EmotionLoadingModel { get; }

	public SkinLoadingModel<SkinCenterCryptoCoinsViewDescription> CryptoCoinsLoadingModel { get; }

	public SkinLoadingModel<bool> CrateLoadingModel { get; }

	public CancellationTokenSource LoadingSource { get; set; }

	public CancellationTokenSource UnloadingSource { get; set; }

	public bool Loaded { get; set; }

	public Task SkinCenterSpritesLoadingTask { get; set; }

	public CharacterCustomizationModel MaleCustomizationModel { get; }

	public CharacterCustomizationModel FemaleCustomizationModel { get; }

	public CharacterShadowModel MaleShadow { get; }

	public CharacterShadowModel FemaleShadow { get; }

	public ZoomModel ZoomModel { get; }

	public CustomizeSceneRotationModel MaleRotationModel { get; }

	public CustomizeSceneRotationModel FemaleRotationModel { get; }

	public SceneRotationInputModel SceneRotationInputModel { get; }

	public CustomizeSceneRotationModel VehicleRotationModel { get; }

	public CustomizeSceneRotationModel WeaponRotationYawModel { get; }

	public CustomizeSceneRotationModel WeaponRotationRollModel { get; }

	public CustomizeSceneRotationModel CryptoCoinsRotationModel { get; }

	public CustomizeSceneRotationModel CrateRotationModel { get; }

	public SceneTattooInputModel SceneTattooInputModel { get; }
}
