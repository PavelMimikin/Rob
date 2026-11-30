using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Game.Global.ImprisonmentYears;
using Game.Global.Localization;
using Game.Shared.Models;
using Models.Models.CustomizationModel;
using Models.References.Character.Customizer;
using Models.References.GlobalProgression;
using Models.References.Tattoo;
using Network.Connection;

namespace Game.Global.Reputation
{
	public static class ReputationMessageRule
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CUnlockAndSetAward_003Ed__1 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public ImprisonmentAwardItemDescription awardItemDescription;

			public IImprisonmentYearsReadonlyModel claimedImprisonmentYearsModel;

			public IImprisonmentYearsReadonlyModel imprisonmentYearsModel;

			public PersonalNotificationModel personalNotificationModel;

			public GlobalLocalizationKeys globalLocalizationKeys;

			public IRoomConnection roomConnection;

			public LocationTattooUnlockDescription locationDescription;

			public GlobalUISoundModel uiSoundModel;

			public ICustomizationModel customization;

			public CharacterSexDescription sex;

			private int _003CawardSetIndex_003E5__2;

			private object _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static bool CanClaimImprisonmentAward(ImprisonmentAwardItemDescription awardItemDescription, int descriptionIndex, IImprisonmentYearsReadonlyModel claimedImprisonmentYearsModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CUnlockAndSetAward_003Ed__1))]
		public static Task<bool> UnlockAndSetAward(ImprisonmentAwardItemDescription awardItemDescription, LocationTattooUnlockDescription locationDescription, IImprisonmentYearsReadonlyModel claimedImprisonmentYearsModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, ICustomizationModel customization, CharacterSexDescription sex, GlobalUISoundModel uiSoundModel, PersonalNotificationModel personalNotificationModel, GlobalLocalizationKeys globalLocalizationKeys, IRoomConnection roomConnection)
		{
			return null;
		}
	}
}
