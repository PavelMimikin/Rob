using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Models.DescriptionModel;
using Models.References.Plot;

namespace Models.Models.LaunderingCable
{
	public class LaunderingCableModel
	{
		private readonly IPrimitiveData<bool> _data;

		[CompilerGenerated]
		private readonly DescriptionModel<LocationPlotLaunderingCableDescription> _003CDescriptionModel_003Ek__BackingField;

		public DescriptionModel<LocationPlotLaunderingCableDescription> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public bool IsLaunderingCableBroken
		{
			get
			{
				return false;
			}
		}

		public LaunderingCableModel(IPrimitiveData<bool> data)
		{
		}

		public void SetBroken(bool isBroken)
		{
		}
	}
}
