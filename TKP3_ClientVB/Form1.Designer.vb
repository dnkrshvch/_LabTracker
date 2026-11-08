'<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblOp1 = New System.Windows.Forms.Label()
        Me.lblOp2 = New System.Windows.Forms.Label()
        Me.lblResult = New System.Windows.Forms.Label()
        Me.lblTime1 = New System.Windows.Forms.Label()
        Me.lblTime2 = New System.Windows.Forms.Label()
        Me.lblTime3 = New System.Windows.Forms.Label()
        Me.txtOp1 = New System.Windows.Forms.TextBox()
        Me.txtOp2 = New System.Windows.Forms.TextBox()
        Me.txtResult = New System.Windows.Forms.TextBox()
        Me.txtTime1 = New System.Windows.Forms.TextBox()
        Me.txtTime2 = New System.Windows.Forms.TextBox()
        Me.txtTime3 = New System.Windows.Forms.TextBox()
        Me.Bt_Late = New System.Windows.Forms.Button()
        Me.Bt_ID = New System.Windows.Forms.Button()
        Me.Bt_vtbl = New System.Windows.Forms.Button()
        Me.Bt_Fn03 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblOp1
        '
        Me.lblOp1.AutoSize = True
        Me.lblOp1.Location = New System.Drawing.Point(20, 20)
        Me.lblOp1.Name = "lblOp1"
        Me.lblOp1.Text = "op1"
        '
        'lblOp2
        '
        Me.lblOp2.AutoSize = True
        Me.lblOp2.Location = New System.Drawing.Point(150, 20)
        Me.lblOp2.Name = "lblOp2"
        Me.lblOp2.Text = "op2"
        '
        'lblResult
        '
        Me.lblResult.AutoSize = True
        Me.lblResult.Location = New System.Drawing.Point(280, 20)
        Me.lblResult.Name = "lblResult"
        Me.lblResult.Text = "Result"
        '
        'lblTime1
        '
        Me.lblTime1.AutoSize = True
        Me.lblTime1.Location = New System.Drawing.Point(20, 100)
        Me.lblTime1.Name = "lblTime1"
        Me.lblTime1.Text = "Time 1"
        '
        'lblTime2
        '
        Me.lblTime2.AutoSize = True
        Me.lblTime2.Location = New System.Drawing.Point(150, 100)
        Me.lblTime2.Name = "lblTime2"
        Me.lblTime2.Text = "Time 2"
        '
        'lblTime3
        '
        Me.lblTime3.AutoSize = True
        Me.lblTime3.Location = New System.Drawing.Point(280, 100)
        Me.lblTime3.Name = "lblTime3"
        Me.lblTime3.Text = "Time 3"
        '
        'txtOp1
        '
        Me.txtOp1.Location = New System.Drawing.Point(20, 40)
        Me.txtOp1.Name = "txtOp1"
        Me.txtOp1.Size = New System.Drawing.Size(110, 22)
        Me.txtOp1.Text = "23"
        '
        'txtOp2
        '
        Me.txtOp2.Location = New System.Drawing.Point(150, 40)
        Me.txtOp2.Name = "txtOp2"
        Me.txtOp2.Size = New System.Drawing.Size(110, 22)
        Me.txtOp2.Text = "2"
        '
        'txtResult
        '
        Me.txtResult.Location = New System.Drawing.Point(280, 40)
        Me.txtResult.Name = "txtResult"
        Me.txtResult.Size = New System.Drawing.Size(110, 22)
        '
        'txtTime1
        '
        Me.txtTime1.Location = New System.Drawing.Point(20, 120)
        Me.txtTime1.Name = "txtTime1"
        Me.txtTime1.Size = New System.Drawing.Size(110, 22)
        '
        'txtTime2
        '
        Me.txtTime2.Location = New System.Drawing.Point(150, 120)
        Me.txtTime2.Name = "txtTime2"
        Me.txtTime2.Size = New System.Drawing.Size(110, 22)
        '
        'txtTime3
        '
        Me.txtTime3.Location = New System.Drawing.Point(280, 120)
        Me.txtTime3.Name = "txtTime3"
        Me.txtTime3.Size = New System.Drawing.Size(110, 22)
        '
        'Bt_Late
        '
        Me.Bt_Late.Location = New System.Drawing.Point(20, 150)
        Me.Bt_Late.Name = "Bt_Late"
        Me.Bt_Late.Size = New System.Drawing.Size(110, 28)
        Me.Bt_Late.Text = "Late binding"
        '
        'Bt_ID
        '
        Me.Bt_ID.Location = New System.Drawing.Point(150, 150)
        Me.Bt_ID.Name = "Bt_ID"
        Me.Bt_ID.Size = New System.Drawing.Size(110, 28)
        Me.Bt_ID.Text = "ID_binding"
        '
        'Bt_vtbl
        '
        Me.Bt_vtbl.Location = New System.Drawing.Point(280, 150)
        Me.Bt_vtbl.Name = "Bt_vtbl"
        Me.Bt_vtbl.Size = New System.Drawing.Size(110, 28)
        Me.Bt_vtbl.Text = "Vtbl_binding"
        '
        'Bt_Fn03
        '
        Me.Bt_Fn03.Location = New System.Drawing.Point(20, 200)
        Me.Bt_Fn03.Name = "Bt_Fn03"
        Me.Bt_Fn03.Size = New System.Drawing.Size(370, 28)
        Me.Bt_Fn03.Text = "Fn03 (variant 3)"
        '
        'Form1
        '
        Me.ClientSize = New System.Drawing.Size(420, 250)
        Me.Controls.Add(Me.lblOp1)
        Me.Controls.Add(Me.lblOp2)
        Me.Controls.Add(Me.lblResult)
        Me.Controls.Add(Me.lblTime1)
        Me.Controls.Add(Me.lblTime2)
        Me.Controls.Add(Me.lblTime3)
        Me.Controls.Add(Me.txtOp1)
        Me.Controls.Add(Me.txtOp2)
        Me.Controls.Add(Me.txtResult)
        Me.Controls.Add(Me.txtTime1)
        Me.Controls.Add(Me.txtTime2)
        Me.Controls.Add(Me.txtTime3)
        Me.Controls.Add(Me.Bt_Late)
        Me.Controls.Add(Me.Bt_ID)
        Me.Controls.Add(Me.Bt_vtbl)
        Me.Controls.Add(Me.Bt_Fn03)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblOp1 As System.Windows.Forms.Label
    Friend WithEvents lblOp2 As System.Windows.Forms.Label
    Friend WithEvents lblResult As System.Windows.Forms.Label
    Friend WithEvents lblTime1 As System.Windows.Forms.Label
    Friend WithEvents lblTime2 As System.Windows.Forms.Label
    Friend WithEvents lblTime3 As System.Windows.Forms.Label
    Friend WithEvents txtOp1 As System.Windows.Forms.TextBox
    Friend WithEvents txtOp2 As System.Windows.Forms.TextBox
    Friend WithEvents txtResult As System.Windows.Forms.TextBox
    Friend WithEvents txtTime1 As System.Windows.Forms.TextBox
    Friend WithEvents txtTime2 As System.Windows.Forms.TextBox
    Friend WithEvents txtTime3 As System.Windows.Forms.TextBox
    Friend WithEvents Bt_Late As System.Windows.Forms.Button
    Friend WithEvents Bt_ID As System.Windows.Forms.Button
    Friend WithEvents Bt_vtbl As System.Windows.Forms.Button
    Friend WithEvents Bt_Fn03 As System.Windows.Forms.Button
End Class