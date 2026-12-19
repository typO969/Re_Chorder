Imports System.ComponentModel
Imports System.Net

Imports reChording.World.Vars.vMain

Public Class FrmGlobals

	Dim keeper As Integer = 0

	Private Sub FrmGlobals_Load(sender As Object, e As EventArgs) Handles Me.Load

		Me.Location = New Point(0, 0)
		checkCheck.Checked = False
		loadNames()
		loadData()

	End Sub

	Private Sub checkCheck_Click(sender As Object, e As EventArgs) Handles checkCheck.Click

		If checkCheck.Checked = False Then
			checkCheck.Checked = False
			globalsTimer.Enabled = False
		ElseIf checkCheck.Checked = True Then
			checkCheck.Checked = True
			globalsTimer.Enabled = True
		End If

	End Sub

	Private Sub globalsTimer_Tick(sender As Object, e As EventArgs) Handles globalsTimer.Tick

		keeper += 1

		If keeper = 39 Then
			blinkData()
		ElseIf keeper = 40 Then
			updateData()
		ElseIf keeper = 50 Then
			keeper = 0
		End If

	End Sub

	Private Sub loadNames()

		Mlbl01.Text = "Debug_On:		 "
		Mlbl02.Text = "screenWidth:  "
		Mlbl03.Text = "screenHeight: "

		lbl01.Text = "sizeSmall:	 "
		lbl02.Text = "pM:					 "
		lbl03.Text = "frmTWidth:	 "
		lbl04.Text = "frmTHeight:	 "
		lbl05.Text = "frmWWidth:	 "
		lbl06.Text = "frmWHeight:	 "
		lbl07.Text = "frmChWidth:	 "
		'lbl08.Text = "frmChContW:	 "

		lbl10.Text = "varFund:		 "
		lbl11.Text = "varFG:			 "
		lbl12.Text = "varRels:		 "
		lbl13.Text = "varSubs:		 "
		lbl14.Text = "varAOT:			 "
		lbl15.Text = "varMajOn:		 "
		lbl16.Text = "varMinOn:		 "

		lbl20.Text = "varOrientT:	 "
		lbl21.Text = "varChange:	 "
		lbl22.Text = "varWheel:		 "

		lbl23.Text = "iCurSelCell:		 "
		lbl24.Text = "selKey:		 "
		lbl25.Text = "selChord:		 "

		lbl26.Text = "tmrUpdate_Interval:	 "
		lbl27.Text = "tmrUpdate:	 "
		lbl28.Text = "timerCounts:	 "

	End Sub

	Private Sub loadData()

		Mlbl01.Text += Debug_On.ToString()
		Mlbl02.Text += screenWidth.ToString()
		Mlbl03.Text += screenHeight.ToString()

		lbl01.Text += sizeSmall.ToString()
		lbl02.Text += pM.ToString()
		lbl03.Text += frmTWidth.ToString()
		lbl04.Text += frmTHeight.ToString()
		lbl05.Text += frmWWidth.ToString()
		lbl06.Text += frmWHeight.ToString()
		lbl07.Text += frmChWidth.ToString()
		'lbl08.Text += frmChContW.ToString()

		lbl10.Text += varFund.ToString()
		lbl11.Text += varFG.ToString()
		lbl12.Text += varRels.ToString()
		lbl13.Text += varSubs.ToString()
		lbl14.Text += varAOT.ToString()
		lbl15.Text += varMajOn.ToString()
		lbl16.Text += varMinOn.ToString()

		lbl20.Text += varOrientT.ToString()
		lbl21.Text += varChange.ToString()
        lbl22.Text += varWheel.ToString()

		Dim selCelly As String = iCurSelCell(0).ToString() & ", " & iCurSelCell(1).ToString()
		lbl23.Text += selCelly.ToString()
		lbl24.Text += selKey.ToString()
        lbl25.Text += selChord.ToString()

		lbl26.Text += FrmChange.tmrUpdate.Interval.ToString()
        lbl27.Text += FrmChange.tmrUpdate.Enabled.ToString()

        lbl28.Text += FrmChange.timerCounts.ToString()
    End Sub

	Private Sub updateData()

		lbl01.Text += sizeSmall.ToString()
		lbl02.Text += pM.ToString()
		lbl03.Text += frmTWidth.ToString()
		lbl04.Text += frmTHeight.ToString()
		lbl05.Text += frmWWidth.ToString()
		lbl06.Text += frmWHeight.ToString()
		lbl07.Text += frmChWidth.ToString()
		'lbl08.Text += frmChContW.ToString()

		lbl10.Text += varFund.ToString()
		lbl11.Text += varFG.ToString()
		lbl12.Text += varRels.ToString()
		lbl13.Text += varSubs.ToString()
		lbl14.Text += varAOT.ToString()
		lbl15.Text += varMajOn.ToString()
		lbl16.Text += varMinOn.ToString()

		lbl20.Text += varOrientT.ToString()
		lbl21.Text += varChange.ToString()
		lbl22.Text += varWheel.ToString()

		Dim selCelly As String = iCurSelCell(0).ToString() & ", " & iCurSelCell(1).ToString()
		lbl23.Text += selCelly
		lbl24.Text += selKey.ToString()
		lbl25.Text += selChord.ToString()

		lbl26.Text += FrmChange.tmrUpdate.Interval.ToString()
		lbl27.Text += FrmChange.tmrUpdate.Enabled.ToString()

		lbl28.Text += FrmChange.timerCounts.ToString()
	End Sub

	Private Sub blinkData()

		lbl01.Text = "sizeSmall:	 "
		lbl02.Text = "pM:					 "
		lbl03.Text = "frmTWidth:	 "
		lbl04.Text = "frmTHeight:	 "
		lbl05.Text = "frmWWidth:	 "
		lbl06.Text = "frmWHeight:	 "
		lbl07.Text = "frmChWidth:	 "
		'lbl08.Text = "frmChContW:	 "

		lbl10.Text = "varFund:		 "
		lbl11.Text = "varFG:			 "
		lbl12.Text = "varRels:		 "
		lbl13.Text = "varSubs:		 "
		lbl14.Text = "varAOT:			 "
		lbl15.Text = "varMajOn:		 "
		lbl16.Text = "varMinOn:		 "

		lbl20.Text = "varOrientT:	 "
		lbl21.Text = "varChange:		 "
		lbl22.Text = "varWheel:		 "

		lbl23.Text = "iCurSelCell: 	 "
		lbl24.Text = "selKey:		 "
		lbl25.Text = "selChord:		 "

		lbl26.Text = "tmrUpdate_Interval:	 "
		lbl27.Text = "tmrUpdate:	 "
		lbl28.Text = "timerCounts:	 "


	End Sub

	Private Sub FrmGlobals_Click(sender As Object, e As EventArgs) Handles Me.Click

		If globalsTimer.Enabled = False Then
			updateData()
		End If

	End Sub

	Private Sub FrmGlobals_GotFocus(sender As Object, e As EventArgs) Handles Me.GotFocus

		If globalsTimer.Enabled = False Then
			updateData()
		End If

	End Sub

	Private Sub FrmGlobals_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

		If FrmTMain.TsmGlobes.Checked = True Then
			FrmTMain.TsmGlobes.Checked = False
		End If
		If FrmWMain.TsmGlobes.Checked = True Then
			FrmWMain.TsmGlobes.Checked = False
		End If

	End Sub

	Private Sub FrmGlobals_Shown(sender As Object, e As EventArgs) Handles Me.Shown

		If FrmTMain.TsmGlobes.Checked = False Then
			FrmTMain.TsmGlobes.Checked = True
		End If
		If FrmWMain.TsmGlobes.Checked = False Then
			FrmWMain.TsmGlobes.Checked = True
		End If

	End Sub
End Class