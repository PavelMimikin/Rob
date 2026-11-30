using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Helicopters
{
	public class HelicopterChassisSettingsOverrideData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003COverrideEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CFrictionAcceleration_003Ek__BackingField;

		public IPrimitiveData<bool> OverrideEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003COverrideEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> FrictionAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CFrictionAcceleration_003Ek__BackingField;
			}
		}
	}
}
