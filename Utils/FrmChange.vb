Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports reChording.World.Vars
Imports reChording.World.exceptionalErrors
Imports reChording.Transpose
Imports reChording.Transpose.Functions
Imports reChording.World.Vars.vMain
Imports reChording.World.Vars.vTrans


Public Class FrmChange

	'dictsKeys_Load()
	Private ReadOnly transposeFn As New Functions()
	Private ReadOnly appErrs As New vErrors()
	Public Shared timerCounts As Integer = 0

	Private _filter As New ClickFilter()

	Private Sub FrmChange_Load(sender As Object, e As EventArgs) Handles MyBase.Load

		Text = "Chord Transposer: for Textual Harrassment - ReChorder"

		StartPosition = FormStartPosition.Manual
		Location = New Point(CInt(FrmTMain.Location.X - frmChWidth), FrmTMain.Location.Y)
		Size = New Size(CInt(frmChWidth), FrmTMain.Height)

		Application.AddMessageFilter(_filter)

		AddHandler tmrUpdate.Tick, AddressOf TmrUpdate_Tick
		tmrUpdate.Enabled = False

		'GroupBox1.Left = 5
		'GroupBox1.Top = 5
		'GroupBox2.Left = 5
		'GroupBox2.Top = 320

		'GroupBox1.Width = Width - frmChContW
		'GroupBox2.Width = Width - frmChContW
		'GroupBox1.Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right Or AnchorStyles.Bottom
		'GroupBox2.Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right Or AnchorStyles.Bottom

		'cmbInputKey.Left = 12
		'txtInput.Left = 12
		'cmbOutKey.Left = 12
		'txtOutput.Left = 12
		'ButChange.Left = 12

		'cmbInputKey.Width = GroupBox1.Width - 16
		'txtInput.Width = GroupBox1.Width - 16
		'cmbOutKey.Width = GroupBox2.Width - 16
		'txtOutput.Width = GroupBox2.Width - 16
		'ButChange.Width = GroupBox2.Width - 16

		ButProg.Text = "Display Progression"
		lblSelKey.Text = "(No Key Selected, Choose from Grid)"

		cmbInputKey.Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right
		txtInput.Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right Or AnchorStyles.Bottom
		cmbOutKey.Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right
		txtOutput.Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right Or AnchorStyles.Bottom
		ButChange.Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right

		' Safe default selection if items exist
		If cmbInputKey.Items.Count > 0 Then
			cmbInputKey.SelectedIndex = Math.Min(6, cmbInputKey.Items.Count - 1)
		End If
		If cmbOutKey.Items.Count > 0 Then
			cmbOutKey.SelectedIndex = Math.Min(6, cmbOutKey.Items.Count - 1)
		End If
		If cmbNegKey.Items.Count > 0 Then
			cmbNegKey.SelectedIndex = Math.Min(Math.Max(cmbInputKey.SelectedIndex, 0), cmbNegKey.Items.Count - 1)
		End If

		' Align AOT once
		Dim newAOT As Integer = getAOT(Me)
		If newAOT = 0 Then
			setAOT(Me, 0)
		ElseIf newAOT = 1 Then
			setAOT(Me, 1)
		End If
	End Sub

 Private Sub ButNegative_Click(sender As Object, e As EventArgs) Handles ButNegative.Click
		If txtNegInput.Text.Trim().Length = 0 Then
			MsgBox("Error " & appErrs.err_NAME & appErrs.err_CODE.ToString() & ": Nothing to process.")
			Exit Sub
		End If

      Dim centerKey As Integer = If(cmbNegKey.SelectedIndex >= 0, cmbNegKey.SelectedIndex, 6)
		txtNegOutput.Text = transposeFn.NegativeHarmonyText(txtNegInput.Text, centerKey)
	End Sub

	' FIX: Correct handler wiring to the right combo
	Private Sub cmbInputKey_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbInputKey.SelectedIndexChanged
		If cmbInputKey.SelectedIndex >= 0 Then
			origKey = cmbInputKey.SelectedIndex
		End If
	End Sub

	Private Sub cmbOutKey_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbOutKey.SelectedIndexChanged
		If cmbOutKey.SelectedIndex >= 0 Then
			destKey = cmbOutKey.SelectedIndex
		End If
	End Sub

	Private Sub ButChange_Click(sender As Object, e As EventArgs) Handles ButChange.Click
		' Validate input
		If txtInput.Text.Trim().Length = 0 Then
			MsgBox("Error " & appErrs.err_NAME & appErrs.err_CODE.ToString() & ": Nothing to transpose.")
			Exit Sub
		End If

		Dim origText As String = txtInput.Text

		If origKey = destKey Then
			MsgBox("Error " & appErrs.err_NAME & appErrs.err_CODE.ToString() & ": The original key and the destination are the same.")
			Exit Sub
		End If

		' Ensure transposition context is set (steps derives from keyMaster)
		transposeFn.keyMaster(origKey, destKey)

		' Normalize lines
		Dim lines As String() = origText.Split(New String() {Environment.NewLine}, StringSplitOptions.None)

		If lines.Length <= 1 Then
			' Single line: split chords on any whitespace
			Dim chords As String() = Regex.Split(origText.Trim(), "\s+")
			Dim posedChordLines As New List(Of String)()

			For Each currChord As String In chords
				If currChord.Length = 0 Then Continue For
				Dim chord As New Chord(currChord)
				Dim tmpChord As String = chord.transpose(currChord, steps)
				posedChordLines.Add(tmpChord)
			Next

			txtOutput.Text = String.Join(" ", posedChordLines)
			Exit Sub
		End If

		' Multi-line: handle optional section headers like "[Verse]" lines; keep structure
		Dim posedLines As New List(Of String)()
		For Each rawLine In lines
			Dim line As String = rawLine
			If String.IsNullOrWhiteSpace(line) Then
				posedLines.Add("") ' preserve blank lines
				Continue For
			End If

			' If line looks like a section header (e.g., [Verse]), keep as-is
			If line.StartsWith("[") AndAlso line.EndsWith("]") Then
				posedLines.Add(line)
				Continue For
			End If

			' Otherwise treat as chord line, split by whitespace
			Dim chords As String() = Regex.Split(line.Trim(), "\s+")
			Dim posedChordLine As New List(Of String)()
			For Each currChord As String In chords
				If currChord.Length = 0 Then Continue For
				Dim chord As New Chord(currChord)
				Dim tmpChord As String = chord.transpose(currChord, steps)
				posedChordLine.Add(tmpChord)
			Next
			posedLines.Add(String.Join(" ", posedChordLine))
		Next

		txtOutput.Text = String.Join(Environment.NewLine, posedLines)
	End Sub

	Private Sub FrmChange_Click(sender As Object, e As EventArgs) Handles MyBase.Click
		FixAOTIfNeeded()
	End Sub

	Private Sub txtInput_Click(sender As Object, e As EventArgs) Handles txtInput.Click
		FixAOTIfNeeded()

		If txtInput.Text = "Input Chords You Want to Change Here...." Then
			txtInput.Clear()
		End If
	End Sub

	'TempLabel.Text = ""     ' which can be changed by NewText Property
	'TempLabel.AutoSize = True      ' adjust according To your text
	'TempLabel.NewText = "C o m i n g   S o o n e r  o  r  L a t e r . . . "     ' whatever you want To display
	'TempLabel.ForeColor = Color.Black ' color To display
	'TempLabel.RotateAngle = -90     ' angle To rotate
	'TempLabel.Location = New Point(31, 156)
	'TabControl1.SelectTab(1)
	'TabControl1.TabPages(1).Controls.Add(TempLabel)
	'TabControl1.SelectTab(0)
	'TempLabel.CreateControl()

	Private Sub FixAOTIfNeeded()
		Dim statusAOT As Integer = getAOT(Me)
		If statusAOT = -1 Then
			If varAOT = 1 Then
				transposeFn.fixAOT(Me, 1)
			Else
				transposeFn.fixAOT(Me, 0)
			End If
		End If
	End Sub

	Private Sub txtNegInput_Click(sender As Object, e As EventArgs) Handles txtNegInput.Click
		FixAOTIfNeeded()

		If txtNegInput.Text = "Input Chords for Negative Harmony Here...." Then
			txtNegInput.Clear()
		End If

	End Sub

	Private Sub FrmChange_MouseEnter(sender As Object, e As EventArgs) Handles Me.MouseEnter
		tmrUpdate.Stop()
		tmrUpdate.Enabled = False

		tmrUpdate.Interval = 1000
		timerCounts = 0
	End Sub

	Private Sub FrmChange_MouseLeave(sender As Object, e As EventArgs) Handles Me.MouseLeave
		tmrUpdate.Interval = 1000
		timerCounts = 0
		tmrUpdate.Enabled = True

		tmrUpdate.Start()
	End Sub

	Private Sub TmrUpdate_Tick(sender As Object, e As EventArgs) Handles tmrUpdate.Tick
		timerCounts += 1

		If timerCounts >= 5 Then
			tmrUpdate.Interval = 2500

			If timerCounts = 8 Then
				tmrUpdate.Interval = 5000
			End If

		ElseIf timerCounts > 10 Then
			tmrUpdate.Interval = 10000

		End If

		If World.vMain.selKey <> "" Then
            lblSelKey.Text = World.vMain.selKey
        Else
            lblSelKey.Text = "(No Key Selected, Choose from Grid)"
        End If
	End Sub

	Private Sub ButProg_Click(sender As Object, e As EventArgs) Handles ButProg.Click

		If lblSelKey.Text = "(No Key Selected, Choose from Grid)" Then
			MsgBox("Error " & appErrs.err_NAME & appErrs.err_CODE.ToString() & ": No key selected. Please select a key from the 2nd column of the grid to display a progression.")

			Exit Sub

		End If

	End Sub

    Private Sub TabControl1_TabIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.TabIndexChanged

		If TabControl1.SelectedIndex <> 2 Then
			' User switched to other tab, stop the timer
			tmrUpdate.Stop()
			tmrUpdate.Enabled = False
		Else
			' User switched to prog tab, start the timer
			tmrUpdate.Interval = 1000
            timerCounts = 0
            tmrUpdate.Enabled = True
            tmrUpdate.Start()
        End If
    End Sub

End Class
