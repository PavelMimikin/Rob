namespace Models.Physics.Delegates
{
	public static class PhysicsDelegates
	{
		public delegate void Copy<T>(ref T source, ref T destination) where T : struct;
	}
}
