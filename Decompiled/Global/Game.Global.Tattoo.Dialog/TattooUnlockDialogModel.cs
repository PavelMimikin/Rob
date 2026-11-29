using System.Collections.Generic;
using Game.Global.SkinCenter.Customization.Models;
using Game.Shared.Models.Screens;
using Models.References.Character.Customizer;
using Models.References.GlobalProgression;
using Models.References.Tattoo;

namespace Game.Global.Tattoo.Dialog;

public class TattooUnlockDialogModel : ScreenModel
{
	public enum TattooUnlockDialogState
	{
		StartBlackScreen,
		PlayingBlackScreen,
		LoadingAnimation,
		StartAnimation,
		TattooAnimation,
		AnimationFinished,
		LoadingSkinCenter,
		ExitBlackScreen,
		PlayingExitBlackScreen,
		Exit
	}

	public enum TattooUnlockAvailability
	{
		Unavailable,
		Available,
		NothingToUnlock
	}

	public TattooDescription CurrentDescription { get; set; }

	public TattooDescription NextDescription { get; set; }

	public int CurrentGradeImprisonmentIndex { get; set; }

	public int NextGradeImprisonmentIndex { get; set; }

	public TattooUnlockDialogState DialogState { get; set; }

	public TattooUnlockAvailability UnlockState { get; set; }

	public LocationTattooUnlockDescription LocationDescription { get; private set; }

	public ImprisonmentAwardItemDescription AwardItemDescription { get; set; }

	public CharacterSexDescription Sex { get; private set; }

	public SkinLoadingModel<CustomizationMaleSnapshotModel> MaleLoadingModel { get; private set; }

	public SkinLoadingModel<CustomizationFemaleSnapshotModel> FemaleLoadingModel { get; private set; }

	public bool IsButtonHighlightActive { get; set; }

	public List<ImprisonmentAwardItemDescription> PredictedClaimedItems { get; }

	public int PredictionRevision { get; private set; }

	public int TattooGrade => 0;

	public bool IsLoading => false;

	public bool IsAnimating => false;

	public void Open(LocationTattooUnlockDescription locationDescription, ImprisonmentAwardItemDescription awardItemDescription, CharacterSexDescription sex)
	{
	}

	public void Close()
	{
	}

	public void PredictClaim(ImprisonmentAwardItemDescription itemDescription)
	{
	}

	public void RollbackPredictedClaim(ImprisonmentAwardItemDescription itemDescription)
	{
	}
}
