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
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.txtNegOutput = New System.Windows.Forms.TextBox()
        Me.ButNegative = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtNegInput = New System.Windows.Forms.TextBox()
        Me.cmbNegKey = New System.Windows.Forms.ComboBox()
        Me.tbpMels = New System.Windows.Forms.TabPage()
        Me.tbpProg = New System.Windows.Forms.TabPage()
        Me.TabControl1.SuspendLayout()
        Me.tbpTrans.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.tbpNegs.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControl1
        '
        Me.TabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TabControl1.Controls.Add(Me.tbpTrans)
        Me.TabControl1.Controls.Add(Me.tbpNegs)
        Me.TabControl1.Controls.Add(Me.tbpProg)
        Me.TabControl1.Controls.Add(Me.tbpMels)
        Me.TabControl1.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.HotTrack = True
        Me.TabControl1.Location = New System.Drawing.Point(1, 4)
        Me.TabControl1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(725, 866)
        Me.TabControl1.TabIndex = 0
        '
        'tbpTrans
        '
        Me.tbpTrans.Controls.Add(Me.GroupBox2)
        Me.tbpTrans.Controls.Add(Me.GroupBox1)
        Me.tbpTrans.Location = New System.Drawing.Point(4, 33)
        Me.tbpTrans.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.tbpTrans.Name = "tbpTrans"
        Me.tbpTrans.Size = New System.Drawing.Size(717, 829)
        Me.tbpTrans.TabIndex = 0
        Me.tbpTrans.Text = "Transpose"
        Me.tbpTrans.ToolTipText = "Change your chords between different keys."
        Me.tbpTrans.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.GroupBox1.Controls.Add(Me.txtInput)
        Me.GroupBox1.Controls.Add(Me.cmbInputKey)
        Me.GroupBox1.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Italic)
        Me.GroupBox1.Location = New System.Drawing.Point(-2, 1)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(1)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(1)
        Me.GroupBox1.Size = New System.Drawing.Size(722, 373)
        Me.GroupBox1.TabIndex = 10
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Original Key:"
        '
        'txtInput
        '
        Me.txtInput.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtInput.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.txtInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtInput.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.txtInput.Location = New System.Drawing.Point(11, 82)
        Me.txtInput.Margin = New System.Windows.Forms.Padding(1)
        Me.txtInput.Multiline = True
        Me.txtInput.Name = "txtInput"
        Me.txtInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtInput.Size = New System.Drawing.Size(705, 270)
        Me.txtInput.TabIndex = 2
        Me.txtInput.Text = "Input Chords You Want to Change Here...."
        '
        'cmbInputKey
        '
        Me.cmbInputKey.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbInputKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbInputKey.Font = New System.Drawing.Font("Consolas", 13.875!)
        Me.cmbInputKey.FormattingEnabled = True
        Me.cmbInputKey.Items.AddRange(New Object() {"G♭ / E♭m  6♭", "D♭ / B♭m  5♭", "A♭ / Fm   4♭", "E♭ / Cm   3♭", "B♭ / Gm   2♭", "F  / Dm   1♭", "C  / Am   -", "G  / Em   1♯", "D  / Bm   2♯", "A  / F♯m  3♯", "E  / C♯m  4♯", "B  / G♯m  5♯", "F♯ / D♯m  6♯", "C♯ / A#m  7♯"})
        Me.cmbInputKey.Location = New System.Drawing.Point(11, 33)
        Me.cmbInputKey.Margin = New System.Windows.Forms.Padding(1)
        Me.cmbInputKey.MaxDropDownItems = 15
        Me.cmbInputKey.Name = "cmbInputKey"
        Me.cmbInputKey.Size = New System.Drawing.Size(693, 35)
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
        Me.GroupBox2.Location = New System.Drawing.Point(1, 384)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(1)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(1)
        Me.GroupBox2.Size = New System.Drawing.Size(723, 449)
        Me.GroupBox2.TabIndex = 11
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Destination Key:"
        '
        'txtOutput
        '
        Me.txtOutput.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtOutput.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOutput.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.txtOutput.Location = New System.Drawing.Point(9, 113)
        Me.txtOutput.Margin = New System.Windows.Forms.Padding(1)
        Me.txtOutput.Multiline = True
        Me.txtOutput.Name = "txtOutput"
        Me.txtOutput.ReadOnly = True
        Me.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtOutput.Size = New System.Drawing.Size(702, 318)
        Me.txtOutput.TabIndex = 5
        Me.txtOutput.Text = "Output Chords will Display Here...."
        Me.txtOutput.WordWrap = False
        '
        'cmbOutKey
        '
        Me.cmbOutKey.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbOutKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbOutKey.Font = New System.Drawing.Font("Consolas", 13.875!)
        Me.cmbOutKey.FormattingEnabled = True
        Me.cmbOutKey.Items.AddRange(New Object() {"G♭ / E♭m  6♭", "D♭ / B♭m  5♭", "A♭ / Fm   4♭", "E♭ / Cm   3♭", "B♭ / Gm   2♭", "F  / Dm   1♭", "C  / Am   -", "G  / Em   1♯", "D  / Bm   2♯", "A  / F♯m  3♯", "E  / C♯m  4♯", "B  / G♯m  5♯", "F♯ / D♯m  6♯", "C♯ / A#m  7♯"})
        Me.cmbOutKey.Location = New System.Drawing.Point(9, 28)
        Me.cmbOutKey.Margin = New System.Windows.Forms.Padding(1)
        Me.cmbOutKey.MaxDropDownItems = 15
        Me.cmbOutKey.Name = "cmbOutKey"
        Me.cmbOutKey.Size = New System.Drawing.Size(687, 35)
        Me.cmbOutKey.TabIndex = 3
        '
        'ButChange
        '
        Me.ButChange.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButChange.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.ButChange.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ButChange.FlatAppearance.BorderSize = 2
        Me.ButChange.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.ButChange.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.ButChange.Font = New System.Drawing.Font("HelveticaNeueLT Std Med Ext", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButChange.Location = New System.Drawing.Point(9, 68)
        Me.ButChange.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.ButChange.Name = "ButChange"
        Me.ButChange.Size = New System.Drawing.Size(687, 36)
        Me.ButChange.TabIndex = 4
        Me.ButChange.Text = "Transpose Chords"
        Me.ButChange.UseVisualStyleBackColor = False
        '
        'tbpNegs
        '
        Me.tbpNegs.Controls.Add(Me.GroupBox4)
        Me.tbpNegs.Controls.Add(Me.GroupBox3)
        Me.tbpNegs.Location = New System.Drawing.Point(4, 33)
        Me.tbpNegs.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.tbpNegs.Name = "tbpNegs"
        Me.tbpNegs.Size = New System.Drawing.Size(717, 829)
        Me.tbpNegs.TabIndex = 1
        Me.tbpNegs.Text = "Negative Harmony"
        Me.tbpNegs.ToolTipText = "Calculate the negative harmony from a melody"
        Me.tbpNegs.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.GroupBox4.Controls.Add(Me.txtNegOutput)
        Me.GroupBox4.Controls.Add(Me.ButNegative)
        Me.GroupBox4.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Italic)
        Me.GroupBox4.Location = New System.Drawing.Point(1, 395)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(1)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(1)
        Me.GroupBox4.Size = New System.Drawing.Size(738, 421)
        Me.GroupBox4.TabIndex = 13
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Negative Harmony Output:"
        '
        'txtNegOutput
        '
        Me.txtNegOutput.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtNegOutput.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtNegOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNegOutput.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.txtNegOutput.Location = New System.Drawing.Point(9, 76)
        Me.txtNegOutput.Margin = New System.Windows.Forms.Padding(1)
        Me.txtNegOutput.Multiline = True
        Me.txtNegOutput.Name = "txtNegOutput"
        Me.txtNegOutput.ReadOnly = True
        Me.txtNegOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtNegOutput.Size = New System.Drawing.Size(705, 334)
        Me.txtNegOutput.TabIndex = 5
        Me.txtNegOutput.Text = "Output Chords will Display Here...."
        Me.txtNegOutput.WordWrap = False
        '
        'ButNegative
        '
        Me.ButNegative.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButNegative.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.ButNegative.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ButNegative.FlatAppearance.BorderSize = 2
        Me.ButNegative.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.ButNegative.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.ButNegative.Font = New System.Drawing.Font("HelveticaNeueLT Std Med Ext", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButNegative.Location = New System.Drawing.Point(25, 30)
        Me.ButNegative.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.ButNegative.Name = "ButNegative"
        Me.ButNegative.Size = New System.Drawing.Size(673, 36)
        Me.ButNegative.TabIndex = 4
        Me.ButNegative.Text = "Calculate Negative Harmony"
        Me.ButNegative.UseVisualStyleBackColor = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.GroupBox3.Controls.Add(Me.txtNegInput)
        Me.GroupBox3.Controls.Add(Me.cmbNegKey)
        Me.GroupBox3.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Italic)
        Me.GroupBox3.Location = New System.Drawing.Point(-3, 7)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(1)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(1)
        Me.GroupBox3.Size = New System.Drawing.Size(722, 385)
        Me.GroupBox3.TabIndex = 12
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Center Key:"
        '
        'txtNegInput
        '
        Me.txtNegInput.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtNegInput.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.txtNegInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNegInput.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.txtNegInput.Location = New System.Drawing.Point(11, 78)
        Me.txtNegInput.Margin = New System.Windows.Forms.Padding(1)
        Me.txtNegInput.Multiline = True
        Me.txtNegInput.Name = "txtNegInput"
        Me.txtNegInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtNegInput.Size = New System.Drawing.Size(705, 297)
        Me.txtNegInput.TabIndex = 2
        Me.txtNegInput.Text = "Input Chords for Negative Harmony Here...."
        '
        'cmbNegKey
        '
        Me.cmbNegKey.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbNegKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbNegKey.Font = New System.Drawing.Font("Consolas", 13.875!)
        Me.cmbNegKey.FormattingEnabled = True
        Me.cmbNegKey.Items.AddRange(New Object() {"G♭ / E♭m  6♭", "D♭ / B♭m  5♭", "A♭ / Fm   4♭", "E♭ / Cm   3♭", "B♭ / Gm   2♭", "F  / Dm   1♭", "C  / Am   -", "G  / Em   1♯", "D  / Bm   2♯", "A  / F♯m  3♯", "E  / C♯m  4♯", "B  / G♯m  5♯", "F♯ / D♯m  6♯", "C♯ / A#m  7♯"})
        Me.cmbNegKey.Location = New System.Drawing.Point(11, 33)
        Me.cmbNegKey.Margin = New System.Windows.Forms.Padding(1)
        Me.cmbNegKey.MaxDropDownItems = 15
        Me.cmbNegKey.Name = "cmbNegKey"
        Me.cmbNegKey.Size = New System.Drawing.Size(693, 35)
        Me.cmbNegKey.TabIndex = 1
        '
        'tbpMels
        '
        Me.tbpMels.Location = New System.Drawing.Point(4, 33)
        Me.tbpMels.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.tbpMels.Name = "tbpMels"
        Me.tbpMels.Size = New System.Drawing.Size(717, 829)
        Me.tbpMels.TabIndex = 2
        Me.tbpMels.Text = "Melodies"
        Me.tbpMels.ToolTipText = "Generate a new melody based on a key and chord progression"
        Me.tbpMels.UseVisualStyleBackColor = True
        '
        'tbpProg
        '
        Me.tbpProg.Location = New System.Drawing.Point(4, 33)
        Me.tbpProg.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.tbpProg.Name = "tbpProg"
        Me.tbpProg.Size = New System.Drawing.Size(717, 829)
        Me.tbpProg.TabIndex = 3
        Me.tbpProg.Text = "Progressions"
        Me.tbpProg.ToolTipText = "Generate a chord progression based on genre and mood"
        Me.tbpProg.UseVisualStyleBackColor = True
        '
        'FrmChange
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(727, 869)
        Me.ControlBox = False
        Me.Controls.Add(Me.TabControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow
        Me.Margin = New System.Windows.Forms.Padding(1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmChange"
        Me.Padding = New System.Windows.Forms.Padding(4)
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
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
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
   Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents txtNegInput As TextBox
    Friend WithEvents cmbNegKey As ComboBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents txtNegOutput As TextBox
    Friend WithEvents ButNegative As Button
    Friend WithEvents tbpProg As TabPage
    Friend WithEvents tbpMels As TabPage
End Class
