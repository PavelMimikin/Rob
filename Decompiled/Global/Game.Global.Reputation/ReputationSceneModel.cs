using System.Threading;
using System.Threading.Tasks;
using Game.Global.CustomizeScene;
using Game.Global.Dithering;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.UI.Models;

namespace Game.Global.Reputation;

public class ReputationSceneModel
{
	public ReputationCameraType CameraType { get; set; }

	public bool NeedUseResetRotation { get; set; }

	public float ResetRotation { get; set; }

	public AnimationModel AnimationModel { get; }

	public CharacterRotationModel YawCharacterRotationModel { get; }

	public CharacterTemporaryModel Character { get; set; }

	public DitheringModel MaleDithering { get; }

	public DitheringModel FemaleDithering { get; }

	public SkinLoadingModel<CustomizationMaleSnapshotModel> MaleLoadingModel { get; }

	public SkinLoadingModel<CustomizationFemaleSnapshotModel> FemaleLoadingModel { get; }

	public SkinLoadingModel<string> CarLoadingModel { get; }

	public SkinLoadingModel<string> HelicopterLoadingModel { get; }

	public SkinLoadingModel<string> WeaponLoadingModel { get; }

	public SkinLoadingModel<string> EmotionLoadingModel { get; }

	public CancellationTokenSource LoadingSource { get; set; }

	public CancellationTokenSource UnloadingSource { get; set; }

	public bool Loaded { get; set; }

	public Task SkinCenterSpritesLoadingTask { get; set; }

	public CharacterCustomizationModel MaleCustomizationModel { get; }

	public CharacterCustomizationModel FemaleCustomizationModel { get; }

	public ZoomModel ZoomModel { get; }

	public CustomizeSceneRotationModel MaleRotationModel { get; }

	public CustomizeSceneRotationModel FemaleRotationModel { get; }

	public SceneRotationInputModel SceneRotationInputModel { get; }

	public SceneTattooInputModel SceneTattooInputModel { get; }

	public bool IsWeaponVisible { get; set; }

	public bool IsCarVisible { get; set; }

	public bool IsHelicopterVisible { get; set; }
}
