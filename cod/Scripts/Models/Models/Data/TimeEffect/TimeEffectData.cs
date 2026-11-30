using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.TimeEffect;

namespace Models.Data.TimeEffect
{
	public class TimeEffectData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<TimeEffectDescription> _003CEffect_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CStartTs_003Ek__BackingField;

		public IPrimitiveData<TimeEffectDescription> Effect
		{
			[CompilerGenerated]
			get
			{
				return _003CEffect_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> StartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CStartTs_003Ek__BackingField;
			}
		}
	}
}
