using System;
using System.Runtime.ConstrainedExecution;
using System.Threading;

using RiceTea.Core;
using RiceTea.Core.Native;
using RiceTea.Core.Threading;
using RiceTea.Core.Windows.Helpers;

using ShioUI.Graphics.Internals;

namespace ShioUI.Graphics;

partial class RenderingController
{
    private sealed class RenderingThread : CriticalFinalizerObject, IDisposable
    {
        private static ulong _idCounter = 0;

        private readonly RenderingController _controller;
        private readonly IFrameWaiter _frameWaiter;
        private readonly Thread _thread;

        private ReaderWriterLockTiny _renderingWaitingHandleLock, _exitTriggerHandleLock;
        private IntPtr _renderingWaitingHandle, _exitTriggerHandle;
        private uint _renderingThreadId;
        private bool _disposed;

        public uint RenderingThreadId => Atomics.Read(ref _renderingThreadId);

        public RenderingThread(RenderingController controller, IFrameWaiter frameWaiter)
        {
            _controller = controller;
            _frameWaiter = frameWaiter;
            _renderingWaitingHandleLock = new();
            _exitTriggerHandleLock = new();

            _thread = new Thread(ThreadLoop)
            {
                IsBackground = true,
                Priority = ThreadPriority.AboveNormal
            };
            _exitTriggerHandle = IntPtr.Zero;
            _thread.Start();
        }

        public void DoRender() => Resume();

        private void Resume()
        {
            IntPtr handle = Atomics.Read(ref _renderingWaitingHandle);
            if (handle == IntPtr.Zero)
                return;
            ref ReaderWriterLockTiny handleLock = ref _renderingWaitingHandleLock;
            handleLock.EnterReaderLock(out bool spinned);
            try
            {
                if (spinned)
                {
                    handle = Atomics.Read(ref _renderingWaitingHandle);
                    if (handle == IntPtr.Zero)
                        return;
                }

                NativeMethods.SetWaitingHandle(handle);
            }
            finally
            {
                handleLock.LeaveReaderLock();
            }
            Thread.MemoryBarrier();
        }

        public void StartNextWaiting()
        {
            IntPtr handle = Atomics.Read(ref _renderingWaitingHandle);
            if (handle == IntPtr.Zero)
                return;

            ref ReaderWriterLockTiny handleLock = ref _renderingWaitingHandleLock;
            handleLock.EnterReaderLock(out bool spinned);
            try
            {
                if (spinned)
                {
                    handle = Atomics.Read(ref _renderingWaitingHandle);
                    if (handle == IntPtr.Zero)
                        return;
                }

                NativeMethods.ResetWaitingHandle(handle);
            }
            finally
            {
                handleLock.LeaveReaderLock();
            }
            Thread.MemoryBarrier();
        }

        private void ThreadLoop()
        {
            const uint Infinite = unchecked((uint)Timeout.Infinite);

            ThreadHelper.SetCurrentThreadName("Shio UI Rendering Thread #" + Atomics.GetAndIncrement(ref _idCounter).ToString("D"));
            Atomics.Write(ref _renderingThreadId, NativeMethods.GetCurrentThreadId());

            RenderingController controller = _controller;
            IFrameWaiter frameWaiter = _frameWaiter;

            IntPtr exitTriggerHandle = NativeMethods.CreateWaitingHandle(autoReset: false);
            try
            {
                if (Atomics.CompareExchange(ref _exitTriggerHandle, exitTriggerHandle, IntPtr.Zero) != IntPtr.Zero)
                    return;
                IntPtr renderingWaitingHandle = NativeMethods.CreateWaitingHandle(autoReset: false);
                try
                {
                    if (Atomics.CompareExchange(ref _renderingWaitingHandle, renderingWaitingHandle, IntPtr.Zero) != IntPtr.Zero)
                        return;
                    NativeMethods.WaitForWaitingHandle(renderingWaitingHandle, timeout: Infinite);
                    do
                    {
                        if (!frameWaiter.TryEnterFrame())
                            break;
                        controller.RenderCore();
                        frameWaiter.LeaveFrameAndWait();
                        NativeMethods.WaitForWaitingHandle(renderingWaitingHandle, timeout: Infinite);
                    } while (true);
                }
                finally
                {
                    Atomics.CompareExchange(ref _renderingWaitingHandle, IntPtr.Zero, renderingWaitingHandle);

                    ref ReaderWriterLockTiny handleLock = ref _renderingWaitingHandleLock;
                    handleLock.EnterWriterLock();
                    try
                    {
                        NativeMethods.DestroyWaitingHandle(renderingWaitingHandle);
                    }
                    finally
                    {
                        handleLock.LeaveWriterLock();
                    }
                }
            }
            finally
            {
                Atomics.CompareExchange(ref _exitTriggerHandle, IntPtr.Zero, exitTriggerHandle);

                ref ReaderWriterLockTiny handleLock = ref _exitTriggerHandleLock;
                handleLock.EnterWriterLock();
                try
                {
                    NativeMethods.SetWaitingHandle(exitTriggerHandle);
                    NativeMethods.DestroyWaitingHandle(exitTriggerHandle);
                }
                finally
                {
                    handleLock.LeaveWriterLock();
                }
            }
        }

        public bool WaitForExit(int millisecondsTimeout)
        {
            if (NativeMethods.GetCurrentThreadId() == Atomics.Read(ref _renderingThreadId) || millisecondsTimeout < Timeout.Infinite)
                return false;
            IntPtr handle = Atomics.Read(ref _exitTriggerHandle);
            if (handle == IntPtr.Zero)
                return true;
            ref ReaderWriterLockTiny handleLock = ref _exitTriggerHandleLock;
            handleLock.EnterReaderLock(out bool spinned);
            try
            {
                if (spinned)
                {
                    handle = Atomics.Read(ref _exitTriggerHandle);
                    if (handle == IntPtr.Zero)
                        return true;
                }

                return NativeMethods.WaitForWaitingHandle(handle, (uint)millisecondsTimeout);
            }
            finally
            {
                handleLock.LeaveReaderLock();
            }
        }

        ~RenderingThread() => DisposeCore();

        private void DisposeCore()
        {
            if (Cells.Exchange(ref _disposed, true))
                return;
            _frameWaiter.Dispose();
            Resume();
            WaitForExit(50);
        }

        public void Dispose()
        {
            DisposeCore();
            GC.SuppressFinalize(this);
        }
    }
}
