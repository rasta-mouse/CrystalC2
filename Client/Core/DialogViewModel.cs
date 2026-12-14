using System;

namespace Client.Core;

public abstract class DialogViewModel<TResult> : ViewModel
{
    public event Action<TResult?>? CloseRequested;

    protected void Close(TResult? result)
        => CloseRequested?.Invoke(result);
}
