using Framework.Replication.Data.Primitive;
using Models.References.RobberAuthority;

namespace Models.Models.RobberAuthority
{
	public class RobberAuthorityModel
	{
		private readonly IPrimitiveData<int> _points;

		private readonly int _maxPoints;

		public int Points
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public RobberAuthorityLevelDescription Level
		{
			get
			{
				return null;
			}
		}

		public long AuthorityLevelUpTs { get; set; }

		public int AnalyticsPointsExceptSales { get; set; }

		public RobberAuthorityModel(IPrimitiveData<int> points)
		{
		}
	}
}
