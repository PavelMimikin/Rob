using System;
using System.Collections.Generic;
using Models.Utils.Pool;

namespace Core;

public class RegisterDisposable : IRegisterDisposable, IDisposable
{
	public enum Size
	{
		Small,
		Big,
		Giant
	}

	private static Pool<List<Action>> _poolGiant;

	private static Pool<List<Action>> _poolBig;

	private static Pool<List<Action>> _poolSmall;

	private readonly Size _size;

	private List<Action> _actions;

	private bool _disposed;

	public bool IsDisposed => false;

	public RegisterDisposable(Size size = Size.Small)
	{
	}

	public void Register(Action action)
	{
	}

	public void Dispose()
	{
	}
}
