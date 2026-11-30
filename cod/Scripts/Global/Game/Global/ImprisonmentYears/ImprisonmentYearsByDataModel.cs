using Framework.Replication.Data.Primitive;

namespace Game.Global.ImprisonmentYears
{
	public class ImprisonmentYearsByDataModel : IImprisonmentYearsReadonlyModel
	{
		private readonly IPrimitiveData<int> _imprisonmentYearsData;

		public int Value
		{
			get
			{
				return 0;
			}
		}

		public ImprisonmentYearsByDataModel(IPrimitiveData<int> imprisonmentYearsData)
		{
		}
	}
}
