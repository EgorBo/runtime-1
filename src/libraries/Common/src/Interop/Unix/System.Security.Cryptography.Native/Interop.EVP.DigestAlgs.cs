// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

internal static partial class Interop
{
    internal static partial class Crypto
    {
        [LibraryImport(Libraries.CryptoNative)]
        private static partial IntPtr CryptoNative_EvpMd5();

        [LibraryImport(Libraries.CryptoNative)]
        private static partial IntPtr CryptoNative_EvpSha1();

        [LibraryImport(Libraries.CryptoNative)]
        private static partial IntPtr CryptoNative_EvpSha256();

        [LibraryImport(Libraries.CryptoNative)]
        private static partial IntPtr CryptoNative_EvpSha384();

        [LibraryImport(Libraries.CryptoNative)]
        private static partial IntPtr CryptoNative_EvpSha512();

        [LibraryImport(Libraries.CryptoNative)]
        private static partial IntPtr CryptoNative_EvpSha3_256();

        [LibraryImport(Libraries.CryptoNative)]
        private static partial IntPtr CryptoNative_EvpSha3_384();

        [LibraryImport(Libraries.CryptoNative)]
        private static partial IntPtr CryptoNative_EvpSha3_512();

        [LibraryImport(Libraries.CryptoNative)]
        private static partial IntPtr CryptoNative_EvpShake128();

        [LibraryImport(Libraries.CryptoNative)]
        private static partial IntPtr CryptoNative_EvpShake256();

        private static int GetEvpMdSize(IntPtr evp) => evp != IntPtr.Zero ? EvpMdSize(evp) : 0;

        // Lazy per-algorithm holders cache both EVP_MD* and its OpenSSL-reported size via CLR type initialization.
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

        private static class EvpSha3_256Holder
        {
            internal static readonly IntPtr Evp = CryptoNative_EvpSha3_256();
            internal static readonly int Size = GetEvpMdSize(Evp);
        }

        private static class EvpSha3_384Holder
        {
            internal static readonly IntPtr Evp = CryptoNative_EvpSha3_384();
            internal static readonly int Size = GetEvpMdSize(Evp);
        }

        private static class EvpSha3_512Holder
        {
            internal static readonly IntPtr Evp = CryptoNative_EvpSha3_512();
            internal static readonly int Size = GetEvpMdSize(Evp);
        }

        private static class EvpShake128Holder
        {
            internal static readonly IntPtr Evp = CryptoNative_EvpShake128();
            internal static readonly int Size = GetEvpMdSize(Evp);
        }

        private static class EvpShake256Holder
        {
            internal static readonly IntPtr Evp = CryptoNative_EvpShake256();
            internal static readonly int Size = GetEvpMdSize(Evp);
        }

        internal static IntPtr HashAlgorithmToEvp(string hashAlgorithmId) =>
            HashAlgorithmToEvp(hashAlgorithmId, out _);

        internal static IntPtr HashAlgorithmToEvp(string hashAlgorithmId, out int hashSizeInBytes)
        {
            switch (hashAlgorithmId)
            {
                case HashAlgorithmNames.MD5:
                    hashSizeInBytes = EvpMd5Holder.Size;
                    return EvpMd5Holder.Evp;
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
                case HashAlgorithmNames.SHA3_256:
                    hashSizeInBytes = EvpSha3_256Holder.Size;
                    return EvpSha3_256Holder.Evp;
                case HashAlgorithmNames.SHA3_384:
                    hashSizeInBytes = EvpSha3_384Holder.Size;
                    return EvpSha3_384Holder.Evp;
                case HashAlgorithmNames.SHA3_512:
                    hashSizeInBytes = EvpSha3_512Holder.Size;
                    return EvpSha3_512Holder.Evp;
                case HashAlgorithmNames.SHAKE128:
                    hashSizeInBytes = EvpShake128Holder.Size;
                    return EvpShake128Holder.Evp;
                case HashAlgorithmNames.SHAKE256:
                    hashSizeInBytes = EvpShake256Holder.Size;
                    return EvpShake256Holder.Evp;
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
                case HashAlgorithmNames.SHA3_256:
                case HashAlgorithmNames.SHA3_384:
                case HashAlgorithmNames.SHA3_512:
                case HashAlgorithmNames.SHAKE128:
                case HashAlgorithmNames.SHAKE256:
                    return true;
                default:
                    throw new CryptographicException(SR.Format(SR.Cryptography_UnknownHashAlgorithm, hashAlgorithmId));
            }
        }
    }
}
