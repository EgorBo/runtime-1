// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Net
{
    internal sealed class AsyncRequestContext : RequestContextBase
    {
        private unsafe NativeOverlapped* _nativeOverlapped;
        private ThreadPoolBoundHandle? _boundHandle;
        private readonly ListenerAsyncResult _result;

#if DEBUG
        private volatile int _nativeOverlappedCounter;
        private volatile int _nativeOverlappedUsed;

        private void DebugRefCountReleaseNativeOverlapped()
        {
            Debug.Assert(Interlocked.Decrement(ref _nativeOverlappedCounter) == 0, "NativeOverlapped released too many times.");
            Interlocked.Decrement(ref _nativeOverlappedUsed);
        }

        private void DebugRefCountAllocNativeOverlapped()
        {
            Debug.Assert(Interlocked.Increment(ref _nativeOverlappedCounter) == 1, "NativeOverlapped allocated without release.");
        }
#endif

        internal AsyncRequestContext(ThreadPoolBoundHandle boundHandle, ListenerAsyncResult result)
        {
            _result = result;
            // SAFETY: To be audited
            unsafe
            {
                BaseConstruction(Allocate(boundHandle, 0));
            }
        }

        private unsafe Interop.HttpApi.HTTP_REQUEST* Allocate(ThreadPoolBoundHandle boundHandle, uint size)
        {
            uint newSize = size != 0 ? size : RequestBuffer == IntPtr.Zero ? 4096 : Size;
            // SAFETY: To be audited
            unsafe
            {
                if (_nativeOverlapped != null)
                {
#if DEBUG
                    DebugRefCountReleaseNativeOverlapped();
#endif

                    NativeOverlapped* nativeOverlapped = _nativeOverlapped;
                    _nativeOverlapped = null;
                    _boundHandle!.FreeNativeOverlapped(nativeOverlapped);
                }

#if DEBUG
                DebugRefCountAllocNativeOverlapped();
#endif
                SetBuffer(checked((int)newSize));
                _boundHandle = boundHandle;
                _nativeOverlapped = boundHandle.AllocateNativeOverlapped(ListenerAsyncResult.IOCallback, state: _result, pinData: RequestBuffer);
            }

            return (Interop.HttpApi.HTTP_REQUEST*)RequestBuffer.ToPointer();
        }

        internal void Reset(ThreadPoolBoundHandle boundHandle, ulong requestId, uint size)
        {
            // SAFETY: To be audited
            unsafe
            {
                SetBlob(Allocate(boundHandle, size));
                RequestBlob->RequestId = requestId;
            }
        }

        protected override void OnReleasePins()
        {
            // SAFETY: To be audited
            unsafe
            {
                if (_nativeOverlapped != null)
                {
#if DEBUG
                    DebugRefCountReleaseNativeOverlapped();
#endif

                    NativeOverlapped* nativeOverlapped = _nativeOverlapped;
                    _nativeOverlapped = null;
                    _boundHandle!.FreeNativeOverlapped(nativeOverlapped);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            // SAFETY: To be audited
            unsafe
            {
                if (_nativeOverlapped != null)
                {
                    Debug.Assert(!disposing, "AsyncRequestContext::Dispose()|Must call ReleasePins() before calling Dispose().");
                    if (!Environment.HasShutdownStarted || disposing)
                    {
#if DEBUG
                        DebugRefCountReleaseNativeOverlapped();
#endif
                        _boundHandle!.FreeNativeOverlapped(_nativeOverlapped);
                    }
                }
            }

            base.Dispose(disposing);
        }

        internal unsafe NativeOverlapped* NativeOverlapped
        {
            get
            {
#if DEBUG
                Debug.Assert(Interlocked.Increment(ref _nativeOverlappedUsed) == 1, "NativeOverlapped reused.");
#endif

                // SAFETY: To be audited
                unsafe
                {
                    return _nativeOverlapped;
                }
            }
        }
    }
}
