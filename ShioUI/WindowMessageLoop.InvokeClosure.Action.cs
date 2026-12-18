using System;
using System.Threading;
using System.Threading.Tasks;

namespace ShioUI;

partial class WindowMessageLoop
{
    private abstract class ActionInvokeClosureBase<TDelegate> : InvokeClosureBase<TDelegate, bool> where TDelegate : Delegate
    {
        protected ActionInvokeClosureBase(TDelegate @delegate, TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken) { }

        protected override bool InvokeCore(TDelegate invoker)
        {
            InvokeCoreWithNoReturn(invoker);
            return true;
        }

        protected abstract void InvokeCoreWithNoReturn(TDelegate invoker);
    }

    private sealed class ActionInvokeClosure : ActionInvokeClosureBase<Action>
    {
        public ActionInvokeClosure(Action @delegate, TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken) { }

        protected override void InvokeCoreWithNoReturn(Action invoker) => invoker.Invoke();
    }

    private sealed class ActionInvokeClosure<TArg> : ActionInvokeClosureBase<Action<TArg>>
    {
        private readonly TArg _arg;

        public ActionInvokeClosure(Action<TArg> @delegate, TArg arg,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg = arg;
        }

        protected override void InvokeCoreWithNoReturn(Action<TArg> invoker) => invoker.Invoke(_arg);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2> : ActionInvokeClosureBase<Action<TArg1, TArg2>>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;

        public ActionInvokeClosure(Action<TArg1, TArg2> @delegate, TArg1 arg1, TArg2 arg2,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
        }

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2> invoker) => invoker.Invoke(_arg1, _arg2);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3> : ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3>>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3> @delegate, TArg1 arg1, TArg2 arg2, TArg3 arg3,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
        }

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3> invoker) => invoker.Invoke(_arg1, _arg2, _arg3);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3, TArg4> : ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3, TArg4>>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3, TArg4> @delegate, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
        }

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3, TArg4> invoker) => invoker.Invoke(_arg1, _arg2, _arg3, _arg4);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5> : ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3, TArg4, TArg5>>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3, TArg4, TArg5> @delegate, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
        }

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3, TArg4, TArg5> invoker) => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6> : ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6>>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6> @delegate, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
            : base(@delegate, completionSource, cancellationToken)
        {
            _arg1 = arg1;
            _arg2 = arg2;
            _arg3 = arg3;
            _arg4 = arg4;
            _arg5 = arg5;
            _arg6 = arg6;
        }

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6> invoker) => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7> : ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7>>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;
        private readonly TArg7 _arg7;

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7> @delegate, 
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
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

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7> invoker) 
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8> : 
        ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8>>
    {
        private readonly TArg1 _arg1;
        private readonly TArg2 _arg2;
        private readonly TArg3 _arg3;
        private readonly TArg4 _arg4;
        private readonly TArg5 _arg5;
        private readonly TArg6 _arg6;
        private readonly TArg7 _arg7;
        private readonly TArg8 _arg8;

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8> @delegate, 
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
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

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8> invoker) 
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9> : 
        ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9>>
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

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9> @delegate, 
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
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

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9> invoker) 
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10> : 
        ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10>>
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

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10> @delegate, 
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, TArg9 arg9, TArg10 arg10,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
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

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10> invoker) 
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11> : 
        ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11>>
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

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11> @delegate, 
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8,
            TArg9 arg9, TArg10 arg10, TArg11 arg11,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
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

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11> invoker) 
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10, _arg11);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12> : 
        ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12>>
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

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12> @delegate, 
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, 
            TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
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

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12> invoker) 
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10, _arg11, _arg12);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13> : 
        ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13>>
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

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13> @delegate, 
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, 
            TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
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

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13> invoker) 
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10, _arg11, _arg12, _arg13);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14> : 
        ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14>>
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

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14> @delegate, 
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8, 
            TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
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

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14> invoker)
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10, _arg11, _arg12, _arg13, _arg14);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15> :
        ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15>>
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

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15> @delegate,
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8,
            TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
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

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15> invoker)
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10, _arg11, _arg12, _arg13, _arg14, _arg15);
    }

    private sealed class ActionInvokeClosure<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16> :
        ActionInvokeClosureBase<Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16>>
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

        public ActionInvokeClosure(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16> @delegate,
            TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6, TArg7 arg7, TArg8 arg8,
            TArg9 arg9, TArg10 arg10, TArg11 arg11, TArg12 arg12, TArg13 arg13, TArg14 arg14, TArg15 arg15, TArg16 arg16,
            TaskCompletionSource<bool>? completionSource, CancellationToken cancellationToken)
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

        protected override void InvokeCoreWithNoReturn(Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8, TArg9, TArg10, TArg11, TArg12, TArg13, TArg14, TArg15, TArg16> invoker)
            => invoker.Invoke(_arg1, _arg2, _arg3, _arg4, _arg5, _arg6, _arg7, _arg8, _arg9, _arg10, _arg11, _arg12, _arg13, _arg14, _arg15, _arg16);
    }
}
