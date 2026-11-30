using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Bollard
{
	[BinarySerializable]
	public class LocationBollardDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CKinematicObjectsControllerEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CRegion_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public int KinematicObjectsControllerEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicObjectsControllerEntityId_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OBB> Region
		{
			[CompilerGenerated]
			get
			{
				return _003CRegion_003Ek__BackingField;
			}
		}

		public LocationBollardDescription(string id, int index, int entityId, int kinematicObjectsControllerEntityId, IReadOnlyList<OBB> region)
			: base(null, 0)
		{
		}
	}
}
