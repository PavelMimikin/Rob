using System.Runtime.CompilerServices;

namespace Framework.Core.Either
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class Left<TLeft, TRight> : IEither<TLeft, TRight>
	{
		[CompilerGenerated]
		private readonly TLeft _003CAsLeft_003Ek__BackingField;

		public TLeft AsLeft
		{
			[CompilerGenerated]
			get
			{
				return _003CAsLeft_003Ek__BackingField;
			}
		}

		public TRight AsRight
		{
			get
			{
				return default(TRight);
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

		public Left(TLeft left)
		{
		}
	}
}
