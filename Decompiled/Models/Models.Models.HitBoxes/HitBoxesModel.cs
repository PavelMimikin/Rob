using Models.HitBox.Data;
using Models.HitBox.HitBoxesDataCollection;
using Models.HitBox.HitBoxesInfo;

namespace Models.Models.HitBoxes;

public class HitBoxesModel
{
	private IHitBoxesDataCollection _hitBoxesDataCollection;

	public IHitBoxesDataCollection HitBoxesDataCollection => null;

	public HitBoxesInfoModel HitBoxesInfo { get; }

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
