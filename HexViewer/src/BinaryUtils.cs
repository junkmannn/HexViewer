using System;
using System.Collections.Generic;

namespace HexViewerNS
{

internal static class BinaryUtils
{
    private static IReadOnlyList<uint> pByteToHexLUT = InitByteToHexLUT();
    private static IReadOnlyList<uint> InitByteToHexLUT()
    {
        uint[] pTmp = new uint[256];
        for (int i = 0; i < 256; i++)
        {
            string sz = i.ToString("X2");
            pTmp[i] = (uint)sz[0] + ((uint)sz[1] << 16);
        }
        pByteToHexLUT = pTmp;
        return pByteToHexLUT;
    }

    public static char[] ArrayToHexString<T>(
        IReadOnlyList<T> _pArr, int _iArrStart, int _iArrEnd,
        int _iNumDigits, char _cDelim
    ) where T : IConvertible {
        char[] pHexStr = new char[(_iNumDigits+1)*(_iArrEnd-_iArrStart)];
        ArrayToHexString(_pArr, _iArrStart, _iArrEnd, pHexStr, 0, _iNumDigits, _cDelim);
        return pHexStr;
    }

    public static void ArrayToHexString<T>(
        IReadOnlyList<T> _pArr, int _iArrStart, int _iArrEnd,
        char[] _pHexStr, int _iHexStrStart, int _iNumDigits, char _cDelim
    ) where T : IConvertible {
        for (int i = _iArrStart, j = _iHexStrStart; i < _iArrEnd; ++i, j+=_iNumDigits+1)
        {
            ULongToHexString(Convert.ToUInt64(_pArr[i]), _iNumDigits, _pHexStr, j);
            _pHexStr[j+_iNumDigits] = _cDelim;
        }
    }

    public static void ULongToHexString(
        ulong _ulVal, int _iNumDigits, char[] _pHexStr, int _iHexStrStart
    ) {
        int i, j;
        for (i = 0, j = _iHexStrStart+_iNumDigits-1; i < _iNumDigits-1; i+=2, j-=2)
        {
            uint uiTmp = pByteToHexLUT[(byte)_ulVal];
            _pHexStr[j] = (char)(uiTmp >> 16);
            _pHexStr[j-1] = (char)uiTmp;
            _ulVal >>= 8;
        }

        if (i != _iNumDigits)
        {
            _pHexStr[_iHexStrStart] = (char)(pByteToHexLUT[(byte)_ulVal & 0xF] >> 16);
        }
    }

    public static char[] ArrayToASCII<T>(
        IReadOnlyList<T> _pArr, int _iArrStart, int _iArrEnd
    ) where T : IConvertible {
        char[] pASCIIStr = new char[_iArrEnd-_iArrStart];
        ArrayToASCII(_pArr, _iArrStart, _iArrEnd, pASCIIStr, 0);
        return pASCIIStr;
    }

    public static void ArrayToASCII<T>(
        IReadOnlyList<T> _pArr, int _iArrStart, int _iArrEnd,
        char[] _pASCIIStr, int _iASCIIStrStart
    ) where T : IConvertible {
        for (int i = _iArrStart, j = _iASCIIStrStart; i < _iArrEnd; ++i, ++j)
        {
            _pASCIIStr[j] = ByteToASCII(Convert.ToByte(_pArr[i]));
        }
    }

    public static char ByteToASCII(byte _by)
    {
        return _by < 32 || _by > 126 ? '.' : (char)_by;
    }

}

}
