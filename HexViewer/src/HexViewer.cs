using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace HexViewerNS
{

// -- TODO --
// - Allow user to enable/disable ascii representation
// - Allow user to modify the number of bytes per row
// - Calculate miMouseSelectionScrollDivider better
// - Keyboard and mouse shortcuts
public class HexViewer<T> : Control where T : IConvertible
{
    #region Types
    private enum MouseDragAction { None, Selection }
    #endregion

    #region Constants
    private const int kiDataRefreshRateDef = 33;
    private const bool kbAutoScrollDef = false;
    private const int kiRowHeadersNumDigitsDef = 4;
    private const int kiRowHeadersRightMarginDef = 10;
    private const int kiColHeadersBottomMarginDef = 2;
    private const int kiHexAreaRightMarginDef = 10;
    private const int kiLineSpacingDef = 2;
    private const string kszHeadersForeColorDef = "DodgerBlue";
    private const string kszPrimarySelectionForeColorDef = "#5aff5a";
    private const string kszSecondarySelectionForeColorDef = "#a0ffa0";
    private const string kszFontDef = "Consolas, 12pt";
    private const string kszForeColorDef = "Black";
    private const string kszBackColorDef = "Silver";
    protected const int kiNumBytesPerRow = 16;
    private const int kiRowHeadersNumDigitsMax = 16;
    private const int kiNumVisibleRowsMax = 128;
    private const int kiCaretWidth = 2;
    #endregion

    #region Fields
    // Rendering
    private Graphics mGfx;
    private Pen mPen;
    private SolidBrush mBrush;

    // Controls
    private VScrollBar mVScrollBar;
    private StatusStrip mStatusStrip;
    private ContextMenuStrip mContextMenuStrip;

    // Positioning and Sizing
    private Rectangle
        mHexAreaRect, mCharAreaRect, mRowHeadersRect, mColHeadersRect,
        mClipRect;
    private SizeF mCharSize;

    // Selection
    private bool mbHexSelection;
    private int miSelectionStartIdx;
    private int miSelectionLength;
    private bool mbSelectionEOL;

    // Visibility
    private int miFirstVisibleRowIdx;
    private int miNumVisibleRows;
    private int miNumRows;
    private int miNumBytes;
    private int miRowHeight;

    // Refresh
    private Timer mDataRefreshTimer;

    // Mouse
    private MouseDragAction mMouseDragAction;
    private Timer mMouseSelectionScrollTimer;
    private int miMouseSelectionLinesToScroll;
    private int miMouseSelectionScrollDivider;

    // Misc
    private bool mbInitialized = false;
    private bool mbOwnsCaret;
    private bool mbDisposed;
    #endregion

    #region Properties
    private IReadOnlyList<T> mpByteSource;
    [Browsable(false)]
    public IReadOnlyList<T> ByteSource
    {
        get
        {
            return mpByteSource;
        }
        set
        {
            mpByteSource = value;

            if (ByteSource == null)
            {
                UpdateNumBytes(0);
            }
            else
            {
                UpdateNumBytes(ByteSource.Count);
            }

            UpdateNumRows();
            UpdateNumVisibleRows();
            UpdateFirstVisibleRowIdx(0);
            UpdateSelection(true, 0, 0, /*miNumBytes == 0*/false);
            Invalidate();
        }
    }

    [Category("HexViewer"), DefaultValue(kiDataRefreshRateDef)]
    public int DataRefreshRate
    {
        get
        {
            return mDataRefreshTimer.Enabled ? mDataRefreshTimer.Interval : 0;
        }
        set
        {
            if (value == 0)
            {
                mDataRefreshTimer.Stop();
            }
            else
            {
                mDataRefreshTimer.Interval = value;
                mDataRefreshTimer.Start();
            }
        }
    }

    private bool mbAutoScroll;
    [Category("HexViewer"), DefaultValue(kbAutoScrollDef)]
    public bool AutoScroll
    {
        get
        {
            return mbAutoScroll;
        }
        set
        {
            mbAutoScroll = value;
        }
    }

    private int miRowHeadersNumDigits;
    [Category("HexViewer"), DefaultValue(kiRowHeadersNumDigitsDef)]
    public int RowHeadersNumDigits
    {
        get
        {
            return miRowHeadersNumDigits;
        }
        set
        {
            miRowHeadersNumDigits = value;
            UpdatePositioningAndSizing();
        }
    }

    private int miRowHeadersRightMargin;
    [Category("HexViewer"), DefaultValue(kiRowHeadersRightMarginDef)]
    public int RowHeadersRightMargin
    {
        get
        {
            return miRowHeadersRightMargin;
        }
        set
        {
            miRowHeadersRightMargin = value;
            UpdatePositioningAndSizing();
        }
    }

    private int miColHeadersBottomMargin;
    [Category("HexViewer"), DefaultValue(kiColHeadersBottomMarginDef)]
    public int ColHeadersBottomMargin
    {
        get
        {
            return miColHeadersBottomMargin;
        }
        set
        {
            miColHeadersBottomMargin = value;
            UpdatePositioningAndSizing();
            UpdateNumVisibleRows();
        }
    }

    private int miHexAreaRightMargin;
    [Category("HexViewer"), DefaultValue(kiHexAreaRightMarginDef)]
    public int HexAreaRightMargin
    {
        get
        {
            return miHexAreaRightMargin;
        }
        set
        {
            miHexAreaRightMargin = value;
            UpdatePositioningAndSizing();
        }
    }

    private int miLineSpacing;
    [Category("HexViewer"), DefaultValue(kiLineSpacingDef)]
    public int LineSpacing
    {
        get
        {
            return miLineSpacing;
        }
        set
        {
            miLineSpacing = value;
            UpdatePositioningAndSizing();
            UpdateNumVisibleRows();
        }
    }

    private Color mHeadersForeColor;
    [Category("HexViewer"), DefaultValue(typeof(Color), kszHeadersForeColorDef)]
    public Color HeadersForeColor
    {
        get
        {
            return mHeadersForeColor;
        }
        set
        {
            mHeadersForeColor = value;
            Invalidate();
        }
    }

    private Color mPrimarySelectionForeColor;
    [Category("HexViewer"), DefaultValue(typeof(Color), kszPrimarySelectionForeColorDef)]
    public Color PrimarySelectionForeColor
    {
        get
        {
            return mPrimarySelectionForeColor;
        }
        set
        {
            mPrimarySelectionForeColor = value;
            Invalidate();
        }
    }

    private Color mSecondarySelectionForeColor;
    [Category("HexViewer"), DefaultValue(typeof(Color), kszSecondarySelectionForeColorDef)]
    public Color SecondarySelectionForeColor
    {
        get
        {
            return mSecondarySelectionForeColor;
        }
        set
        {
            mSecondarySelectionForeColor = value;
            Invalidate();
        }
    }

    [Browsable(false)]
    public HexViewerSelectionInfo SelectionInfo
    {
        get
        {
            GetSelectionRange(out int iSelectionStartIdx, out int iSelectionEndIdx);
            return new HexViewerSelectionInfo(iSelectionStartIdx, iSelectionEndIdx, mbHexSelection);
        }
        set
        {
            UpdateSelection(value.IsHex, value.StartIdx, value.EndIdx-value.StartIdx, false);
        }
    }

    [Browsable(false)]
    public int NumBytes
    {
        get { return miNumBytes; }
    }
    #endregion

    #region Protected Properties
    protected Rectangle HexAreaRect
    {
        get { return mHexAreaRect; }
    }

    protected Rectangle CharAreaRect
    {
        get { return mCharAreaRect; }
    }

    protected SizeF CharSize
    {
        get { return mCharSize; }
    }

    protected int FirstVisibleRowIdx
    {
        get { return miFirstVisibleRowIdx; }
    }

    protected int NumVisibleRows
    {
        get { return miNumVisibleRows; }
    }

    protected int NumRows
    {
        get { return miNumRows; }
    }

    protected int RowHeight
    {
        get { return miRowHeight; }
    }
    #endregion

    #region Overridden Properties
    [DefaultValue(typeof(Font), kszFontDef)]
    public new Font Font
    {
        get
        {
            return base.Font;
        }
        set
        {
            base.Font = value;
            UpdatePositioningAndSizing();
            UpdateNumVisibleRows();
        }
    }

    [DefaultValue(typeof(Color), kszForeColorDef)]
    public new Color ForeColor
    {
        get { return base.ForeColor; }
        set { base.ForeColor = value; }
    }

    [DefaultValue(typeof(Color), kszBackColorDef)]
    public new Color BackColor
    {
        get { return base.BackColor; }
        set { base.BackColor = value; }
    }

    protected override Padding DefaultMargin { get { return new Padding(0); } }
    #endregion

    #region My Events
    [Category("HexViewer")]
    public event EventHandler SelectionChanged;

    private void RaiseSelectionChanged()
    {
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }
    #endregion

    #region Ctor
    public HexViewer() : base()
    {
        #region Initialize fields
        mGfx = CreateGraphics();
        mPen = new Pen(Color.Black);
        mBrush = new SolidBrush(Color.Black);

        mVScrollBar = CreateVScrollBar();
        Controls.Add(mVScrollBar);

        mStatusStrip = CreateStatusStrip();
        Controls.Add(mStatusStrip);

        mContextMenuStrip = CreateContextMenuStrip();

        mHexAreaRect = new Rectangle(0, 0, 0, 0);
        mCharAreaRect = new Rectangle(0, 0, 0, 0);
        mRowHeadersRect = new Rectangle(0, 0, 0, 0);
        mColHeadersRect = new Rectangle(0, 0, 0, 0);
        mClipRect = new Rectangle(0, 0, 0, 0);
        mCharSize = new SizeF(0.0f, 0.0f);

        mbHexSelection = false;
        miSelectionStartIdx = 0;
        miSelectionLength = 0;
        mbSelectionEOL = false;

        miFirstVisibleRowIdx = 0;
        miNumVisibleRows = 0;
        miNumRows = 0;
        miNumBytes = 0;
        miRowHeight = 1;

        mDataRefreshTimer = CreateDataRefreshTimer();

        mMouseDragAction = MouseDragAction.None;
        mMouseSelectionScrollTimer = CreateMouseSelectionScrollTimer();
        miMouseSelectionLinesToScroll = 0;
        miMouseSelectionScrollDivider = 25;

        mbOwnsCaret = false;
        mbDisposed = false;
        #endregion

        #region Initialize Properties
        ByteSource = null;
        DataRefreshRate = kiDataRefreshRateDef;
        AutoScroll = kbAutoScrollDef;
        RowHeadersNumDigits = kiRowHeadersNumDigitsDef;
        RowHeadersRightMargin = kiRowHeadersRightMarginDef;
        ColHeadersBottomMargin = kiColHeadersBottomMarginDef;
        HexAreaRightMargin = kiHexAreaRightMarginDef;
        LineSpacing = kiLineSpacingDef;
        HeadersForeColor =
            (Color) new ColorConverter().ConvertFromInvariantString(kszHeadersForeColorDef);
        PrimarySelectionForeColor =
            (Color) new ColorConverter().ConvertFromInvariantString(kszPrimarySelectionForeColorDef);
        SecondarySelectionForeColor =
            (Color) new ColorConverter().ConvertFromInvariantString(kszSecondarySelectionForeColorDef);

        Font = (Font) new FontConverter().ConvertFromInvariantString(kszFontDef);
        ForeColor = (Color) new ColorConverter().ConvertFromInvariantString(kszForeColorDef);
        BackColor = (Color) new ColorConverter().ConvertFromInvariantString(kszBackColorDef);
        DoubleBuffered = true;
        #endregion

        mbInitialized = true;
    }
    #endregion

    #region Public API

    #endregion

    #region Protected API
    protected virtual void OnCharAreaRectChanged(EventArgs _e) { }

    protected virtual void OnFirstVisibleRowIdxChanged(EventArgs _e) { }

    protected virtual void OnNumVisibleRowsChanged(EventArgs _e) { }
    #endregion

    #region ScrollBar
    private VScrollBar CreateVScrollBar()
    {
        VScrollBar2 sb = new VScrollBar2();
        sb.Minimum = 0;
        sb.SmallChange = 1;
        sb.Dock = DockStyle.Right;
        sb.ValueChanged += VScrollBar_ValueChanged;
        sb.Cursor = Cursors.Default;
        return sb;
    }

    private void VScrollBar_ValueChanged(object _sender, EventArgs _e)
    {
        UpdateFirstVisibleRowIdx(mVScrollBar.Value);
    }
    #endregion

    #region ContextMenuStrip
    private ContextMenuStrip CreateContextMenuStrip()
    {
        ContextMenuStrip cms = new ContextMenuStrip();

        ToolStripMenuItem copyMI = new ToolStripMenuItem("Copy");
        copyMI.Click += CopyMenuItem_Click;
        ToolStripMenuItem selectAllMI = new ToolStripMenuItem("Select All");
        selectAllMI.Click += SelectAllMenuItem_Click;

        cms.Items.Add(copyMI);
        cms.Items.Add(selectAllMI);

        return cms;
    }

    private void CopyMenuItem_Click(object _sender, EventArgs _e)
    {
        CopyToClipboard();
    }

    private void SelectAllMenuItem_Click(object _sender, EventArgs _e)
    {
        SelectAll();
    }
    #endregion

    #region StatusStrip
    private StatusStrip CreateStatusStrip()
    {
        StatusStrip ss = new StatusStrip();
        ss.BackColor = DefaultBackColor;
        ss.Cursor = Cursors.Default;
        ss.SizingGrip = false;

        for (int i = 0; i < 3; ++i)
        {
            ToolStripStatusLabel label = new ToolStripStatusLabel();
            label.Text = "placeholder";
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Margin = new Padding(0);
            label.AutoSize = false;
            ss.Items.Add(label);
        }

        ToolStripStatusLabel offsetLabel = (ToolStripStatusLabel)ss.Items[0];
        ToolStripStatusLabel blockLabel = (ToolStripStatusLabel)ss.Items[1];
        ToolStripStatusLabel sizeLabel = (ToolStripStatusLabel)ss.Items[2];

        offsetLabel.Width = 100;
        offsetLabel.BorderSides = ToolStripStatusLabelBorderSides.Right;

        blockLabel.Width = 175;
        blockLabel.BorderSides = ToolStripStatusLabelBorderSides.Right;

        sizeLabel.Width = 100;

        return ss;
    }

    private void UpdateStatusStripSelection()
    {
        ToolStripStatusLabel offsetLabel = (ToolStripStatusLabel)mStatusStrip.Items[0];
        ToolStripStatusLabel blockLabel = (ToolStripStatusLabel)mStatusStrip.Items[1];

        offsetLabel.Text = String.Format("Offset: {0:X}", miSelectionStartIdx);

        if (miSelectionLength != 0)
        {
            GetSelectionRange(out int iSelectionStartIdx, out int iSelectionEndIdx);
            blockLabel.Text = String.Format(
                "Block: {0:X}-{1:X} ({2:X})",
                iSelectionStartIdx, iSelectionEndIdx-1, Math.Abs(miSelectionLength)
            );
        }
        else
        {
            blockLabel.Text = "";
        }
    }

    private void UpdateStatusStripNumBytes()
    {
        ToolStripStatusLabel sizeLabel = (ToolStripStatusLabel)mStatusStrip.Items[2];
        sizeLabel.Text = String.Format("Size: {0:X}", miNumBytes);
    }
    #endregion

    #region Caret
    private void UpdateCaret()
    {
        if (!mbOwnsCaret)
        {
            return;
        }

        int iSelectionEndIdx = miSelectionStartIdx+miSelectionLength;

        int iFirstVisibleByteIdx = miFirstVisibleRowIdx*kiNumBytesPerRow;
        int iPastLastVisibleByteIdx = (miFirstVisibleRowIdx+miNumVisibleRows)*kiNumBytesPerRow;

        bool bShowCaret;
        if (mbSelectionEOL)
        {
            bShowCaret = iSelectionEndIdx > iFirstVisibleByteIdx &&
                         iSelectionEndIdx <= iPastLastVisibleByteIdx;
        }
        else
        {
            bShowCaret = iSelectionEndIdx >= iFirstVisibleByteIdx &&
                         iSelectionEndIdx < iPastLastVisibleByteIdx;
        }

        if (bShowCaret)
        {
            if (mbSelectionEOL || (miSelectionLength > 0 && iSelectionEndIdx%kiNumBytesPerRow != 0))
            {
                int iByteIdxOffset = (iSelectionEndIdx-1)-miFirstVisibleRowIdx*kiNumBytesPerRow;
                int iRow = iByteIdxOffset/kiNumBytesPerRow;
                int iCol = iByteIdxOffset-iRow*kiNumBytesPerRow;
                if (mbHexSelection)
                {
	                Win32.SetCaretPos(
		                (int)(mHexAreaRect.Location.X+(iCol*3+2)*mCharSize.Width),
		                mHexAreaRect.Location.Y+iRow*miRowHeight
	                );
                }
                else
                {
	                Win32.SetCaretPos(
		                (int)(mCharAreaRect.Location.X+(iCol+1)*mCharSize.Width),
		                mCharAreaRect.Location.Y+iRow*miRowHeight
	                );
                }
            }
            else
            {
                int iByteIdxOffset = iSelectionEndIdx-miFirstVisibleRowIdx*kiNumBytesPerRow;
                int iRow = iByteIdxOffset/kiNumBytesPerRow;
                int iCol = iByteIdxOffset-iRow*kiNumBytesPerRow;
                if (mbHexSelection)
                {
	                Win32.SetCaretPos(
		                (int)(mHexAreaRect.Location.X+iCol*3*mCharSize.Width),
		                mHexAreaRect.Location.Y+iRow*miRowHeight
	                );
                }
                else
                {
	                Win32.SetCaretPos(
		                (int)(mCharAreaRect.Location.X+iCol*mCharSize.Width),
		                mCharAreaRect.Location.Y+iRow*miRowHeight
	                );
                }
            }
        }
        else
        {
            HideCaret();
        }
    }

    private void HideCaret()
    {
        Win32.SetCaretPos(-10, -10);
    }
    #endregion

    #region Control Events
    protected override void OnResize(EventArgs _e)
    {
        base.OnResize(_e);

        // https://msdn.microsoft.com/en-us/library/system.windows.forms.control.onresize(v=vs.110).aspx
        // "The OnResize method can be called during construction, so if you
        //  override OnResize it can be called before the control constructor is called."
        if (!mbInitialized)
        {
            return;
        }

        UpdateSizing();
        UpdateNumVisibleRows();
    }

    protected override void OnGotFocus(EventArgs _e)
    {
        base.OnGotFocus(_e);

        mbOwnsCaret = true;
        Win32.CreateCaret(Handle, IntPtr.Zero, kiCaretWidth, (int)mCharSize.Height);
        Win32.ShowCaret(Handle);
        UpdateCaret();
    }

    protected override void OnLostFocus(EventArgs _e)
    {
        base.OnLostFocus(_e);

        if (mbOwnsCaret)
        {
            mbOwnsCaret = false;
            Win32.DestroyCaret();
        }
    }
    #endregion

    #region Mouse
    private Timer CreateMouseSelectionScrollTimer()
    {
        Timer timer = new Timer();
        timer.Tick += new EventHandler(OnMouseSelectionScroll);
        timer.Interval = 33;
        return timer;
    }

    protected override void OnMouseWheel(MouseEventArgs _e)
    {
        base.OnMouseWheel(_e);

        int iNumLinesToScroll = _e.Delta*SystemInformation.MouseWheelScrollLines / 120;
        OffsetFirstVisibleRowIdx(-iNumLinesToScroll);
    }

    protected override void OnMouseDown(MouseEventArgs _e)
    {
        base.OnMouseDown(_e);

        // Console.WriteLine("OnMouseDown"); // DEBUG

        Focus();

        switch (_e.Button)
        {
        case MouseButtons.Left:
            OnMouseDownLeftButton(_e);
            break;
        case MouseButtons.Right:
            SetMouseDragAction(MouseDragAction.None);
            OnMouseDownRightButton(_e);
            break;
        default:
            SetMouseDragAction(MouseDragAction.None);
            break;
        }
    }

    private void OnMouseDownLeftButton(MouseEventArgs _e)
    {
        Point loc = _e.Location;

        if (mHexAreaRect.Contains(loc))
        {
            SetMouseDragAction(MouseDragAction.Selection);
            UpdateSelection(
                true, HexCharAreaPointToByteIdx(loc, out bool bEndOfLine, true), 0, bEndOfLine
            );
        }
        else if (mCharAreaRect.Contains(loc))
        {
            SetMouseDragAction(MouseDragAction.Selection);
            UpdateSelection(
                false, HexCharAreaPointToByteIdx(loc, out bool bEndOfLine, false), 0, bEndOfLine
            );
        }
    }

    private void OnMouseDownRightButton(MouseEventArgs _e)
    {
        Point loc = _e.Location;

        if (mClipRect.Contains(loc))
        {
            Cursor = Cursors.Default;
            mContextMenuStrip.Show(this, loc);
        }
    }

    protected override void OnMouseUp(MouseEventArgs _e)
    {
        base.OnMouseUp(_e);

        // Console.WriteLine("OnMouseUp"); // DEBUG

        switch (_e.Button)
        {
        case MouseButtons.Left:
            SetMouseDragAction(MouseDragAction.None);
            break;
        }
    }

    protected override void OnMouseCaptureChanged(EventArgs _e)
    {
        base.OnMouseCaptureChanged(_e);

        // Console.WriteLine("OnMouseCaptureChanged"); // DEBUG

        SetMouseDragAction(MouseDragAction.None);
    }

    protected override void OnMouseMove(MouseEventArgs _e)
    {
        base.OnMouseMove(_e);

        // Console.WriteLine("OnMouseMove");

        Point loc = _e.Location;

        if (mMouseDragAction == MouseDragAction.Selection ||
            mHexAreaRect.Contains(loc) || mCharAreaRect.Contains(loc)
        ) {
            Cursor = Cursors.IBeam;
        }
        else
        {
            Cursor = Cursors.Default;
        }

        if (mMouseDragAction == MouseDragAction.Selection)
        {
            int iDistance = loc.Y-mHexAreaRect.Y;
            if (iDistance < 0)
            {
                miMouseSelectionLinesToScroll = iDistance/miMouseSelectionScrollDivider;
            }
            else if (iDistance > mHexAreaRect.Height)
            {
                miMouseSelectionLinesToScroll =
                    (iDistance-mHexAreaRect.Height)/miMouseSelectionScrollDivider;
            }

            bool bEndOfLine;
            int iSelectionEndIdx = HexCharAreaPointToByteIdx(loc, out bEndOfLine, mbHexSelection);
            UpdateSelection(iSelectionEndIdx-miSelectionStartIdx, bEndOfLine);
        }
    }

    private void OnMouseSelectionScroll(object _sender, EventArgs _e)
    {
        OffsetFirstVisibleRowIdx(miMouseSelectionLinesToScroll);

        int iSelectionEndIdx = HexCharAreaPointToByteIdx(
            PointToClient(MousePosition), out bool bEndOfLine, mbHexSelection
        );
        UpdateSelection(iSelectionEndIdx-miSelectionStartIdx, bEndOfLine);
    }

    private void SetMouseDragAction(MouseDragAction _mouseDragAction)
    {
        if (mMouseDragAction == MouseDragAction.Selection)
        {
            mMouseSelectionScrollTimer.Stop();
        }

        if (_mouseDragAction == MouseDragAction.Selection)
        {
            mMouseSelectionScrollTimer.Start();
            miMouseSelectionLinesToScroll = 0;
        }

        mMouseDragAction = _mouseDragAction;
    }
    #endregion

    #region Keyboard
    protected override bool ProcessCmdKey(ref Message _msg, Keys _keyData)
    {
        switch (_keyData)
        {
        case Keys.Control | Keys.C:
            CopyToClipboard();
            return true;
        case Keys.Control | Keys.A:
            SelectAll();
            return true;
        }

        return base.ProcessCmdKey(ref _msg, _keyData);
    }

    protected override bool IsInputKey(Keys _keyData)
    {
        switch (_keyData)
        {
        case Keys.Up:
        case Keys.Down:
        case Keys.Left:
        case Keys.Right:
        case Keys.Up | Keys.Shift:
        case Keys.Down | Keys.Shift:
        case Keys.Left | Keys.Shift:
        case Keys.Right | Keys.Shift:
            return true;
        }
        return base.IsInputKey(_keyData);
    }

    protected override void OnKeyDown(KeyEventArgs _e)
    {
        base.OnKeyDown(_e);

        switch (_e.KeyCode)
        {
        case Keys.PageDown:
            OffsetFirstVisibleRowIdx(miNumVisibleRows); // TODO IMPROVE
            break;
        case Keys.PageUp:
            OffsetFirstVisibleRowIdx(-miNumVisibleRows); // TODO IMPROVE
            break;
        case Keys.Down:
            switch (ModifierKeys)
            {
            case Keys.None:
                ClearAndOffsetSelection(kiNumBytesPerRow);
                EnsureVisible();
                break;
            case Keys.Shift:
                OffsetSelection(kiNumBytesPerRow);
                EnsureVisible();
                break;
            }
            break;
        case Keys.Up:
            switch (ModifierKeys)
            {
            case Keys.None:
                ClearAndOffsetSelection(-kiNumBytesPerRow);
                EnsureVisible();
                break;
            case Keys.Shift:
                OffsetSelection(-kiNumBytesPerRow);
                EnsureVisible();
                break;
            }
            break;
        case Keys.Right:
            switch (ModifierKeys)
            {
            case Keys.None:
                ClearAndOffsetSelection(1);
                EnsureVisible();
                break;
            case Keys.Shift:
                OffsetSelection(1);
                EnsureVisible();
                break;
            }
            break;
        case Keys.Left:
            switch (ModifierKeys)
            {
            case Keys.None:
                ClearAndOffsetSelection(-1);
                EnsureVisible();
                break;
            case Keys.Shift:
                OffsetSelection(-1);
                EnsureVisible();
                break;
            }
            break;
        }
    }
    #endregion

    #region Refresh
    private Timer CreateDataRefreshTimer()
    {
        Timer timer = new Timer();
        timer.Tick += OnDataRefresh;
        timer.Interval = kiDataRefreshRateDef;
        timer.Start();
        return timer;
    }

    private void OnDataRefresh(object _sender, EventArgs _e)
    {
        if (ByteSource == null)
        {
            return;
        }

        int iNewNumBytes = ByteSource.Count;

        if (miNumBytes == iNewNumBytes)
        {
            return;
        }

        UpdateNumBytes(iNewNumBytes);
        UpdateNumRows();
        UpdateNumVisibleRows();

        if (AutoScroll)
        {
            UpdateFirstVisibleRowIdx(miNumRows-miNumVisibleRows);
        }

        int iPastLastVisibleByteIdx = (miFirstVisibleRowIdx+miNumVisibleRows)*kiNumBytesPerRow;
        if (miNumBytes <= iPastLastVisibleByteIdx)
        {
            Invalidate();
        }
    }
    #endregion

    #region Painting
    protected override void OnPaint(PaintEventArgs _e)
    {
        base.OnPaint(_e);

        Stopwatch sw = Stopwatch.StartNew();

        Graphics gfx = _e.Graphics;

        // DEBUG
        // gfx.DrawRectangle(mPen, mRowHeadersRect);
        // gfx.DrawRectangle(mPen, mColHeadersRect);
        // gfx.DrawRectangle(mPen, mHexAreaRect);
        // gfx.DrawRectangle(mPen, mCharAreaRect);
        // gfx.DrawRectangle(mPen, mClipRect);

        DrawColHeaders(gfx);
        DrawRowHeaders(gfx);
        DrawHexAndCharArea(gfx);

        // Console.WriteLine(sw.ElapsedMilliseconds);
    }

    private void DrawColHeaders(Graphics _gfx)
    {
        Color oldBrushColor = mBrush.Color;

        const string szColHeaders = "00 01 02 03 04 05 06 07 08 09 0A 0B 0C 0D 0E 0F";
        mBrush.Color = HeadersForeColor;
        _gfx.DrawString(
            szColHeaders, Font, mBrush, mColHeadersRect.Location,
            StringFormat.GenericTypographic
        );

        mBrush.Color = oldBrushColor;
    }

    private void DrawRowHeaders(Graphics _gfx)
    {
        Color oldBrushColor = mBrush.Color;

        mBrush.Color = HeadersForeColor;

        char[] pHexStr = new char[RowHeadersNumDigits];
        int iDrawStringY = mHexAreaRect.Location.Y;

        for (int i = 0, j = miFirstVisibleRowIdx*kiNumBytesPerRow;
             i < miNumVisibleRows; ++i, j+=kiNumBytesPerRow
        ) {
            BinaryUtils.ULongToHexString((ulong)j, RowHeadersNumDigits, pHexStr, 0);
            _gfx.DrawString(
                new string(pHexStr, 0, RowHeadersNumDigits), Font, mBrush,
                mRowHeadersRect.Location.X, iDrawStringY, StringFormat.GenericTypographic
            );
            iDrawStringY += miRowHeight;
        }

        mBrush.Color = oldBrushColor;
    }

    private char[][] mpHexAreaString = null;
    private char[][] mpCharAreaString = null;
    private void DrawHexAndCharArea(Graphics _gfx)
    {
        #region Init
        if (mpHexAreaString == null)
        {
            mpHexAreaString = new char[kiNumVisibleRowsMax][];
            mpCharAreaString = new char[kiNumVisibleRowsMax][];
            for (int i = 0; i < kiNumVisibleRowsMax; ++i)
            {
                mpHexAreaString[i] = new char[3*kiNumBytesPerRow];
                mpCharAreaString[i] = new char[kiNumBytesPerRow];
            }
        }
        #endregion

        if (miNumVisibleRows == 0)
        {
            return;
        }

        Color oldBrushColor = mBrush.Color;

        int iFirstVisibleByteIdx = miFirstVisibleRowIdx*kiNumBytesPerRow;
        int iPastLastVisibleByteIdx =
            Math.Min((miFirstVisibleRowIdx+miNumVisibleRows)*kiNumBytesPerRow, miNumBytes);

        #region Build hexadecimal and ASCII strings
        int iByteIdx = iFirstVisibleByteIdx;

        for (int i = 0; i < miNumVisibleRows-1; ++i)
        {
            BinaryUtils.ArrayToHexString(
                ByteSource, iByteIdx, iByteIdx+kiNumBytesPerRow,
                mpHexAreaString[i], 0, 2, ' '
            );
            BinaryUtils.ArrayToASCII(
                ByteSource, iByteIdx, iByteIdx+kiNumBytesPerRow,
                mpCharAreaString[i], 0
            );
            iByteIdx += kiNumBytesPerRow;
        }

        BinaryUtils.ArrayToHexString(
            ByteSource, iByteIdx, iPastLastVisibleByteIdx,
            mpHexAreaString[miNumVisibleRows-1], 0, 2, ' '
        );
        BinaryUtils.ArrayToASCII(
            ByteSource, iByteIdx, iPastLastVisibleByteIdx,
            mpCharAreaString[miNumVisibleRows-1], 0
        );
        #endregion

        int iSelectionStartIdx;
        int iSelectionEndIdx;
        int iSelectionStartRowIdx;
        int iSelectionEndRowIdx;

        #region Calculate selection
        GetSelectionRange(out iSelectionStartIdx, out iSelectionEndIdx);

        if (iSelectionStartIdx >= iPastLastVisibleByteIdx ||
            iSelectionEndIdx <= iFirstVisibleByteIdx
        ) {
            iSelectionStartIdx = iFirstVisibleByteIdx;
            iSelectionEndIdx = iFirstVisibleByteIdx;
        }
        else
        {
            if (iSelectionStartIdx < iFirstVisibleByteIdx)
            {
                iSelectionStartIdx = iFirstVisibleByteIdx;
            }
            if (iSelectionEndIdx > iPastLastVisibleByteIdx)
            {
                iSelectionEndIdx = iPastLastVisibleByteIdx;
            }
        }

        iSelectionStartRowIdx = iSelectionStartIdx/kiNumBytesPerRow;
        iSelectionEndRowIdx = iSelectionEndIdx/kiNumBytesPerRow;
        #endregion

        #region Draw strings
        int iHexDrawStringX = mHexAreaRect.Location.X;
        int iCharDrawStringX = mCharAreaRect.Location.X;
        int iDrawStringY = 0;
        int iHexAreaStringIdx = 0;
        int iCharAreaStringIdx = 0;

        #region Non-highlighted string portion #1
        mBrush.Color = ForeColor;
        iDrawStringY = mHexAreaRect.Location.Y;

        for (int i = miFirstVisibleRowIdx; i < iSelectionStartRowIdx; ++i)
        {
            _gfx.DrawString(
                new string(mpHexAreaString[i-miFirstVisibleRowIdx], 0, 3*kiNumBytesPerRow),
                Font, mBrush, iHexDrawStringX, iDrawStringY, StringFormat.GenericTypographic
            );
            _gfx.DrawString(
                new string(mpCharAreaString[i-miFirstVisibleRowIdx], 0, kiNumBytesPerRow),
                Font, mBrush, iCharDrawStringX, iDrawStringY, StringFormat.GenericTypographic
            );
            iDrawStringY += miRowHeight;
        }

        _gfx.DrawString(
            new string(
                mpHexAreaString[iSelectionStartRowIdx-miFirstVisibleRowIdx],
                0, 3*(iSelectionStartIdx-iSelectionStartRowIdx*kiNumBytesPerRow)
            ), Font, mBrush, iHexDrawStringX, iDrawStringY, StringFormat.GenericTypographic
        );
        _gfx.DrawString(
            new string(
                mpCharAreaString[iSelectionStartRowIdx-miFirstVisibleRowIdx],
                0, iSelectionStartIdx-iSelectionStartRowIdx*kiNumBytesPerRow
            ), Font, mBrush, iCharDrawStringX, iDrawStringY, StringFormat.GenericTypographic
        );
        #endregion

        #region Highlighted string portion
        iHexAreaStringIdx = 0;
        iCharAreaStringIdx = 0;
        for (int i = iSelectionStartRowIdx*kiNumBytesPerRow; i < iSelectionStartIdx; ++i)
        {
            int iSub = iSelectionStartRowIdx-miFirstVisibleRowIdx;
            mpHexAreaString[iSub][iHexAreaStringIdx++] = ' ';
            mpHexAreaString[iSub][iHexAreaStringIdx++] = ' ';
            iHexAreaStringIdx++;
            mpCharAreaString[iSub][iCharAreaStringIdx++] = ' ';
        }

        iDrawStringY =
            mHexAreaRect.Location.Y+(iSelectionStartRowIdx-miFirstVisibleRowIdx)*miRowHeight;
        mBrush.Color = mbHexSelection ? PrimarySelectionForeColor : SecondarySelectionForeColor;
        for (int i = iSelectionStartRowIdx; i < iSelectionEndRowIdx; ++i)
        {
            _gfx.DrawString(
                new string(mpHexAreaString[i-miFirstVisibleRowIdx], 0, 3*kiNumBytesPerRow),
                Font, mBrush, iHexDrawStringX, iDrawStringY, StringFormat.GenericTypographic
            );
            iDrawStringY += miRowHeight;
        }
        _gfx.DrawString(
            new string(
                mpHexAreaString[iSelectionEndRowIdx-miFirstVisibleRowIdx],
                0, 3*(iSelectionEndIdx-iSelectionEndRowIdx*kiNumBytesPerRow)
            ), Font, mBrush, iHexDrawStringX, iDrawStringY, StringFormat.GenericTypographic
        );

        iDrawStringY =
            mHexAreaRect.Location.Y+(iSelectionStartRowIdx-miFirstVisibleRowIdx)*miRowHeight;
        mBrush.Color = !mbHexSelection ? PrimarySelectionForeColor : SecondarySelectionForeColor;
        for (int i = iSelectionStartRowIdx; i < iSelectionEndRowIdx; ++i)
        {
            _gfx.DrawString(
                new string(mpCharAreaString[i-miFirstVisibleRowIdx], 0, kiNumBytesPerRow),
                Font, mBrush, iCharDrawStringX, iDrawStringY, StringFormat.GenericTypographic
            );
            iDrawStringY += miRowHeight;
        }
        _gfx.DrawString(
            new string(
                mpCharAreaString[iSelectionEndRowIdx-miFirstVisibleRowIdx],
                0, iSelectionEndIdx-iSelectionEndRowIdx*kiNumBytesPerRow
            ), Font, mBrush, iCharDrawStringX, iDrawStringY, StringFormat.GenericTypographic
        );
        #endregion

        #region Non-highlighted string portion #2
        iHexAreaStringIdx = 0;
        iCharAreaStringIdx = 0;
        for (int i = iSelectionEndRowIdx*kiNumBytesPerRow; i < iSelectionEndIdx; ++i)
        {
            int iSub = iSelectionEndRowIdx-miFirstVisibleRowIdx;
	        mpHexAreaString[iSub][iHexAreaStringIdx++] = ' ';
	        mpHexAreaString[iSub][iHexAreaStringIdx++] = ' ';
	        iHexAreaStringIdx++;
	        mpCharAreaString[iSub][iCharAreaStringIdx++] = ' ';
        }

        mBrush.Color = ForeColor;
        iDrawStringY =
            mHexAreaRect.Location.Y+(iSelectionEndRowIdx-miFirstVisibleRowIdx)*miRowHeight;

        // int iLastVisibleRowIdx = miFirstVisibleRowIdx+miNumVisibleRows-1;
        int iLastVisibleRowIdx = iPastLastVisibleByteIdx/kiNumBytesPerRow;

        for (int i = iSelectionEndRowIdx; i < iLastVisibleRowIdx; ++i)
        {
            _gfx.DrawString(
                new string(mpHexAreaString[i-miFirstVisibleRowIdx], 0, 3*kiNumBytesPerRow),
                Font, mBrush, iHexDrawStringX, iDrawStringY, StringFormat.GenericTypographic
            );
            _gfx.DrawString(
                new string(mpCharAreaString[i-miFirstVisibleRowIdx], 0, kiNumBytesPerRow),
                Font, mBrush, iCharDrawStringX, iDrawStringY, StringFormat.GenericTypographic
            );
            iDrawStringY += miRowHeight;
        }

        _gfx.DrawString(
            new string(
                mpHexAreaString[iLastVisibleRowIdx-miFirstVisibleRowIdx],
                0, 3*(iPastLastVisibleByteIdx-iLastVisibleRowIdx*kiNumBytesPerRow)
            ), Font, mBrush, iHexDrawStringX, iDrawStringY, StringFormat.GenericTypographic
        );
        _gfx.DrawString(
            new string(
                mpCharAreaString[iLastVisibleRowIdx-miFirstVisibleRowIdx],
                0, iPastLastVisibleByteIdx-iLastVisibleRowIdx*kiNumBytesPerRow
            ), Font, mBrush, iCharDrawStringX, iDrawStringY, StringFormat.GenericTypographic
        );
        #endregion
        #endregion

        mBrush.Color = oldBrushColor;
    }
    #endregion

    #region Visibility
    private void UpdatePositioningAndSizing()
    {
        mCharSize = mGfx.MeasureString("I", Font, int.MaxValue, StringFormat.GenericTypographic);

        miRowHeight = (int)mCharSize.Height+LineSpacing;

        mClipRect.Width = Math.Max(ClientSize.Width-mVScrollBar.Width, 0);
        mClipRect.Height = Math.Max(ClientSize.Height-mStatusStrip.Height, 0);

        mColHeadersRect.Width = (int)(3*mCharSize.Width*kiNumBytesPerRow-mCharSize.Width);
        mColHeadersRect.Height = (int)mCharSize.Height;

        mRowHeadersRect.Width = (int)(RowHeadersNumDigits*mCharSize.Width);
        mRowHeadersRect.Height =
            Math.Max(mClipRect.Height-mColHeadersRect.Height-ColHeadersBottomMargin, 0);

        mColHeadersRect.X = mRowHeadersRect.Width+RowHeadersRightMargin;
        mRowHeadersRect.Y = mColHeadersRect.Height+ColHeadersBottomMargin;

        mHexAreaRect.X = mColHeadersRect.X;
        mHexAreaRect.Y = mRowHeadersRect.Y;
        mHexAreaRect.Width = (int)(mColHeadersRect.Width+mCharSize.Width);
        mHexAreaRect.Height = mRowHeadersRect.Height;

        mCharAreaRect.X = mHexAreaRect.X+mHexAreaRect.Width+HexAreaRightMargin;
        mCharAreaRect.Y = mHexAreaRect.Y;
        mCharAreaRect.Width = (int)(mCharSize.Width*kiNumBytesPerRow+mCharSize.Width);
        mCharAreaRect.Height = mHexAreaRect.Height;
        OnCharAreaRectChanged(EventArgs.Empty);

        if (Focused)
        {
            Win32.DestroyCaret();
            Win32.CreateCaret(Handle, IntPtr.Zero, kiCaretWidth, (int)mCharSize.Height);
            UpdateCaret();
        }

        Invalidate();
    }

    private void UpdateSizing()
    {
        mClipRect.Width = Math.Max(ClientSize.Width-mVScrollBar.Width, 0);
        mClipRect.Height = Math.Max(ClientSize.Height-mStatusStrip.Height, 0);

        mRowHeadersRect.Height =
            Math.Max(mClipRect.Height-mColHeadersRect.Height-ColHeadersBottomMargin, 0);

        mHexAreaRect.Height = mRowHeadersRect.Height;

        mCharAreaRect.Height = mRowHeadersRect.Height;
        OnCharAreaRectChanged(EventArgs.Empty);

        Invalidate();
    }

    private void UpdateFirstVisibleRowIdx(int _iIdx)
    {
        if (_iIdx == miFirstVisibleRowIdx)
        {
            return;
        }

        _iIdx = Math.Min(_iIdx, mVScrollBar.Maximum /* = Math.Max(miNumRows-1, 0) */);

        miFirstVisibleRowIdx = _iIdx;
        OnFirstVisibleRowIdxChanged(EventArgs.Empty);

        mVScrollBar.Value = _iIdx;

        UpdateCaret();
        Invalidate();
    }

    private void OffsetFirstVisibleRowIdx(int _iOffset)
    {
        int iFirstVisibleRowIdxTmp = miFirstVisibleRowIdx+_iOffset;
        if (iFirstVisibleRowIdxTmp < 0)
        {
            UpdateFirstVisibleRowIdx(0);
        }
        else if (iFirstVisibleRowIdxTmp+miNumVisibleRows > miNumRows)
        {
            UpdateFirstVisibleRowIdx(miNumRows-miNumVisibleRows);
        }
        else
        {
            UpdateFirstVisibleRowIdx(iFirstVisibleRowIdxTmp);
        }
    }

    private void UpdateNumVisibleRows()
    {
        int iNumVisibleRowsTmp = Math.Min(mHexAreaRect.Height/miRowHeight, miNumRows);

        if (iNumVisibleRowsTmp == miNumVisibleRows)
        {
            return;
        }

        miNumVisibleRows = iNumVisibleRowsTmp;
        OnNumVisibleRowsChanged(EventArgs.Empty);

        mVScrollBar.LargeChange = Math.Max(miNumVisibleRows, 1);

        if (miFirstVisibleRowIdx+miNumVisibleRows > miNumRows)
        {
            UpdateFirstVisibleRowIdx(miNumRows-miNumVisibleRows);
        }

        UpdateCaret();
        Invalidate();
    }

    private void UpdateNumRows()
    {
        miNumRows = (miNumBytes+kiNumBytesPerRow-1)/kiNumBytesPerRow; // Ceiling
        mVScrollBar.Maximum = Math.Max(miNumRows-1, 0);
    }

    private void UpdateNumBytes(int _iNumBytes)
    {
        miNumBytes = _iNumBytes;
        UpdateStatusStripNumBytes();
    }

    private void EnsureVisible()
    {
        int iRowIdx = (miSelectionStartIdx+miSelectionLength)/kiNumBytesPerRow;
        if (mbSelectionEOL && iRowIdx > 0)
        {
            --iRowIdx;
        }

        if (iRowIdx < miFirstVisibleRowIdx)
        {
            OffsetFirstVisibleRowIdx(iRowIdx-miFirstVisibleRowIdx);
        }
        else if (iRowIdx >= miFirstVisibleRowIdx+miNumVisibleRows)
        {
            OffsetFirstVisibleRowIdx(iRowIdx-miNumVisibleRows+1-miFirstVisibleRowIdx);
        }
    }
    #endregion

    #region Selection
    private void UpdateSelection(bool _bHex, int _iStartIdx, int _iLength, bool _bEOL)
    {
        if (_bHex == mbHexSelection && _iStartIdx == miSelectionStartIdx &&
            _iLength == miSelectionLength
        ) {
            return;
        }

        mbHexSelection = _bHex;
        miSelectionStartIdx = _iStartIdx;
        mbSelectionEOL = _bEOL;

        if (miSelectionLength == 0 && _iLength == 0)
        {
            UpdateCaret();
        }
        else
        {
            miSelectionLength = _iLength;
            UpdateCaret();
            Invalidate();
        }

        RaiseSelectionChanged();

        UpdateStatusStripSelection();
    }

    private void UpdateSelection(int _iLength, bool _bEOL)
    {
        if (miSelectionLength == _iLength)
        {
            if (mbSelectionEOL != _bEOL)
            {
                mbSelectionEOL = _bEOL;
                UpdateCaret();
            }
        }
        else
        {
            miSelectionLength = _iLength;
            mbSelectionEOL = _bEOL;
            RaiseSelectionChanged();
            UpdateCaret();
            UpdateStatusStripSelection();
            Invalidate();
        }
    }

    private void ClearAndOffsetSelection(int _iOffset)
    {
        int iSelectionEndIdx = miSelectionStartIdx+miSelectionLength+_iOffset;
        if (iSelectionEndIdx < 0)
        {
            iSelectionEndIdx = 0;
        }
        else if (iSelectionEndIdx > miNumBytes)
        {
            iSelectionEndIdx = miNumBytes;
        }
        UpdateSelection(mbHexSelection, iSelectionEndIdx, 0, iSelectionEndIdx == miNumBytes);
    }

    private void OffsetSelection(int _iOffset)
    {
        int iNewSelectionLength = miSelectionLength+_iOffset;
        int iSelectionEndIdx = miSelectionStartIdx+iNewSelectionLength;
        if (iSelectionEndIdx < 0)
        {
            iNewSelectionLength -= iSelectionEndIdx;
        }
        else if (iSelectionEndIdx > miNumBytes)
        {
            iNewSelectionLength -= iSelectionEndIdx-miNumBytes;
        }
        UpdateSelection(iNewSelectionLength, iSelectionEndIdx >= miNumBytes);
    }

    private void SelectAll()
    {
        UpdateSelection(mbHexSelection, 0, miNumBytes, true);
    }

    private void GetSelectionRange(out int _iStartIdx, out int _iEndIdx)
    {
        if (miSelectionLength < 0)
        {
            _iStartIdx = miSelectionStartIdx+miSelectionLength;
            _iEndIdx = miSelectionStartIdx;
        }
        else
        {
            _iStartIdx = miSelectionStartIdx;
            _iEndIdx = miSelectionStartIdx+miSelectionLength;
        }
    }
    #endregion

    #region Other Actions
    private void CopyToClipboard()
    {
        if (miSelectionLength == 0)
        {
            return;
        }

        GetSelectionRange(out int iSelectionStartIdx, out int iSelectionEndIdx);

        char[] pStr = null;

        if (mbHexSelection)
        {
            pStr = BinaryUtils.ArrayToHexString(
                ByteSource, iSelectionStartIdx, iSelectionEndIdx, 2, ' '
            );
        }
        else
        {
            int iSelectionLength = iSelectionEndIdx-iSelectionStartIdx;
            pStr = new char[iSelectionLength];
            for (int i = 0, j = iSelectionStartIdx; i < iSelectionLength; ++i, ++j)
            {
                pStr[i] = BinaryUtils.ByteToASCII(Convert.ToByte(ByteSource[j]));
            }
        }

        try
        {
            Clipboard.SetText(new string(pStr));
        }
        catch (ExternalException)
        {
            // TODO: Show error message box
        }
    }
    #endregion

    #region Pixel to Data
    private int HexCharAreaPointToByteIdx(Point _pt, out bool _bEndOfLine, bool _bIsHex)
    {
        if (_bIsHex)
        {
            return HexAreaPointToByteIdx(_pt-(Size)mHexAreaRect.Location, out _bEndOfLine);
        }
        else
        {
            return CharAreaPointToByteIdx(_pt-(Size)mCharAreaRect.Location, out _bEndOfLine);
        }
    }

    private int HexAreaPointToByteIdx(Point _pt, out bool _bEndOfLine)
    {
        int iRow = _pt.Y/miRowHeight;
        if (iRow < 0)
        {
            iRow = 0;
        }
        else if (iRow >= miNumVisibleRows)
        {
            iRow = Math.Max(miNumVisibleRows-1, 0);
        }

        int iCol = (int)(_pt.X/(3*mCharSize.Width));
        if (iCol < 0)
        {
            iCol = 0;
        }
        else if (iCol >= kiNumBytesPerRow)
        {
            iCol = kiNumBytesPerRow;
        }
        else if (_pt.X-iCol*3*mCharSize.Width >= 2*mCharSize.Width)
        {
            ++iCol;
        }

	    int iByteIdx = (miFirstVisibleRowIdx+iRow)*kiNumBytesPerRow+iCol;
	    if (iByteIdx >= miNumBytes)
	    {
            _bEndOfLine = true;
		    iByteIdx = miNumBytes;
	    }
        else if (iCol == kiNumBytesPerRow)
        {
            _bEndOfLine = true;
        }
        else
        {
            _bEndOfLine = false;
        }

        return iByteIdx;
    }

    private int CharAreaPointToByteIdx(Point _pt, out bool _bEndOfLine)
    {
        int iRow = _pt.Y/miRowHeight;
        if (iRow < 0)
        {
            iRow = 0;
        }
        else if (iRow >= miNumVisibleRows)
        {
            iRow = Math.Max(miNumVisibleRows-1, 0);
        }

        int iCol = (int)(_pt.X/mCharSize.Width);
        if (iCol < 0)
        {
            iCol = 0;
        }
        else if (iCol >= kiNumBytesPerRow)
        {
            iCol = kiNumBytesPerRow;
        }

        int iByteIdx = (miFirstVisibleRowIdx+iRow)*kiNumBytesPerRow+iCol;
        if (iByteIdx >= miNumBytes)
        {
            _bEndOfLine = true;
            iByteIdx = miNumBytes;
        }
        else if (iCol == kiNumBytesPerRow)
        {
            _bEndOfLine = true;
        }
        else
        {
            _bEndOfLine = false;
        }

        return iByteIdx;
    }
    #endregion

    #region Misc
    protected override void Dispose(bool _bDisposing)
    {
        if (mbDisposed)
        {
            return;
        }

        if (_bDisposing)
        {
            mGfx.Dispose();
            mPen.Dispose();
            mBrush.Dispose();
            mVScrollBar.Dispose();
            mStatusStrip.Dispose();
            mMouseSelectionScrollTimer.Dispose();
            mDataRefreshTimer.Dispose();
        }

        if (mbOwnsCaret)
        {
            mbOwnsCaret = false;
            Win32.DestroyCaret();
        }

        mbDisposed = true;

        base.Dispose(_bDisposing);
    }
    #endregion
}

}
