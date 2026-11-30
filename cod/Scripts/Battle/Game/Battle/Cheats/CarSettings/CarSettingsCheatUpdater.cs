using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Models.WorldSettingsOverride;
using Models.References.Car;
using Models.References.Car.Upgrades;
using Models.References.Utils;
using Models.Utils.SerializeReferences;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.Cheats.CarSettings
{
	public class CarSettingsCheatUpdater : IUpdater
	{
		private enum InputCommand
		{
			Empty = 0,
			FillSuspensionWithReferences = 1,
			FillSuspensionWithOverride = 2,
			SetNewSuspensionSettings = 3,
			FillTireFrictionWithReferences = 4,
			FillTireFrictionWithOverride = 5,
			SetNewTireFrictionSettings = 6,
			FillSteeringWithReferences = 7,
			FillSteeringWithOverride = 8,
			SetNewSteeringSettings = 9,
			FillTransmissionWithReferences = 10,
			FillTransmissionWithOverride = 11,
			SetNewTransmissionSettings = 12,
			FillPhysicsDragWithReferences = 13,
			FillPhysicsDragWithOverride = 14,
			SetNewPhysicsDragSettings = 15,
			FillBurnoutWithReferences = 16,
			FillBurnoutWithOverride = 17,
			SetNewBurnoutSettings = 18,
			FillEngineWithReferences = 19,
			FillEngineWithOverride = 20,
			SetNewEngineSettings = 21,
			FillUpgradesWithReferences = 22,
			FillUpgradesWithOverride = 23,
			SetNewUpgradesSettings = 24
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendSetCarBurnoutSettingsOverrideMessage_003Ed__38 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarSettingsCheatUpdater _003C_003E4__this;

			public CarDescription carDescription;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendSetCarEngineSettingsOverrideMessage_003Ed__39 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarSettingsCheatUpdater _003C_003E4__this;

			public CarDescription carDescription;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendSetCarPhysicsDragSettingsOverrideMessage_003Ed__37 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarSettingsCheatUpdater _003C_003E4__this;

			public CarDescription carDescription;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendSetCarSteeringSettingsOverrideMessage_003Ed__35 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarSettingsCheatUpdater _003C_003E4__this;

			public CarDescription carDescription;

			public byte[] maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve;

			public byte[] steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendSetCarSuspensionSettingsOverrideMessage_003Ed__33 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarSettingsCheatUpdater _003C_003E4__this;

			public CarDescription carDescription;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendSetCarTireFrictionSettingsOverrideMessage_003Ed__34 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarSettingsCheatUpdater _003C_003E4__this;

			public CarDescription carDescription;

			public byte[] fwLongFrictionCurve;

			public byte[] fwLatFrictionCurve;

			public byte[] bwLongFrictionCurve;

			public byte[] bwLatFrictionCurve;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendSetCarTransmissionSettingsOverrideMessage_003Ed__36 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarSettingsCheatUpdater _003C_003E4__this;

			public CarDescription carDescription;

			public byte[] forwardGears;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendSetCarUpgradesSettingsOverrideMessage_003Ed__40 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarSettingsCheatUpdater _003C_003E4__this;

			public CarDescription carDescription;

			public byte[] ecu;

			public byte[] engineCooling;

			public byte[] steeringRack;

			public byte[] suspension;

			public byte[] turbocharger;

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

		private readonly CarSettingsCheatView _view;

		private readonly WorldSettingsOverrideModel _worldSettingsOverrideModel;

		private readonly IRoomConnection _roomConnection;

		public ReadOnlyEnum<CarDescription> CarDescriptionsEnum
		{
			get
			{
				return null;
			}
		}

		public CarSettingsCheatUpdater(CarSettingsCheatView view, WorldSettingsOverrideModel worldSettingsOverrideModel, IRoomConnection roomConnection)
		{
		}

		public void Update()
		{
		}

		private void FillSuspensionWithReferences()
		{
		}

		private void FillSuspensionWithOverride()
		{
		}

		private void SetNewSuspensionSettings()
		{
		}

		private void FillTireFrictionWithReferences()
		{
		}

		private void FillTireFrictionWithOverride()
		{
		}

		private void SetNewTireFrictionSettings()
		{
		}

		private void FillSteeringWithReferences()
		{
		}

		private void FillSteeringWithOverride()
		{
		}

		private void SetNewSteeringSettings()
		{
		}

		private void FillTransmissionWithReferences()
		{
		}

		private void FillTransmissionWithOverride()
		{
		}

		private void SetNewTransmissionSettings()
		{
		}

		private void FillPhysicsDragWithReferences()
		{
		}

		private void FillPhysicsDragWithOverride()
		{
		}

		private void SetNewPhysicsDragSettings()
		{
		}

		private void FillBurnoutWithReferences()
		{
		}

		private void FillBurnoutWithOverride()
		{
		}

		private void SetNewBurnoutSettings()
		{
		}

		private void FillEngineWithReferences()
		{
		}

		private void FillEngineWithOverride()
		{
		}

		private void SetNewEngineSettings()
		{
		}

		private void FillUpgradesWithReferences()
		{
		}

		private void FillUpgradesWithOverride()
		{
		}

		private static CarSettingsCheatUpgradesItem[] FillUpgradesCollection<T>(IReadOnlyDictionary<T, CarUpgradeEffectDescription> collection) where T : IEnumItem
		{
			return null;
		}

		private void SetNewUpgradesSettings()
		{
		}

		private static byte[] EncodeUpgradesCollection<T>(CarSettingsCheatUpgradesItem[] upgradesForEncode, ReadOnlyEnum<T> upgradesDescriptions, SerializeReferencesExtensions.ItemWriteDelegate<T> writeKeyFunc) where T : class, IEnumItem
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSendSetCarSuspensionSettingsOverrideMessage_003Ed__33))]
		private void SendSetCarSuspensionSettingsOverrideMessage(CarDescription carDescription)
		{
		}

		[AsyncStateMachine(typeof(_003CSendSetCarTireFrictionSettingsOverrideMessage_003Ed__34))]
		private void SendSetCarTireFrictionSettingsOverrideMessage(CarDescription carDescription, byte[] fwLongFrictionCurve, byte[] fwLatFrictionCurve, byte[] bwLongFrictionCurve, byte[] bwLatFrictionCurve)
		{
		}

		[AsyncStateMachine(typeof(_003CSendSetCarSteeringSettingsOverrideMessage_003Ed__35))]
		private void SendSetCarSteeringSettingsOverrideMessage(CarDescription carDescription, byte[] maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve, byte[] steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve)
		{
		}

		[AsyncStateMachine(typeof(_003CSendSetCarTransmissionSettingsOverrideMessage_003Ed__36))]
		private void SendSetCarTransmissionSettingsOverrideMessage(CarDescription carDescription, byte[] forwardGears)
		{
		}

		[AsyncStateMachine(typeof(_003CSendSetCarPhysicsDragSettingsOverrideMessage_003Ed__37))]
		private void SendSetCarPhysicsDragSettingsOverrideMessage(CarDescription carDescription)
		{
		}

		[AsyncStateMachine(typeof(_003CSendSetCarBurnoutSettingsOverrideMessage_003Ed__38))]
		private void SendSetCarBurnoutSettingsOverrideMessage(CarDescription carDescription)
		{
		}

		[AsyncStateMachine(typeof(_003CSendSetCarEngineSettingsOverrideMessage_003Ed__39))]
		private void SendSetCarEngineSettingsOverrideMessage(CarDescription carDescription)
		{
		}

		[AsyncStateMachine(typeof(_003CSendSetCarUpgradesSettingsOverrideMessage_003Ed__40))]
		private void SendSetCarUpgradesSettingsOverrideMessage(CarDescription carDescription, byte[] ecu, byte[] engineCooling, byte[] steeringRack, byte[] suspension, byte[] turbocharger)
		{
		}

		private InputCommand ReadInput()
		{
			return InputCommand.Empty;
		}

		private void ClearInput()
		{
		}

		private void FillAnimationCurveWithCurve(AnimationCurve animationCurve, Curve curve)
		{
		}

		private void ClearAnimationCurve(AnimationCurve animationCurve)
		{
		}

		private Curve CalculateCurveFromAnimationCurve(AnimationCurve animationCurve)
		{
			return null;
		}
	}
}
