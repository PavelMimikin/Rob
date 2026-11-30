using System.Runtime.CompilerServices;

namespace Common.ReactCore
{
	public class Property<T> : IProperty<T>, ISetProperty<T>
	{
		private T _value;

		public T Value
		{
			get
			{
				return default(T);
			}
			set
			{
			}
		}

		public event PropertyChangedHandler<T> Changed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public Property(T value = default(T))
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
