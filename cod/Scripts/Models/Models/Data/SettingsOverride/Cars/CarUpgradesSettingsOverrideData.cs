using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Cars
{
	public class CarUpgradesSettingsOverrideData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDataVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte[]> _003CEcu_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte[]> _003CEngineCooling_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte[]> _003CSteeringRack_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte[]> _003CSuspension_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte[]> _003CTurbocharger_003Ek__BackingField;

		public IPrimitiveData<int> DataVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CDataVersion_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte[]> Ecu
		{
			[CompilerGenerated]
			get
			{
				return _003CEcu_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte[]> EngineCooling
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineCooling_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte[]> SteeringRack
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringRack_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte[]> Suspension
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspension_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte[]> Turbocharger
		{
			[CompilerGenerated]
			get
			{
				return _003CTurbocharger_003Ek__BackingField;
			}
		}
	}
}
