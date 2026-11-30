using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car
{
	[BinarySerializable]
	public class CarPhysicsDragDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CNotFullGroundedAngularDrag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CFullGroundedAngularDragZ_003Ek__BackingField;

		public float NotFullGroundedAngularDrag
		{
			[CompilerGenerated]
			get
			{
				return _003CNotFullGroundedAngularDrag_003Ek__BackingField;
			}
		}

		public float FullGroundedAngularDragZ
		{
			[CompilerGenerated]
			get
			{
				return _003CFullGroundedAngularDragZ_003Ek__BackingField;
			}
		}

		public CarPhysicsDragDescription(string id, int index, float notFullGroundedAngularDrag, float fullGroundedAngularDragZ)
			: base(null, 0)
		{
		}
	}
}
