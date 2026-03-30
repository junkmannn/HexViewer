

namespace HexViewerNS
{

public struct HexViewerSelectionInfo
{
    public HexViewerSelectionInfo(int _iStartIdx, int _iEndIdx, bool _bIsHex)
    {
        StartIdx = _iStartIdx;
        EndIdx = _iEndIdx;
        IsHex = _bIsHex;
    }

    public int StartIdx { get; }
    public int EndIdx { get; }
    public bool IsHex { get; }
}

}
