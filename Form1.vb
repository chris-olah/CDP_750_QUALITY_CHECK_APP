Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports System.Diagnostics.Metrics
Imports System.DirectoryServices.ActiveDirectory
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Globalization
Imports System.IO
Imports System.IO.Ports
Imports System.Linq
Imports System.Reflection.Emit
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Runtime.Serialization
Imports System.Security.Policy
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports System.Windows.Forms.ComponentModel.Com2Interop
Imports System.Windows.Forms.Design
Imports System.Windows.Forms.VisualStyles
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Button

Public Class Form1
    Public Declare Function timeGetTime Lib "winmm.dll" () As Long
    Dim gComFlag As Integer
    Friend WithEvents SerialPort As New SerialPort
    Friend WithEvents serial As IO.Ports.SerialPort
    Friend WithEvents ComCB As System.Windows.Forms.ComboBox
    Friend WithEvents BAUDCB As System.Windows.Forms.ComboBox
    Friend WithEvents ShowImgCB As System.Windows.Forms.ComboBox
    Friend WithEvents RefreshDropDown As System.Windows.Forms.ComboBox
    Public MBMP As Bitmap
    Public MBMPo As Bitmap
    Public MBMPB As Bitmap
    Public CurZoom As Byte
    Friend WithEvents OFD As OpenFileDialog
    Friend WithEvents PortBox As System.Windows.Forms.ComboBox


    Public colortest = "set win A0 to 0 0 287 63" + vbCrLf +
        "use font TH13" + vbCrLf +
        "pace 20" + vbCrLf +
        "ForeColor 000000" + vbCrLf +
        "bAcKColor FF0000" + vbCrLf +
        "stream string RED" + vbCrLf +
        "ForeColor 000000" + vbCrLf +
        "bAcKColor 00FF00" + vbCrLf +
        "stream string GREEN" + vbCrLf +
        "ForeColor 000000" + vbCrLf +
        "bAcKColor 0000FF" + vbCrLf +
        "stream string BLUE" + vbCrLf +
        "ForeColor 000000" + vbCrLf +
        "bAcKColor FFFFFF" + vbCrLf +
        "stream string WHITE" + vbCrLf +
        "repeat"

    Public redColorTest = "set win A0 to 0 0 287 63" + vbCrLf +
        "use font TH13" + vbCrLf +
        "pace 20" + vbCrLf +
        "ForeColor 000000" + vbCrLf +
        "bAcKColor FF0000" + vbCrLf +
        "stream string RED" + vbCrLf +
        "repeat"

    Public blueColorTest = "set win A0 to 0 0 287 63" + vbCrLf +
        "use font TH13" + vbCrLf +
        "pace 20" + vbCrLf +
        "ForeColor 000000" + vbCrLf +
        "bAcKColor 0000FF" + vbCrLf +
        "stream string BLUE" + vbCrLf +
        "repeat"

    Public greenColorTest = "set win A0 to 0 0 287 63" + vbCrLf +
        "use font TH13" + vbCrLf +
        "pace 20" + vbCrLf +
        "ForeColor 000000" + vbCrLf +
        "bAcKColor 00FF00" + vbCrLf +
        "stream string GREEN" + vbCrLf +
        "repeat"

    Public whiteColorTest = "set win A0 to 0 0 287 63" + vbCrLf +
        "use font TH13" + vbCrLf +
        "pace 20" + vbCrLf +
        "ForeColor 000000" + vbCrLf +
        "bAcKColor FFFFFF" + vbCrLf +
        "stream string WHITE" + vbCrLf +
        "repeat"

    Private Sub OpenComPort(ByVal comPortName As String)
        Try
            SerialPort = New SerialPort(comPortName)

            SerialPort.BaudRate = 460800
            SerialPort.Parity = Parity.None
            SerialPort.DataBits = 8
            SerialPort.StopBits = StopBits.One
            If SerialPort.IsOpen Then

            Else
                SerialPort.Open()
            End If
            'MessageBox.Show("COM Port " & comPortName & " opened successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error opening COM Port: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ShowEverything()
        For Each ctrl As Control In Me.Controls
            ctrl.Visible = True
        Next
    End Sub

    Public Sub ShowPortPage()
        Label39.Visible = True
        Label20.Visible = True
        Label46.Visible = True
        ComboBox1.Visible = True
        Button41.Visible = True
        PictureBox3.Visible = True
        Button32.Visible = True
        Label56.Visible = True
    End Sub

    Public Sub HidePortPage()
        Label39.Visible = False
        Label20.Visible = False
        Label46.Visible = False
        CheckBox1.Visible = False
        PictureBox3.Visible = False
        Button32.Visible = False
        Button41.Visible = False
        ComboBox1.Visible = False
        Label56.Visible = False
    End Sub

    Public Sub HideAllPagesExceptFirst()
        HideAddressTest()
        HideAllColorTest()
        HideLightSensorTest()
        HideAllPictureTest()
        HideRevisionTest()
        HideAllDiagnosticsTest()

    End Sub

    ' sub routine to hide all controls within app EXCEPT test status 
    Private Sub HideAllControls()
        For Each ctrl As Control In Me.Controls
            ctrl.Visible = False
        Next
        ShowTestStatus()
    End Sub

    Public Sub ShowTestStatus()
        Label51.Visible = True
        Label32.Visible = True
        CheckBox9.Visible = True
        Label33.Visible = True
        Label36.Visible = True
        Label47.Visible = True
        Label49.Visible = True
        Label55.Visible = True
        CheckBox12.Visible = True
        CheckBox13.Visible = True
        CheckBox14.Visible = True
        CheckBox18.Visible = True
        CheckBox15.Visible = True
    End Sub

    Public Sub ShowAddressTest()
        Label21.Visible = True
        CheckBox2.Visible = True
        PictureBox1.Visible = True
        Label39.Hide()
        Label20.Hide()
        CheckBox1.Hide()
        Button33.Visible = True
        Label2.Visible = True
        Label13.Visible = True
        Label23.Visible = True
        Label37.Visible = True
        Button42.Visible = True
    End Sub

    Public Sub HideAddressTest()
        Label21.Hide()
        CheckBox2.Hide()
        CheckBox3.Hide()
        CheckBox4.Hide()
        PictureBox1.Hide()
        PictureBox2.Hide()
        Button60.Hide()
        Button33.Hide()
        Label2.Hide()
        Label13.Hide()
        Label23.Hide()
        Label37.Hide()
        Button42.Hide()
    End Sub

    Public Sub ShowColorTest()
        Label10.Visible = True
        Button20.Visible = True
        Button34.Visible = True
        Button20.Visible = True
        Button30.Visible = True
        Button25.Visible = True
        Button31.Visible = True
        Button43.Visible = True
        Label12.Visible = True
        CheckBox5.Visible = True
        CheckBox6.Visible = True
    End Sub

    Public Sub HideAllColorTest()
        Label10.Hide()
        Button4.Hide()
        CheckBox5.Hide()
        CheckBox6.Hide()
        CheckBox8.Hide()
        Label12.Hide()
        Label14.Hide()
        Label15.Hide()
        Button20.Hide()
        Button30.Hide()
        Button25.Hide()
        Button31.Hide()
        Button4.Hide()
        Button34.Hide()
        Button43.Hide()
    End Sub


    Public Sub ShowLightSensorTest()
        Label16.Visible = True
        Button7.Visible = True
        TextBox4.Visible = True
        Button35.Visible = True
        Button38.Visible = True
        TextBox4.Visible = True
        TextBox16.Visible = True
        Label45.Visible = True
        Label48.Visible = True
        CheckBox11.Visible = True
        Label38.Visible = True
        CheckBox7.Visible = True
        Button44.Visible = True
    End Sub

    Public Sub HideLightSensorTest()
        Label16.Hide()
        Button7.Hide()
        Button38.Hide()
        TextBox4.Hide()
        TextBox16.Hide()
        Label45.Hide()
        Label48.Hide()
        CheckBox7.Hide()
        Button35.Hide()
        CheckBox11.Hide()
        Label38.Hide()
        Label41.Hide()
        Label40.Hide()
        Label42.Hide()
        Label43.Hide()
        Button44.Hide()
    End Sub

    Public Sub ShowLightSensorTestNotWorkingText()

    End Sub

    Public Sub ShowPictureTest()
        Label24.Visible = True
        Button19.Visible = True
        Button36.Visible = True
        Button45.Visible = True
        CheckBox10.Visible = True
        Label57.Visible = True
    End Sub

    Public Sub HideAllPictureTest()
        Label24.Visible = False
        Button19.Visible = False
        CheckBox10.Visible = False
        Button36.Visible = False
        Button45.Visible = False
        Label57.Visible = False
    End Sub

    Public Sub ShowRevisionTest()
        Label52.Visible = True
        Button17.Visible = True
        Button18.Visible = True
        Label50.Visible = True
        CheckBox17.Visible = True
        CheckBox16.Visible = True
        Button47.Visible = True
    End Sub

    Public Sub HideRevisionTest()
        Label52.Visible = False
        Button17.Visible = False
        Button18.Visible = False
        Label50.Visible = False
        CheckBox17.Visible = False
        CheckBox16.Visible = False
        Label54.Visible = False
        Label53.Visible = False
        Button47.Visible = False
    End Sub

    Public Sub ShowDiagnosticsTest()
        Label22.Visible = True
        Button10.Visible = True
        Button40.Visible = True
        Label27.Visible = True
        Label44.Visible = True
        TextBox17.Visible = True
        TextBox18.Visible = True
        Button39.Visible = True
        Button46.Visible = True
        Label6.Visible = True
        TextBox5.Visible = True
        If Label22.Visible = True Then
            Button39.PerformClick()
        End If
        Label17.Visible = True
        Label3.Visible = True
        Label31.Visible = True
        TextBox3.Visible = True
        Button48.Visible = True
    End Sub

    Public Sub HideAllDiagnosticsTest()
        Label22.Hide()
        Button40.Hide()
        Label27.Hide()
        Label44.Hide()
        TextBox17.Hide()
        TextBox18.Hide()
        Button39.Hide()
        Button46.Hide()
        Label6.Visible = False
        TextBox5.Visible = False
        Button10.Visible = False
        Label17.Visible = False
        Label3.Visible = False
        Label31.Visible = False
        TextBox3.Visible = False
        Button48.Visible = False
    End Sub

    Public Sub HideComm()
        'NumericUpDown1.Enabled = False
        Button24.Enabled = False
        Button26.Enabled = False
        Label21.Hide()
        CheckBox2.Hide()
        CheckBox3.Hide()
        PictureBox1.Hide()
        PictureBox2.Hide()
        Button60.Hide()
        CheckBox4.Hide()
        Label10.Hide()
        Button4.Hide()
        CheckBox5.Hide()
        CheckBox6.Hide()
        CheckBox8.Hide()
        Label12.Hide()
        CheckBox6.Hide()
        CheckBox8.Hide()
        Label12.Hide()
        Label14.Hide()
        Label15.Hide()
        HideLightSensorTest()
        HideLightSensorTest()
        HideAllPictureTest()
        HideAllDiagnosticsTest()
        HideRevisionTest()
    End Sub

    Public Sub UncheckAllCheckboxes()
        CheckBox1.Checked = False
        CheckBox2.Checked = False
        CheckBox3.Checked = False
        CheckBox4.Checked = False
        CheckBox5.Checked = False
        CheckBox6.Checked = False
        CheckBox8.Checked = False
        CheckBox7.Checked = False
        CheckBox9.Checked = False
        CheckBox10.Checked = False
        CheckBox11.Checked = False
        CheckBox12.Checked = False
        CheckBox13.Checked = False
        CheckBox14.Checked = False
        CheckBox15.Checked = False
        CheckBox17.Checked = False
        CheckBox16.Checked = False
        CheckBox18.Checked = False
    End Sub
    Public Sub loadDipSwitchPictures()
        Dim dip1FilePath As String = Application.StartupPath & "DipSwitchPosition1.bmp"
        Dim dip7FilePath As String = Application.StartupPath & "DipSwitchPosition7.bmp"
        Dim dip1Bitmap As New Bitmap(dip1FilePath)
        Dim dip7Bitmap As New Bitmap(dip7FilePath)
        PictureBox2.Image = dip1Bitmap
        PictureBox1.Image = dip7Bitmap
    End Sub

    Public Sub autoDetComs(ByVal signAddress As Integer)
        Dim portNames As String() = GetSerialPortNames(PortBox, False)
        For Each sp As String In portNames
            ComboBox1.Items.Add(sp)
        Next
        ComboBox1.Items.Add("COM4")
        ComboBox1.Items.Add("COM5")

    End Sub

    Function GetSerialPortNames(ByVal thisCombobBox As System.Windows.Forms.ComboBox, ByVal tryToFind As Boolean,
                                Optional ByVal signAddress As Integer = 1, Optional ByVal eType As Byte = 2) As String()
        ' Show all available COM ports.
        Dim portNames As String() = SerialPort.GetPortNames
        For Each sp As String In portNames
            ComboBox1.Items.Add(sp)
        Next
        If ComboBox1.Items.Count = 0 Then
            ComboBox1.Items.Add("COM NOT FOUND")
            ComboBox1.SelectedIndex = 0
        End If
        'For Each sp As String In System.IO.Ports.SerialPortNames
        '    thisCombobBox.Items.Add(sp)
        'Next
        'If thisCombobBox.Items.Count = 0 Then
        '    thisCombobBox.Items.Add("COM NOT FOUND")
        '    thisCombobBox.SelectedIndex = 0
        '    Return False
        'End If


        'thisCombobBox.SelectedIndex = 0
        Return portNames
    End Function

    Public Function getLightSensorValue() As String
        TheRTB.Text = Dump(SendSerial("", 197))
        Dim returnBytes = TheRTB.Text
        Return returnBytes
    End Function
    Public Sub loadbmp(ByVal bmpfilename As String)
        Dim ysize As Integer
        MBMP = New Bitmap(Bitmap.FromFile(bmpfilename))
        MBMPo = MBMP

        ImgPB.Width = MBMP.Width + 1
        ImgPB.Height = MBMP.Height + 1
        DrawImg(MBMP, CurZoom, 4, ImgPB)
    End Sub

    Public Sub openbmp()
        OFD = New OpenFileDialog()
        OFD.Filter = "BMP Files (*.bmp)|*.bmp|PNG Files (*.png)|*.png"
        OFD.FileName = ""
        OFD.ShowDialog()
        If OFD.FileName = "" Then
            Exit Sub
        End If
        CurZoom = 1
        loadbmp(OFD.FileName)
    End Sub

    Function OpenSerial() As Boolean

        SerialPort = New IO.Ports.SerialPort()
        If SerialPort.IsOpen() Then
            Return True
        Else
            With SerialPort
                .PortName = "COM3"
                .BaudRate = CInt(TextBox1.Text)
                .StopBits = IO.Ports.StopBits.One
                .DataBits = 8
                .Parity = IO.Ports.Parity.None
            End With
        End If
        If Not SerialPort.IsOpen Then
            Try
                SerialPort.Open()
            Catch ex As Exception
                ShowPortPage()
                MsgBox("Please Connect RS485 Convert Cord from Laptop to Controller", MsgBoxStyle.Critical)
            End Try

        End If

        Return True
    End Function

    Public Sub DrawImg(ByVal BmpToDraw As Bitmap, ByVal ZoomFactor As Integer, ByVal MaxZoom As Integer, ByRef PB As PictureBox)
        Dim x, y, xN, yN As Integer
        If BmpToDraw Is Nothing Then Exit Sub
        If ZoomFactor < 1 Then ZoomFactor = 1
        If ZoomFactor > MaxZoom Then ZoomFactor = MaxZoom
        Dim NewBmp As Bitmap = New Bitmap(BmpToDraw.Width * ZoomFactor, BmpToDraw.Height * ZoomFactor)
        Dim mcolor As Color
        For x = 0 To BmpToDraw.Width - 1
            For y = 0 To BmpToDraw.Height - 1
                mcolor = BmpToDraw.GetPixel(x, y)
                For xN = 0 To ZoomFactor - 1
                    For yN = 0 To ZoomFactor - 1
                        NewBmp.SetPixel((x * ZoomFactor) + xN, (y * ZoomFactor) + yN, mcolor)
                    Next
                Next
            Next
        Next
        PB.Image = NewBmp
        PB.Width = NewBmp.Width
        PB.Height = NewBmp.Height

    End Sub
    Function SendSerial(ByVal data As String, ByVal cmd As Byte, Optional extraTime As Integer = 0,
                        Optional ByVal signAddress As Byte = 1, Optional ByVal wait4resp As Boolean = True,
                        Optional ByVal waitTime As Integer = 50000) As String
        Dim xmt() As Byte
        ReDim xmt(Len(data) + 6)    ' leave room for checksum
        Dim i, hlen As Integer
        Dim sw As New Stopwatch

        TheRTB.Text = ""

        xmt(0) = &HAA
        xmt(1) = signAddress
        xmt(2) = cmd
        If UseDataLengthCB.Checked Then
            xmt(3) = (Len(data) + 1) And &HFF
            xmt(4) = ((Len(data) + 1) >> 8) And &HFF
        Else
            xmt(3) = (Len(data) + 7) And &HFF
            xmt(4) = ((Len(data) + 7) >> 8) And &HFF
        End If

        For i = 0 To 4
            hlen += xmt(i)
            hlen = hlen And 255
        Next
        xmt(5) = CByte(hlen)

        For i = 0 To Len(data) - 1
            xmt(i + 6) = CByte(Asc(Mid(data, i + 1, 1)))
        Next
        xmt(UBound(xmt)) = 0

        Try
            SerialPort.DiscardInBuffer()
            SerialPort.Write(xmt, 0, xmt.Count)

            If Not wait4resp Then Return "Didn't Wait"

            Dim okToLook As Boolean = True
            Dim rxbytes() As Byte = Nothing
            Dim returnBytes() As Byte = Nothing
            wait_ms(5)
            sw.Start()
            Dim maxByteTime As Integer = 50 ' milliseconds
            Dim byteTime As Stopwatch = New Stopwatch
            While sw.ElapsedMilliseconds < waitTime And okToLook
                While SerialPort.BytesToRead > 0
                    If rxbytes Is Nothing Then ReDim rxbytes(0) Else ReDim Preserve rxbytes(rxbytes.Length)
                    rxbytes(UBound(rxbytes)) = SerialPort.ReadByte
                    byteTime.Restart()
                    ' wait_ms(1)
                    'returnBytes()
                End While
                If byteTime.ElapsedMilliseconds > maxByteTime Then okToLook = False
                Application.DoEvents()
            End While


            If rxbytes Is Nothing Then
                TheRTB.AppendText("ERROR BYTE COUNT " & TimeStamp(sw))
                Return "ERROR LOW BYTE COUNT"
            End If


            sw.Stop()
            Dim RcvStr As String = ""
            Dim receiveBuffer As New List(Of Byte)
            For i = 0 To UBound(rxbytes)
                'receiveBuffer.Add(rxbytes(i))
                RcvStr &= Chr(rxbytes(i))
            Next
            SerialPort.DiscardInBuffer()

            Return RcvStr

        Catch ex As Exception
            MessageBox.Show("COM Port May Take a couple seconds to reconnect, keep pressing ok")
        End Try

    End Function

    Public Function TimeStamp(ByRef swx As Stopwatch) As String
        Return CStr(swx.ElapsedMilliseconds) & "mS" & vbCrLf
    End Function

    Function IsWithin(ByVal Val As Integer, ByVal minval As Integer, ByVal maxval As Integer) As Boolean
        If Val <= maxval And Val >= minval Then Return True
        Return False
    End Function

    Public Sub wait_ms(ByVal ms As Integer)
        Dim sw As New Stopwatch
        sw.Start()
        While sw.ElapsedMilliseconds < ms
            Application.DoEvents()
        End While
    End Sub

    Public Function Dump(ByVal datastr As String) As String
        Dim i, Addr, index, leftover, numchunks As Integer
        Dim buffer, temp As String

        If datastr = Nothing Then
            Exit Function
        End If
        buffer = CStr(datastr.Length) & " bytes " & vbCrLf
        numchunks = Math.Floor(Len(datastr) / 8)
        leftover = Len(datastr) Mod 8

        Addr = 0
        Do While Len(datastr) > 0
            index = Math.Min(Len(datastr), 8)
            temp = Mid(datastr, 1, index)
            buffer = buffer & Hex(Addr).PadLeft(8, "0") & " - "
            For i = 1 To index
                buffer = buffer & Hex(Asc(Mid(temp, i, 1))).PadLeft(2, "0") & " "
            Next
            buffer &= " "
            If index <> 8 Then
                For i = 1 To 8 - index
                    buffer &= "   "
                Next
            End If
            For i = 1 To Len(temp)
                If IsWithin(Asc(Mid(temp, i, 1)), 32, 127) Then
                    buffer &= Mid(temp, i, 1)
                Else
                    buffer &= "."
                End If
            Next
            buffer &= vbCrLf
            datastr = Mid(datastr, index + 1, Len(datastr) - index)
            Addr += index
        Loop

        ' Debug.Print(buffer)
        Return buffer

    End Function

    Dim gLightSensorStatus As Integer
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        HideComm()
        'ShowEverything()
        Me.Text = "CDP750_LED_BOARD_TEST"
        'SerialPort1 = New IO.Ports.SerialPort()
        wait_ms(50)
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)
        Dim filePathSetup As String = Application.StartupPath & "CDPLEDBoardTestExampleSetup.jpg"
        '"D:\CDP750LEDTEST\CDP750LEDTEST\bin\Debug\net8.0-windows\CDPLEDBoardTestExampleSetup.jpg"
        If IO.File.Exists(filePathSetup) Then
            Dim filePathSetupBitmap As New Bitmap(filePathSetup)
            PictureBox3.Image = filePathSetupBitmap
        Else
            MessageBox.Show("Image File Not Found" & filePathSetup)
        End If
        loadDipSwitchPictures()
        HideAllPagesExceptFirst()

    End Sub

    ' TIMER -  top light sensor value 
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Button7.PerformClick()
        Button38.PerformClick()
    End Sub

    ' TIMER - bottom light sensor value 
    Private Sub Timer2_Ticket(sender As Object, e As EventArgs) Handles Timer2.Tick
    End Sub

    ' CHECKBOX - com 3 port open
    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked Then
            HidePortPage()
            ShowAddressTest()
            OpenSerial()
            'Button2.PerformClick()
            'Dim serialStatus As Boolean = OpenSerial()
            'If serialStatus = True Then
            'ShowColorTest()
            'HidePortPage()

            'Else
            'CheckBox1.Checked = False
            'End If
        Else
            HideComm()
        End If
    End Sub

    ' TEXTBOX - set baudrate (460800) OR 921600
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    ' BUTTON - show led's 
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        TheRTB.Text = Dump(SendSerial("3", 127))
    End Sub

    ' CHECKBOX - use data length checkbox 
    Private Sub UseDataLengthCM_CheckedChanged(sender As Object, e As EventArgs) Handles UseDataLengthCB.CheckedChanged

    End Sub

    Private Sub TheRTB_TextChanged(sender As Object, e As EventArgs) Handles TheRTB.TextChanged

    End Sub
    Dim gImageSlotFinal As String
    ' BUTTON - request all variables 
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim i As Integer

        TheRTB.Text = ""
        Dim sw As New Stopwatch
        sw.Start()
        Dim rtnstr As String = SendSerial("var ALLV" & vbCr, 57)
        sw.Stop()
        If rtnstr = "" Then
            TheRTB.Text = "RETURN WAS EMPTY"
            Exit Sub
        End If
        If rtnstr = Chr(0) Or rtnstr = Chr(1) Then
            TheRTB.Text = "BAD RETURN"
            Exit Sub
        End If
        If Mid(rtnstr, Len(rtnstr), 1) <> Chr(6) Then
            TheRTB.Text = "Error with return, last character was not ACK" & vbCrLf
            TheRTB.AppendText(Dump(rtnstr))
            Exit Sub
        End If
        TheRTB.AppendText("Time to Send/RCV = " & sw.ElapsedMilliseconds & vbCrLf)
        TheRTB.AppendText("Rcv'd " & rtnstr.Length & " bytes " & vbCrLf)
        TheRTB.AppendText(Dump(rtnstr))
        Dim VarNames() As String = rtnstr.Split(",")
        VarNameCb.Items.Clear()
        For i = 0 To UBound(VarNames) - 1
            VarNameCb.Items.Add(VarNames(i))
            gImageSlotFinal = VarNames(52)
        Next
        'VarNameCb.SelectedIndex = 0 commented out because caused exception

    End Sub

    Private Sub VarNameCb_SelectedIndexChanged(sender As Object, e As EventArgs) Handles VarNameCb.SelectedIndexChanged

    End Sub

    ' BUTTON - show rev button 
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        TheRTB.Text = Dump(SendSerial("0", 127))
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs)
        TheRTB.Text = Dump(SendSerial("1", 127))
    End Sub

    ' BUTTON - get button to get a variable value 
    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim RtnStr As String = SendSerial("var " & VarNameCb.Text & vbCr, 57)
        TheRTB.Text = Dump(RtnStr)
        If Mid(RtnStr, Len(RtnStr), 1) <> Chr(6) Then Exit Sub
        If Mid(VarNameCb.Text, 1, 3) = "IMG" Then
            Dim H As Integer = Asc(Mid(RtnStr, 1, 1)) + (Asc(Mid(RtnStr, 2, 1)) << 8)
            Dim w As Integer = Asc(Mid(RtnStr, 3, 1)) + (Asc(Mid(RtnStr, 4, 1)) << 8)
            '  RtnStr = Mid(RtnStr, 4, Len(RtnStr) - 4)
            Dim Xbmp As Bitmap = New Bitmap(w, H)
            Dim X, Y, R, G, B, idx As Integer
            idx = 5
            For Y = 0 To H - 1
                For X = 0 To w - 1
                    R = Asc(Mid(RtnStr, idx, 1))
                    G = Asc(Mid(RtnStr, idx + 1, 1))
                    B = Asc(Mid(RtnStr, idx + 2, 1))
                    idx += 3
                    Xbmp.SetPixel(X, Y, Color.FromArgb(R, G, B))
                Next
            Next
            MBMP = Xbmp
            DrawImg(MBMP, CurZoom, 4, ImgPB)
            MBMPo = MBMP


        Else
            ValueTB.Text = Mid(RtnStr, 1, Len(RtnStr) - 1)
        End If

    End Sub

    Public Function getVarValue(varName As String)
        Try
            Dim RtnStr As String = SendSerial("var " & varName & vbCr, 57)
            TheRTB.Text = Dump(RtnStr)
            If String.IsNullOrEmpty(RtnStr) Then Exit Function
            If Mid(RtnStr, Len(RtnStr), 1) <> Chr(6) Then Exit Function
            If Mid(VarNameCb.Text, 1, 3) = "IMG" Then
                Dim H As Integer = Asc(Mid(RtnStr, 1, 1)) + (Asc(Mid(RtnStr, 2, 1)) << 8)
                Dim w As Integer = Asc(Mid(RtnStr, 3, 1)) + (Asc(Mid(RtnStr, 4, 1)) << 8)
                '  RtnStr = Mid(RtnStr, 4, Len(RtnStr) - 4)
                Dim Xbmp As Bitmap = New Bitmap(w, H)
                Dim X, Y, R, G, B, idx As Integer
                idx = 5
                For Y = 0 To H - 1
                    For X = 0 To w - 1
                        R = Asc(Mid(RtnStr, idx, 1))
                        G = Asc(Mid(RtnStr, idx + 1, 1))
                        B = Asc(Mid(RtnStr, idx + 2, 1))
                        idx += 3
                        Xbmp.SetPixel(X, Y, Color.FromArgb(R, G, B))
                    Next
                Next
                MBMP = Xbmp
                DrawImg(MBMP, CurZoom, 4, ImgPB)
                MBMPo = MBMP


            Else
                ValueTB.Text = Mid(RtnStr, 1, Len(RtnStr) - 1)
            End If
            Return ValueTB.Text
        Catch ex As Exception
            Return "Error"

        End Try
    End Function

    Public Function getStatsFromLEDCardAddress7(varName As String)
        Dim RtnStr As String = SendSerial("var " & varName & vbCr, 57)
        TheRTB.Text = Dump(RtnStr)
        If String.IsNullOrEmpty(RtnStr) Then Exit Function
        If Mid(RtnStr, Len(RtnStr), 1) <> Chr(6) Then Exit Function
        If Mid(VarNameCb.Text, 1, 3) = "IMG" Then
            Dim H As Integer = Asc(Mid(RtnStr, 1, 1)) + (Asc(Mid(RtnStr, 2, 1)) << 8)
            Dim w As Integer = Asc(Mid(RtnStr, 3, 1)) + (Asc(Mid(RtnStr, 4, 1)) << 8)
            '  RtnStr = Mid(RtnStr, 4, Len(RtnStr) - 4)
            Dim Xbmp As Bitmap = New Bitmap(w, H)
            Dim X, Y, R, G, B, idx As Integer
            idx = 5
            For Y = 0 To H - 1
                For X = 0 To w - 1
                    R = Asc(Mid(RtnStr, idx, 1))
                    G = Asc(Mid(RtnStr, idx + 1, 1))
                    B = Asc(Mid(RtnStr, idx + 2, 1))
                    idx += 3
                    Xbmp.SetPixel(X, Y, Color.FromArgb(R, G, B))
                Next
            Next
            MBMP = Xbmp
            DrawImg(MBMP, CurZoom, 4, ImgPB)
            MBMPo = MBMP


        Else
            ValueTB.Text = Mid(RtnStr, 1, Len(RtnStr) - 1)
        End If
        Return ValueTB.Text
    End Function

    Public Function setVarValue(varName As String)
        Dim RtnStr, BUFFER As String
        Dim ExtraTime As Integer = 0

        If Mid(varName, 1, 3) = "IMG" Then
            BUFFER = Chr(MBMPo.Height And 255) & Chr((MBMPo.Height And &HFF00) >> 8)
            BUFFER += Chr(MBMPo.Width And 255) & Chr((MBMPo.Width And &HFF00) >> 8)
            TheRTB.Text = " Setting Images Takes Time Please Be patient....."
            TheRTB.Invalidate()
            Application.DoEvents()
            ExtraTime = 5000
            Dim x, y As Integer
            Dim mcolor As Color
            For y = 0 To MBMPo.Height - 1
                For x = 0 To MBMPo.Width - 1
                    mcolor = MBMPo.GetPixel(x, y)
                    BUFFER += Chr(mcolor.R) & Chr(mcolor.G) & Chr(mcolor.B)
                Next
            Next
        Else
            BUFFER = ValueTB.Text
        End If

        RtnStr = SendSerial("var " & varName & " " & BUFFER & vbCr, 47, ExtraTime)
        TheRTB.Text = Dump(RtnStr)
        Return BUFFER
    End Function

    Public Sub SetImage()
        Dim RtnStr, BUFFER As String
        Dim ExtraTime As Integer = 0
        Dim tempBitmap As Bitmap = Bitmap.FromFile(Application.StartupPath & "test_image_3_64x64.bmp")
        'C:\Users\ChrisOlah\Downloads\CDP750LEDTEST\CDP750LEDTEST\bin\Debug\net8.0-windows\test_image_3_64x64.bmp"
        Try
            VarNameCb.SelectedIndex = 53
        Catch ex As Exception

        End Try

        ' Dim tempString = VarNameCb.Text ' debug 

        If Mid(VarNameCb.Text, 1, 3) = "IMG" Then
            BUFFER = Chr(tempBitmap.Height And 255) & Chr((tempBitmap.Height And &HFF00) >> 8)
            BUFFER += Chr(tempBitmap.Width And 255) & Chr((tempBitmap.Width And &HFF00) >> 8)
            TheRTB.Text = " Setting Images Takes Time Please Be patient....."
            TheRTB.Invalidate()
            Application.DoEvents()
            ExtraTime = 5000
            'Dim byteList As System.Collections.Generic.List(Of Byte)
            Dim x, y As Integer
            Dim mcolor As Color
            'Dim pixelColor As Color
            For y = 0 To tempBitmap.Height - 1
                For x = 0 To tempBitmap.Width - 1
                    mcolor = tempBitmap.GetPixel(x, y)
                    'byteList.Add(mcolor.R)
                    'byteList.Add(mcolor.G)
                    'byteList.Add(mcolor.B)
                    BUFFER += Chr(mcolor.R) & Chr(mcolor.G) & Chr(mcolor.B)
                Next
            Next
        Else
            BUFFER = ValueTB.Text
        End If

        'Dim BUFFER_STRING As String = Encoding.UTF8.GetString(byteList)
        RtnStr = SendSerial("var " & VarNameCb.Text & " " & BUFFER & vbCr, 47, ExtraTime)
        TheRTB.Text = Dump(RtnStr)
    End Sub

    ' BUTTON - set button to set a variable value 
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim RtnStr, BUFFER As String
        Dim ExtraTime As Integer = 0
        Dim tempBitmap As Bitmap = Bitmap.FromFile(Application.StartupPath & "test_image_64x64.bmp")
        'C:\Users\ChrisOlah\Downloads\CDP750LEDTEST\CDP750LEDTEST\bin\Debug\net8.0-windows\test_image_64x64.bmp

        If Mid(VarNameCb.Text, 1, 3) = "IMG" Then
            BUFFER = Chr(tempBitmap.Height And 255) & Chr((tempBitmap.Height And &HFF00) >> 8)
            BUFFER += Chr(tempBitmap.Width And 255) & Chr((tempBitmap.Width And &HFF00) >> 8)
            TheRTB.Text = " Setting Images Takes Time Please Be patient....."
            TheRTB.Invalidate()
            Application.DoEvents()
            ExtraTime = 5000
            'Dim byteList As System.Collections.Generic.List(Of Byte)
            Dim x, y As Integer
            Dim mcolor As Color
            'Dim pixelColor As Color
            For y = 0 To tempBitmap.Height - 1
                For x = 0 To tempBitmap.Width - 1
                    mcolor = tempBitmap.GetPixel(x, y)
                    'byteList.Add(mcolor.R)
                    'byteList.Add(mcolor.G)
                    'byteList.Add(mcolor.B)
                    BUFFER += Chr(mcolor.R) & Chr(mcolor.G) & Chr(mcolor.B)
                Next
            Next
        Else
            BUFFER = ValueTB.Text
        End If

        'Dim BUFFER_STRING As String = Encoding.UTF8.GetString(byteList)
        RtnStr = SendSerial("var " & VarNameCb.Text & " " & BUFFER & vbCr, 47, ExtraTime)
        TheRTB.Text = Dump(RtnStr)

    End Sub

    Private Sub ValueTB_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ValueTB.SelectedIndexChanged

    End Sub

    ' BUTTON - show current LSENSE (or light sensor) value 
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Button2.PerformClick() ' reqall button 
        Button21.PerformClick() ' clear sign 
        Dim returnString As String = getLightSensorValue()
        Dim bytesReturnedTotal As String = Mid(returnString, 1, 2)
        RichTextBox2.Text = returnString
        If bytesReturnedTotal = "10" Then
            Dim lowByte As String = Mid(returnString, 22, 2)
            Dim highByte As String = Mid(returnString, 25, 2)
            Dim hexValue As String = "0x" & highByte & lowByte
            Dim decimalValue As Integer = Convert.ToInt32(hexValue, 16)
            TextBox4.Text = decimalValue.ToString()
        End If
    End Sub

    ' TEXTBOX - show LSENSE (or light sensor) value
    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub

    ' BUTTON - show panel test 
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        TheRTB.Text = Dump(SendSerial("2", 127))
    End Sub

    ' TEXTBOX - textbox to hold shock value 
    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs)

    End Sub

    ' TEXTBOX - textbox to hold bright value 
    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles TextBox4.TextChanged

    End Sub

    ' BUTTON - get bright value 
    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Button2.PerformClick()
        Dim BRIGHT_value As String = getVarValue("BRIGHT")
        TextBox4.Text = BRIGHT_value
    End Sub

    ' TEXTBOX - display SSTIME value 
    Private Sub TextBox5_TextChanged(sender As Object, e As EventArgs)

    End Sub

    ' BUTTON - do Text to speech 
    Private Sub Button16_Click(sender As Object, e As EventArgs)
        Button2.PerformClick()
        TheRTB.Text = Dump(SendSerial("0", 150))
    End Sub

    ' TEXTBOX - hold text to speech value 
    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs)

    End Sub

    ' BUTTON - get sound value (agc) 
    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Button2.PerformClick()
        Dim AGC_value As String = getVarValue("AGC")
        TextBox7.Text = AGC_value
    End Sub

    ' BUTTON - get ttslevel value (ttsvalue) 
    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Button2.PerformClick()
        Dim TTSLEVEL_value As String = getVarValue("TTSLEVEL")
        TextBox8.Text = TTSLEVEL_value
    End Sub

    ' TEXTBOX - hold agc sound value 
    Private Sub TextBox7_TextChanged(sender As Object, e As EventArgs) Handles TextBox7.TextChanged

    End Sub

    ' TEXTBOX - hold ttslevel  value 
    Private Sub TextBox8_TextChanged(sender As Object, e As EventArgs) Handles TextBox8.TextChanged

    End Sub

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    ' TEXTBOX - run test program 
    Private Sub TextBox9_TextChanged(sender As Object, e As EventArgs) Handles TextBox9.TextChanged

    End Sub

    ' TEXTBOX - type in port number 
    Private Sub TextBox10_TextChanged(sender As Object, e As EventArgs) Handles TextBox10.TextChanged

    End Sub

    ' TEXTBOX - type in IP address 
    Private Sub TextBox11_TextChanged(sender As Object, e As EventArgs) Handles TextBox11.TextChanged
        Dim IPAddress As String = TextBox11.Text
        'UDPSend(TxBytes(), IPAddress, 1500, 40001)
    End Sub

    ' TEXTBOX - set BRIGHT value 
    Private Sub TextBox12_TextChanged(sender As Object, e As EventArgs)

    End Sub

    ' BUTTON - get all variable values 
    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        Button2.PerformClick()
        Dim LSENSE_value As String = getVarValue("LSENSE")
        TextBox2.Text = LSENSE_value
        Dim BRIGHT_value As String = getVarValue("BRIGHT")
        TextBox4.Text = BRIGHT_value
        Dim SSLEVEL_value As String = getVarValue("SSLEVEL")
        Dim SSTIME_value As String = getVarValue("SSTIME")
        Dim AGC_value As String = getVarValue("AGC")
        TextBox7.Text = AGC_value
        Dim TTSLEVEL_value As String = getVarValue("TTSLEVEL")
        TextBox8.Text = TTSLEVEL_value
    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub TextBox12_TextChanged_1(sender As Object, e As EventArgs)

    End Sub

    ' BUTTON - clear button 
    Private Sub Button21_Click(sender As Object, e As EventArgs) Handles Button21.Click
        TheRTB.Text = Dump(SendSerial("", 87))
    End Sub

    ' BUTTON - reset controller button 
    Private Sub Button22_Click(sender As Object, e As EventArgs) Handles Button22.Click
        TheRTB.Text = Dump(SendSerial("", 77))
    End Sub


    ' BUTTON - flash LED card's (1) try using rj45 cable with rs485 converter, if that does not work try 2) flash directly with 
    Private Sub Button20_Click(sender As Object, e As EventArgs)
        Dim ofd As New OpenFileDialog
        ofd.Title = "Select a SWX file"
        ofd.Filter = "SWX Files (*.swx)|*.swx|All Files (*.*)|*.*"
        ofd.InitialDirectory = Application.StartupPath & "FRMW-XXXXXX REV A00 CDP RFRSH LED CARD"

        If ofd.ShowDialog = DialogResult.OK Then
            Try
                Process.Start(ofd.FileName)
            Catch ex As Exception
                MessageBox.Show("Error opening file: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub Button24_Click(sender As Object, e As EventArgs) Handles Button24.Click
        Dim ofd As New OpenFileDialog()
        ofd.Title = "Select a SWX file"
        ofd.Filter = "SWX Files (*.swx)|*.swx|All Files (*.*)|*.*"
        ofd.InitialDirectory = Application.StartupPath() & "FRMW-000055 CDP 384x64 Controller Firmware"

        If ofd.ShowDialog() = DialogResult.OK Then
            Try
                Process.Start(ofd.FileName)
            Catch ex As Exception
                MessageBox.Show("Error opening file: " & ex.Message)
            End Try
        End If
    End Sub
    Dim gImageStatus As String
    Private Sub Button23_Click(sender As Object, e As EventArgs) Handles Button23.Click
        TheRTB.Text = Dump(SendSerial(gImageSlotNumber.ToString(), 167))
    End Sub

    Private Sub ImgPB_Click(sender As Object, e As EventArgs) Handles ImgPB.Click

    End Sub

    Public Sub doImageStuff()
        Dim exampleImage As Bitmap = Bitmap.FromFile(Application.StartupPath & "\testimage_64x64.bmp")

        openbmp()
        Dim scale_factor As Single = Single.Parse(".5")

        Dim bm_source As New Bitmap(ImgPB.Image)

        Dim bm_dest As New Bitmap(
            CInt(exampleImage.Width * scale_factor),
            CInt(exampleImage.Height * scale_factor))

        Dim gr_dest As Graphics = Graphics.FromImage(bm_dest)

        gr_dest.DrawImage(bm_source, 0, 0,
            bm_dest.Width + 1,
            bm_dest.Height + 1)

        ImgPB.Image = exampleImage
        MBMP = bm_dest
        MBMPo = exampleImage
    End Sub

    ' BUTTON - load bitmap test button 
    Private Sub Button27_Click(sender As Object, e As EventArgs) Handles Button27.Click
        Dim exampleImage As Bitmap = Bitmap.FromFile(Application.StartupPath & "\testimage_64x64.bmp")

        openbmp()
        Dim scale_factor As Single = Single.Parse(".5")

        Dim bm_source As New Bitmap(ImgPB.Image)

        Dim bm_dest As New Bitmap(
            CInt(exampleImage.Width * scale_factor),
            CInt(exampleImage.Height * scale_factor))

        Dim gr_dest As Graphics = Graphics.FromImage(bm_dest)

        gr_dest.DrawImage(bm_source, 0, 0,
            bm_dest.Width + 1,
            bm_dest.Height + 1)

        ImgPB.Image = exampleImage
        MBMP = bm_dest
        MBMPo = exampleImage
    End Sub

    Dim gImageSlotNumber As Integer
    ' NUMERIC UP AND DOWN - choose which image slot to "SHOW IMG" on (can be used to locate bad LED's) 
    Private Sub NumericUpDown1_ValueChanged(sender As Object, e As EventArgs)
        gImageSlotNumber = NumericUpDown1.Value
    End Sub

    Private Sub Button25_Click(sender As Object, e As EventArgs)
        Dim testProgramBuffer = "progTest"
        Dim RtnStr = SendSerial(testProgramBuffer, 17)
        TheRTB.Text = Dump(RtnStr)
    End Sub

    Private Sub RichTextBox1_TextChanged_1(sender As Object, e As EventArgs)
    End Sub

    Private Sub Button28_Click(sender As Object, e As EventArgs) Handles Button28.Click
        Dim RtnStr, BUFFER As String
        Dim ExtraTime As Integer = 0

        BUFFER = Chr(64 And 255) & Chr((64 And &HFF00) >> 8)
        BUFFER += Chr(64 And 255) & Chr((64 And &HFF00) >> 8)
        TheRTB.Text = " Setting Images Takes Time Please Be patient....."
        TheRTB.Invalidate()
        Application.DoEvents()
        ExtraTime = 5000
        'Dim byteList As System.Collections.Generic.List(Of Byte)
        Dim x, y As Integer
        Dim mcolor As Color
        'Dim pixelColor As Color
        For y = 0 To MBMPo.Height - 1
            For x = 0 To MBMPo.Width - 1
                mcolor = MBMPo.GetPixel(x, y)
                'byteList.Add(mcolor.R)
                'byteList.Add(mcolor.G)
                'byteList.Add(mcolor.B)
                BUFFER += Chr(mcolor.R) & Chr(mcolor.G) & Chr(mcolor.B)
            Next
        Next
        BUFFER = ValueTB.Text

        'Dim BUFFER_STRING As String = Encoding.UTF8.GetString(byteList)
        RtnStr = SendSerial("var " & "IMG0" & " " & BUFFER & vbCr, 47, ExtraTime)
        TheRTB.Text = Dump(RtnStr)
    End Sub

    ' BUTTON - get all values 
    Private Sub Button29_Click(sender As Object, e As EventArgs) Handles Button29.Click
        Button2.PerformClick()

        ' light sensor status
        If Not SerialPort.IsOpen Then
            MsgBox("Unable to connect to PORT, please connect cord and restart application", MsgBoxStyle.Critical)
        Else
        End If
        Dim LSENSE_value As String = getVarValue("LSENSE")
        TextBox2.Text = LSENSE_value
        Dim LSENSE_value_integer As Integer = CInt(LSENSE_value)
        If LSENSE_value_integer < 25 Then
            TextBox13.Text = "BAD"
            TextBox13.Font = New Font(TextBox13.Font, FontStyle.Bold)
        Else
            TextBox13.Text = "GOOD"
            TextBox13.Font = New Font(TextBox13.Font, FontStyle.Regular)
        End If

        ' address status 
        Dim addressStatus As String = (SendSerial("1", 127))

        If addressStatus = "" Then ' if send serial returns 6 
            TextBox14.Text = "GOOD"
            TextBox14.Font = New Font(TextBox14.Font, FontStyle.Regular)
        Else
            TextBox14.Text = "BAD"
            TextBox14.Font = New Font(TextBox14.Font, FontStyle.Bold)
        End If


        ' show image status 
        ' 1. Load Red Bitmap file 
        ' 2. VarNameCB -> Needs to be IMG0
        ' 3. Set Button for this 
        ' 4. Click show button SendSerial for set and verify returns 6

        ' 5. Send Serial and 
        Dim filePath As String = Application.StartupPath & "test_image_64x64.bmp"
        Dim redBitmap As New Bitmap(filePath)

        ImgPB.Image = redBitmap


        If VarNameCb.Items.Count > 51 Then
            VarNameCb.SelectedIndex = 52
        Else
        End If

        Dim RtnStr, BUFFER As String
        Dim ExtraTime As Integer = 0

        BUFFER = Chr(redBitmap.Height And 255) & Chr((redBitmap.Height And &HFF00) >> 8)
        BUFFER += Chr(redBitmap.Width And 255) & Chr((redBitmap.Width And &HFF00) >> 8)
        TheRTB.Text = " Setting Images Takes Time Please Be patient....."
        TheRTB.Invalidate()
        Application.DoEvents()
        ExtraTime = 5000
        'Dim byteList As System.Collections.Generic.List(Of Byte)
        Dim x, y As Integer
        Dim mcolor As Color
        'Dim pixelColor As Color
        For y = 0 To redBitmap.Height - 1
            For x = 0 To redBitmap.Width - 1
                mcolor = redBitmap.GetPixel(x, y)
                'byteList.Add(mcolor.R)
                'byteList.Add(mcolor.G)
                'byteList.Add(mcolor.B)
                BUFFER += Chr(mcolor.R) & Chr(mcolor.G) & Chr(mcolor.B)
            Next
        Next
        BUFFER = ValueTB.Text

        Dim tempString As String = "IMG0"

        RtnStr = SendSerial("var " & VarNameCb.Text & " " & BUFFER & vbCr, 47, ExtraTime)
        TheRTB.Text = Dump(RtnStr)

        Button23.PerformClick() ' SHOW IMAGE BUTTON with send serial ("0", 167)
        Dim imageStatus As String = SendSerial(gImageSlotNumber.ToString(), 167)


        If imageStatus = "" Then ' if serial returns 6
            TextBox15.Text = "GOOD"
            TextBox15.Font = New Font(TextBox14.Font, FontStyle.Regular)
        Else
            TextBox15.Text = "BAD"
            TextBox15.Font = New Font(TextBox14.Font, FontStyle.Bold)
        End If
    End Sub


    Dim gLightSensorValue As Boolean
    Private Sub TextBox12_TextChanged_2(sender As Object, e As EventArgs) Handles TextBox12.TextChanged
        'gLightSensorValue = CInt(TextBox2.Value)
    End Sub

    ' TEXTBOX - light sensor status 
    Private Sub TextBox13_TextChanged(sender As Object, e As EventArgs) Handles TextBox13.TextChanged

    End Sub

    ' TEXTBOX - show address status text box 
    Private Sub TextBox14_TextChanged(sender As Object, e As EventArgs) Handles TextBox14.TextChanged

    End Sub

    ' TEXTBOX - show image status 
    Private Sub TextBox15_TextChanged(sender As Object, e As EventArgs) Handles TextBox15.TextChanged

    End Sub

    Private Sub NumericUpDown1_ValueChanged_1(sender As Object, e As EventArgs) Handles NumericUpDown1.ValueChanged
        gImageSlotNumber = NumericUpDown1.Value
    End Sub

    ' PICTUREBOX2 - dip switch position 1 
    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click

    End Sub

    ' PICTUREBOX1 - dip switch position 7
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub CheckBox2_CheckedChanged_1(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged
        ' Check top board dip position 7
        If CheckBox2.Checked = True Then
            CheckBox2.Hide()
            CheckBox3.Visible = True
            PictureBox2.Visible = True
            PictureBox1.Hide()
        End If
    End Sub

    ' SHOW Address Button 
    Private Sub Button60_Click(sender As Object, e As EventArgs) Handles Button60.Click
        TheRTB.Text = Dump(SendSerial("1", 127))
        CheckBox4.Visible = True
    End Sub

    Private Sub CheckBox3_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox3.CheckedChanged
        ' Check bottom board dip position 7 
        If CheckBox3.Checked = True Then
            CheckBox3.Hide()
            PictureBox2.Hide()
            Button60.Visible = True
            Button60.PerformClick()
        End If
    End Sub

    Private Sub CheckBox4_CheckedChanged(sender As Object, e As EventArgs)

    End Sub


    ' BUTTON - run color test button    
    Private Sub Button4_Click_1(sender As Object, e As EventArgs) Handles Button4.Click
        'automatically load and run colortest.srs

        'Button2.PerformClick()
        Dim Buffer As String = "progTEST"
        RichTextBox1.Text = colortest
        Dim i As Integer
        For i = 0 To RichTextBox1.Lines.GetUpperBound(0)        ' get lines from the richtextbox control
            Buffer += RichTextBox1.Lines(i) & vbCrLf      ' every line of the program is separated by a cr
        Next

        Dim RtnStr As String = SendSerial(Buffer, 17)
        TheRTB.Text = Dump(RtnStr)

        'Dim Buffer As String = "progTEST"
        'RichTextBox1.Text = colortest
        'Buffer += colortest
        'TheRTB.Text = Dump(SendSerial(Buffer, 17))
        wait_ms(1000)
        RtnStr = SendSerial("", 37)
        TheRTB.Text = Dump(RtnStr)
    End Sub

    Private Sub CheckBox4_CheckedChanged_1(sender As Object, e As EventArgs) Handles CheckBox4.CheckedChanged
        If CheckBox4.Checked = True Then
            CheckBox9.Checked = True
            HideAddressTest()
            ShowColorTest()
        End If
    End Sub

    ' CHECKBOX - run color test yes box prompt to go to light sensor test
    Private Sub CheckBox5_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox5.CheckedChanged
        If CheckBox5.Checked = True Then
            CheckBox6.Checked = False
            Label14.Visible = True
            Label15.Visible = True
        Else
            Label14.Visible = False
            Label15.Visible = False
        End If
    End Sub

    ' Checkbox for color test 
    Private Sub CheckBox6_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox6.CheckedChanged
        If CheckBox6.Checked = True Then
            Label14.Hide()
            Label15.Hide()
            CheckBox5.Visible = False
            CheckBox8.Visible = True
        End If
    End Sub

    Private Sub CheckBox8_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox8.CheckedChanged
        If CheckBox8.Checked = True Then
            CheckBox12.Checked = True
            ShowLightSensorTest()
            HideAllColorTest()
        End If
    End Sub

    Private Sub Label17_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button19_Click_1(sender As Object, e As EventArgs) Handles Button19.Click
        Button2.PerformClick()
        CheckBox10.Visible = True


        ' show image status 
        ' 1. Load Red Bitmap file 
        ' 2. VarNameCB -> Needs to be IMG0
        ' 3. Set Button for this 
        ' 4. Click show button SendSerial for set and verify returns 6

        ' 5. Send Serial and 
        Dim filePath As String = Application.StartupPath & "test_image_3_64x64.bmp"
        Dim redBitmap As New Bitmap(filePath)
        Try
            VarNameCb.SelectedIndex = 52
        Catch ex As Exception
            MessageBox.Show("Stop Spamming Button")
        End Try


        SetImage()

        TheRTB.Text = Dump(SendSerial(gImageSlotNumber.ToString(), 167))
    End Sub

    Private Sub CheckBox7_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox7.CheckedChanged
        If CheckBox7.Checked = True Then
            CheckBox13.Checked = True
            CheckBox7.Hide()
            ShowPictureTest()
            HideLightSensorTest()
            Button19.PerformClick()
        End If
    End Sub

    Private Sub CheckBox10_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox10.CheckedChanged
        CheckBox14.Checked = True
        ShowDiagnosticsTest()
        'ShowRevisionTest()
        HideAllPictureTest()
    End Sub

    Private Sub Label23_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click

    End Sub

    ' LABEL - show ports page, main title 
    Private Sub Label39_Click(sender As Object, e As EventArgs) Handles Label39.Click

    End Sub

    ' LABEL - show ports page, check ports label
    Private Sub Label20_Click(sender As Object, e As EventArgs) Handles Label20.Click

    End Sub

    ' BUTTON - display red color 
    Private Sub Button20_Click_1(sender As Object, e As EventArgs) Handles Button20.Click

        'Button2.PerformClick()
        Dim Buffer As String = "progTEST"
        RichTextBox1.Text = redColorTest
        Dim i As Integer
        For i = 0 To RichTextBox1.Lines.GetUpperBound(0)        ' get lines from the richtextbox control
            Buffer += RichTextBox1.Lines(i) & vbCrLf      ' every line of the program is separated by a cr
        Next

        Dim RtnStr As String = SendSerial(Buffer, 17)
        TheRTB.Text = Dump(RtnStr)

        'Dim Buffer As String = "progTEST"
        'RichTextBox1.Text = colortest
        'Buffer += colortest
        'TheRTB.Text = Dump(SendSerial(Buffer, 17))
        wait_ms(1000)
        RtnStr = SendSerial("", 37)
        TheRTB.Text = Dump(RtnStr)
    End Sub

    ' BUTTON - green color test 
    Private Sub Button30_Click(sender As Object, e As EventArgs) Handles Button30.Click
        'automatically load and run colortest.srs
        Button25.Visible = True

        'Button2.PerformClick()
        Dim Buffer As String = "progTEST"
        RichTextBox1.Text = greenColorTest
        Dim i As Integer
        For i = 0 To RichTextBox1.Lines.GetUpperBound(0)        ' get lines from the richtextbox control
            Buffer += RichTextBox1.Lines(i) & vbCrLf      ' every line of the program is separated by a cr
        Next

        Dim RtnStr As String = SendSerial(Buffer, 17)
        TheRTB.Text = Dump(RtnStr)

        'Dim Buffer As String = "progTEST"
        'RichTextBox1.Text = colortest
        'Buffer += colortest
        'TheRTB.Text = Dump(SendSerial(Buffer, 17))
        wait_ms(1000)
        RtnStr = SendSerial("", 37)
        TheRTB.Text = Dump(RtnStr)
    End Sub


    ' BUTTON - blue color test 
    Private Sub Button25_Click_1(sender As Object, e As EventArgs) Handles Button25.Click
        'automatically load and run colortest.srs
        Button2.PerformClick()
        Dim Buffer As String = "progTEST"
        RichTextBox1.Text = blueColorTest
        Dim i As Integer
        For i = 0 To RichTextBox1.Lines.GetUpperBound(0)        ' get lines from the richtextbox control
            Buffer += RichTextBox1.Lines(i) & vbCrLf      ' every line of the program is separated by a cr
        Next

        Dim RtnStr As String = SendSerial(Buffer, 17)
        TheRTB.Text = Dump(RtnStr)

        'Dim Buffer As String = "progTEST"
        'RichTextBox1.Text = colortest
        'Buffer += colortest
        'TheRTB.Text = Dump(SendSerial(Buffer, 17))
        wait_ms(1000)
        RtnStr = SendSerial("", 37)
        TheRTB.Text = Dump(RtnStr)
    End Sub

    ' Button - white color test 
    Private Sub Button31_Click(sender As Object, e As EventArgs) Handles Button31.Click
        'automatically load and run colortest.srs
        Button31.Visible = True
        Button25.Visible = True
        Button30.Visible = True
        Button20.Visible = True
        Label12.Visible = True
        CheckBox5.Visible = True
        CheckBox6.Visible = True
        Dim Buffer As String = "progTEST"
        RichTextBox1.Text = whiteColorTest
        Dim i As Integer
        For i = 0 To RichTextBox1.Lines.GetUpperBound(0)        ' get lines from the richtextbox control
            Buffer += RichTextBox1.Lines(i) & vbCrLf      ' every line of the program is separated by a cr
        Next

        Dim RtnStr As String = SendSerial(Buffer, 17)
        TheRTB.Text = Dump(RtnStr)

        'Dim Buffer As String = "progTEST"
        'RichTextBox1.Text = colortest
        'Buffer += colortest
        'TheRTB.Text = Dump(SendSerial(Buffer, 17))
        wait_ms(1000)
        RtnStr = SendSerial("", 37)
        TheRTB.Text = Dump(RtnStr)
        CheckBox5.Visible = True
        CheckBox6.Visible = True
        'CheckBox8.Visible = True
        Label12.Visible = True
        CheckBox5.Visible = True
        CheckBox6.Visible = True
        Label12.Visible = True
    End Sub

    ' BUTTON - show ports page, find ports  
    Private Sub Button32_Click(sender As Object, e As EventArgs) Handles Button32.Click
        autoDetComs(0)
    End Sub

    ' BUTTON - restart test - show address page 
    Private Sub Button33_Click(sender As Object, e As EventArgs) Handles Button33.Click
        Timer1.Stop()
        Timer1.Enabled = False
        HideAllControls()
        ShowPortPage()
        UncheckAllCheckboxes()
    End Sub

    Private Sub Button34_Click(sender As Object, e As EventArgs) Handles Button34.Click
        Timer1.Stop()
        Timer1.Enabled = False
        HideAllControls()
        ShowPortPage()
        UncheckAllCheckboxes()
    End Sub

    ' BUTTON - restart test - light sensor page 
    Private Sub Button35_Click(sender As Object, e As EventArgs) Handles Button35.Click
        Timer1.Stop()
        Timer1.Enabled = False
        HideAllControls()
        ShowPortPage()
        UncheckAllCheckboxes()
    End Sub

    ' BUTTON - restart test - display picture page 
    Private Sub Button36_Click(sender As Object, e As EventArgs) Handles Button36.Click
        Timer1.Stop()
        Timer1.Enabled = False
        HideAllControls()
        ShowPortPage()
        UncheckAllCheckboxes()
    End Sub

    Private Sub CheckBox11_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox11.CheckedChanged
        Label41.Visible = True
        Label40.Visible = True
        Label42.Visible = True
        Label43.Visible = True
    End Sub

    ' BUTTON - get light sensor value of bottom sensor (address 7) 
    Private Sub Button38_Click(sender As Object, e As EventArgs) Handles Button38.Click
        'Button2.PerformClick() ' reqall button 
        Button21.PerformClick() ' clear sign 
        Dim returnString As String = getLightSensorValue()
        Dim bytesReturnedTotal As String = Mid(returnString, 1, 2)
        RichTextBox2.Text = returnString
        If bytesReturnedTotal = "10" Then
            Dim lowByte As String = Mid(returnString, 37, 2)
            Dim highByte As String = Mid(returnString, 40, 2)
            Dim hexValue As String = "0x" & highByte & lowByte
            Dim decimalValue As Integer = Convert.ToInt32(hexValue, 16)
            TextBox16.Text = decimalValue.ToString()
        End If
    End Sub

    Private Sub Button39_Click(sender As Object, e As EventArgs) Handles Button39.Click
        displayTopBoardBadLEDCount()
        displayBottomBoardBadLEDCount()
        Button16.PerformClick()
        Button13.PerformClick()
    End Sub

    Public Sub displayTopBoardBadLEDCount()
        Button2.PerformClick() ' reqall button 
        Button21.PerformClick() ' clear sign 
        Dim returnString As String = getLightSensorValue()
        RichTextBox2.Text = returnString
        Dim bytesReturnedTotal As String = Mid(returnString, 1, 2)
        If bytesReturnedTotal = "10" Then
            Dim lowByte As String = Mid(returnString, 28, 2)
            'Dim first As Integer = Convert.ToInt32(firstByte, 16)
            Dim highByte As String = Mid(returnString, 31, 2)
            Dim hexValue As String = "0x" & highByte & lowByte
            Dim decimalValue As Integer = Convert.ToInt32(hexValue, 16)
            TextBox17.Text = decimalValue.ToString()
        End If
    End Sub

    Public Sub displayBottomBoardBadLEDCount()
        Button2.PerformClick() ' reqall button 
        Button21.PerformClick() ' clear sign 
        Dim returnString As String = getLightSensorValue()
        RichTextBox2.Text = returnString
        Dim bytesReturnedTotal As String = Mid(returnString, 1, 2)
        If bytesReturnedTotal = "10" Then
            Dim lowByte As String = Mid(returnString, 43, 2)
            'Dim first As Integer = Convert.ToInt32(firstByte, 16)
            Dim highByte As String = Mid(returnString, 67, 2)
            Dim hexValue As String = "0x" & highByte & lowByte
            Dim decimalValue As Integer = Convert.ToInt32(hexValue, 16)
            TextBox18.Text = decimalValue.ToString()
        End If

    End Sub

    Private Sub Button37_Click(sender As Object, e As EventArgs) Handles Button37.Click
        Dim RtnStr As String = SendSerial("var " & VarNameCb.Text & vbCr, 57)
        TheRTB.Text = Dump(RtnStr)
        If Mid(RtnStr, Len(RtnStr), 1) <> Chr(6) Then Exit Sub
        If Mid(VarNameCb.Text, 1, 3) = "IMG" Then
            Dim H As Integer = Asc(Mid(RtnStr, 1, 1)) + (Asc(Mid(RtnStr, 2, 1)) << 8)
            Dim w As Integer = Asc(Mid(RtnStr, 3, 1)) + (Asc(Mid(RtnStr, 4, 1)) << 8)
            '  RtnStr = Mid(RtnStr, 4, Len(RtnStr) - 4)
            Dim Xbmp As Bitmap = New Bitmap(w, H)
            Dim X, Y, R, G, B, idx As Integer
            idx = 5
            For Y = 0 To H - 1
                For X = 0 To w - 1
                    R = Asc(Mid(RtnStr, idx, 1))
                    G = Asc(Mid(RtnStr, idx + 1, 1))
                    B = Asc(Mid(RtnStr, idx + 2, 1))
                    idx += 3
                    Xbmp.SetPixel(X, Y, Color.FromArgb(R, G, B))
                Next
            Next
            MBMP = Xbmp
            DrawImg(MBMP, CurZoom, 4, ImgPB)
            MBMPo = MBMP


        Else
            ValueTB.Text = Mid(RtnStr, 1, Len(RtnStr) - 1)
        End If

    End Sub

    ' TEXTBOX - live panels information 
    Private Sub TextBox18_TextChanged(sender As Object, e As EventArgs) Handles TextBox18.TextChanged

    End Sub

    ' TEXTBOX - out LED's information 
    Private Sub TextBox17_TextChanged(sender As Object, e As EventArgs) Handles TextBox17.TextChanged
        'SendSerial()
    End Sub


    Public Sub getBottomBoardPixelCount()
        TheRTB.Text = Dump(SendSerial("", 197))
    End Sub

    Public Sub getOutLEDInfomration()

    End Sub

    ' BUTTON - next button on LED diagnostics page 
    Private Sub Button40_Click(sender As Object, e As EventArgs) Handles Button40.Click
        If TextBox5.Text = "" Then
            Exit Sub
        End If
        CheckBox18.Checked = True
        HideAllDiagnosticsTest()
        ShowRevisionTest()
        Button17.PerformClick()
    End Sub

    ' COMBOBOX - show ports page, allow port selection 
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    ' BUTTON - start test (opens serial) 
    Private Sub Button41_Click(sender As Object, e As EventArgs) Handles Button41.Click
        Dim selectedPort As String = ComboBox1.Text
        If SerialPort.IsOpen = False Then
            OpenComPort(selectedPort)
        End If
        'If SerialPort.IsOpen Then
        HidePortPage()
        ShowAddressTest()
        Button2.PerformClick()
        TheRTB.Text = Dump(SendSerial("1", 127))
    End Sub

    ' TEXTBOX - hold second light sensor value 
    Private Sub TextBox16_TextChanged(sender As Object, e As EventArgs) Handles TextBox16.TextChanged

    End Sub

    Private Sub RichTextBox2_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox2.TextChanged

    End Sub

    ' BUTTON - show address next button to skip address page/when done 
    Private Sub Button42_Click(sender As Object, e As EventArgs) Handles Button42.Click
        CheckBox9.Checked = True
        HideAddressTest()
        ShowColorTest()
    End Sub

    ' BUTTON - color test next button to skip color test page/when done 
    Private Sub Button43_Click(sender As Object, e As EventArgs) Handles Button43.Click
        CheckBox12.Checked = True
        ShowLightSensorTest()
        HideAllColorTest()
    End Sub

    ' BUTTON - light sensor test next button to skip light sensor test/when done 
    Private Async Sub Button44_Click(sender As Object, e As EventArgs) Handles Button44.Click
        Await Task.Delay(300)
        If TextBox4.Text = "" Or TextBox16.Text = "" Then
            Exit Sub
        End If
        CheckBox13.Checked = True
        HideLightSensorTest()
        ShowPictureTest()
        Button19.PerformClick()
    End Sub

    ' BUTTON - next button for show picture test 
    Private Async Sub Button45_Click(sender As Object, e As EventArgs) Handles Button45.Click
        Await Task.Delay(300)
        TheRTB.Text = Dump(SendSerial("3", 127))
        CheckBox14.Checked = True
        HideAllPictureTest()
        'ShowRevisionTest()
        ShowDiagnosticsTest()
    End Sub

    ' LABEL VISIBLE CHANGED - if light sensor test is up 
    Private Sub Label16_VisibleChanged(sender As Object, e As EventArgs) Handles Label16.VisibleChanged
        If Label16.Visible = True Then
            Timer1.Start()
        Else
            Timer1.Stop()
        End If
        'If Label22.Visible = True Then
        '    Timer1.Start()
        'Else
        '    Timer1.Stop()
        'End If
    End Sub

    Private Sub Button46_Click(sender As Object, e As EventArgs) Handles Button46.Click
        Timer1.Stop()
        HideAllDiagnosticsTest()
        ShowPortPage()
        UncheckAllCheckboxes()
    End Sub

    ' BUTTON - show bad led's
    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        CheckBox18.Checked = True
        TheRTB.Text = Dump(SendSerial("3", 127))
    End Sub

    ' BUTTON - get top board bad LED's 
    Private Sub Button16_Click_1(sender As Object, e As EventArgs) Handles Button16.Click
        Dim returnString = Dump(SendSerial("", 207))
        Dim allReturnedBytes As String() = ExtractHexBytes(returnString)
        Dim xycoords As String() = SelectXYCoordinates(allReturnedBytes)

        Dim concatenated As String = String.Join(", ", xycoords)

        TextBox5.Text = concatenated
    End Sub

    ' BUTTON - get bottom board bad LED's 
    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Dim returnString = Dump(SendSerial("", 217))
        Dim allReturnedBytes As String() = ExtractHexBytes(returnString)
        Dim xycoords As String() = SelectXYCoordinates(allReturnedBytes)

        Dim concatenated As String = String.Join(", ", xycoords)

        TextBox3.Text = concatenated
    End Sub

    ' go through the string returned and extract exclusively the hex values 
    Function ExtractHexBytes(dump As String) As String()
        Dim result() As String = {}
        Dim count As Integer
        count = 0

        Dim parts() As String
        parts = Split(dump, " ")

        Dim i As Integer
        For i = LBound(parts) To UBound(parts)
            Dim p As String
            p = Trim(parts(i))

            If Len(p) = 2 Then
                If p Like "[0-9A-Fa-f][0-9A-Fa-f]" Then
                    ReDim Preserve result(0 To count)
                    result(count) = UCase(p)
                    count = count + 1
                End If
            End If
        Next i

        ExtractHexBytes = result
    End Function

    ' go through list of all hex values, every five bytes select first and third element 
    Function SelectXYCoordinates(inputArray() As String) As String()
        Dim result() As String = {}
        Dim count As Integer
        count = 0

        Dim i As Integer
        For i = 0 To UBound(inputArray) Step 5
            If i <= UBound(inputArray) And i + 2 <= UBound(inputArray) Then
                Dim xVal As Integer
                Dim yVal As Integer

                xVal = CInt("&H" & inputArray(i))
                yVal = CInt("&H" & inputArray(i + 2))

                If count >= 0 Then ReDim Preserve result(0 To count)
                result(count) = "(" & xVal & "," & yVal & ")"
                count = count + 1
            End If
        Next i

        SelectXYCoordinates = result
    End Function



    Private Sub TextBox5_TextChanged_1(sender As Object, e As EventArgs) Handles TextBox5.TextChanged

    End Sub

    Private Sub TextBox3_TextChanged_1(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub Label31_Click(sender As Object, e As EventArgs) Handles Label31.Click

    End Sub

    Private Sub Label22_Click(sender As Object, e As EventArgs) Handles Label22.Click

    End Sub

    Private Sub CheckBox9_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox9.CheckedChanged

    End Sub

    Private Sub CheckBox15_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox15.CheckedChanged

    End Sub

    ' BUTTON - show rev on board 
    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        TheRTB.Text = TheRTB.Text = Dump(SendSerial("0", 127))
    End Sub

    ' BUTTON - restart button for show rev screen 
    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click
        Timer1.Stop()
        HideRevisionTest()
        ShowPortPage()
        Timer1.Stop()
        UncheckAllCheckboxes()
    End Sub

    ' BUTTON - finish button for show revision 
    Private Sub Button47_Click(sender As Object, e As EventArgs) Handles Button47.Click
        Timer1.Stop()
        Timer1.Enabled = False
        HideAllControls()
        ShowPortPage()
        UncheckAllCheckboxes()
    End Sub

    ' CHECKBOX - no button for show revision test 
    Private Sub CheckBox16_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox16.CheckedChanged
        If CheckBox16.Checked = True Then
            Label54.Visible = True
            Label53.Visible = True
        Else
            Label54.Visible = False
            Label53.Visible = False
        End If
    End Sub

    ' CHECKBOX - yes button for show revision test 
    Private Sub CheckBox17_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox17.CheckedChanged
        CheckBox18.Checked = True
        Timer1.Stop()
        Timer1.Enabled = False
        HideAllControls()
        ShowPortPage()
        UncheckAllCheckboxes()
    End Sub

    ' BUTTON - restart for led diagnostics 
    Private Sub Button48_Click(sender As Object, e As EventArgs) Handles Button48.Click
        Timer1.Stop()
        Timer1.Enabled = False
        HideAllControls()
        ShowPortPage()
        UncheckAllCheckboxes()
    End Sub

    'Private Sub Label22_VisibleChanged(sender As Object, e As EventArgs) Handles Label22.VisibleChanged
    '    If Label22.Visible = True Then
    '        Button10_Click(Button10, New EventArgs())
    '    End If

    'End Sub
End Class
