using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Models.DescriptionModel;
using Models.Models.OpenCloseRequest;
using Models.Models.PrimitiveModel;
using Models.Models.WindowBlindsAffectedColliders;
using Models.Models.WindowBlindsDestroy;
using Models.Models.WindowBlindsInitialize;
using Models.References.WindowBlinds;

namespace Models.Models.WindowBlinds
{
	public class WindowBlindsModel
	{
		[CompilerGenerated]
		private readonly WindowBlindsInitializeModel _003CInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WindowBlindsDestroyModel _003CDestroy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OpenCloseRequestModel _003COpenCloseRequestModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CAreBlindsOpenModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DescriptionModel<LocationWindowBlindsDescription> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WindowBlindsAffectedCollidersModel _003CAffectedCollidersModel_003Ek__BackingField;

		public WindowBlindsInitializeModel Initialize
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialize_003Ek__BackingField;
			}
		}

		public WindowBlindsDestroyModel Destroy
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroy_003Ek__BackingField;
			}
		}

		public OpenCloseRequestModel OpenCloseRequestModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenCloseRequestModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> AreBlindsOpenModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAreBlindsOpenModel_003Ek__BackingField;
			}
		}

		public DescriptionModel<LocationWindowBlindsDescription> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public WindowBlindsAffectedCollidersModel AffectedCollidersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAffectedCollidersModel_003Ek__BackingField;
			}
		}

		public WindowBlindsModel(IPrimitiveData<bool> areBlindsOpenData)
		{
		}
	}
}
