<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Public Class Form1
    Const ITERATIONS = 500000

    Private Sub Bt_Late_Click(ByVal sender As System.Object,
                              ByVal e As System.EventArgs) Handles Bt_Late.Click
        ' Пример позднего связывания
        Dim obj As Object
        Dim i As Long
        Dim Start As DateTime = DateTime.Now
        ' Создание объекта с указанным ProgId
        obj = CreateObject("TKP3_AutoSvr.CoMyMath.1")
        txtResult.Text = obj.Add(txtOp1.Text, txtOp2.Text)
        For i = 1 To ITERATIONS
            obj.Add(txtOp1.Text, txtOp2.Text)
        Next
        txtTime1.Text = (DateTime.Now - Start).TotalSeconds
        obj = Nothing
    End Sub

    Private Sub Bt_ID_Click(ByVal sender As System.Object,
                            ByVal e As System.EventArgs) Handles Bt_ID.Click
        ' Пример ID-связывания
        Dim obj As TKP3AutoSvrLib.CoMyMath ' указание на TypeLib
        Dim i As Long
        Dim Start As DateTime = DateTime.Now
        obj = New TKP3AutoSvrLib.CoMyMath
        txtResult.Text = obj.Add(txtOp1.Text, txtOp2.Text)
        For i = 1 To ITERATIONS
            obj.Add(txtOp1.Text, txtOp2.Text)
        Next
        txtTime2.Text = (DateTime.Now - Start).TotalSeconds
    End Sub

    Private Sub Bt_vtbl_Click(ByVal sender As System.Object,
                              ByVal e As System.EventArgs) Handles Bt_vtbl.Click
        ' Пример связывания через vtbl (очень раннего связывания)
        Dim i As Long
        Dim obj As New TKP3AutoSvrLib.CoMyMath
        Dim Start As DateTime = DateTime.Now
        txtResult.Text = obj.Add(txtOp1.Text, txtOp2.Text)
        For i = 1 To ITERATIONS
            obj.Add(txtOp1.Text, txtOp2.Text)
        Next
        txtTime3.Text = (DateTime.Now - Start).TotalSeconds
    End Sub

    Private Sub Bt_Fn03_Click(ByVal sender As System.Object,
                              ByVal e As System.EventArgs) Handles Bt_Fn03.Click
        ' Проверка индивидуального задания (вариант 3)
        Dim fn As New TKP3AutoSvrLib.CoFn03
        MessageBox.Show("Fun31(2.5, 3.7) = " & fn.Fun31(2.5, 3.7) & vbCrLf &
                        "Fun32(4, 5, 6) = " & fn.Fun32(4, 5, 6) & vbCrLf &
                        "Fun33(7) = " & fn.Fun33(7))
    End Sub
End Class