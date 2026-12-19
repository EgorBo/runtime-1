// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Net
{
    internal abstract class RequestContextBase : IDisposable
    {
        private unsafe Interop.HttpApi.HTTP_REQUEST* _memoryBlob;
        private unsafe Interop.HttpApi.HTTP_REQUEST* _originalBlobAddress;
        private IntPtr _backingBuffer = IntPtr.Zero;
        private int _backingBufferLength;

        // Must call this from derived class' constructors.
        protected unsafe void BaseConstruction(Interop.HttpApi.HTTP_REQUEST* requestBlob)
        {
            if (requestBlob != null)
            {
                // SAFETY: To be audited
                unsafe
                {
                    _memoryBlob = requestBlob;
                }
            }
        }

        // ReleasePins() should be called exactly once.  It must be called before Dispose() is called, which means it must be called
        // before an object (HttpListenerRequest) which closes the RequestContext on demand is returned to the application.
        internal void ReleasePins()
        {
            // SAFETY: To be audited
            unsafe
            {
                Debug.Assert(_memoryBlob != null || _backingBuffer == IntPtr.Zero, "RequestContextBase::ReleasePins()|ReleasePins() called twice.");
                _originalBlobAddress = _memoryBlob;
            }
            UnsetBlob();
            OnReleasePins();
        }

        protected abstract void OnReleasePins();

        public void Close()
        {
            Dispose();
        }

        public void Dispose()
        {
            // SAFETY: To be audited
            unsafe
            {
                Debug.Assert(_memoryBlob == null, "RequestContextBase::Dispose()|Dispose() called before ReleasePins().");
            }
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            IntPtr backingBuffer = Interlocked.Exchange(ref _backingBuffer, IntPtr.Zero);
            if (backingBuffer != IntPtr.Zero)
            {
                // SAFETY: To be audited
                unsafe
                {
                    Marshal.FreeHGlobal(backingBuffer);
                }
            }
        }

        ~RequestContextBase()
        {
            Dispose(false);
        }

        internal unsafe Interop.HttpApi.HTTP_REQUEST* RequestBlob
        {
            get
            {
                // SAFETY: To be audited
                unsafe
                {
                    Debug.Assert(_memoryBlob != null || _backingBuffer == IntPtr.Zero, "RequestContextBase::Dispose()|RequestBlob requested after ReleasePins().");
                    return _memoryBlob;
                }
            }
        }

        internal IntPtr RequestBuffer
        {
            get
            {
                return _backingBuffer;
            }
        }

        internal uint Size
        {
            get
            {
                return (uint)_backingBufferLength;
            }
        }

        internal IntPtr OriginalBlobAddress
        {
            get
            {
                // SAFETY: To be audited
                unsafe
                {
                    Interop.HttpApi.HTTP_REQUEST* blob = _memoryBlob;
                    return (IntPtr)(blob == null ? _originalBlobAddress : blob);
                }
            }
        }

        protected unsafe void SetBlob(Interop.HttpApi.HTTP_REQUEST* requestBlob)
        {
            // SAFETY: To be audited
            unsafe
            {
                Debug.Assert(_memoryBlob != null || _backingBuffer == IntPtr.Zero, "RequestContextBase::Dispose()|SetBlob() called after ReleasePins().");
            }
            if (requestBlob == null)
            {
                UnsetBlob();
                return;
            }

            // SAFETY: To be audited
            unsafe
            {
                _memoryBlob = requestBlob;
            }
        }

        protected void UnsetBlob()
        {
            // SAFETY: To be audited
            unsafe
            {
                _memoryBlob = null;
            }
        }

        protected void SetBuffer(int size)
        {
            if (_backingBuffer != IntPtr.Zero)
            {
                // SAFETY: To be audited
                unsafe
                {
                    Marshal.FreeHGlobal(_backingBuffer);
                }
            }

            _backingBuffer = size == 0 ? IntPtr.Zero : Marshal.AllocHGlobal(size);
            _backingBufferLength = size;

            // Zero out the contents of the buffer.
            // SAFETY: To be audited
            unsafe
            {
                new Span<byte>(_backingBuffer.ToPointer(), size).Clear();
            }
        }
    }
}
