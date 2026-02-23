<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSettings
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.BtnClose = New System.Windows.Forms.Button()
        Me.settGr1 = New System.Windows.Forms.GroupBox()
        Me.cbMin = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cbMaj = New System.Windows.Forms.CheckBox()
        Me.radOrientT = New System.Windows.Forms.RadioButton()
        Me.radOrientW = New System.Windows.Forms.RadioButton()
        Me.settGr2 = New System.Windows.Forms.GroupBox()
        Me.cbVizSim = New System.Windows.Forms.CheckBox()
        Me.cbVizSubs = New System.Windows.Forms.CheckBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cbVizRels = New System.Windows.Forms.CheckBox()
        Me.cbVizFG = New System.Windows.Forms.CheckBox()
        Me.cbVizFund = New System.Windows.Forms.CheckBox()
        Me.lblOutput = New System.Windows.Forms.Label()
        Me.settGr1.SuspendLayout()
        Me.settGr2.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnClose
        '
        Me.BtnClose.Location = New System.Drawing.Point(137, 434)
        Me.BtnClose.Name = "BtnClose"
        Me.BtnClose.Size = New System.Drawing.Size(116, 29)
        Me.BtnClose.TabIndex = 0
        Me.BtnClose.Text = "Close"
        Me.BtnClose.UseVisualStyleBackColor = True
        '
        'settGr1
        '
        Me.settGr1.Controls.Add(Me.cbMin)
        Me.settGr1.Controls.Add(Me.Label1)
        Me.settGr1.Controls.Add(Me.cbMaj)
        Me.settGr1.Controls.Add(Me.radOrientT)
        Me.settGr1.Controls.Add(Me.radOrientW)
        Me.settGr1.Location = New System.Drawing.Point(12, 12)
        Me.settGr1.Name = "settGr1"
        Me.settGr1.Size = New System.Drawing.Size(349, 95)
        Me.settGr1.TabIndex = 1
        Me.settGr1.TabStop = False
        Me.settGr1.Text = "Settings:"
        '
        'cbMin
        '
        Me.cbMin.AutoSize = True
        Me.cbMin.Location = New System.Drawing.Point(147, 47)
        Me.cbMin.Name = "cbMin"
        Me.cbMin.Size = New System.Drawing.Size(202, 20)
        Me.cbMin.TabIndex = 9
        Me.cbMin.Text = "Emphasize minor (dim Major)"
        Me.cbMin.UseVisualStyleBackColor = True
        Me.cbMin.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(102, 16)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "App Orientation:"
        '
        'cbMaj
        '
        Me.cbMaj.AutoSize = True
        Me.cbMaj.Location = New System.Drawing.Point(147, 21)
        Me.cbMaj.Name = "cbMaj"
        Me.cbMaj.Size = New System.Drawing.Size(202, 20)
        Me.cbMaj.TabIndex = 8
        Me.cbMaj.Text = "Emphasize Major (dim minor)"
        Me.cbMaj.UseVisualStyleBackColor = True
        Me.cbMaj.Visible = False
        '
        'radOrientT
        '
        Me.radOrientT.AutoSize = True
        Me.radOrientT.Checked = True
        Me.radOrientT.Location = New System.Drawing.Point(15, 37)
        Me.radOrientT.Name = "radOrientT"
        Me.radOrientT.Size = New System.Drawing.Size(51, 20)
        Me.radOrientT.TabIndex = 1
        Me.radOrientT.TabStop = True
        Me.radOrientT.Text = "Tall"
        Me.radOrientT.UseVisualStyleBackColor = True
        '
        'radOrientW
        '
        Me.radOrientW.AutoSize = True
        Me.radOrientW.Location = New System.Drawing.Point(15, 60)
        Me.radOrientW.Name = "radOrientW"
        Me.radOrientW.Size = New System.Drawing.Size(60, 20)
        Me.radOrientW.TabIndex = 0
        Me.radOrientW.Text = "Wide"
        Me.radOrientW.UseVisualStyleBackColor = True
        '
        'settGr2
        '
        Me.settGr2.Controls.Add(Me.cbVizSim)
        Me.settGr2.Controls.Add(Me.cbVizSubs)
        Me.settGr2.Controls.Add(Me.Label2)
        Me.settGr2.Controls.Add(Me.cbVizRels)
        Me.settGr2.Controls.Add(Me.cbVizFG)
        Me.settGr2.Controls.Add(Me.cbVizFund)
        Me.settGr2.Location = New System.Drawing.Point(12, 118)
        Me.settGr2.Name = "settGr2"
        Me.settGr2.Size = New System.Drawing.Size(349, 216)
        Me.settGr2.TabIndex = 2
        Me.settGr2.TabStop = False
        Me.settGr2.Text = "Visual Settings:"
        '
        'cbVizSim
        '
        Me.cbVizSim.AutoSize = True
        Me.cbVizSim.Location = New System.Drawing.Point(70, 178)
        Me.cbVizSim.Name = "cbVizSim"
        Me.cbVizSim.Size = New System.Drawing.Size(169, 20)
        Me.cbVizSim.TabIndex = 7
        Me.cbVizSim.Text = "Combine Similar Colors"
        Me.cbVizSim.UseVisualStyleBackColor = True
        '
        'cbVizSubs
        '
        Me.cbVizSubs.AutoSize = True
        Me.cbVizSubs.Location = New System.Drawing.Point(34, 145)
        Me.cbVizSubs.Name = "cbVizSubs"
        Me.cbVizSubs.Size = New System.Drawing.Size(172, 20)
        Me.cbVizSubs.TabIndex = 5
        Me.cbVizSubs.Text = "Subsets (Light Oranges)"
        Me.cbVizSubs.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(132, 16)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Chord Quality Colors:"
        '
        'cbVizRels
        '
        Me.cbVizRels.AutoSize = True
        Me.cbVizRels.Location = New System.Drawing.Point(34, 115)
        Me.cbVizRels.Name = "cbVizRels"
        Me.cbVizRels.Size = New System.Drawing.Size(148, 20)
        Me.cbVizRels.TabIndex = 2
        Me.cbVizRels.Text = "Relationship (Reds)"
        Me.cbVizRels.UseVisualStyleBackColor = True
        '
        'cbVizFG
        '
        Me.cbVizFG.AutoSize = True
        Me.cbVizFG.Location = New System.Drawing.Point(34, 85)
        Me.cbVizFG.Name = "cbVizFG"
        Me.cbVizFG.Size = New System.Drawing.Size(207, 20)
        Me.cbVizFG.TabIndex = 1
        Me.cbVizFG.Text = "Functional Grade (Light Blues)"
        Me.cbVizFG.UseVisualStyleBackColor = True
        '
        'cbVizFund
        '
        Me.cbVizFund.AutoSize = True
        Me.cbVizFund.Location = New System.Drawing.Point(34, 55)
        Me.cbVizFund.Name = "cbVizFund"
        Me.cbVizFund.Size = New System.Drawing.Size(191, 20)
        Me.cbVizFund.TabIndex = 0
        Me.cbVizFund.Text = "Fundamentals (Dark Blues)"
        Me.cbVizFund.UseVisualStyleBackColor = True
        '
        'lblOutput
        '
        Me.lblOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblOutput.Font = New System.Drawing.Font("Arial", 10.2!)
        Me.lblOutput.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Assertive
        Me.lblOutput.Location = New System.Drawing.Point(27, 337)
        Me.lblOutput.Name = "lblOutput"
        Me.lblOutput.Size = New System.Drawing.Size(318, 94)
        Me.lblOutput.TabIndex = 4
        Me.lblOutput.Text = "Descriptions of Chord Quality"
        Me.lblOutput.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FrmSettings
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(394, 499)
        Me.ControlBox = False
        Me.Controls.Add(Me.settGr2)
        Me.Controls.Add(Me.settGr1)
        Me.Controls.Add(Me.lblOutput)
        Me.Controls.Add(Me.BtnClose)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSettings"
        Me.ShowInTaskbar = False
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmSettings"
        Me.TopMost = True
        Me.settGr1.ResumeLayout(False)
        Me.settGr1.PerformLayout()
        Me.settGr2.ResumeLayout(False)
        Me.settGr2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents BtnClose As Button
    Friend WithEvents settGr1 As GroupBox
    Friend WithEvents settGr2 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents radOrientT As RadioButton
    Friend WithEvents radOrientW As RadioButton
    Friend WithEvents cbVizRels As CheckBox
    Friend WithEvents cbVizFG As CheckBox
    Friend WithEvents cbVizFund As CheckBox
    Friend WithEvents cbVizSubs As CheckBox
    Friend WithEvents lblOutput As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents cbVizSim As CheckBox
    Friend WithEvents cbMin As CheckBox
    Friend WithEvents cbMaj As CheckBox
End Class
