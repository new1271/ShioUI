using System;
using System.Threading;
using System.Threading.Tasks;

namespace ShioUI;

partial class WindowMessageLoop
{
    private static bool TryInvokeCoreAsync<TResult>(uint threadId, Func<TResult> func, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TResult>(func, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg, TResult>(uint threadId, Func<TArg, TResult> func, TArg arg, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg, TResult>(func, arg, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TResult>(uint threadId,
        Func<TArg1, TArg2, TResult> func, TArg1 arg1, TArg2 arg2, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TResult>(func, arg1, arg2, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TResult>(func, arg1, arg2, arg3, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TArg4, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TResult>(func, arg1, arg2, arg3, arg4, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TResult>(func, arg1, arg2, arg3, arg4, arg5, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, null, cancellationToken));

    private static bool TryInvokeCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, TArg16 arg16, CancellationToken cancellationToken = default)
        => TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16, null, cancellationToken));

    private static Task<TResult>? TryInvokeTaskCoreAsync<TResult>(uint threadId, Func<TResult> func, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TResult>(func, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg, TResult>(uint threadId, Func<TArg, TResult> func, TArg arg, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg, TResult>(func, arg, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TResult>(uint threadId,
        Func<TArg1, TArg2, TResult> func, TArg1 arg1, TArg2 arg2, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TResult>(func, arg1, arg2, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TResult>(func, arg1, arg2, arg3, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TArg4, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TResult>(func, arg1, arg2, arg3, arg4, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TResult>(func, arg1, arg2, arg3, arg4, arg5, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, completionSource, cancellationToken)) ? completionSource.Task : null;
    }

    private static Task<TResult>? TryInvokeTaskCoreAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult>(uint threadId,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, TArg16 arg16, CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        return TryPostInvokeClosure(threadId, new FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult>(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16, completionSource, cancellationToken)) ? completionSource.Task : null;
    }
}
