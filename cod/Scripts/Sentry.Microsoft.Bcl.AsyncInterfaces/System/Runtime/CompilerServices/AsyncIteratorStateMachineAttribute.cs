namespace System.Runtime.CompilerServices
{
	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	internal sealed class AsyncIteratorStateMachineAttribute : StateMachineAttribute
	{
		[NullableContext(1)]
		public AsyncIteratorStateMachineAttribute(Type stateMachineType)
			: base(null)
		{
		}
	}
}
