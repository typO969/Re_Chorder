<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmChange
		Inherits System.Windows.Forms.Form

		'Form overrides dispose to clean up the component list.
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

		'Required by the Windows Form Designer
		Private components As System.ComponentModel.IContainer

		'NOTE: The following procedure is required by the Windows Form Designer
		'It can be modified using the Windows Form Designer.  
		'Do not modify it using the code editor.
		<System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.tbpTrans = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtInput = New System.Windows.Forms.TextBox()
        Me.cmbInputKey = New System.Windows.Forms.ComboBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtOutput = New System.Windows.Forms.TextBox()
        Me.cmbOutKey = New System.Windows.Forms.ComboBox()
        Me.ButChange = New System.Windows.Forms.Button()
        Me.tbpNegs = New System.Windows.Forms.TabPage()
        Me.comingSoon = New System.Windows.Forms.Label()
        Me.TabControl1.SuspendLayout()
        Me.tbpTrans.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.tbpNegs.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControl1
        '
        Me.TabControl1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.TabControl1.Controls.Add(Me.tbpTrans)
        Me.TabControl1.Controls.Add(Me.tbpNegs)
        Me.TabControl1.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.HotTrack = True
        Me.TabControl1.Location = New System.Drawing.Point(0, 4)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(487, 948)
        Me.TabControl1.TabIndex = 0
        '
        'tbpTrans
        '
        Me.tbpTrans.Controls.Add(Me.GroupBox1)
        Me.tbpTrans.Controls.Add(Me.GroupBox2)
        Me.tbpTrans.Location = New System.Drawing.Point(4, 33)
        Me.tbpTrans.Name = "tbpTrans"
        Me.tbpTrans.Padding = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tbpTrans.Size = New System.Drawing.Size(479, 911)
        Me.tbpTrans.TabIndex = 0
        Me.tbpTrans.Text = "Transpose"
        Me.tbpTrans.ToolTipText = "Change your chords between different keys."
        Me.tbpTrans.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.GroupBox1.Controls.Add(Me.txtInput)
        Me.GroupBox1.Controls.Add(Me.cmbInputKey)
        Me.GroupBox1.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Italic)
        Me.GroupBox1.Location = New System.Drawing.Point(-1, 11)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(1, 1, 1, 1)
        Me.GroupBox1.MaximumSize = New System.Drawing.Size(477, 365)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(1, 1, 1, 1)
        Me.GroupBox1.Size = New System.Drawing.Size(477, 365)
        Me.GroupBox1.TabIndex = 10
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Original Key:"
        '
        'txtInput
        '
        Me.txtInput.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.txtInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtInput.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.txtInput.Location = New System.Drawing.Point(11, 60)
        Me.txtInput.Margin = New System.Windows.Forms.Padding(1, 1, 1, 1)
        Me.txtInput.Multiline = True
        Me.txtInput.Name = "txtInput"
        Me.txtInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtInput.Size = New System.Drawing.Size(461, 297)
        Me.txtInput.TabIndex = 2
        Me.txtInput.Text = "Input Chords You Want to Change Here...."
        '
        'cmbInputKey
        '
        Me.cmbInputKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbInputKey.Font = New System.Drawing.Font("Consolas", 13.875!)
        Me.cmbInputKey.FormattingEnabled = True
        Me.cmbInputKey.Items.AddRange(New Object() {"G♭ / E♭m  6♭", "D♭ / B♭m  5♭", "A♭ / Fm   4♭", "E♭ / Cm   3♭", "B♭ / Gm   2♭", "F  / Dm   1♭", "C  / Am   -", "G  / Em   1♯", "D  / Bm   2♯", "A  / F♯m  3♯", "E  / C♯m  4♯", "B  / G♯m  5♯", "F♯ / D♯m  6♯", "C♯ / A#m  7♯"})
        Me.cmbInputKey.Location = New System.Drawing.Point(11, 23)
        Me.cmbInputKey.Margin = New System.Windows.Forms.Padding(1, 1, 1, 1)
        Me.cmbInputKey.MaxDropDownItems = 15
        Me.cmbInputKey.Name = "cmbInputKey"
        Me.cmbInputKey.Size = New System.Drawing.Size(448, 35)
        Me.cmbInputKey.TabIndex = 1
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.GroupBox2.Controls.Add(Me.txtOutput)
        Me.GroupBox2.Controls.Add(Me.cmbOutKey)
        Me.GroupBox2.Controls.Add(Me.ButChange)
        Me.GroupBox2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Italic)
        Me.GroupBox2.Location = New System.Drawing.Point(1, 378)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(1, 1, 1, 1)
        Me.GroupBox2.MaximumSize = New System.Drawing.Size(493, 449)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(1, 1, 1, 1)
        Me.GroupBox2.Size = New System.Drawing.Size(493, 449)
        Me.GroupBox2.TabIndex = 11
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Destination Key:"
        '
        'txtOutput
        '
        Me.txtOutput.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOutput.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.txtOutput.Location = New System.Drawing.Point(15, 95)
        Me.txtOutput.Margin = New System.Windows.Forms.Padding(1, 1, 1, 1)
        Me.txtOutput.Multiline = True
        Me.txtOutput.Name = "txtOutput"
        Me.txtOutput.ReadOnly = True
        Me.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtOutput.Size = New System.Drawing.Size(461, 342)
        Me.txtOutput.TabIndex = 5
        Me.txtOutput.Text = "Output Chords will Display Here...."
        Me.txtOutput.WordWrap = False
        '
        'cmbOutKey
        '
        Me.cmbOutKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbOutKey.Font = New System.Drawing.Font("Consolas", 13.875!)
        Me.cmbOutKey.FormattingEnabled = True
        Me.cmbOutKey.Items.AddRange(New Object() {"G♭ / E♭m  6♭", "D♭ / B♭m  5♭", "A♭ / Fm   4♭", "E♭ / Cm   3♭", "B♭ / Gm   2♭", "F  / Dm   1♭", "C  / Am   -", "G  / Em   1♯", "D  / Bm   2♯", "A  / F♯m  3♯", "E  / C♯m  4♯", "B  / G♯m  5♯", "F♯ / D♯m  6♯", "C♯ / A#m  7♯"})
        Me.cmbOutKey.Location = New System.Drawing.Point(9, 20)
        Me.cmbOutKey.Margin = New System.Windows.Forms.Padding(1, 1, 1, 1)
        Me.cmbOutKey.MaxDropDownItems = 15
        Me.cmbOutKey.Name = "cmbOutKey"
        Me.cmbOutKey.Size = New System.Drawing.Size(465, 35)
        Me.cmbOutKey.TabIndex = 3
        '
        'ButChange
        '
        Me.ButChange.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.ButChange.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.ButChange.Font = New System.Drawing.Font("Arial", 12.0!)
        Me.ButChange.Location = New System.Drawing.Point(9, 55)
        Me.ButChange.Name = "ButChange"
        Me.ButChange.Size = New System.Drawing.Size(465, 36)
        Me.ButChange.TabIndex = 4
        Me.ButChange.Text = "Transpose Chords"
        Me.ButChange.UseVisualStyleBackColor = True
        '
        'tbpNegs
        '
        Me.tbpNegs.Controls.Add(Me.comingSoon)
        Me.tbpNegs.Location = New System.Drawing.Point(4, 33)
        Me.tbpNegs.Name = "tbpNegs"
        Me.tbpNegs.Padding = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tbpNegs.Size = New System.Drawing.Size(479, 830)
        Me.tbpNegs.TabIndex = 1
        Me.tbpNegs.Text = "Negative Harmony"
        Me.tbpNegs.UseVisualStyleBackColor = True
        '
        'comingSoon
        '
        Me.comingSoon.AutoSize = True
        Me.comingSoon.Font = New System.Drawing.Font("Gobold Thin", 18.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.comingSoon.Location = New System.Drawing.Point(28, 125)
        Me.comingSoon.Name = "comingSoon"
        Me.comingSoon.Size = New System.Drawing.Size(506, 39)
        Me.comingSoon.TabIndex = 0
        Me.comingSoon.Text = "C o m i n g   S o o n e r  o  r  L a t e r . . . "
        Me.comingSoon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FrmChange
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(492, 864)
        Me.ControlBox = False
        Me.Controls.Add(Me.TabControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(1, 1, 1, 1)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(510, 911)
        Me.MinimizeBox = False
        Me.Name = "FrmChange"
        Me.Padding = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "(Zwitter! Zwitter!)"
        Me.TabControl1.ResumeLayout(False)
        Me.tbpTrans.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.tbpNegs.ResumeLayout(False)
        Me.tbpNegs.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TabControl1 As TabControl
	Friend WithEvents tbpTrans As TabPage
	Friend WithEvents GroupBox1 As GroupBox
	Friend WithEvents txtInput As TextBox
	Friend WithEvents cmbInputKey As ComboBox
	Friend WithEvents GroupBox2 As GroupBox
	Friend WithEvents txtOutput As TextBox
	Friend WithEvents cmbOutKey As ComboBox
	Friend WithEvents ButChange As Button
	Friend WithEvents tbpNegs As TabPage
	Friend WithEvents comingSoon As Label
End Class
