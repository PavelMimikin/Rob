using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Cars
{
	public class CarTireFrictionSettingsOverrideData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDataVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte[]> _003CFWLongFrictionCurve_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte[]> _003CFWLatFrictionCurve_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CFWFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CFWBlockFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte[]> _003CBWLongFrictionCurve_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte[]> _003CBWLatFrictionCurve_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CBWFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CBWBlockFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CFrictionForceApplyOffsetYAlongLinkDirection_003Ek__BackingField;

		public IPrimitiveData<int> DataVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CDataVersion_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte[]> FWLongFrictionCurve
		{
			[CompilerGenerated]
			get
			{
				return _003CFWLongFrictionCurve_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte[]> FWLatFrictionCurve
		{
			[CompilerGenerated]
			get
			{
				return _003CFWLatFrictionCurve_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> FWFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CFWFrictionStiffness_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> FWBlockFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CFWBlockFrictionStiffness_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte[]> BWLongFrictionCurve
		{
			[CompilerGenerated]
			get
			{
				return _003CBWLongFrictionCurve_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte[]> BWLatFrictionCurve
		{
			[CompilerGenerated]
			get
			{
				return _003CBWLatFrictionCurve_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> BWFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CBWFrictionStiffness_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> BWBlockFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CBWBlockFrictionStiffness_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> FrictionForceApplyOffsetYAlongLinkDirection
		{
			[CompilerGenerated]
			get
			{
				return _003CFrictionForceApplyOffsetYAlongLinkDirection_003Ek__BackingField;
			}
		}
	}
}
