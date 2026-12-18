using System.Runtime.CompilerServices;

using RiceTea.Core;
using RiceTea.Core.Helpers;

using ShioUI.Internals;
using ShioUI.Internals.Native;

namespace ShioUI;

partial class WindowMessageLoop
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool TryPostInvokeClosure(uint threadId, IInvokeClosure closure)
    {
        InvokeMessageFilter.Instance.AddInvoke(closure);
        return TryPostInvokeMessage(threadId);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool TryPostInvokeMessage(uint threadId)
    {
        if (Atomics.CompareExchange(ref _invokeBarrier, 1, 0) != 0)
        {
            DebugHelper.WriteLine("Duplicate Invoke call!");
            return Atomics.Read(ref _threadIdForMessageLoop) == threadId;
        }
        try
        {
            return User32.PostThreadMessageW(threadId, CustomWindowMessages.ShioUI_WindowInvoke, 0, 0);
        }
        finally
        {
            Atomics.Write(ref _invokeBarrier, 0);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ProcessAllInvoke() => InvokeMessageFilter.Instance.ProcessAllInvoke();
}
