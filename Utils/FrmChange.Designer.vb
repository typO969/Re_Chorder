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
        Me.components = New System.ComponentModel.Container()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.tbpTrans = New System.Windows.Forms.TabPage()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtOutput = New System.Windows.Forms.TextBox()
        Me.cmbOutKey = New System.Windows.Forms.ComboBox()
        Me.ButChange = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtInput = New System.Windows.Forms.TextBox()
        Me.cmbInputKey = New System.Windows.Forms.ComboBox()
        Me.tbpNegs = New System.Windows.Forms.TabPage()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.txtNegOutput = New System.Windows.Forms.TextBox()
        Me.ButNegative = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtNegInput = New System.Windows.Forms.TextBox()
        Me.cmbNegKey = New System.Windows.Forms.ComboBox()
        Me.tbpProg = New System.Windows.Forms.TabPage()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.ButProg = New System.Windows.Forms.Button()
        Me.tbpMels = New System.Windows.Forms.TabPage()
        Me.tmrUpdate = New System.Windows.Forms.Timer(Me.components)
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.cbGenPunk = New System.Windows.Forms.CheckBox()
        Me.cbGenFolk = New System.Windows.Forms.CheckBox()
        Me.cbGenCountry = New System.Windows.Forms.CheckBox()
        Me.cbGenClassical = New System.Windows.Forms.CheckBox()
        Me.cbGenBlues = New System.Windows.Forms.CheckBox()
        Me.cbGenJazz = New System.Windows.Forms.CheckBox()
        Me.cbGenPop = New System.Windows.Forms.CheckBox()
        Me.cbGenRock = New System.Windows.Forms.CheckBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.cbModDespair = New System.Windows.Forms.CheckBox()
        Me.cbModSad = New System.Windows.Forms.CheckBox()
        Me.cbModNostal = New System.Windows.Forms.CheckBox()
        Me.cbModMech = New System.Windows.Forms.CheckBox()
        Me.cbModMystery = New System.Windows.Forms.CheckBox()
        Me.cbModAwe = New System.Windows.Forms.CheckBox()
        Me.cbModHope = New System.Windows.Forms.CheckBox()
        Me.cbModJoy = New System.Windows.Forms.CheckBox()
        Me.GroupBox8 = New System.Windows.Forms.GroupBox()
        Me.CheckBox9 = New System.Windows.Forms.CheckBox()
        Me.CheckBox10 = New System.Windows.Forms.CheckBox()
        Me.CheckBox11 = New System.Windows.Forms.CheckBox()
        Me.CheckBox12 = New System.Windows.Forms.CheckBox()
        Me.CheckBox5 = New System.Windows.Forms.CheckBox()
        Me.CheckBox6 = New System.Windows.Forms.CheckBox()
        Me.CheckBox7 = New System.Windows.Forms.CheckBox()
        Me.CheckBox8 = New System.Windows.Forms.CheckBox()
        Me.CheckBox4 = New System.Windows.Forms.CheckBox()
        Me.CheckBox3 = New System.Windows.Forms.CheckBox()
        Me.CheckBox2 = New System.Windows.Forms.CheckBox()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.GroupBox9 = New System.Windows.Forms.GroupBox()
        Me.lblSelKey = New System.Windows.Forms.Label()
        Me.TabControl1.SuspendLayout()
        Me.tbpTrans.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.tbpNegs.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.tbpProg.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox8.SuspendLayout()
        Me.GroupBox9.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.tbpTrans)
        Me.TabControl1.Controls.Add(Me.tbpNegs)
        Me.TabControl1.Controls.Add(Me.tbpProg)
        Me.TabControl1.Controls.Add(Me.tbpMels)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.HotTrack = True
        Me.TabControl1.Location = New System.Drawing.Point(4, 4)
        Me.TabControl1.Margin = New System.Windows.Forms.Padding(0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(529, 713)
        Me.TabControl1.TabIndex = 0
        '
        'tbpTrans
        '
        Me.tbpTrans.BackColor = System.Drawing.Color.White
        Me.tbpTrans.Controls.Add(Me.GroupBox2)
        Me.tbpTrans.Controls.Add(Me.GroupBox1)
        Me.tbpTrans.Location = New System.Drawing.Point(4, 33)
        Me.tbpTrans.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.tbpTrans.Name = "tbpTrans"
        Me.tbpTrans.Size = New System.Drawing.Size(711, 824)
        Me.tbpTrans.TabIndex = 0
        Me.tbpTrans.Text = "Transpose"
        Me.tbpTrans.ToolTipText = "Change your chords between different keys."
        Me.tbpTrans.UseVisualStyleBackColor = True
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
        'tbpNegs
        '
        Me.tbpNegs.BackColor = System.Drawing.Color.White
        Me.tbpNegs.Controls.Add(Me.GroupBox4)
        Me.tbpNegs.Controls.Add(Me.GroupBox3)
        Me.tbpNegs.Location = New System.Drawing.Point(4, 33)
        Me.tbpNegs.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.tbpNegs.Name = "tbpNegs"
        Me.tbpNegs.Size = New System.Drawing.Size(711, 824)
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
        'tbpProg
        '
        Me.tbpProg.BackColor = System.Drawing.Color.White
        Me.tbpProg.Controls.Add(Me.GroupBox8)
        Me.tbpProg.Controls.Add(Me.GroupBox9)
        Me.tbpProg.Controls.Add(Me.GroupBox6)
        Me.tbpProg.Controls.Add(Me.GroupBox5)
        Me.tbpProg.Controls.Add(Me.GroupBox7)
        Me.tbpProg.Location = New System.Drawing.Point(4, 33)
        Me.tbpProg.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.tbpProg.Name = "tbpProg"
        Me.tbpProg.Size = New System.Drawing.Size(521, 676)
        Me.tbpProg.TabIndex = 3
        Me.tbpProg.Text = "Progressions"
        Me.tbpProg.ToolTipText = "Generate a chord progression based on genre and mood"
        Me.tbpProg.UseVisualStyleBackColor = True
        '
        'GroupBox7
        '
        Me.GroupBox7.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.GroupBox7.Controls.Add(Me.TextBox1)
        Me.GroupBox7.Controls.Add(Me.ButProg)
        Me.GroupBox7.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Italic)
        Me.GroupBox7.Location = New System.Drawing.Point(9, 363)
        Me.GroupBox7.Margin = New System.Windows.Forms.Padding(1)
        Me.GroupBox7.MaximumSize = New System.Drawing.Size(730, 400)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Padding = New System.Windows.Forms.Padding(1)
        Me.GroupBox7.Size = New System.Drawing.Size(516, 329)
        Me.GroupBox7.TabIndex = 14
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "Chord Progression Output:"
        '
        'TextBox1
        '
        Me.TextBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TextBox1.Font = New System.Drawing.Font("HelveticaNeueLT Std Ext", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(9, 76)
        Me.TextBox1.Margin = New System.Windows.Forms.Padding(1)
        Me.TextBox1.Multiline = True
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.ReadOnly = True
        Me.TextBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TextBox1.Size = New System.Drawing.Size(483, 242)
        Me.TextBox1.TabIndex = 5
        Me.TextBox1.Text = "Output Chords will Display Here...."
        Me.TextBox1.WordWrap = False
        '
        'ButProg
        '
        Me.ButProg.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButProg.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.ButProg.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ButProg.FlatAppearance.BorderSize = 2
        Me.ButProg.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.ButProg.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.ButProg.Font = New System.Drawing.Font("HelveticaNeueLT Std Med Ext", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButProg.Location = New System.Drawing.Point(25, 30)
        Me.ButProg.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.ButProg.Name = "ButProg"
        Me.ButProg.Size = New System.Drawing.Size(456, 36)
        Me.ButProg.TabIndex = 4
        Me.ButProg.Text = "ButProg | Display Progression"
        Me.ButProg.UseVisualStyleBackColor = False
        '
        'tbpMels
        '
        Me.tbpMels.BackColor = System.Drawing.Color.White
        Me.tbpMels.Location = New System.Drawing.Point(4, 33)
        Me.tbpMels.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.tbpMels.Name = "tbpMels"
        Me.tbpMels.Size = New System.Drawing.Size(711, 824)
        Me.tbpMels.TabIndex = 2
        Me.tbpMels.Text = "Melodies"
        Me.tbpMels.ToolTipText = "Generate a new melody based on a key and chord progression"
        Me.tbpMels.UseVisualStyleBackColor = True
        '
        'tmrUpdate
        '
        Me.tmrUpdate.Interval = 1000
        '
        'GroupBox6
        '
        Me.GroupBox6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.GroupBox6.Controls.Add(Me.cbGenPunk)
        Me.GroupBox6.Controls.Add(Me.cbGenFolk)
        Me.GroupBox6.Controls.Add(Me.cbGenCountry)
        Me.GroupBox6.Controls.Add(Me.cbGenClassical)
        Me.GroupBox6.Controls.Add(Me.cbGenBlues)
        Me.GroupBox6.Controls.Add(Me.cbGenJazz)
        Me.GroupBox6.Controls.Add(Me.cbGenPop)
        Me.GroupBox6.Controls.Add(Me.cbGenRock)
        Me.GroupBox6.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Italic)
        Me.GroupBox6.Location = New System.Drawing.Point(9, 24)
        Me.GroupBox6.Margin = New System.Windows.Forms.Padding(0)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Padding = New System.Windows.Forms.Padding(0)
        Me.GroupBox6.Size = New System.Drawing.Size(234, 139)
        Me.GroupBox6.TabIndex = 29
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Genres:"
        '
        'cbGenPunk
        '
        Me.cbGenPunk.AutoSize = True
        Me.cbGenPunk.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbGenPunk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cbGenPunk.Location = New System.Drawing.Point(15, 98)
        Me.cbGenPunk.Margin = New System.Windows.Forms.Padding(0)
        Me.cbGenPunk.Name = "cbGenPunk"
        Me.cbGenPunk.Size = New System.Drawing.Size(69, 24)
        Me.cbGenPunk.TabIndex = 12
        Me.cbGenPunk.Text = "Punk"
        Me.cbGenPunk.UseVisualStyleBackColor = True
        '
        'cbGenFolk
        '
        Me.cbGenFolk.AutoSize = True
        Me.cbGenFolk.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbGenFolk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cbGenFolk.Location = New System.Drawing.Point(120, 98)
        Me.cbGenFolk.Margin = New System.Windows.Forms.Padding(0)
        Me.cbGenFolk.Name = "cbGenFolk"
        Me.cbGenFolk.Size = New System.Drawing.Size(64, 24)
        Me.cbGenFolk.TabIndex = 10
        Me.cbGenFolk.Text = "Folk"
        Me.cbGenFolk.UseVisualStyleBackColor = True
        '
        'cbGenCountry
        '
        Me.cbGenCountry.AutoSize = True
        Me.cbGenCountry.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbGenCountry.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cbGenCountry.Location = New System.Drawing.Point(120, 74)
        Me.cbGenCountry.Margin = New System.Windows.Forms.Padding(0)
        Me.cbGenCountry.Name = "cbGenCountry"
        Me.cbGenCountry.Size = New System.Drawing.Size(91, 24)
        Me.cbGenCountry.TabIndex = 9
        Me.cbGenCountry.Text = "Country"
        Me.cbGenCountry.UseVisualStyleBackColor = True
        '
        'cbGenClassical
        '
        Me.cbGenClassical.AutoSize = True
        Me.cbGenClassical.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbGenClassical.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cbGenClassical.Location = New System.Drawing.Point(120, 50)
        Me.cbGenClassical.Margin = New System.Windows.Forms.Padding(0)
        Me.cbGenClassical.Name = "cbGenClassical"
        Me.cbGenClassical.Size = New System.Drawing.Size(100, 24)
        Me.cbGenClassical.TabIndex = 8
        Me.cbGenClassical.Text = "Classical"
        Me.cbGenClassical.UseVisualStyleBackColor = True
        '
        'cbGenBlues
        '
        Me.cbGenBlues.AutoSize = True
        Me.cbGenBlues.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbGenBlues.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cbGenBlues.Location = New System.Drawing.Point(120, 26)
        Me.cbGenBlues.Margin = New System.Windows.Forms.Padding(0)
        Me.cbGenBlues.Name = "cbGenBlues"
        Me.cbGenBlues.Size = New System.Drawing.Size(74, 24)
        Me.cbGenBlues.TabIndex = 7
        Me.cbGenBlues.Text = "Blues"
        Me.cbGenBlues.UseVisualStyleBackColor = True
        '
        'cbGenJazz
        '
        Me.cbGenJazz.AutoSize = True
        Me.cbGenJazz.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbGenJazz.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cbGenJazz.Location = New System.Drawing.Point(15, 74)
        Me.cbGenJazz.Margin = New System.Windows.Forms.Padding(0)
        Me.cbGenJazz.Name = "cbGenJazz"
        Me.cbGenJazz.Size = New System.Drawing.Size(65, 24)
        Me.cbGenJazz.TabIndex = 6
        Me.cbGenJazz.Text = "Jazz"
        Me.cbGenJazz.UseVisualStyleBackColor = True
        '
        'cbGenPop
        '
        Me.cbGenPop.AutoSize = True
        Me.cbGenPop.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbGenPop.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cbGenPop.Location = New System.Drawing.Point(15, 50)
        Me.cbGenPop.Margin = New System.Windows.Forms.Padding(0)
        Me.cbGenPop.Name = "cbGenPop"
        Me.cbGenPop.Size = New System.Drawing.Size(62, 24)
        Me.cbGenPop.TabIndex = 3
        Me.cbGenPop.Text = "Pop"
        Me.cbGenPop.UseVisualStyleBackColor = True
        '
        'cbGenRock
        '
        Me.cbGenRock.AutoSize = True
        Me.cbGenRock.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbGenRock.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cbGenRock.Location = New System.Drawing.Point(15, 26)
        Me.cbGenRock.Margin = New System.Windows.Forms.Padding(0)
        Me.cbGenRock.Name = "cbGenRock"
        Me.cbGenRock.Size = New System.Drawing.Size(71, 24)
        Me.cbGenRock.TabIndex = 0
        Me.cbGenRock.Text = "Rock"
        Me.cbGenRock.UseVisualStyleBackColor = True
        '
        'GroupBox5
        '
        Me.GroupBox5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.GroupBox5.Controls.Add(Me.cbModDespair)
        Me.GroupBox5.Controls.Add(Me.cbModSad)
        Me.GroupBox5.Controls.Add(Me.cbModNostal)
        Me.GroupBox5.Controls.Add(Me.cbModMech)
        Me.GroupBox5.Controls.Add(Me.cbModMystery)
        Me.GroupBox5.Controls.Add(Me.cbModAwe)
        Me.GroupBox5.Controls.Add(Me.cbModHope)
        Me.GroupBox5.Controls.Add(Me.cbModJoy)
        Me.GroupBox5.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Italic)
        Me.GroupBox5.Location = New System.Drawing.Point(252, 24)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(0)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(0)
        Me.GroupBox5.Size = New System.Drawing.Size(255, 139)
        Me.GroupBox5.TabIndex = 30
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Moods:"
        '
        'cbModDespair
        '
        Me.cbModDespair.AutoSize = True
        Me.cbModDespair.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbModDespair.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.cbModDespair.Location = New System.Drawing.Point(143, 98)
        Me.cbModDespair.Margin = New System.Windows.Forms.Padding(0)
        Me.cbModDespair.Name = "cbModDespair"
        Me.cbModDespair.Size = New System.Drawing.Size(90, 24)
        Me.cbModDespair.TabIndex = 19
        Me.cbModDespair.Text = "Despair"
        Me.cbModDespair.UseVisualStyleBackColor = True
        '
        'cbModSad
        '
        Me.cbModSad.AutoSize = True
        Me.cbModSad.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbModSad.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.cbModSad.Location = New System.Drawing.Point(143, 74)
        Me.cbModSad.Margin = New System.Windows.Forms.Padding(0)
        Me.cbModSad.Name = "cbModSad"
        Me.cbModSad.Size = New System.Drawing.Size(61, 24)
        Me.cbModSad.TabIndex = 17
        Me.cbModSad.Text = "Sad"
        Me.cbModSad.UseVisualStyleBackColor = True
        '
        'cbModNostal
        '
        Me.cbModNostal.AutoSize = True
        Me.cbModNostal.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbModNostal.ForeColor = System.Drawing.Color.Maroon
        Me.cbModNostal.Location = New System.Drawing.Point(143, 50)
        Me.cbModNostal.Margin = New System.Windows.Forms.Padding(0)
        Me.cbModNostal.Name = "cbModNostal"
        Me.cbModNostal.Size = New System.Drawing.Size(103, 24)
        Me.cbModNostal.TabIndex = 16
        Me.cbModNostal.Text = "Nostalgic"
        Me.cbModNostal.UseVisualStyleBackColor = True
        '
        'cbModMech
        '
        Me.cbModMech.AutoSize = True
        Me.cbModMech.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbModMech.ForeColor = System.Drawing.Color.Gray
        Me.cbModMech.Location = New System.Drawing.Point(143, 26)
        Me.cbModMech.Margin = New System.Windows.Forms.Padding(0)
        Me.cbModMech.Name = "cbModMech"
        Me.cbModMech.Size = New System.Drawing.Size(117, 24)
        Me.cbModMech.TabIndex = 15
        Me.cbModMech.Text = "Mechanical"
        Me.cbModMech.UseVisualStyleBackColor = True
        '
        'cbModMystery
        '
        Me.cbModMystery.AutoSize = True
        Me.cbModMystery.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbModMystery.ForeColor = System.Drawing.Color.Gray
        Me.cbModMystery.Location = New System.Drawing.Point(18, 98)
        Me.cbModMystery.Margin = New System.Windows.Forms.Padding(0)
        Me.cbModMystery.Name = "cbModMystery"
        Me.cbModMystery.Size = New System.Drawing.Size(116, 24)
        Me.cbModMystery.TabIndex = 12
        Me.cbModMystery.Text = "Mysterious"
        Me.cbModMystery.UseVisualStyleBackColor = True
        '
        'cbModAwe
        '
        Me.cbModAwe.AutoSize = True
        Me.cbModAwe.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbModAwe.ForeColor = System.Drawing.Color.Green
        Me.cbModAwe.Location = New System.Drawing.Point(18, 74)
        Me.cbModAwe.Margin = New System.Windows.Forms.Padding(0)
        Me.cbModAwe.Name = "cbModAwe"
        Me.cbModAwe.Size = New System.Drawing.Size(64, 24)
        Me.cbModAwe.TabIndex = 10
        Me.cbModAwe.Text = "Awe"
        Me.cbModAwe.UseVisualStyleBackColor = True
        '
        'cbModHope
        '
        Me.cbModHope.AutoSize = True
        Me.cbModHope.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbModHope.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.cbModHope.Location = New System.Drawing.Point(18, 50)
        Me.cbModHope.Margin = New System.Windows.Forms.Padding(0)
        Me.cbModHope.Name = "cbModHope"
        Me.cbModHope.Size = New System.Drawing.Size(90, 24)
        Me.cbModHope.TabIndex = 9
        Me.cbModHope.Text = "Hopeful"
        Me.cbModHope.UseVisualStyleBackColor = True
        '
        'cbModJoy
        '
        Me.cbModJoy.AutoSize = True
        Me.cbModJoy.Font = New System.Drawing.Font("HelveticaNeueLT Std", 10.0!)
        Me.cbModJoy.ForeColor = System.Drawing.Color.LimeGreen
        Me.cbModJoy.Location = New System.Drawing.Point(18, 26)
        Me.cbModJoy.Margin = New System.Windows.Forms.Padding(0)
        Me.cbModJoy.Name = "cbModJoy"
        Me.cbModJoy.Size = New System.Drawing.Size(77, 24)
        Me.cbModJoy.TabIndex = 7
        Me.cbModJoy.Text = "Joyful"
        Me.cbModJoy.UseVisualStyleBackColor = True
        '
        'GroupBox8
        '
        Me.GroupBox8.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox8.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.GroupBox8.Controls.Add(Me.CheckBox9)
        Me.GroupBox8.Controls.Add(Me.CheckBox10)
        Me.GroupBox8.Controls.Add(Me.CheckBox11)
        Me.GroupBox8.Controls.Add(Me.CheckBox12)
        Me.GroupBox8.Controls.Add(Me.CheckBox5)
        Me.GroupBox8.Controls.Add(Me.CheckBox6)
        Me.GroupBox8.Controls.Add(Me.CheckBox7)
        Me.GroupBox8.Controls.Add(Me.CheckBox8)
        Me.GroupBox8.Controls.Add(Me.CheckBox4)
        Me.GroupBox8.Controls.Add(Me.CheckBox3)
        Me.GroupBox8.Controls.Add(Me.CheckBox2)
        Me.GroupBox8.Controls.Add(Me.CheckBox1)
        Me.GroupBox8.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Italic)
        Me.GroupBox8.Location = New System.Drawing.Point(9, 163)
        Me.GroupBox8.Margin = New System.Windows.Forms.Padding(0)
        Me.GroupBox8.Name = "GroupBox8"
        Me.GroupBox8.Padding = New System.Windows.Forms.Padding(0)
        Me.GroupBox8.Size = New System.Drawing.Size(503, 100)
        Me.GroupBox8.TabIndex = 31
        Me.GroupBox8.TabStop = False
        Me.GroupBox8.Text = "Quantity/Sections:"
        '
        'CheckBox9
        '
        Me.CheckBox9.AutoSize = True
        Me.CheckBox9.Font = New System.Drawing.Font("HelveticaNeueLT Std Med Cn", 10.0!, System.Drawing.FontStyle.Bold)
        Me.CheckBox9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.CheckBox9.Location = New System.Drawing.Point(297, 50)
        Me.CheckBox9.Margin = New System.Windows.Forms.Padding(0)
        Me.CheckBox9.Name = "CheckBox9"
        Me.CheckBox9.Size = New System.Drawing.Size(113, 24)
        Me.CheckBox9.TabIndex = 22
        Me.CheckBox9.Text = "Breakdown"
        Me.CheckBox9.UseVisualStyleBackColor = True
        '
        'CheckBox10
        '
        Me.CheckBox10.AutoSize = True
        Me.CheckBox10.Font = New System.Drawing.Font("HelveticaNeueLT Std Med Cn", 10.0!, System.Drawing.FontStyle.Bold)
        Me.CheckBox10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.CheckBox10.Location = New System.Drawing.Point(410, 26)
        Me.CheckBox10.Margin = New System.Windows.Forms.Padding(0)
        Me.CheckBox10.Name = "CheckBox10"
        Me.CheckBox10.Size = New System.Drawing.Size(62, 24)
        Me.CheckBox10.TabIndex = 21
        Me.CheckBox10.Text = "Solo"
        Me.CheckBox10.UseVisualStyleBackColor = True
        '
        'CheckBox11
        '
        Me.CheckBox11.AutoSize = True
        Me.CheckBox11.Font = New System.Drawing.Font("HelveticaNeueLT Std Med Cn", 10.0!, System.Drawing.FontStyle.Bold)
        Me.CheckBox11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.CheckBox11.Location = New System.Drawing.Point(410, 50)
        Me.CheckBox11.Margin = New System.Windows.Forms.Padding(0)
        Me.CheckBox11.Name = "CheckBox11"
        Me.CheckBox11.Size = New System.Drawing.Size(70, 24)
        Me.CheckBox11.TabIndex = 20
        Me.CheckBox11.Text = "Outro"
        Me.CheckBox11.UseVisualStyleBackColor = True
        '
        'CheckBox12
        '
        Me.CheckBox12.AutoSize = True
        Me.CheckBox12.Font = New System.Drawing.Font("HelveticaNeueLT Std Med Cn", 10.0!, System.Drawing.FontStyle.Bold)
        Me.CheckBox12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.CheckBox12.Location = New System.Drawing.Point(297, 25)
        Me.CheckBox12.Margin = New System.Windows.Forms.Padding(0)
        Me.CheckBox12.Name = "CheckBox12"
        Me.CheckBox12.Size = New System.Drawing.Size(77, 24)
        Me.CheckBox12.TabIndex = 19
        Me.CheckBox12.Text = "Bridge"
        Me.CheckBox12.UseVisualStyleBackColor = True
        '
        'CheckBox5
        '
        Me.CheckBox5.AutoSize = True
        Me.CheckBox5.Font = New System.Drawing.Font("HelveticaNeueLT Std Med Cn", 10.0!, System.Drawing.FontStyle.Bold)
        Me.CheckBox5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.CheckBox5.Location = New System.Drawing.Point(129, 49)
        Me.CheckBox5.Margin = New System.Windows.Forms.Padding(0)
        Me.CheckBox5.Name = "CheckBox5"
        Me.CheckBox5.Size = New System.Drawing.Size(79, 24)
        Me.CheckBox5.TabIndex = 18
        Me.CheckBox5.Text = "Verse.I"
        Me.CheckBox5.UseVisualStyleBackColor = True
        '
        'CheckBox6
        '
        Me.CheckBox6.AutoSize = True
        Me.CheckBox6.Font = New System.Drawing.Font("HelveticaNeueLT Std Med Cn", 10.0!, System.Drawing.FontStyle.Bold)
        Me.CheckBox6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.CheckBox6.Location = New System.Drawing.Point(208, 26)
        Me.CheckBox6.Margin = New System.Windows.Forms.Padding(0)
        Me.CheckBox6.Name = "CheckBox6"
        Me.CheckBox6.Size = New System.Drawing.Size(84, 24)
        Me.CheckBox6.TabIndex = 17
        Me.CheckBox6.Text = "Verse.II"
        Me.CheckBox6.UseVisualStyleBackColor = True
        '
        'CheckBox7
        '
        Me.CheckBox7.AutoSize = True
        Me.CheckBox7.Font = New System.Drawing.Font("HelveticaNeueLT Std Med Cn", 10.0!, System.Drawing.FontStyle.Bold)
        Me.CheckBox7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.CheckBox7.Location = New System.Drawing.Point(208, 50)
        Me.CheckBox7.Margin = New System.Windows.Forms.Padding(0)
        Me.CheckBox7.Name = "CheckBox7"
        Me.CheckBox7.Size = New System.Drawing.Size(89, 24)
        Me.CheckBox7.TabIndex = 16
        Me.CheckBox7.Text = "Verse.III"
        Me.CheckBox7.UseVisualStyleBackColor = True
        '
        'CheckBox8
        '
        Me.CheckBox8.AutoSize = True
        Me.CheckBox8.Font = New System.Drawing.Font("HelveticaNeueLT Std Med Cn", 10.0!, System.Drawing.FontStyle.Bold)
        Me.CheckBox8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.CheckBox8.Location = New System.Drawing.Point(129, 27)
        Me.CheckBox8.Margin = New System.Windows.Forms.Padding(0)
        Me.CheckBox8.Name = "CheckBox8"
        Me.CheckBox8.Size = New System.Drawing.Size(65, 24)
        Me.CheckBox8.TabIndex = 15
        Me.CheckBox8.Text = "Intro"
        Me.CheckBox8.UseVisualStyleBackColor = True
        '
        'CheckBox4
        '
        Me.CheckBox4.AutoSize = True
        Me.CheckBox4.Font = New System.Drawing.Font("HelveticaNeueLT Std Lt Cn", 10.0!, System.Drawing.FontStyle.Italic)
        Me.CheckBox4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.CheckBox4.Location = New System.Drawing.Point(20, 50)
        Me.CheckBox4.Margin = New System.Windows.Forms.Padding(0)
        Me.CheckBox4.Name = "CheckBox4"
        Me.CheckBox4.Size = New System.Drawing.Size(45, 24)
        Me.CheckBox4.TabIndex = 14
        Me.CheckBox4.Text = "x2"
        Me.CheckBox4.UseVisualStyleBackColor = True
        '
        'CheckBox3
        '
        Me.CheckBox3.AutoSize = True
        Me.CheckBox3.Font = New System.Drawing.Font("HelveticaNeueLT Std Lt Cn", 10.0!, System.Drawing.FontStyle.Italic)
        Me.CheckBox3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.CheckBox3.Location = New System.Drawing.Point(65, 27)
        Me.CheckBox3.Margin = New System.Windows.Forms.Padding(0)
        Me.CheckBox3.Name = "CheckBox3"
        Me.CheckBox3.Size = New System.Drawing.Size(45, 24)
        Me.CheckBox3.TabIndex = 13
        Me.CheckBox3.Text = "x3"
        Me.CheckBox3.UseVisualStyleBackColor = True
        '
        'CheckBox2
        '
        Me.CheckBox2.AutoSize = True
        Me.CheckBox2.Font = New System.Drawing.Font("HelveticaNeueLT Std Lt Cn", 10.0!, System.Drawing.FontStyle.Italic)
        Me.CheckBox2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.CheckBox2.Location = New System.Drawing.Point(65, 50)
        Me.CheckBox2.Margin = New System.Windows.Forms.Padding(0)
        Me.CheckBox2.Name = "CheckBox2"
        Me.CheckBox2.Size = New System.Drawing.Size(45, 24)
        Me.CheckBox2.TabIndex = 12
        Me.CheckBox2.Text = "x4"
        Me.CheckBox2.UseVisualStyleBackColor = True
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Font = New System.Drawing.Font("HelveticaNeueLT Std Lt Cn", 10.0!, System.Drawing.FontStyle.Italic)
        Me.CheckBox1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.CheckBox1.Location = New System.Drawing.Point(20, 26)
        Me.CheckBox1.Margin = New System.Windows.Forms.Padding(0)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(45, 24)
        Me.CheckBox1.TabIndex = 11
        Me.CheckBox1.Text = "x1"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'GroupBox9
        '
        Me.GroupBox9.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox9.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.GroupBox9.Controls.Add(Me.lblSelKey)
        Me.GroupBox9.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Italic)
        Me.GroupBox9.Location = New System.Drawing.Point(9, 273)
        Me.GroupBox9.Margin = New System.Windows.Forms.Padding(0)
        Me.GroupBox9.Name = "GroupBox9"
        Me.GroupBox9.Padding = New System.Windows.Forms.Padding(0)
        Me.GroupBox9.Size = New System.Drawing.Size(507, 78)
        Me.GroupBox9.TabIndex = 32
        Me.GroupBox9.TabStop = False
        Me.GroupBox9.Text = "Selected Key:"
        '
        'lblSelKey
        '
        Me.lblSelKey.BackColor = System.Drawing.Color.WhiteSmoke
        Me.lblSelKey.Font = New System.Drawing.Font("HelveticaNeueLT Std Ext", 12.0!)
        Me.lblSelKey.ForeColor = System.Drawing.Color.Teal
        Me.lblSelKey.Location = New System.Drawing.Point(57, 23)
        Me.lblSelKey.Margin = New System.Windows.Forms.Padding(0)
        Me.lblSelKey.MaximumSize = New System.Drawing.Size(390, 46)
        Me.lblSelKey.Name = "lblSelKey"
        Me.lblSelKey.Padding = New System.Windows.Forms.Padding(40, 8, 40, 8)
        Me.lblSelKey.Size = New System.Drawing.Size(390, 40)
        Me.lblSelKey.TabIndex = 0
        Me.lblSelKey.Text = "lblSelKey"
        Me.lblSelKey.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FrmChange
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(537, 721)
        Me.ControlBox = False
        Me.Controls.Add(Me.TabControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow
        Me.Margin = New System.Windows.Forms.Padding(1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(555, 768)
        Me.Name = "FrmChange"
        Me.Padding = New System.Windows.Forms.Padding(4)
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "(Zwitter! Zwitter!)"
        Me.TabControl1.ResumeLayout(False)
        Me.tbpTrans.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.tbpNegs.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.tbpProg.ResumeLayout(False)
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox8.ResumeLayout(False)
        Me.GroupBox8.PerformLayout()
        Me.GroupBox9.ResumeLayout(False)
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
    Friend WithEvents GroupBox7 As GroupBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents ButProg As Button
    Friend WithEvents tmrUpdate As Timer
    Friend WithEvents GroupBox8 As GroupBox
    Friend WithEvents CheckBox9 As CheckBox
    Friend WithEvents CheckBox10 As CheckBox
    Friend WithEvents CheckBox11 As CheckBox
    Friend WithEvents CheckBox12 As CheckBox
    Friend WithEvents CheckBox5 As CheckBox
    Friend WithEvents CheckBox6 As CheckBox
    Friend WithEvents CheckBox7 As CheckBox
    Friend WithEvents CheckBox8 As CheckBox
    Friend WithEvents CheckBox4 As CheckBox
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents GroupBox9 As GroupBox
    Friend WithEvents lblSelKey As Label
    Friend WithEvents GroupBox6 As GroupBox
    Friend WithEvents cbGenPunk As CheckBox
    Friend WithEvents cbGenFolk As CheckBox
    Friend WithEvents cbGenCountry As CheckBox
    Friend WithEvents cbGenClassical As CheckBox
    Friend WithEvents cbGenBlues As CheckBox
    Friend WithEvents cbGenJazz As CheckBox
    Friend WithEvents cbGenPop As CheckBox
    Friend WithEvents cbGenRock As CheckBox
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents cbModDespair As CheckBox
    Friend WithEvents cbModSad As CheckBox
    Friend WithEvents cbModNostal As CheckBox
    Friend WithEvents cbModMech As CheckBox
    Friend WithEvents cbModMystery As CheckBox
    Friend WithEvents cbModAwe As CheckBox
    Friend WithEvents cbModHope As CheckBox
    Friend WithEvents cbModJoy As CheckBox
End Class
