using System.Runtime.CompilerServices;

namespace Models.References.Realm
{
	public class RealmVersionedValues<TValue> where TValue : IRealmVersionedValue
	{
		[CompilerGenerated]
		private readonly TValue[] _003CValues_003Ek__BackingField;

		public TValue[] Values
		{
			[CompilerGenerated]
			get
			{
				return _003CValues_003Ek__BackingField;
			}
		}

		public RealmVersionedValues(TValue[] values)
		{
		}
	}
}
