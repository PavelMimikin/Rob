using System.Runtime.CompilerServices;

namespace Framework.Core.Either
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class Right<TLeft, TRight> : IEither<TLeft, TRight>
	{
		[CompilerGenerated]
		private readonly TRight _003CAsRight_003Ek__BackingField;

		public TLeft AsLeft
		{
			get
			{
				return default(TLeft);
			}
		}

		public TRight AsRight
		{
			[CompilerGenerated]
			get
			{
				return _003CAsRight_003Ek__BackingField;
			}
		}

		public bool IsLeft
		{
			get
			{
				return false;
			}
		}

		public bool IsRight
		{
			get
			{
				return false;
			}
		}

		public Right(TRight right)
		{
		}
	}
}
