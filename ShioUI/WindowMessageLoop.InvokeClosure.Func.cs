using System;
using System.Threading;
using System.Threading.Tasks;

namespace ShioUI;

partial class WindowMessageLoop
{
    private sealed class FuncInvokeClosure<TResult> : InvokeClosureBase<Func<TResult>, TResult>
    {
        public FuncInvokeClosure(Func<TResult> @delegate, TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken) { }

        protected override TResult InvokeCore(Func<TResult> invoker) => invoker.Invoke();
    }

    private sealed class FuncInvokeClosure<TArg, TResult> : InvokeClosureBase<Func<TArg, TResult>, TResult>
    {
        private readonly TArg _arg;

        public FuncInvokeClosure(Func<TArg, TResult> @delegate, TArg arg,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg = arg;
        }

        protected override TResult InvokeCore(Func<TArg, TResult> invoker) => invoker.Invoke(_arg);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TResult> : InvokeClosureBase<Func<TArg1, TArg2, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;

        public FuncInvokeClosure(Func<TArg1, TArg2, TResult> @delegate, TArg1 arg1, TArg2 arg2,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TResult> invoker) => invoker.Invoke(_arg1, _arg2);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TResult> : InvokeClosureBase<Func<TArg1, TArg2, TArg3, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TResult> @delegate, TArg1 arg1, TArg2 arg2, TArg3 arg3,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TResult> invoker) => invoker.Invoke(_arg1, _arg2, _arg3);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TResult> : InvokeClosureBase<Func<TArg1, TArg2, TArg3, TArg4, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TArg4, TResult> @delegate, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TArg4, TResult> invoker) => invoker.Invoke(_arg1, _arg2, _arg3, _arg4);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TResult> : InvokeClosureBase<Func<TArg1, TArg2, TArg3, TArg4, TArg5, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TResult> @delegate, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TResult> invoker) => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult> : InvokeClosureBase<Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult> @delegate, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
            _arg6 = arg6;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TResult> invoker) => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult> :
        InvokeClosureBase<Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;
        private readonly TArg7 _arg7;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult> @delegate,
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
            _arg6 = arg6;
            _arg7 = arg7;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TResult> invoker)
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult> :
        InvokeClosureBase<Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;
        private readonly TArg7 _arg7;
        private readonly TArg8 _arg8;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult> @delegate,
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
            _arg6 = arg6;
            _arg7 = arg7;
            _arg8 = arg8;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TResult> invoker)
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult> :
        InvokeClosureBase<Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;
        private readonly TArg7 _arg7;
        private readonly TArg8 _arg8;
        private readonly TArg9 _arg9;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult> @delegate,
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
            _arg6 = arg6;
            _arg7 = arg7;
            _arg8 = arg8;
            _arg9 = arg9;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TResult> invoker)
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult> :
        InvokeClosureBase<Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;
        private readonly TArg7 _arg7;
        private readonly TArg8 _arg8;
        private readonly TArg9 _arg9;
        private readonly TArg10 _arg10;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult> @delegate,
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
            _arg6 = arg6;
            _arg7 = arg7;
            _arg8 = arg8;
            _arg9 = arg9;
            _arg10 = arg10;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TResult> invoker)
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult> :
        InvokeClosureBase<Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;
        private readonly TArg7 _arg7;
        private readonly TArg8 _arg8;
        private readonly TArg9 _arg9;
        private readonly TArg10 _arg10;
        private readonly TArg11 _arg11;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult> @delegate,
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8,
            TArg9 arg9, TArg10 arg10, TArg11 arg11,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
            _arg6 = arg6;
            _arg7 = arg7;
            _arg8 = arg8;
            _arg9 = arg9;
            _arg10 = arg10;
            _arg11 = arg11;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TResult> invoker)
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10, _arg11);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult> :
        InvokeClosureBase<Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;
        private readonly TArg7 _arg7;
        private readonly TArg8 _arg8;
        private readonly TArg9 _arg9;
        private readonly TArg10 _arg10;
        private readonly TArg11 _arg11;
        private readonly TArg12 _arg12;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult> @delegate,
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8,
            TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
            _arg6 = arg6;
            _arg7 = arg7;
            _arg8 = arg8;
            _arg9 = arg9;
            _arg10 = arg10;
            _arg11 = arg11;
            _arg12 = arg12;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TResult> invoker)
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10, _arg11, _arg12);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult> :
        InvokeClosureBase<Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;
        private readonly TArg7 _arg7;
        private readonly TArg8 _arg8;
        private readonly TArg9 _arg9;
        private readonly TArg10 _arg10;
        private readonly TArg11 _arg11;
        private readonly TArg12 _arg12;
        private readonly TArg13 _arg13;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult> @delegate,
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8,
            TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
            _arg6 = arg6;
            _arg7 = arg7;
            _arg8 = arg8;
            _arg9 = arg9;
            _arg10 = arg10;
            _arg11 = arg11;
            _arg12 = arg12;
            _arg13 = arg13;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TResult> invoker)
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10, _arg11, _arg12, _arg13);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult> :
        InvokeClosureBase<Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;
        private readonly TArg7 _arg7;
        private readonly TArg8 _arg8;
        private readonly TArg9 _arg9;
        private readonly TArg10 _arg10;
        private readonly TArg11 _arg11;
        private readonly TArg12 _arg12;
        private readonly TArg13 _arg13;
        private readonly TArg14 _arg14;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult> @delegate,
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8,
            TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
            _arg6 = arg6;
            _arg7 = arg7;
            _arg8 = arg8;
            _arg9 = arg9;
            _arg10 = arg10;
            _arg11 = arg11;
            _arg12 = arg12;
            _arg13 = arg13;
            _arg14 = arg14;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TResult> invoker)
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10, _arg11, _arg12, _arg13, _arg14);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult> :
        InvokeClosureBase<Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;
        private readonly TArg7 _arg7;
        private readonly TArg8 _arg8;
        private readonly TArg9 _arg9;
        private readonly TArg10 _arg10;
        private readonly TArg11 _arg11;
        private readonly TArg12 _arg12;
        private readonly TArg13 _arg13;
        private readonly TArg14 _arg14;
        private readonly TArg15 _arg15;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult> @delegate,
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8,
            TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
            _arg6 = arg6;
            _arg7 = arg7;
            _arg8 = arg8;
            _arg9 = arg9;
            _arg10 = arg10;
            _arg11 = arg11;
            _arg12 = arg12;
            _arg13 = arg13;
            _arg14 = arg14;
            _arg15 = arg15;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TResult> invoker)
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10, _arg11, _arg12, _arg13, _arg14, _arg15);
    }

    private sealed class FuncInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult> :
        InvokeClosureBase<Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult>, TResult>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;
        private readonly TArg7 _arg7;
        private readonly TArg8 _arg8;
        private readonly TArg9 _arg9;
        private readonly TArg10 _arg10;
        private readonly TArg11 _arg11;
        private readonly TArg12 _arg12;
        private readonly TArg13 _arg13;
        private readonly TArg14 _arg14;
        private readonly TArg15 _arg15;
        private readonly TArg16 _arg16;

        public FuncInvokeClosure(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult> @delegate,
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8,
            TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, TArg16 arg16,
            TaskCompletionSource<TResult>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
            _arg6 = arg6;
            _arg7 = arg7;
            _arg8 = arg8;
            _arg9 = arg9;
            _arg10 = arg10;
            _arg11 = arg11;
            _arg12 = arg12;
            _arg13 = arg13;
            _arg14 = arg14;
            _arg15 = arg15;
            _arg16 = arg16;
        }

        protected override TResult InvokeCore(Func<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16, TResult> invoker)
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10, _arg11, _arg12, _arg13, _arg14, _arg15, _arg16);
    }
}
