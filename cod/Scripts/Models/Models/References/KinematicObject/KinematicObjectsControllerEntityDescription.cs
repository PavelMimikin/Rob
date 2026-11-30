using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.KinematicObject
{
	[BinarySerializable]
	public class KinematicObjectsControllerEntityDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KinematicObjectsControllerDescription _003CDescription_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public KinematicObjectsControllerDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public KinematicObjectsControllerEntityDescription(string id, int index, int entityId, KinematicObjectsControllerDescription description)
			: base(null, 0)
		{
		}
	}
}
