using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Protol.Common
{

    public class PackageFormatHighPerf
    {
        private byte[] _buffer;
        private int _writeIndex;
        private int _readIndex;

        public static readonly int pkgMinLen = 7;
        public static readonly int pkgHeadLen = 6;

        public PackageFormatHighPerf(int bufferSize = 4096)
        {
            _buffer = ArrayPool<byte>.Shared.Rent(bufferSize);
            _writeIndex = 0;
            _readIndex = 0;
        }

        public void AddData(ReadOnlySpan<byte> data)
        {
            if (_buffer.Length - _writeIndex < data.Length)
            {
                ExpandBuffer(data.Length);
            }

            data.CopyTo(_buffer.AsSpan(_writeIndex));
            _writeIndex += data.Length;
        }

        public bool HaveHolePackage()
        {
            RemoveRedundance();

            if (GetSize() < pkgMinLen)
                return false;

            if (GetCheckSum() != GetByte(_readIndex + 5))
            {
                _readIndex += 6;
                return false;
            }

            if (GetSize() < GetFrameLen())
                return false;

            if (GetByte(_readIndex + GetFrameLen() - 1) != 0xAA)
                return false;

            return true;
        }

        public ReadOnlySpan<byte> GetFrameData()
        {
            int frameLen = GetFrameDataLen();
            return new ReadOnlySpan<byte>(_buffer, _readIndex + pkgHeadLen, frameLen);
        }

        public void DeleteFrame()
        {
            _readIndex += GetFrameLen();

            // 回收空间
            if (_readIndex == _writeIndex)
            {
                _readIndex = 0;
                _writeIndex = 0;
            }
        }

        private int GetSize() => _writeIndex - _readIndex;

        private byte GetByte(int pos) => _buffer[pos];

        private int GetFrameDataLen()
        {
            int basePos = _readIndex;
            int n1 = _buffer[basePos + 1] << 24;
            int n2 = _buffer[basePos + 2] << 16;
            int n3 = _buffer[basePos + 3] << 8;
            int n4 = _buffer[basePos + 4];

            return n1 + n2 + n3 + n4;
        }

        private int GetFrameLen() => GetFrameDataLen() + pkgMinLen;

        private byte GetCheckSum()
        {
            int basePos = _readIndex;
            int iSum = _buffer[basePos + 1] + _buffer[basePos + 2] + _buffer[basePos + 3] + _buffer[basePos + 4];
            return (byte)(iSum % 256);
        }

        private void RemoveRedundance()
        {
            while (_readIndex < _writeIndex && _buffer[_readIndex] != 0x55)
            {
                _readIndex++;
            }
        }

        private void ExpandBuffer(int requiredFree)
        {
            int sizeToCopy = _writeIndex - _readIndex;
            int newSize = (_buffer.Length + requiredFree) * 2;
            var newBuffer = ArrayPool<byte>.Shared.Rent(newSize);
            Array.Copy(_buffer, _readIndex, newBuffer, 0, sizeToCopy);
            ArrayPool<byte>.Shared.Return(_buffer);
            _buffer = newBuffer;
            _writeIndex = sizeToCopy;
            _readIndex = 0;
        }

        public void Clear()
        {
            ArrayPool<byte>.Shared.Return(_buffer);
            _buffer = ArrayPool<byte>.Shared.Rent(4096);
            _readIndex = 0;
            _writeIndex = 0;
        }
    }
}
