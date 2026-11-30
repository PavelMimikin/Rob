using System.Runtime.CompilerServices;
using Models.HitBox.Data;
using Models.HitBox.HitBoxesDataCollection;
using Models.HitBox.HitBoxesInfo;

namespace Models.Models.HitBoxes
{
	public class HitBoxesModel
	{
		private IHitBoxesDataCollection _hitBoxesDataCollection;

		[CompilerGenerated]
		private readonly HitBoxesInfoModel _003CHitBoxesInfo_003Ek__BackingField;

		public IHitBoxesDataCollection HitBoxesDataCollection
		{
			get
			{
				return null;
			}
		}

		public HitBoxesInfoModel HitBoxesInfo
		{
			[CompilerGenerated]
			get
			{
				return _003CHitBoxesInfo_003Ek__BackingField;
			}
		}

		public void Initialize(int collectionSize)
		{
		}

		public void Free()
		{
		}

		public HitBoxesData BuildNewData(int startShapesCapacity = 32, int startHitBoxesCapacity = 32)
		{
			return null;
		}

		private void Free(HitBoxesData data)
		{
		}
	}
}
