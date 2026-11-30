using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.SkinCenter.Customization.Models;
using Game.Shared.Models.Screens;
using Models.References.Character.Customizer;
using Models.References.GlobalProgression;
using Models.References.Tattoo;

namespace Game.Global.Tattoo.Dialog
{
	public class TattooUnlockDialogModel : ScreenModel
	{
		public enum TattooUnlockDialogState
		{
			StartBlackScreen = 0,
			PlayingBlackScreen = 1,
			LoadingAnimation = 2,
			StartAnimation = 3,
			TattooAnimation = 4,
			AnimationFinished = 5,
			LoadingSkinCenter = 6,
			ExitBlackScreen = 7,
			PlayingExitBlackScreen = 8,
			Exit = 9
		}

		public enum TattooUnlockAvailability
		{
			Unavailable = 0,
			Available = 1,
			NothingToUnlock = 2
		}

		[CompilerGenerated]
		private readonly List<ImprisonmentAwardItemDescription> _003CPredictedClaimedItems_003Ek__BackingField;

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

		public List<ImprisonmentAwardItemDescription> PredictedClaimedItems
		{
			[CompilerGenerated]
			get
			{
				return _003CPredictedClaimedItems_003Ek__BackingField;
			}
		}

		public int PredictionRevision { get; private set; }

		public int TattooGrade
		{
			get
			{
				return 0;
			}
		}

		public bool IsLoading
		{
			get
			{
				return false;
			}
		}

		public bool IsAnimating
		{
			get
			{
				return false;
			}
		}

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
}
