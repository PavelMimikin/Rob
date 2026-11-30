using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Helicopter
{
	public class HelicopterWheelData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSpringLength_003Ek__BackingField;

		public IPrimitiveData<int> SpringLength
		{
			[CompilerGenerated]
			get
			{
				return _003CSpringLength_003Ek__BackingField;
			}
		}
	}
}
