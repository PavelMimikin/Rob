using System.Collections;
using System.Collections.Generic;
using Models.HitBox.Data;

namespace Models.HitBox.HitBoxesDataCollection
{
	public interface IHitBoxesDataCollection : IEnumerable<HitBoxesData>, IEnumerable
	{
		HitBoxesData Get(long tickIndex);
	}
}
