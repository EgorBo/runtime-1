// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

internal static partial class Interop
{
    internal static partial class Crypto
    {
        [LibraryImport(Libraries.AndroidCryptoNative)]
        private static partial IntPtr CryptoNative_EvpMd5();

        [LibraryImport(Libraries.AndroidCryptoNative)]
        private static partial IntPtr CryptoNative_EvpSha1();

        [LibraryImport(Libraries.AndroidCryptoNative)]
        private static partial IntPtr CryptoNative_EvpSha256();

        [LibraryImport(Libraries.AndroidCryptoNative)]
        private static partial IntPtr CryptoNative_EvpSha384();

        [LibraryImport(Libraries.AndroidCryptoNative)]
        private static partial IntPtr CryptoNative_EvpSha512();

        private static int GetEvpMdSize(IntPtr evp) => evp != IntPtr.Zero ? EvpMdSize(evp) : 0;

        // Lazy per-algorithm holders cache both the native algorithm ID and its reported size via CLR type initialization.
        private static class EvpMd5Holder
        {
            internal static readonly IntPtr Evp = CryptoNative_EvpMd5();
            internal static readonly int Size = GetEvpMdSize(Evp);
        }

        private static class EvpSha1Holder
        {
            internal static readonly IntPtr Evp = CryptoNative_EvpSha1();
            internal static readonly int Size = GetEvpMdSize(Evp);
        }

        private static class EvpSha256Holder
        {
            internal static readonly IntPtr Evp = CryptoNative_EvpSha256();
            internal static readonly int Size = GetEvpMdSize(Evp);
        }

        private static class EvpSha384Holder
        {
            internal static readonly IntPtr Evp = CryptoNative_EvpSha384();
            internal static readonly int Size = GetEvpMdSize(Evp);
        }

        private static class EvpSha512Holder
        {
            internal static readonly IntPtr Evp = CryptoNative_EvpSha512();
            internal static readonly int Size = GetEvpMdSize(Evp);
        }

        internal static IntPtr HashAlgorithmToEvp(string hashAlgorithmId) =>
            HashAlgorithmToEvp(hashAlgorithmId, out _);

        internal static IntPtr HashAlgorithmToEvp(string hashAlgorithmId, out int hashSizeInBytes)
        {
            switch (hashAlgorithmId)
            {
                case HashAlgorithmNames.SHA1:
                    hashSizeInBytes = EvpSha1Holder.Size;
                    return EvpSha1Holder.Evp;
                case HashAlgorithmNames.SHA256:
                    hashSizeInBytes = EvpSha256Holder.Size;
                    return EvpSha256Holder.Evp;
                case HashAlgorithmNames.SHA384:
                    hashSizeInBytes = EvpSha384Holder.Size;
                    return EvpSha384Holder.Evp;
                case HashAlgorithmNames.SHA512:
                    hashSizeInBytes = EvpSha512Holder.Size;
                    return EvpSha512Holder.Evp;
                case HashAlgorithmNames.MD5:
                    hashSizeInBytes = EvpMd5Holder.Size;
                    return EvpMd5Holder.Evp;
                case HashAlgorithmNames.SHA3_256:
                case HashAlgorithmNames.SHA3_384:
                case HashAlgorithmNames.SHA3_512:
                case HashAlgorithmNames.SHAKE128:
                case HashAlgorithmNames.SHAKE256:
                    throw new PlatformNotSupportedException();
                default:
                    throw new CryptographicException(SR.Format(SR.Cryptography_UnknownHashAlgorithm, hashAlgorithmId));
            }
        }

        internal static bool HashAlgorithmSupported(string hashAlgorithmId)
        {
            switch (hashAlgorithmId)
            {
                case HashAlgorithmNames.SHA1:
                case HashAlgorithmNames.SHA256:
                case HashAlgorithmNames.SHA384:
                case HashAlgorithmNames.SHA512:
                case HashAlgorithmNames.MD5:
                    return true;
                case HashAlgorithmNames.SHA3_256:
                case HashAlgorithmNames.SHA3_384:
                case HashAlgorithmNames.SHA3_512:
                case HashAlgorithmNames.SHAKE128:
                case HashAlgorithmNames.SHAKE256:
                    return false;
                default:
                    throw new CryptographicException(SR.Format(SR.Cryptography_UnknownHashAlgorithm, hashAlgorithmId));
            }
        }
    }
}
