using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace ShioUI;

partial class WindowMessageLoop
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke(Action action)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg>(Action<TArg> action, TArg arg)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2>(Action<TArg1, TArg2> action, TArg1 arg1, TArg2 arg2)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3>(Action<TArg1, TArg2, TArg3> action, TArg1 arg1, TArg2 arg2, TArg3 arg3)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3, TArg4>(Action<TArg1, TArg2, TArg3, TArg4> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3, arg4));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3, TArg4, TArg5>(Action<TArg1, TArg2, TArg3, TArg4, TArg5> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3, arg4, arg5));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3, arg4, arg5, arg6));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Invoke<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, TArg16 arg16)
        => ThrowWhenMessageLoopThreadNotExists(TryInvoke(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync(Action action, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg>(Action<TArg> action, TArg arg, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2>(Action<TArg1, TArg2> action, TArg1 arg1, TArg2 arg2, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3>(Action<TArg1, TArg2, TArg3> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4>(Action<TArg1, TArg2, TArg3, TArg4> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, arg4, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5>(Action<TArg1, TArg2, TArg3, TArg4, TArg5> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, arg4, arg5, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InvokeAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, TArg16 arg16, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync(Action action, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg>(Action<TArg> action, TArg arg, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2>(Action<TArg1, TArg2> action, TArg1 arg1, TArg2 arg2, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3>(Action<TArg1, TArg2, TArg3> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4>(Action<TArg1, TArg2, TArg3, TArg4> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, arg4, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5>(Action<TArg1, TArg2, TArg3, TArg4, TArg5> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, arg4, arg5, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, cancellationToken));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task InvokeTaskAsync<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16>(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16> action, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, TArg16 arg16, CancellationToken cancellationToken = default)
        => ThrowWhenMessageLoopThreadNotExists(TryInvokeTaskAsync(action, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16, cancellationToken));
}
