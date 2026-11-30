using Models.Physics.Collections.Data;

namespace Models.HitBox.Data
{
	public class HitBoxesData
	{
		public long TickIndex;

		public HitBoxShapesData Shapes;

		public PhysicsLinkedListData<HitBoxData> HitBoxes;

		public int HitBoxesPartsSize;

		public HitBoxPartData[] HitBoxesParts;
	}
}
