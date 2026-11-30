using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.MetalDetector;

namespace Models.Data
{
	public class MetalDetectorData : CompositeData
	{
		[CompilerGenerated]
		private readonly LocationMetalDetectorDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSignal_003Ek__BackingField;

		public LocationMetalDetectorDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSignal
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSignal_003Ek__BackingField;
			}
		}

		public MetalDetectorData(LocationMetalDetectorDescription description)
		{
		}
	}
}
