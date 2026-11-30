using System.Runtime.CompilerServices;
using Models.References.Location;

namespace Models.Models.RentSign
{
	public class RentSignModel
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RentSignInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RentSignDestroyModel _003CDestroyModel_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public RentSignInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public RentSignDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public RentSignModel(int entityId, OrientedPoint spotPoint)
		{
		}
	}
}
