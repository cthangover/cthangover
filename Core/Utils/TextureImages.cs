using System;
using System.Buffers.Binary;
using System.IO;
using System.Numerics;
using Godot;

namespace Cthangover.Core.Utils
{
    /// <summary>Decodes mod-provider bytes. Render callers retain native compression; pixel callers own a readable image.</summary>
    public static class TextureImages
    {
        /// <summary>Decodes a single 2D image. The caller owns the result, including when it is uploaded as a texture.</summary>
        public static Image Decode(byte[] bytes, string path, out Error error, bool readable = false, int maxSide = 16384)
        {
            error = Error.Unavailable;
            if (!GameEnvironment.IsRuntime)
                return null;
            error = Error.FileCorrupt;
            if (bytes == null || bytes.Length == 0)
                return null;

            var extension = Path.GetExtension(path)?.ToLowerInvariant();
            if (extension == ".dds" && (!TryGetDdsSize(bytes, out var width, out var height)
                || width > maxSide || height > maxSide))
                return null;

            var image = new Image();
            try
            {
                error = extension switch
                {
                    ".png" => image.LoadPngFromBuffer(bytes),
                    ".jpg" or ".jpeg" => image.LoadJpgFromBuffer(bytes),
                    ".webp" => image.LoadWebpFromBuffer(bytes),
                    ".dds" => image.LoadDdsFromBuffer(bytes),
                    ".ktx" => image.LoadKtxFromBuffer(bytes),
                    ".tga" => image.LoadTgaFromBuffer(bytes),
                    ".bmp" => image.LoadBmpFromBuffer(bytes),
                    ".svg" => image.LoadSvgFromBuffer(bytes),
                    _ => Error.FileUnrecognized
                };
                if (error == Error.Ok)
                {
                    if (image.IsEmpty() || image.GetWidth() > maxSide || image.GetHeight() > maxSide)
                        error = Error.FileCorrupt;
                    else if (readable)
                        error = MakeReadable(image);
                }

                if (error != Error.Ok)
                    return null;
                var result = image;
                image = null;
                return result;
            }
            finally
            {
                image?.Dispose();
            }
        }

        /// <summary>Decompresses an owned image in place before pixel access, resizing or format conversion.</summary>
        public static Error MakeReadable(Image image)
        {
            if (!GameEnvironment.IsRuntime)
                return Error.Unavailable;
            if (image == null || image.IsEmpty())
                return Error.InvalidData;
            return image.IsCompressed() ? image.Decompress() : Error.Ok;
        }

        /// <summary>Checks the dimensions and layout of a single 2D DDS before invoking the native decoder.</summary>
        public static bool TryGetDdsSize(ReadOnlySpan<byte> bytes, out int width, out int height)
        {
            width = height = 0;
            if (bytes.Length <= 128 || U32(bytes, 0) != 0x20534444 || U32(bytes, 4) != 124
                || U32(bytes, 76) != 32 || (U32(bytes, 112) & 0x20FE00) != 0 || U32(bytes, 24) > 1)
                return false;
            var fourCc = (U32(bytes, 80) & 4) != 0 ? U32(bytes, 84) : 0;
            var hasDx10Header = fourCc == 0x30315844;
            if (hasDx10Header
                && (bytes.Length <= 148 || U32(bytes, 132) != 3
                    || (U32(bytes, 136) & 4) != 0 || U32(bytes, 140) != 1))
                return false;

            var w = U32(bytes, 16);
            var h = U32(bytes, 12);
            if (w == 0 || h == 0 || w > 16384 || h > 16384)
                return false;
            var mipCount = (U32(bytes, 8) & 0x20000) != 0 ? U32(bytes, 28) : 1;
            if (mipCount == 0 || mipCount > BitOperations.Log2(Math.Max(w, h)) + 1)
                return false;

            var bytesPerUnit = DdsUnitSize(bytes, fourCc);
            if (bytesPerUnit == 0)
                return false;
            long length = hasDx10Header ? 148 : 128;
            var mipWidth = w;
            var mipHeight = h;
            for (var level = 0; level < mipCount; level++)
            {
                length += bytesPerUnit < 0
                    ? (long)((mipWidth + 3) / 4) * ((mipHeight + 3) / 4) * -bytesPerUnit
                    : (long)mipWidth * mipHeight * bytesPerUnit;
                mipWidth = Math.Max(1u, mipWidth / 2);
                mipHeight = Math.Max(1u, mipHeight / 2);
            }
            if (length > bytes.Length)
                return false;

            width = (int)w;
            height = (int)h;
            return true;
        }

        // Negative values denote bytes per 4x4 BC block. Positive values denote bytes per pixel.
        private static int DdsUnitSize(ReadOnlySpan<byte> bytes, uint fourCc)
        {
            if (fourCc == 0x30315844) // DX10
            {
                return U32(bytes, 128) switch
                {
                    71 or 72 or 80 => -8, // BC1, BC4
                    74 or 75 or 77 or 78 or 83 or 95 or 96 or 98 or 99 => -16, // BC2/3/5/6/7
                    2 => 16,
                    6 => 12,
                    10 or 11 or 12 or 16 => 8,
                    24 or 28 or 29 or 34 or 35 or 36 or 41 or 67 or 87 => 4,
                    49 or 54 or 56 or 57 or 85 or 86 or 115 => 2,
                    61 or 65 => 1,
                    _ => 0
                };
            }

            return fourCc switch
            {
                0x31545844 or 0x31495441 or 0x55344342 => -8, // DXT1, ATI1, BC4U
                0x32545844 or 0x33545844 or 0x34545844 or 0x35545844
                    or 0x32495441 or 0x55354342 or 0x59583241 => -16, // DXT2–5, ATI2, BC5U, A2XY
                36 or 113 or 115 => 8,
                111 => 2,
                112 or 114 => 4,
                116 => 16,
                0 when U32(bytes, 88) is 8 or 16 or 24 or 32 => (int)U32(bytes, 88) / 8,
                _ => 0
            };
        }

        private static uint U32(ReadOnlySpan<byte> bytes, int offset)
            => BinaryPrimitives.ReadUInt32LittleEndian(bytes[offset..]);
    }
}
