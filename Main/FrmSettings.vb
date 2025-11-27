Imports reChording.World.Vars.vMain


Public Class FrmSettings

		Private Sub FrmSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
				Text = "ReChorder Settings, Options, Wings n' Things"

				If varOrientT = 1 Then
						radOrientT.Checked = True
				ElseIf varOrientT = 0 Then
						radOrientW.Checked = True
						'Else
				End If
				If varFund = 1 Then
						cbVizFund.Checked = True
				ElseIf varFund = 0 Then
						cbVizFund.Checked = False
						'Else
				End If
				If varFG = 1 Then
						cbVizFG.Checked = True
				ElseIf varFG = 0 Then
						cbVizFG.Checked = False
						'Else
				End If
				If varRels = 1 Then
						cbVizRels.Checked = True
				ElseIf varRels = 0 Then
						cbVizRels.Checked = False
						'Else
				End If
				If varSubs = 1 Then
						cbVizSubs.Checked = True
				ElseIf varSubs = 0 Then
						cbVizSubs.Checked = False
						'Else
				End If
				If varMajOn = 1 Then
						cbMaj.Checked = True
						cbMin.Enabled = False
				ElseIf varMajOn = 0 Then
						cbMaj.Checked = False
						cbMin.Enabled = True
						'Else
				End If
				If varMinOn = 1 Then
						cbMin.Checked = True
						cbMaj.Enabled = False
				ElseIf varMinOn = 0 Then
						cbMin.Checked = False
						cbMaj.Enabled = True
						'Else
				End If
		End Sub

		Private Sub BtnClose_Click(sender As Object, e As EventArgs) Handles BtnClose.Click
				settGr1.Enabled = False
				settGr2.Enabled = False
				BtnClose.Enabled = False

				If radOrientT.Checked Then
						varOrientT = 1
						My.Settings.cfgTall = 1
				ElseIf radOrientW.Checked Then
						varOrientT = 0
						My.Settings.cfgTall = 0
				End If
				If Not cbVizSim.Checked Then
						If cbVizFund.Checked Then
								varFund = 1
								My.Settings.cfgFund = 1
						Else
								varFund = 0
								My.Settings.cfgFund = 0
						End If

						If cbVizFG.Checked Then
								varFG = 1
								My.Settings.cfgFG = 1
						Else
								varFG = 0
								My.Settings.cfgFG = 0
						End If

						If cbVizRels.Checked Then
								varRels = 1
								My.Settings.cfgRels = 1
						Else
								varRels = 0
								My.Settings.cfgRels = 0
						End If

						If cbVizSubs.Checked Then
								varSubs = 1
								My.Settings.cfgSubs = 1
						Else
								varSubs = 0
								My.Settings.cfgSubs = 0
						End If

				ElseIf cbVizSim.Checked Then

						If cbVizFund.Checked Then
								varFund = 1
								My.Settings.cfgFund = 1
								varFG = 1
								My.Settings.cfgFG = 1
						Else
								varFund = 0
								My.Settings.cfgFund = 0
								varFG = 0
								My.Settings.cfgFG = 0
						End If
						If cbVizRels.Checked Then
								varRels = 1
								My.Settings.cfgRels = 1
								varSubs = 1
								My.Settings.cfgSubs = 1
						Else
								varRels = 0
								My.Settings.cfgRels = 0
								varSubs = 0
								My.Settings.cfgSubs = 0
						End If
				End If
				If cbMaj.Checked Then
						varMajOn = 1
				End If
				If cbMin.Checked Then
						varMinOn = 1
				End If
				My.Settings.Save()
				Hide()

				If varOrientT = 1 Then
						FrmTMain.Show()
						FrmwMain.Hide()
				ElseIf varOrientT = 0 Then
						FrmwMain.Show()
						FrmTMain.Hide()
				Else
						MsgBox("Something got fucked up. Loading initial state.", MsgBoxStyle.OkOnly, "Errore")
						FrmTMain.Show()
				End If

				If varChange = 1 Then
						FrmChange.Show()
				ElseIf varChange = 0 Then
						FrmChange.Hide()
				Else
						FrmChange.Hide()
				End If

				If varWheel = 1 Then
						FrmWheel.Show()
				ElseIf varWheel = 0 Then
						FrmWheel.Hide()
				Else
						FrmWheel.Hide()
				End If

				If cbMaj.Checked And cbMin.Checked Then
						MsgBox("Cannot Select both Major and minor to emphasize")
						settGr1.Enabled = True
						settGr2.Enabled = True
						BtnClose.Enabled = True
						cbMaj.Checked = False
						cbMin.Checked = False
				End If

		End Sub

		Private Sub cbVizFund_CheckedChanged(sender As Object, e As EventArgs) Handles cbVizFund.CheckedChanged
				If cbVizFund.CheckState = 1 Then
						lblOutput.Text = "The standard notes required to build the chord, includes root, m3, M3, P5, m7, m6."
				End If
		End Sub

		Private Sub cbVizFG_CheckedChanged(sender As Object, e As EventArgs) Handles cbVizFG.CheckedChanged
				If cbVizFG.CheckState = 1 Then
						lblOutput.Text = "Functional Grade shows the chord's proximity to the tonal center represented by the root in addition to displaying the grade of the membership."
				End If
		End Sub

		Private Sub cbVizRels_CheckedChanged(sender As Object, e As EventArgs) Handles cbVizRels.CheckedChanged
				If cbVizRels.CheckState = 1 Then
						lblOutput.Text = "Shows functional proximity to the chord, where harmonic function decides distance."
				End If
		End Sub

		Private Sub cbVizSubs_CheckedChanged(sender As Object, e As EventArgs) Handles cbVizSubs.CheckedChanged
				If cbVizSubs.CheckState = 1 Then
						lblOutput.Text = "The chord's common notes regardless of key."
				End If
		End Sub

		Private Sub cbVizSim_CheckedChanged(sender As Object, e As EventArgs) Handles cbVizSim.CheckedChanged
				If cbVizSim.Checked Then
						cbVizFG.Checked = False
						cbVizSubs.Checked = False
						cbVizFund.Checked = False
						cbVizRels.Checked = False
						cbVizFG.Enabled = False
						cbVizSubs.Enabled = False
				Else
						cbVizFG.Checked = False
						cbVizSubs.Checked = False
						cbVizFund.Checked = False
						cbVizRels.Checked = False
						cbVizFG.Enabled = True
						cbVizSubs.Enabled = True
				End If
		End Sub

		Private Sub cbMaj_CheckedChanged(sender As Object, e As EventArgs) Handles cbMaj.CheckedChanged
				If cbMaj.Checked Then
						cbMin.Checked = False
						cbMin.Enabled = False
				Else
						cbMin.Enabled = True
				End If
				If cbMaj.Checked And cbMin.Checked Then
						MsgBox("Cannot Select both Major and minor to emphasize")
						cbMaj.Checked = False
						cbMin.Checked = False
				End If
		End Sub

		Private Sub cbMin_CheckedChanged(sender As Object, e As EventArgs) Handles cbMin.CheckedChanged
				If cbMin.Checked Then
						cbMaj.Checked = False
						cbMaj.Enabled = False
				Else
						cbMaj.Enabled = True
				End If
				If cbMaj.Checked And cbMin.Checked Then
						MsgBox("Cannot Select both Major and minor to emphasize")
						cbMaj.Checked = False
						cbMin.Checked = False
				End If
		End Sub
End Class