using Models.HitBox.Data;

namespace Models.HitBox.Interpolation.Collection
{
	public interface IInterpolatedHitBoxes
	{
		bool TryGet(long ts, out HitBoxesData hitBoxesData);

		HitBoxesData Get(long ts);

		void Resize(int requiredCount);

		void Clear();
	}
}
