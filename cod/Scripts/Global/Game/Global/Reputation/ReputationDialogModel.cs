using System.Runtime.CompilerServices;
using Game.Shared.Models.Screens;
using Models.References.Tattoo;

namespace Game.Global.Reputation
{
	public class ReputationDialogModel : ScreenModel
	{
		public LocationTattooUnlockDescription LocationDescription;

		public ReputationMode ReputationMode;

		public int AwardSetDescriptionIndex;

		[CompilerGenerated]
		private readonly ReputationSceneModel _003CReputationSceneModel_003Ek__BackingField;

		public string StartItemId { get; private set; }

		public ReputationSceneModel ReputationSceneModel
		{
			[CompilerGenerated]
			get
			{
				return _003CReputationSceneModel_003Ek__BackingField;
			}
		}

		public void Open(string id)
		{
		}

		public void Open()
		{
		}

		public void Open(LocationTattooUnlockDescription locationDescription, bool isActiveBlackScreen)
		{
		}
	}
}
