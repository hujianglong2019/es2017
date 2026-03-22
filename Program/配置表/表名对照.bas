Attribute VB_Name = "模块1"
Option Explicit

Public Enum SuccessMark
    NotFinished = -1
    Successful = 0
    NoOutputSheet = 1
    NoOutputFilename = 2
End Enum

Public isSuccess As SuccessMark
Public isAll As Boolean
Public serverFolder As String
Public clientFolder As String
Public editorFolder As String

Sub ToPhp()    'Create UTF-8 file

    Dim DataRange As Range
    Dim NameRef As Worksheet
    Dim XlsxNameRange As Range
    Dim JsonNameRange As Range
    Dim ForServerRange As Range
    Dim ForClientRange As Range
    Dim ForEditorRange As Range
    
    Dim workFile As String
    Dim splitName() As String
    Dim fileNamePos As Integer
    Dim fileName As String
    Dim serverName As String
    Dim clientName As String
    Dim editorName As String
    Dim isRefOpen As Boolean
    
    Dim isForClient As Boolean
    Dim isForServer As Boolean
    Dim isForEditor As Boolean
    Dim fso As Object
    
    If Application.Calculation = xlCalculationAutomatic Then _
        Application.Calculation = xlCalculationManual
    Set fso = CreateObject("Scripting.FileSystemObject")
    isSuccess = SuccessMark.NotFinished
    
'   Set data range
    If CheckFormat(ActiveWorkbook.Name, ".xlsx") = False Then
        MsgBox prompt:="非法表格！", _
               Buttons:=vbOKOnly + vbExclamation, _
               Title:="WARNING"
        Exit Sub
    End If
    
    If CheckSheetExist("输出") = False Then
        MsgBox prompt:="找不到""输出""表！", _
               Buttons:=vbOKOnly + vbExclamation, _
               Title:="WARNING"
        isSuccess = SuccessMark.NoOutputSheet
        Exit Sub
    End If
    
    workFile = ActiveWorkbook.Name
    ActiveWorkbook.Worksheets("输出").UsedRange.ClearFormats
    Set DataRange = ActiveWorkbook.Worksheets("输出").UsedRange

'   Check if folders exist
    serverFolder = Replace(ActiveWorkbook.Path, "Design\Config", "Server\Http\Config\")
    clientFolder = ActiveWorkbook.Path & "\Client\"
    editorFolder = ActiveWorkbook.Path & "\Editor\"
    
    
    If Not fso.FolderExists(serverFolder) Then _
        fso.CreateFolder serverFolder
    If Not fso.FolderExists(clientFolder) Then _
        fso.CreateFolder clientFolder
    If Not fso.FolderExists(editorFolder) Then _
        fso.CreateFolder editorFolder
    
    isRefOpen = True
    If CheckOpen("表名对照.xlsm") = False Then
        Workbooks.Open ActiveWorkbook.Path & "\表名对照.xlsm"
        isRefOpen = False
    End If
    
    Set NameRef = Workbooks("表名对照.xlsm").Worksheets("表名对照")
    Set XlsxNameRange = NameRef.Range("A:A")
    Set JsonNameRange = NameRef.Range("B:B")
    Set ForServerRange = NameRef.Range("C:C")
    Set ForClientRange = NameRef.Range("D:D")
    Set ForEditorRange = NameRef.Range("E:E")
    
    
'   Get file name
    Workbooks(workFile).Activate
    splitName = Split(ActiveWorkbook.Name, ".")
    
    If XlsxNameRange.Find(what:=splitName(0), LookAt:=xlWhole) Is Nothing Then
        MsgBox prompt:="未找到表名！", _
               Buttons:=vbOKOnly + vbExclamation, _
               Title:="WARNING"
        isSuccess = SuccessMark.NoOutputFilename
        Exit Sub
    End If
    
    fileNamePos = XlsxNameRange.Find(what:=splitName(0), LookAt:=xlWhole).Row
    fileName = JsonNameRange(fileNamePos, 1)
    serverName = serverFolder & fileName
    clientName = clientFolder & fileName
    editorName = editorFolder & fileName
    
    isForServer = ForServerRange(fileNamePos, 1)
    isForClient = ForClientRange(fileNamePos, 1)
    'isForEditor = ForEditorRange(fileNamePos, 1)
    
'   Delete old files
    If fso.FileExists(ActiveWorkbook.FullName & ".php") = True Then _
        Kill ActiveWorkbook.FullName & ".php"
    If fso.FileExists(serverName & ".php") = True Then _
        Kill serverName & ".php"
    If fso.FileExists(clientName & ".php") = True Then _
        Kill clientName & ".php"
    If fso.FileExists(editorName & ".php") = True Then _
        Kill editorName & ".php"

    
'   Write to files
    WriteToPhpFile dataSource:=DataRange, _
                   fileName:=serverName, _
                   isFor:=isForServer
'    WriteToPhpFile dataSource:=DataRange, _
'                   fileName:=clientName, _
'                   isFor:=isForClient
'    WriteToPhpFile dataSource:=DataRange, _
'                   fileName:=editorName, _
'                   isFor:=isForEditor
                        
'   Mark as successful
    isSuccess = SuccessMark.Successful
    If Not isAll Then _
        OutputFileLists
    If Application.Calculation = xlCalculationManual Then _
        Application.Calculation = xlCalculationAutomatic
    If Not isAll Then
        If Not isRefOpen Then _
            Workbooks("表名对照.xlsm").Close savechanges:=True
        MsgBox prompt:="完成！", _
               Buttons:=vbOKOnly + vbInformation, _
               Title:="INFORMATION"
    End If

End Sub

Sub WriteToPhpFile(dataSource As Range, fileName As String, isFor As Boolean)

    Dim total As Integer
    Dim fields As Integer
    Dim objStream As Object
    Dim i As Integer
    Dim j As Integer
    
    If Not isFor Then _
        Exit Sub

'   Write temp file
    total = dataSource.Columns.Count
    fields = dataSource.Rows.Count
    
    Set objStream = CreateObject("ADODB.Stream")
    With objStream
        .Type = 2
        .Charset = "UTF-8"
        .Open
        
        .WriteText "<?php" & vbNewLine & "return array("
        For i = 4 To fields
            If Not dataSource(i, 1).Value = "" Then
                .WriteText vbNewLine & vbTab & "'" & dataSource(i, 1) & "' => array(" & vbNewLine
                For j = 1 To total
                    .WriteText vbTab & vbTab & "'" & dataSource(2, j) & "' => "
                    .WriteText WriteData(dataSource(i, j), dataSource(3, j), "php")
                    .WriteText IIf(j = total, "", ",") & vbNewLine
                Next j
                .WriteText vbTab & ")" & IIf(i = fields, "", ",")
            End If
        Next i
        .WriteText vbNewLine & ");"
        
'        .WriteText IIf(fields > 4, "[", "")
'
'        For i = 4 To fields
'            If Not dataSource(i, 1).Value = "" Then
'                .WriteText "{"
'                For j = 1 To total
'                    .WriteText """" & dataSource(2, j) & """:"
'                    .WriteText WriteData(dataSource(i, j), dataSource(3, j))
'                    .WriteText IIf(j = total, "", ",")
'                Next j
'                .WriteText "}" & IIf(i = fields, "", ",")
'            End If
'        Next i
'
'        .WriteText IIf(fields > 4, "]", "")
        .SaveToFile ActiveWorkbook.FullName & ".php"
    End With
    Set objStream = Nothing
    
    RemoveBOM readFile:=ActiveWorkbook.FullName & ".php", _
              writeFile:=fileName & ".php"
    Kill ActiveWorkbook.FullName & ".php"

End Sub

Sub ToLua()    'Create UTF-8 file

    Dim DataRange As Range
    Dim NameRef As Worksheet
    Dim XlsxNameRange As Range
    Dim JsonNameRange As Range
    Dim ForServerRange As Range
    Dim ForClientRange As Range
    Dim ForEditorRange As Range
    
    Dim workFile As String
    Dim splitName() As String
    Dim fileNamePos As Integer
    Dim fileName As String
    Dim serverName As String
    Dim clientName As String
    Dim editorName As String
    Dim isRefOpen As Boolean
    
    Dim isForClient As Boolean
    Dim isForServer As Boolean
    Dim isForEditor As Boolean
    Dim fso As Object       'FileSystemObject
    
    Set fso = CreateObject("Scripting.FileSystemObject")
    isSuccess = SuccessMark.NotFinished
    
'   Set data range
    If CheckFormat(ActiveWorkbook.Name, ".xlsx") = False Then
        MsgBox prompt:="非法表格！", _
               Buttons:=vbOKOnly + vbExclamation, _
               Title:="WARNING"
        Exit Sub
    End If
    
    If CheckSheetExist("输出") = False Then
        MsgBox prompt:="找不到""输出""表！", _
               Buttons:=vbOKOnly + vbExclamation, _
               Title:="WARNING"
        isSuccess = SuccessMark.NoOutputSheet
        Exit Sub
    End If
    
    workFile = ActiveWorkbook.Name
    ActiveWorkbook.Worksheets("输出").UsedRange.ClearFormats
    Set DataRange = ActiveWorkbook.Worksheets("输出").UsedRange

'   Check if folders exist
    serverFolder = Replace(ActiveWorkbook.Path, "Design\Config", "Server\Http\Config\")
    clientFolder = ActiveWorkbook.Path & "\Client\"
    editorFolder = ActiveWorkbook.Path & "\Editor\"
    
    
    If Not fso.FolderExists(serverFolder) Then _
        fso.CreateFolder serverFolder
    If Not fso.FolderExists(clientFolder) Then _
        fso.CreateFolder clientFolder
    If Not fso.FolderExists(editorFolder) Then _
        fso.CreateFolder editorFolder
    
    isRefOpen = True
    If CheckOpen("表名对照.xlsm") = False Then
        Workbooks.Open ActiveWorkbook.Path & "\表名对照.xlsm"
        isRefOpen = False
    End If
    
    Set NameRef = Workbooks("表名对照.xlsm").Worksheets("表名对照")
    Set XlsxNameRange = NameRef.Range("A:A")
    Set JsonNameRange = NameRef.Range("B:B")
    Set ForServerRange = NameRef.Range("C:C")
    Set ForClientRange = NameRef.Range("D:D")
    Set ForEditorRange = NameRef.Range("E:E")
    
    
'   Get file name
    Workbooks(workFile).Activate
    splitName = Split(ActiveWorkbook.Name, ".")
    
    If XlsxNameRange.Find(what:=splitName(0), LookAt:=xlWhole) Is Nothing Then
        MsgBox prompt:="未找到表名！", _
               Buttons:=vbOKOnly + vbExclamation, _
               Title:="WARNING"
        isSuccess = SuccessMark.NoOutputFilename
        Exit Sub
    End If
    
    fileNamePos = XlsxNameRange.Find(what:=splitName(0), LookIn:=xlValues, LookAt:=xlWhole).Row
    fileName = JsonNameRange(fileNamePos, 1)
    serverName = serverFolder & fileName
    clientName = clientFolder & fileName
    editorName = editorFolder & fileName
    
    isForServer = ForServerRange(fileNamePos, 1)
    isForClient = ForClientRange(fileNamePos, 1)
    'isForEditor = ForEditorRange(fileNamePos, 1)
    
'   Delete old files
    If fso.FileExists(ActiveWorkbook.FullName & ".lua.txt") Then _
        Kill ActiveWorkbook.FullName & ".lua.txt"
    If fso.FileExists(serverName & ".lua.txt") Then _
        Kill serverName & ".lua.txt"
    If fso.FileExists(clientName & ".lua.txt") Then _
        Kill clientName & ".lua.txt"
    If fso.FileExists(editorName & ".lua.txt") Then _
        Kill editorName & ".lua.txt"

    
'   Write to files
'    WriteToLuaFile dataSource:=DataRange, _
'                   fileName:=serverName, _
'                   configName:=fileName, _
'                   isFor:=isForServer
    WriteToLuaFile dataSource:=DataRange, _
                   fileName:=clientName, _
                   configName:=fileName, _
                   isFor:=isForClient
                   
    WriteToCSFile dataSource:=DataRange, _
                   fileName:=clientName, _
                   configName:=fileName, _
                   isFor:=isForClient
                   
'    WriteToLuaFile dataSource:=DataRange, _
'                   fileName:=editorName, _
'                   configName:=fileName, _
'                   isFor:=isForEditor
                        
'   Mark as successful
    isSuccess = SuccessMark.Successful
    
    If Not isAll Then
        OutputFileLists
        If Not isRefOpen Then _
            Workbooks("表名对照.xlsm").Close savechanges:=True
        MsgBox prompt:="完成！", _
               Buttons:=vbOKOnly + vbInformation, _
               Title:="INFORMATION"
    End If

End Sub

Sub WriteToLuaFile(dataSource As Range, fileName As String, configName As String, isFor As Boolean)

    Dim totalColumns As Integer
    Dim totalRows As Integer
    Dim objStream As Object
    Dim i As Integer
    Dim sheeti As Integer
    Dim j As Integer

    If Not isFor Then _
        Exit Sub

'   Write temp file
    totalColumns = dataSource.Columns.Count
    totalRows = dataSource.Rows.Count

    Set objStream = CreateObject("ADODB.Stream")
    With objStream
        .Type = 2
        .Charset = "UTF-8"
        .Open
        
' 注译
    .WriteText "--[["
     
        If Not dataSource(1, 1).Text = "" Then
            For j = 2 To totalColumns
                .WriteText vbNewLine
                .WriteText vbTab & dataSource(1, j)
            Next j
        End If
    .WriteText vbNewLine
    .WriteText "]]"
    
    
    ' 包含文件
    .WriteText vbNewLine
    If Not dataSource(2, 1).Text = "" Then
        For j = 2 To totalColumns
            .WriteText vbNewLine
            .WriteText dataSource(2, j)
        Next j
    End If
         
    .WriteText vbNewLine
   
   
    ' 导出表名
    .WriteText vbNewLine
    If Not dataSource(3, 1).Text = "" Then
        For sheeti = 2 To totalColumns
        
        
            configName = dataSource(3, sheeti)
            
            Dim sheetDataRange As Range
            Set sheetDataRange = ActiveWorkbook.Worksheets(configName).UsedRange
            
            Dim ColumnsCount As Integer
            Dim RowsCount As Integer
            Dim idName As String
            idName = ""
    
            ColumnsCount = sheetDataRange.Columns.Count
            RowsCount = sheetDataRange.Rows.Count
               
            .WriteText configName & "={"
            
            ' 从第四行开始读取
            For i = 4 To RowsCount
            
                '第一列不为空，以第一列为Key
                If Not sheetDataRange(i, 1).Text = "" Then
                
                    '有子表
                    If sheetDataRange(3, 2).Text = "subid" Then
                    
                        '一级索引
                        If idName <> sheetDataRange(i, 1) Then
                            idName = sheetDataRange(i, 1)
                            
                            If sheetDataRange(3, 1).Text = "string" Then
                                .WriteText vbNewLine & vbTab & "[" & """" & idName & """" & "]={" & vbNewLine
                            Else
                                .WriteText vbNewLine & vbTab & "[" & idName & "]={" & vbNewLine
                            End If
                    
                        End If
                    
                    
                        .WriteText vbNewLine & vbTab & vbTab & "[" & sheetDataRange(i, 2) & "]={" & vbNewLine
                        
                        For j = 1 To ColumnsCount
                            .WriteText vbTab & vbTab & vbTab & sheetDataRange(2, j) & "="
                            .WriteText WriteData(sheetDataRange(i, j), sheetDataRange(3, j), "lua")
                            .WriteText IIf(j = ColumnsCount, "", ",") & vbNewLine
                        Next j
                        
                        .WriteText vbTab & vbTab & "}" & IIf(i = RowsCount, "", ",")
                        
                        
                        '子表结束
                        If idName <> sheetDataRange(i + 1, 1) Then
                            .WriteText vbNewLine
                            .WriteText vbTab & "},"
                        
                        End If
                    
                    '有枚举子表
                    ElseIf sheetDataRange(2, 1).Text = "enum" Then
                    
                        '枚举
                        Dim enumName As String
                        enumName = sheetDataRange(i, 2)
                        
                         If Not sheetDataRange(i, 3).Text = "" Then
                             .WriteText vbNewLine & vbTab & enumName & "=" & sheetDataRange(i, 3).Text & IIf(i = RowsCount, "", ",")
                         
                         Else
                                .WriteText vbNewLine & vbTab & enumName & "=" & (i - 3) & IIf(i = RowsCount, "", ",")
                         End If
                        '.WriteText vbNewLine & vbTab & "[" & """" & idName & """" & "]={" & vbNewLine
                        
                        
                        
                  
                    
                        
                        
                    '无子表
                    Else
                    
                        idName = sheetDataRange(i, 1)
                            
                        If sheetDataRange(3, 1).Text = "string" Then
                            .WriteText vbNewLine & vbTab & "[" & """" & idName & """" & "]={" & vbNewLine
                        Else
                            .WriteText vbNewLine & vbTab & "[" & idName & "]={" & vbNewLine
                        End If
                     
                        For j = 1 To ColumnsCount
                            .WriteText vbTab & vbTab & sheetDataRange(2, j) & "="
                            .WriteText WriteData(sheetDataRange(i, j), sheetDataRange(3, j), "lua")
                            .WriteText IIf(j = ColumnsCount, "", ",") & vbNewLine
                        Next j
                        
                        .WriteText vbNewLine
                        .WriteText vbTab & "}" & IIf(i = RowsCount, "", ",")
                       
                    End If
                    
                   
                    
                '第一列为空
                Else
                    .WriteText vbNewLine
                     For j = 2 To ColumnsCount
                        .WriteText vbTab & sheetDataRange(2, j) & "="
                        .WriteText WriteData(sheetDataRange(i, j), sheetDataRange(3, j), "lua")
                        .WriteText IIf(j = ColumnsCount, "", ",") & vbNewLine
                     Next j
                    .WriteText vbTab & IIf(i = RowsCount, "", ",")
                 
                End If
            Next i
        .WriteText vbNewLine & "}"
        .WriteText vbNewLine
        .WriteText vbNewLine
        
        Next sheeti
    End If
         
    .WriteText vbNewLine







    .SaveToFile ActiveWorkbook.FullName & ".lua.txt"
    End With
    Set objStream = Nothing

    RemoveBOM readFile:=ActiveWorkbook.FullName & ".lua.txt", _
              writeFile:=fileName & ".lua.txt"
    Kill ActiveWorkbook.FullName & ".lua.txt"



End Sub


Sub WriteToCSFile(dataSource As Range, fileName As String, configName As String, isFor As Boolean)

    Dim totalColumns As Integer
    Dim totalRows As Integer
    Dim objStream As Object
    Dim i As Integer
    Dim sheeti As Integer
    Dim j As Integer

    If Not isFor Then _
        Exit Sub
    
    
'   Write temp file
    totalColumns = dataSource.Columns.Count
    totalRows = dataSource.Rows.Count
    
    If Not dataSource(4, 1).Text = "导出cs" Then
        Exit Sub
    End If
    
    Dim csFileName As String
    csFileName = dataSource(4, 2).Text
    
    Set objStream = CreateObject("ADODB.Stream")
    With objStream
        .Type = 2
        .Charset = "UTF-8"
        .Open
        
     
    
    ' 包含头文件
    .WriteText vbNewLine
    If Not dataSource(2, 1).Text = "" Then
            .WriteText "using System;"
            .WriteText "using System;"
            .WriteText "using System;"
    End If
         
    .WriteText vbNewLine
   
   
    ' 导出C# 文件
    .WriteText vbNewLine
    If Not dataSource(3, 1).Text = "" Then
        For sheeti = 2 To totalColumns
        
        
            configName = dataSource(3, sheeti)
            
            Dim sheetDataRange As Range
            Set sheetDataRange = ActiveWorkbook.Worksheets(configName).UsedRange
            
            Dim ColumnsCount As Integer
            Dim RowsCount As Integer
            Dim idName As String
            idName = ""
    
            ColumnsCount = sheetDataRange.Columns.Count
            RowsCount = sheetDataRange.Rows.Count
            
            If sheetDataRange(1, 2).Text = "tocs" Then
                .WriteText "public enum " & configName & "{"
                .WriteText vbNewLine
                .WriteText vbTab & "NONE = 0, "
            End If
            

            
              ' 从第四行开始读取
            For i = 4 To RowsCount
            
            
                '第一列不为空，以第一列为Key
                If Not sheetDataRange(i, 1).Text = "" And sheetDataRange(1, 2).Text = "tocs" Then
                
                    '枚举
                    Dim enumName As String
                    enumName = sheetDataRange(i, 2)
                    
                    '枚举值
                    Dim enumValue As String
                    enumValue = i - 3
                    
                    If Not sheetDataRange(i, 3).Text = "" Then
                      enumValue = sheetDataRange(i, 3)
                    End If
                
                    .WriteText vbNewLine & vbTab & enumName & "=" & enumValue & IIf(i = RowsCount, "", ",")
                        
                  
                End If
                
             Next i
           
            If sheetDataRange(1, 2).Text = "tocs" Then
              .WriteText vbNewLine & "}"
            End If
            
            .WriteText vbNewLine
            .WriteText vbNewLine
        
        Next sheeti
    End If
         
    .WriteText vbNewLine
      
    
    .SaveToFile ActiveWorkbook.FullName & ".cs"
    End With
    Set objStream = Nothing

    RemoveBOM readFile:=ActiveWorkbook.FullName & ".cs", _
              writeFile:=clientFolder & csFileName & ".cs"
    Kill ActiveWorkbook.FullName & ".cs"
    
    

End Sub
    
Sub RemoveBOM(readFile As String, writeFile As String)      'Remove BOM

    Dim ReadIntFileNum As Integer
    Dim WriteIntFileNum As Integer
    Dim fileByte As Byte

    ReadIntFileNum = FreeFile()
    WriteIntFileNum = FreeFile() + 1

    Open readFile For Binary As #ReadIntFileNum
    Open writeFile For Binary As #WriteIntFileNum

    Seek #ReadIntFileNum, 4
    Do While Loc(ReadIntFileNum) < LOF(ReadIntFileNum)
        Get #ReadIntFileNum, , fileByte
        Put #WriteIntFileNum, , fileByte
    Loop

    Close #ReadIntFileNum
    Close #WriteIntFileNum
    
End Sub

Public Sub AllToConfig() 'Output all .xlsx files to .json/.lua.txt files
    
    Dim workPath As String
    Dim fileName As String
    Dim fileNameArr As Object
    Dim i As Integer
    Dim failureLog As String
    Dim nameRefOpen As Boolean
    Dim fileOpen As Boolean
    Dim fileCount As Integer
    Dim fileDone As Integer
    
    If Application.ScreenUpdating = True Then _
        Application.ScreenUpdating = False
    
    workPath = ActiveWorkbook.Path & "\"
    isAll = True
    failureLog = ""
    nameRefOpen = True
    Set fileNameArr = CreateObject("System.Collections.ArrayList")
    Application.StatusBar = "准备..."
    
    If CheckOpen("表名对照.xlsm") = False Then
        Workbooks.Open fileName:=workPath & "表名对照.xlsm", _
                       UpdateLinks:=3
        nameRefOpen = False
    End If
    
    fileCount = WorksheetFunction.CountA(Workbooks("表名对照.xlsm").Worksheets("表名对照").Range("A:A")) - 1
    fileDone = 0
    fileName = Dir(workPath)
    Do While Not fileName = ""
        If CheckFormat(fileName, ".xlsx") = True Then
            fileNameArr.Add fileName
        End If
        fileName = Dir
    Loop
        
    For i = 0 To fileNameArr.Count - 1
        fileName = fileNameArr(i)
        If CheckOpen(fileName) = True Then
            Workbooks(fileName).Activate
            fileOpen = True
        Else
            Workbooks.Open (workPath & fileName)
            fileOpen = False
        End If

        ToPhp
        ToLua
        If Not fileOpen Then _
            Workbooks(fileName).Close savechanges:=False
        If isSuccess = SuccessMark.Successful Then
            fileDone = fileDone + 1
            Application.StatusBar = fileDone & "/" & fileCount & "  " & fileName
        Else
            failureLog = failureLog & _
                         IIf(failureLog = "", "", vbNewLine) & _
                         WriteFailureLog(fileName, isSuccess)
        End If
    Next i
            
    If nameRefOpen = False Then _
        Workbooks("表名对照.xlsm").Close savechanges:=True
    isAll = False
    
    OutputFileLists
    
    If Application.ScreenUpdating = False Then _
        Application.ScreenUpdating = True
    If Not failureLog = "" Then _
        Debug.Print failureLog
    MsgBox prompt:="输出完成！" & vbNewLine & vbNewLine & failureLog, _
           Buttons:=vbOKOnly + vbInformation, _
           Title:="INFORMATION"
    Application.StatusBar = ""
        
End Sub

Function WriteFailureLog(fileName As String, isSuccess As SuccessMark) As String    'Write failure log

    Select Case isSuccess
        Case SuccessMark.NotFinished
            WriteFailureLog = fileName & " : 未完成输出"
        Case SuccessMark.Successful
            WriteFailureLog = ""
        Case SuccessMark.NoOutputSheet
            WriteFailureLog = fileName & " : 找不到输出表"
        Case SuccessMark.NoOutputFilename
            WriteFailureLog = fileName & " : 找不到输出表名"
    End Select
    
End Function

Function WriteData(data As Range, dataType As String, fileType As String)
    
    Dim mark As String
    
    Select Case fileType
        Case "php"
            mark = "'"
        Case "lua"
            mark = """"
    End Select
    
    If dataType = "string" Then
        WriteData = mark & IIf(data = 0, "", data) & mark
    Else    'Numeric value should not incluede quotation marks
            'Numeric value should be 0 instead of ""
            'Float number should not be presented as ".XX"
        If data = "" Then
            WriteData = "0"
        ElseIf data Like ".*" Then
            WriteData = "0" & data
        Else
            WriteData = data
        End If
    End If
    
End Function

Sub OutputFileList(fileType As String)  'Output file list of fileType
    
    Dim workPath As String
    Dim fileName As String
    Dim OutputRange As Range
    Dim i As Integer
    
    Select Case fileType
        Case "server"
            workPath = serverFolder
            Set OutputRange = Workbooks("表名对照.xlsm").Worksheets("配置表清单").Range("A:A")
        Case "client"
            workPath = clientFolder
            Set OutputRange = Workbooks("表名对照.xlsm").Worksheets("配置表清单").Range("B:B")
        Case "editor"
            workPath = editorFolder
            Set OutputRange = Workbooks("表名对照.xlsm").Worksheets("配置表清单").Range("C:C")
    End Select
    
    OutputRange.ClearContents
    OutputRange(1, 1) = fileType
    
    fileName = Dir(workPath)
    i = 2
    Do While Not fileName = ""
        OutputRange(i, 1) = Replace(fileName, ".json", "")
        fileName = Dir
        i = i + 1
    Loop
    
    OutputRange.EntireColumn.AutoFit
    Workbooks("表名对照.xlsm").Worksheets("配置表清单").UsedRange.Borders.LineStyle = xlContinuous

End Sub

Sub OutputFileLists()   'Output all file lists
    
    OutputFileList "server"
    OutputFileList "client"
    OutputFileList "editor"
    
End Sub

Function CheckOpen(fileFullName As String) As Boolean   'Check if a file is open
    
    Dim book As Workbook
    
    For Each book In Workbooks
        If book.Name = fileFullName Then
            CheckOpen = True
            Exit Function
        End If
    Next book
    
    CheckOpen = False
    
End Function

Function CheckFormat(fileName As String, format) As Boolean     'Check a file's format
    
    If fileName Like "*" & format Then
        CheckFormat = True
    Else
        CheckFormat = False
    End If
    
End Function

Function CheckSheetExist(sheetName As String) As Boolean    'Check if a sheet exists
    
    Dim sheet As Worksheet

    For Each sheet In ActiveWorkbook.Worksheets
        If sheet.Name = sheetName Then
            CheckSheetExist = True
            Exit Function
        End If
    Next sheet
    
    CheckSheetExist = False
    
End Function
