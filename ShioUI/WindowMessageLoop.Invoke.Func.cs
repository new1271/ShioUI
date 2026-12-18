using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace ShioUI;

partial class WindowMessageLoop
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TResult>(Func<TResult> func)
        => TryInvoke(func, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg, TResult>(Func<TArg, TResult> func, TArg arg)
        => TryInvoke(func, arg, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TResult>(Func<TArg1, TArg2, TResult> func, TArg1 arg1, TArg2 arg2)
        => TryInvoke(func, arg1, arg2, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TResult>(Func<TArg1, TArg2, TArg3, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3)
        => TryInvoke(func, arg1, arg2, arg3, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TArg4, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4)
        => TryInvoke(func, arg1, arg2, arg3, arg4, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5)
        => TryInvoke(func, arg1, arg2, arg3, arg4, arg5, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6)
        => TryInvoke(func, arg1, arg2, arg3, arg4, arg5, arg6, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7)
        => TryInvoke(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8)
        => TryInvoke(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9)
        => TryInvoke(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10)
        => TryInvoke(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11)
        => TryInvoke(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12)
        => TryInvoke(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13)
        => TryInvoke(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14)
        => TryInvoke(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15)
        => TryInvoke(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, TArg16 arg16)
        => TryInvoke(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16, out TResult? result) ? result : ThrowWhenMessageLoopThreadNotExists<TResult>();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TResult>(Func<TResult> func, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg, TResult>(Func<TArg, TResult> func, TArg arg, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TResult>(Func<TArg1, TArg2, TResult> func, TArg1 arg1, TArg2 arg2, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TResult>(Func<TArg1, TArg2, TArg3, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, arg4, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, arg4, arg5, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, TArg16 arg16, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TResult>(Func<TResult> func, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg, TResult>(Func<TArg, TResult> func, TArg arg, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TResult>(Func<TArg1, TArg2, TResult> func, TArg1 arg1, TArg2 arg2, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TResult>(Func<TArg1, TArg2, TArg3, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, arg4, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, arg4, arg5, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<TResult> InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult>(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult> func, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, TArg16 arg16, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(func, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16, cancellationToken));
}
