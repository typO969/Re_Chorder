Imports System.Reflection
Imports System.Runtime.InteropServices
Imports reChording.World.Vars.vMain
Imports reChording.World.Vars.vTable
Imports reChording.World.exceptionalErrors
Imports reChording.addon.Colors
Imports reChording.Transpose.Functions
Public Class FrmTMain

		Dim appFn As New Transpose.Functions()

		'Load user32 for doublebuffering
		<DllImport("user32.dll")>
		Private Shared Function ReleaseCapture() As Boolean
		End Function
		Private Declare Function GetCapture Lib "user32" Alias "GetCapture" () As Integer
		Private Const WM_NCLBUTTONDOWN As Integer = &HA1

		Public Shared Sub enableDoubleBuffered(Dgv As DataGridView)
				Dim dgvType As Type = Dgv.[GetType]()
				Dim pi As PropertyInfo = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
				pi.SetValue(Dgv, True, Nothing)
		End Sub

		Private Sub FrmTMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
				enableDoubleBuffered(DgvTall)

				varOrientT = My.Settings.cfgTall
				varFund = My.Settings.cfgFund
				varFG = My.Settings.cfgFG
				varRels = My.Settings.cfgRels
				varSubs = My.Settings.cfgSubs
				varAOT = My.Settings.cfgAOT
				varChange = My.Settings.cfgChange
				'varNegHarm = My.Settings.cfgNegHarms
				'varWheel = My.Settings.cfgWheel

				'Sm-max: 1920 x 1200
				'Lg-min: 2560 x 1440
				'Lg-max: 3840 x 2160
				If screenWidth <= 1920 And screenHeight <= 1200 Then
						sizeSmall = 1
						TsmSize.Text = "Larger Size"
				ElseIf screenWidth > 2000 And screenHeight > 1300 Then
						sizeSmall = 0
						TsmSize.Text = "Smaller Size"
				End If

				resetMajMin()
				resizeContents()
				Text = ProductName & " v" & ProductVersion

				'On top Settings
				If varAOT = 1 Then
						setAOT(Me, 1)
						setAOT(FrmWMain, 1)
						setAOT(FrmChange, 1)
						setAOT(FrmWheel, 1)
						TsmOnTop.Checked = True
				Else
						setAOT(Me, 0)
						setAOT(FrmWMain, 0)
						setAOT(FrmChange, 0)
						setAOT(FrmWheel, 0)
						TsmOnTop.Checked = False
				End If

				'set up huds
				rxtHUD1.BackColor = Color.FromArgb(KeyCol(0), KeyCol(1), KeyCol(2))
				rxtHUD2.BackColor = Color.FromArgb(KeyCol(0), KeyCol(1), KeyCol(2))
				rxtHUD1.ForeColor = Color.FromArgb(KeyCol_F(0), KeyCol_F(1), KeyCol_F(2))
				rxtHUD2.ForeColor = Color.FromArgb(KeyCol_F(0), KeyCol_F(1), KeyCol_F(2))

				PaintTargets_Load("T")
				FrmChange.Location = New Point(Me.Location.X - FrmChange.Width, Me.Location.Y)
				'FrmNegHarms.Location = New Point(Me.Location.X + FrmChange.Width, Me.Location.Y)

				If varChange = 1 Then
						FrmChange.Show()
						TsmChange.Checked = True
				ElseIf varChange = 0 Then
						FrmChange.Hide()
						TsmChange.Checked = False
				End If

				If varWheel = 1 Then
						FrmWheel.Show()
						TsmWheel.Checked = True
				ElseIf varWheel = 0 Then
						FrmWheel.Hide()
						TsmWheel.Checked = False
				End If

				If varOrientT = 0 Then
						FrmwMain.Show()
						Hide()
				ElseIf varOrientT = 1 Then
						Show()
						FrmwMain.Hide()
				End If
		End Sub

		Private Sub TsmExit_Click(sender As Object, e As EventArgs) Handles TsmExit.Click
				Application.Exit()
		End Sub

		Private Sub TsmSettings_Click(sender As Object, e As EventArgs) Handles TsmSettings.Click
				FrmSettings.Show()
				Hide()
				If varOrientT = 1 Then
						FrmSettings.radOrientT.Checked = True
				ElseIf varOrientT = 0 Then
						FrmSettings.radOrientW.Checked = True
						'Else
				End If
				If varFund = 1 Then
						FrmSettings.cbVizFund.Checked = True
				ElseIf varFund = 0 Then
						FrmSettings.cbVizFund.Checked = False
						'Else
				End If
				If varFG = 1 Then
						FrmSettings.cbVizFG.Checked = True
				ElseIf varFG = 0 Then
						FrmSettings.cbVizFG.Checked = False
						'Else
				End If
				If varRels = 1 Then
						FrmSettings.cbVizRels.Checked = True
				ElseIf varRels = 0 Then
						FrmSettings.cbVizRels.Checked = False
						'Else
				End If
				If varSubs = 1 Then
						FrmSettings.cbVizSubs.Checked = True
				ElseIf varSubs = 0 Then
						FrmSettings.cbVizSubs.Checked = False
						'Else
				End If
				FrmSettings.settGr1.Enabled = True
				FrmSettings.settGr2.Enabled = True
				FrmSettings.BtnClose.Enabled = True
		End Sub

		Private Sub TsmAbout_Click(sender As Object, e As EventArgs) Handles TsmAbout.Click
				Dim tsmCheck As Integer = Math.Abs(CInt(FrmSplash.Visible))
				If tsmCheck <> 1 Then
						FrmSplash.Show()
				Else
						FrmSplash.Hide()
				End If
		End Sub

		Private Sub TsmOnTop_Click(sender As Object, e As EventArgs) Handles TsmOnTop.Click
				Dim newAOT As Integer = getAOT(Me)
				TsmOnTop.Checked = TsmOnTop.Checked = False

				If newAOT = 0 Then
						setAOT(Me, 1)
						setAOT(FrmwMain, 1)
						setAOT(FrmChange, 1)
						setAOT(FrmWheel, 1)
				ElseIf newAOT = 1 Then
						setAOT(Me, 0)
						setAOT(FrmWMain, 0)
						setAOT(FrmChange, 0)
						setAOT(FrmWheel, 0)
				End If

		End Sub

		Private Sub TsmSize_Click(sender As Object, e As EventArgs) Handles TsmSize.Click
				sizeSmall = If(sizeSmall = 1, 0, 1)
				TsmSize.Text = If(sizeSmall = 1, "Larger Size", "Smaller Size")
				resizeContents()

				DgvTall.ClearSelection()
				Size = New Size(CInt(frmTWidth * pM), CInt(frmTHeight * pM))
				DgvTall.Refresh()
				StartPosition = FormStartPosition.CenterScreen
				CenterToScreen()

				PaintTargets_Load("T")
		End Sub

		Private Sub TsmChange_Click(sender As Object, e As EventArgs) Handles TsmChange.Click
				varChange = If(varChange = 1, 0, 1)
				TsmChange.Checked = If(TsmChange.Checked = True, False, True)

				If varChange = 1 Then
						FrmChange.Show()
				Else
						FrmChange.Hide()
				End If

				My.Settings.cfgChange = varChange
				My.Settings.Save()
		End Sub

		Private Sub TsmWheel_Click(sender As Object, e As EventArgs) Handles TsmWheel.Click
				varWheel = If(varWheel = 1, 0, 1)
				TsmWheel.Checked = If(TsmWheel.Checked = True, False, True)

				If varWheel = 1 Then
						FrmWheel.Hide()
				Else
						FrmWheel.Show()
				End If

				My.Settings.cfgWheel = varWheel
				My.Settings.Save()
		End Sub

		Private Sub TsmWide_Click(sender As Object, e As EventArgs) Handles TsmWide.Click
				varOrientT = If(varOrientT = 1, 0, 1) ' Toggle the value of varOrientT

				If varOrientT = 1 Then
						FrmwMain.Hide()
						Show()
				Else
						FrmwMain.Show()
						Hide()
				End If

				My.Settings.cfgTall = varOrientT
				My.Settings.Save()
		End Sub

		Private Sub DgvTall_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DgvTall.CellMouseClick
				'reset row selection
				For rs = 1 To 14 Step 1
						If rs = 7 Or rs = 8 Then
								rs += 1
						Else
								DgvTall.Rows(rs).Cells(0).Style.BackColor = Color.FromArgb(chordCol(0), chordCol(1), chordCol(2))
								DgvTall.Rows(rs).Cells(1).Style.BackColor = Color.FromArgb(KeyCol(0), KeyCol(1), KeyCol(2))
								DgvTall.Rows(rs).Cells(2).Style.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))
								DgvTall.Rows(rs).Cells(3).Style.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))
								DgvTall.Rows(rs).Cells(4).Style.BackColor = Color.FromArgb(perfCol(0), perfCol(1), perfCol(2))
								DgvTall.Rows(rs).Cells(5).Style.BackColor = Color.FromArgb(dimCol(0), dimCol(1), dimCol(2))
								DgvTall.Rows(rs).Cells(6).Style.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))
								DgvTall.Rows(rs).Cells(7).Style.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))
								DgvTall.Rows(rs).Cells(8).Style.BackColor = Color.FromArgb(perfCol(0), perfCol(1), perfCol(2))
								DgvTall.Rows(rs).Cells(9).Style.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))
								DgvTall.Rows(rs).Cells(10).Style.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))
								DgvTall.Rows(rs).Cells(11).Style.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))
								DgvTall.Rows(rs).Cells(12).Style.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))

								'now update the font colors
								For c = 0 To 12 Step 1
										DgvTall.Rows(rs).Cells(c).Style.ForeColor = Color.FromArgb(nonSelCellC_F(0), nonSelCellC_F(1), nonSelCellC_F(2))
								Next c
						End If
				Next rs
				'reset guide rows
				For ck = 0 To 12 Step 1
						DgvTall.Rows(0).Cells(ck).Style.BackColor = Color.FromArgb(TypeGuide(0), TypeGuide(1), TypeGuide(2))
						DgvTall.Rows(7).Cells(ck).Style.BackColor = Color.FromArgb(TypeGuide(0), TypeGuide(1), TypeGuide(2))
						DgvTall.Rows(8).Cells(ck).Style.BackColor = Color.FromArgb(TypeGuide(0), TypeGuide(1), TypeGuide(2))
						DgvTall.Rows(15).Cells(ck).Style.BackColor = Color.FromArgb(TypeGuide(0), TypeGuide(1), TypeGuide(2))
						DgvTall.Rows(16).Cells(ck).Style.BackColor = Color.FromArgb(minMajGuide(0), minMajGuide(1), minMajGuide(2))
				Next ck

				With DgvTall
						Try
								Select_Col(e)

								'Rows before hoes
								If .CurrentCellAddress.Y <= 0 Or .CurrentCellAddress.Y = 7 Or .CurrentCellAddress.Y = 8 Or .CurrentCellAddress.Y = 15 Or .CurrentCellAddress.Y = 16 Then
										Select_None(e)
								ElseIf .CurrentCellAddress.Y = 1 Then       'C Chord/Key ROW
										Select_Row(1, e)
								ElseIf .CurrentCellAddress.Y = 2 Then       'C# Chord/Key ROW
										Select_Row(2, e)
								ElseIf .CurrentCellAddress.Y = 3 Then       'D Chord/Key ROW
										Select_Row(3, e)
								ElseIf .CurrentCellAddress.Y = 4 Then       'D# Chord/Key ROW
										Select_Row(4, e)
								ElseIf .CurrentCellAddress.Y = 5 Then       'E Chord/Key ROW
										Select_Row(5, e)
								ElseIf .CurrentCellAddress.Y = 6 Then       'F Chord/Key ROW
										Select_Row(6, e)
								ElseIf .CurrentCellAddress.Y = 9 Then        'F# Chord/Key ROW
										Select_Row(9, e)
								ElseIf .CurrentCellAddress.Y = 10 Then       'G Chord/Key ROW
										Select_Row(10, e)
								ElseIf .CurrentCellAddress.Y = 11 Then       'G# Chord/Key ROW
										Select_Row(11, e)
								ElseIf .CurrentCellAddress.Y = 12 Then       'A Chord/Key ROW
										Select_Row(12, e)
								ElseIf .CurrentCellAddress.Y = 13 Then       'A# Chord/Key ROW
										Select_Row(13, e)
								ElseIf .CurrentCellAddress.Y = 14 Then       'B Chord/Key ROW
										Select_Row(14, e)
								Else
										Select_None(e)
										.Invalidate()
										'Paint trigger
								End If

								'Column Infogauger
								Dim selCellValue As String = UCase(Replace(DgvTall(e.ColumnIndex, e.RowIndex).Value.ToString, " ", "/"))
								Dim selCellKeyValue As String = UCase(Replace(DgvTall(0, e.RowIndex).Value.ToString, " ", "/"))
								'Dim selCellKeyInfo As String = DgvTall(0, e.RowIndex).Value.ToString & "-" & DgvTall(3, e.RowIndex).Value.ToString & "-" & DgvTall(4, e.RowIndex).Value.ToString
								'Dim SelCellRow As Integer = selCell(1)
								If .CurrentCellAddress.X = 0 Then
										rxtHUD1.Text = selCellValue & " Chord"
										rxtHUD2.Text = "in the key of " & selCellKeyValue
								ElseIf .CurrentCellAddress.X = 1 Then
										rxtHUD1.Text = "Key of " & selCellKeyValue
										rxtHUD2.Text = "is signified by the following accidentalals: " & selCellValue
								ElseIf .CurrentCellAddress.X = 2 Then
										rxtHUD1.Text = selCellValue & " Note"
										rxtHUD2.Text = "[+3] ♭3: min.3rd |+2: Aug.2nd"
								ElseIf .CurrentCellAddress.X = 3 Then
										rxtHUD1.Text = selCellValue & " Note"
										rxtHUD2.Text = "[+4] 3: Maj.3rd"
								ElseIf .CurrentCellAddress.X = 4 Then
										rxtHUD1.Text = selCellValue & " Note"
										rxtHUD2.Text = "[+7] 5: Perf.5th"
								ElseIf .CurrentCellAddress.X = 5 Then
										rxtHUD1.Text = selCellValue & " Note"
										rxtHUD2.Text = "[+6] °5: dim.5th |+4: Aug.4th"
								ElseIf .CurrentCellAddress.X = 6 Then
										rxtHUD1.Text = selCellValue & " Note"
										rxtHUD2.Text = "[+1] ♭2: min.2nd |[+13] ♭9: min.9th"
								ElseIf .CurrentCellAddress.X = 7 Then
										rxtHUD1.Text = selCellValue & " Note"
										rxtHUD2.Text = "[+2] 2: Maj.2nd |su2: Sus.2nd |[+14] 9: Maj.9th"
								ElseIf .CurrentCellAddress.X = 8 Then
										rxtHUD1.Text = selCellValue & " Note"
										rxtHUD2.Text = "[+5] 4: Perf.4th |su4: Sus.4th |[+17] 11: Perf.11th"
								ElseIf .CurrentCellAddress.X = 9 Then
										rxtHUD1.Text = selCellValue & " Note"
										rxtHUD2.Text = "[+10] ♭7: min.7th |Dom.7th |+6: Aug.6th"
								ElseIf .CurrentCellAddress.X = 10 Then
										rxtHUD1.Text = selCellValue & " Note"
										rxtHUD2.Text = "[+11] 7M: Maj.7th"
								ElseIf .CurrentCellAddress.X = 11 Then
										rxtHUD1.Text = selCellValue & " Note"
										rxtHUD2.Text = "[+9] 6: Maj.6th |°7: dim.7th |[+21] 13: Maj.13th (rel min → 1st chord)"
								ElseIf .CurrentCellAddress.X = 12 Then
										rxtHUD1.Text = selCellValue & " Note"
										rxtHUD2.Text = "[+8] ♭6: min.6th |+5: Aug.5th |[+20] ♭13: min.13th"
								Else
										rxtHUD1.Text = selCellValue & " N/a"
										rxtHUD2.Text = "N/A Selected"
								End If

								'update guide colors to current
								.Rows(0).Cells(e.ColumnIndex).Style.BackColor = Color.FromArgb(seltypeG(0), seltypeG(1), seltypeG(2))
								.Rows(7).Cells(e.ColumnIndex).Style.BackColor = Color.FromArgb(seltypeG(0), seltypeG(1), seltypeG(2))
								.Rows(8).Cells(e.ColumnIndex).Style.BackColor = Color.FromArgb(seltypeG(0), seltypeG(1), seltypeG(2))
								.Rows(15).Cells(e.ColumnIndex).Style.BackColor = Color.FromArgb(seltypeG(0), seltypeG(1), seltypeG(2))
								.Rows(16).Cells(e.ColumnIndex).Style.BackColor = Color.FromArgb(selminMajG(0), selminMajG(1), selminMajG(2))

								'CHANGE COLORS / CURR SEL CELL
								.Rows(e.RowIndex).Cells(e.ColumnIndex).Style.SelectionBackColor = Color.FromArgb(selCellC(0), selCellC(1), selCellC(2))
								.Rows(e.RowIndex).Cells(e.ColumnIndex).Style.SelectionForeColor = Color.FromArgb(selCellC_F(0), selCellC_F(1), selCellC_F(2))

						Catch ex As ArgumentOutOfRangeException
								Debug.WriteLine("Exception Message: " & ex.Message)
						End Try
				End With
				'DgvTall.Invalidate()
				Refresh()
		End Sub

		Private Sub DgvTall_Paint(sender As Object, e As PaintEventArgs) Handles DgvTall.Paint
				Dim dataDict As New Dictionary(Of Integer, (core As Rectangle(), funcGrade As Rectangle(), relations As Rectangle(), subset As Rectangle())) From {
										{1, (coreC.ToArray(), funcGradeC.ToArray(), relationsC.ToArray(), subsetC.ToArray())},
										{2, (coreDb.ToArray(), funcGradeDb.ToArray(), relationsDb.ToArray(), subsetDb.ToArray())},
										{3, (coreD.ToArray(), funcGradeD.ToArray(), relationsD.ToArray(), subsetD.ToArray())},
										{4, (coreEb.ToArray(), funcGradeEb.ToArray(), relationsEb.ToArray(), subsetEb.ToArray())},
										{5, (coreE.ToArray(), funcGradeE.ToArray(), relationsE.ToArray(), subsetE.ToArray())},
										{6, (coreF.ToArray(), funcGradeF.ToArray(), relationsF.ToArray(), subsetF.ToArray())},
										{9, (coreGb.ToArray(), funcGradeGb.ToArray(), relationsGb.ToArray(), subsetGb.ToArray())},
										{10, (coreG.ToArray(), funcGradeG.ToArray(), relationsG.ToArray(), subsetG.ToArray())},
										{11, (coreAb.ToArray(), funcGradeAb.ToArray(), relationsAb.ToArray(), subsetAb.ToArray())},
										{12, (coreA.ToArray(), funcGradeA.ToArray(), relationsA.ToArray(), subsetA.ToArray())}
								}

				'Major or minor restrictive overlay
				Dim majFillBrush As New SolidBrush(Color.FromArgb(250, blackening(0), blackening(1), blackening(2)))
				Dim minFillBrush As New SolidBrush(Color.FromArgb(100, blackening(0), blackening(1), blackening(2)))
				If varMajOn = 1 Then
						FillRectangles(blackenMaj, majFillBrush, e.Graphics)
						FillRectangles(blueminMaj, minFillBrush, e.Graphics)
				ElseIf varMinOn = 1 Then
						FillRectangles(blackenMin, majFillBrush, e.Graphics)
						FillRectangles(blueminMin, minFillBrush, e.Graphics)
				End If

				'all other cell paint events
				If dataDict.ContainsKey(selCell(1)) Then
						Dim data = dataDict(selCell(1))

						If selCell(1) = 1 Or selCell(1) = 2 Or selCell(1) = 3 Or selCell(1) = 4 Or selCell(1) = 5 Or selCell(1) = 6 Or selCell(1) = 9 Or selCell(1) = 10 Or selCell(1) = 11 Or selCell(1) = 12 Or selCell(1) = 13 Or selCell(1) = 14 Then
								DrawCellData(e, data, varFund, varFG, varRels, varSubs)
						End If
				End If

		End Sub

		Private Sub DrawCellData(e As PaintEventArgs, data As (core As Rectangle(), funcGrade As Rectangle(), relations As Rectangle(), subset As Rectangle()), varFund As Integer, varFG As Integer, varRels As Integer, varSubs As Integer)

				If varFund = 1 Then
						Dim ColDBlue As New SolidBrush(Color.FromArgb(125, deepBlue(0), deepBlue(1), deepBlue(2)))
						FillRectangles(data.core, ColDBlue, e.Graphics)
				End If

				If varFG = 1 Then
						Dim ColBlue2 As New SolidBrush(Color.FromArgb(140, liteBlue(0), liteBlue(1), liteBlue(2)))
						FillRectangles(data.funcGrade, ColBlue2, e.Graphics)
				End If

				If varRels = 1 Then
						Dim ColRed As New SolidBrush(Color.FromArgb(150, midRed(0), midRed(1), midRed(2)))
						FillRectangles(data.relations, ColRed, e.Graphics)
				End If

				If varSubs = 1 Then
						Dim ColOran As New SolidBrush(Color.FromArgb(150, liteOrange(0), liteOrange(1), liteOrange(2)))
						FillRectangles(data.subset, ColOran, e.Graphics)
				End If

		End Sub

		Private Sub FillRectangles(rectangles As IEnumerable(Of Rectangle), brush As SolidBrush, graphics As Graphics)
				For Each rect As Rectangle In rectangles
						graphics.FillRectangle(brush, rect)
				Next
		End Sub

		Friend Sub DgvTall_SelectionChanged(sender As Object, e As EventArgs) Handles DgvTall.SelectionChanged
				'Get the current cell location.
				selCell = {DgvTall.CurrentCellAddress.X, DgvTall.CurrentCellAddress.Y}
				' Debug.WriteLine("selcell -> string: " & selCell(0) & ", " & selCell(1))

		End Sub

		Private Sub DgvTall_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvTall.CellFormatting
				'FONT OF CURRENT SEL CELL
				Dim dgv = TryCast(sender, DataGridView)

				If dgv.Rows(e.RowIndex).Selected Then
						e.CellStyle.Font = New Font(e.CellStyle.Font, FontStyle.Bold)
				End If
		End Sub

		Private Sub DgvTall_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DgvTall.CellPainting
				'RED BOX DRAWING
				Try
						Dim selectedCellCount As Integer = DgvTall.GetCellCount(DataGridViewElementStates.Selected)

						If selectedCellCount > 0 Then
								If e.ColumnIndex >= 0 And e.RowIndex >= 1 Then
										Dim csc As New Rectangle
										csc = DgvTall.GetCellDisplayRectangle(selCell(0), selCell(1), False)

										e.Paint(csc, DataGridViewPaintParts.All)

										Dim selCellPen As Pen
										selCellPen = New Pen(Drawing.Color.Red) With {.Width = 2}
										'DgvTall.Invalidate()

										Try
												e.Graphics.DrawLine(selCellPen, csc.Left, csc.Top, csc.Right, csc.Top)
												e.Graphics.DrawLine(selCellPen, csc.Left, csc.Bottom - 1, csc.Right, csc.Bottom - 1)
												e.Graphics.DrawLine(selCellPen, csc.Left, csc.Top, csc.Left, csc.Bottom)
												e.Graphics.DrawLine(selCellPen, csc.Right - 1, csc.Top, csc.Right - 1, csc.Bottom)

												'e.Handled = True
										Finally
												selCellPen.Dispose()
										End Try
								Else
										'some code
								End If

						End If
				Catch ex As ArgumentOutOfRangeException
						'some code
				Catch ex As NullReferenceException
						'some code
				End Try
		End Sub

		Public Sub resizeContents()
				'hubHold As Integer() = {0, 353}
				'hubHUD1 As Integer() = {115, 26}
				'hubHUD2 As Integer() = {403, 26}
				'frmTallSm As Integer() = {555, 788}
				'frmTall As Integer() = {540, 775}
				'frmChng As Integer = 400

				If sizeSmall = 1 Then       'Make it smaller
			'SMALL - frmTMain:	555 x 788 (*.75) = 416.25 x 591	
			'				 frmWMain:	971 x 555 (*.75) = 728.25 x 416.25
			'				 frmChange:	400 x 788 (*.75) = 300 x 591
			pM = 0.75
			fplLBLHolder.Left = CInt(hubTHold(0) * pM)
						fplLBLHolder.Top = CInt(hubTHold(1) * pM)
						rxtHUD1.Width = CInt(hubTHUD1(0) * pM)
						rxtHUD1.Height = CInt(hubTHUD1(1) * pM)
						rxtHUD1.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_THud1), FontStyle.Bold)
						rxtHUD2.Width = CInt(hubTHUD2(0) * pM)
						rxtHUD2.Height = CInt(hubTHUD2(1) * pM)
						rxtHUD2.Font = New Font("Arial Narrow", appFn.FontSizer(fs_THud2), FontStyle.Regular)
						frmTWidth = frmTallSm(0)
						frmTHeight = frmTallSm(1)
                        frmChWidth = CInt(frmChng * pM)
				ElseIf sizeSmall = 0 Then       'make it larger
						'LARGE - frmTMain:		540 x 775
						'				 frmWMain:		984 x 570
						'				 frmChange:		400 x 755
						pM = 1
						fplLBLHolder.Left = CInt(hubTHold(0) * pM)
						fplLBLHolder.Top = CInt(hubTHold(1) * pM)
						rxtHUD1.Width = CInt(hubTHUD1(0) * pM)
						rxtHUD1.Height = CInt(hubTHUD1(1) * pM)
						rxtHUD1.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCell), FontStyle.Bold)
						rxtHUD2.Width = CInt(hubTHUD2(0) * pM)
						rxtHUD2.Height = CInt(hubTHUD2(1) * pM)
						rxtHUD2.Font = New Font("Arial Narrow", appFn.FontSizer(fs_THud1), FontStyle.Regular)
						frmTWidth = frmTall(0)
						frmTHeight = frmTall(1)
						frmChWidth = frmChng
				End If

				DgvTall.MinimumSize = New Size(CInt(520 * pM), CInt(713 * pM))

				Size = New Size(CInt(frmTWidth * pM), CInt(frmTHeight * pM))
				FrmChange.Size = New Size(CInt(frmChWidth), CInt(frmTHeight * pM))
                FrmChange.Location = New Point(Me.Location.X - FrmChange.Width, Me.Location.Y)
				DgvTall.ClearSelection()
				StartPosition = FormStartPosition.CenterScreen
				CenterToScreen()

				SetupDG()
				FormatDG()

		End Sub

		Private Sub FrmTMain_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
				'Dim FrmWSizee As String
				'Dim FrmHSizee As String
				'FrmWSizee = Convert.ToString(Me.Width)
				'FrmHSizee = Convert.ToString(Me.Height)
				'Debug.WriteLine(FrmWSizee & "," & FrmHSizee)
				'FrmChange.Location = New Point(Left - FrmChange.Width, Top)
		End Sub

		Private Sub resetMajMin()
				varMajOn = 0
				varMinOn = 0
				cbMaj.Checked = False
				cbMin.Checked = False

				DgvTall.Invalidate()
		End Sub

		Private Sub cbMaj_CheckedChanged(sender As Object, e As EventArgs) Handles cbMaj.CheckedChanged
		End Sub
		Private Sub cbMin_CheckedChanged(sender As Object, e As EventArgs)
		End Sub

		Private Sub cbMaj_Click(sender As Object, e As EventArgs) Handles cbMaj.Click
				Dim cbMajCheck As Integer = Math.Abs(CInt(cbMaj.Checked))
				'Debug.WriteLine("cbMajCheck = " & cbMajCheck.ToString() & ", varMinOn = " & varMinOn.ToString())

				If Math.Abs(CInt(cbMaj.Checked)) = cbMajCheck Then
						If cbMajCheck = 1 Then
								varMajOn = 1
								cbMaj.Checked = True
								cbMin.Checked = False
								varMinOn = 0
								DgvTall.Invalidate()
								'Debug.WriteLine("They are both 0")
						ElseIf cbMajCheck = 0 Then
								varMajOn = 0
								cbMaj.Checked = False
								DgvTall.Invalidate()
								'Debug.WriteLine("They are both 1")
						End If
				Else
						resetMajMin()
				End If
		End Sub

		Private Sub cbMin_Click(sender As Object, e As EventArgs) Handles cbMin.Click
				Dim cbMinCheck As Integer = Math.Abs(CInt(cbMin.Checked))
				'Debug.WriteLine("cbMinCheck = " & cbMinCheck.ToString() & ", varMajOn = " & varMajOn.ToString())

				If Math.Abs(CInt(cbMin.Checked)) = cbMinCheck Then
						If cbMinCheck = 1 Then
								varMinOn = 1
								cbMin.Checked = True
								cbMaj.Checked = False
								varMajOn = 0
								DgvTall.Invalidate()
								'Debug.WriteLine("They are both 0")
						ElseIf cbMinCheck = 0 Then
								varMinOn = 0
								cbMin.Checked = False
								DgvTall.Invalidate()
								'Debug.WriteLine("They are both 1")
						End If
				Else
						resetMajMin()
				End If
		End Sub

		Public Sub Select_Col(e As DataGridViewCellMouseEventArgs)

				'column selection backgrounds
				For c = 1 To 14 Step 1
						If c = 7 Then
								c += 1
								'ElseIf c = 8 Then
								'		c += 1
						Else
								DgvTall.Rows(c).Cells(e.ColumnIndex).Style.BackColor = Color.FromArgb(selminCol(0), selminCol(1), selminCol(2))
								DgvTall.Rows(c).Cells(e.ColumnIndex).Style.ForeColor = Color.FromArgb(selminCol_F(0), selminCol_F(1), selminCol_F(2))
						End If
				Next c

		End Sub

		Public Sub Select_Row(selrow As Integer, e As DataGridViewCellMouseEventArgs)

				'row selection setting backgrounds
				DgvTall.Rows(selrow).Cells(0).Style.BackColor = Color.FromArgb(selChordCol(0), selChordCol(1), selChordCol(2))
				DgvTall.Rows(selrow).Cells(1).Style.BackColor = Color.FromArgb(selKeyCol(0), selKeyCol(1), selKeyCol(2))
				DgvTall.Rows(selrow).Cells(2).Style.BackColor = Color.FromArgb(selminCol(0), selminCol(1), selminCol(2))
				DgvTall.Rows(selrow).Cells(3).Style.BackColor = Color.FromArgb(selMajCol(0), selMajCol(1), selMajCol(2))
				DgvTall.Rows(selrow).Cells(4).Style.BackColor = Color.FromArgb(selPerfCol(0), selPerfCol(1), selPerfCol(2))
				DgvTall.Rows(selrow).Cells(5).Style.BackColor = Color.FromArgb(seldimCol(0), seldimCol(1), seldimCol(2))
				DgvTall.Rows(selrow).Cells(6).Style.BackColor = Color.FromArgb(selminCol(0), selminCol(1), selminCol(2))
				DgvTall.Rows(selrow).Cells(7).Style.BackColor = Color.FromArgb(selMajCol(0), selMajCol(1), selMajCol(2))
				DgvTall.Rows(selrow).Cells(8).Style.BackColor = Color.FromArgb(selPerfCol(0), selPerfCol(1), selPerfCol(2))
				DgvTall.Rows(selrow).Cells(9).Style.BackColor = Color.FromArgb(selminCol(0), selminCol(1), selminCol(2))
				DgvTall.Rows(selrow).Cells(10).Style.BackColor = Color.FromArgb(selMajCol(0), selMajCol(1), selMajCol(2))
				DgvTall.Rows(selrow).Cells(11).Style.BackColor = Color.FromArgb(selMajCol(0), selMajCol(1), selMajCol(2))
				DgvTall.Rows(selrow).Cells(12).Style.BackColor = Color.FromArgb(selminCol(0), selminCol(1), selminCol(2))

				'font colors
				DgvTall.Rows(selrow).Cells(0).Style.ForeColor = Color.FromArgb(selChordCol_F(0), selChordCol_F(1), selChordCol_F(2))
				DgvTall.Rows(selrow).Cells(1).Style.ForeColor = Color.FromArgb(selKeyCol_F(0), selKeyCol_F(1), selKeyCol_F(2))
				DgvTall.Rows(selrow).Cells(2).Style.ForeColor = Color.FromArgb(selminCol_F(0), selminCol_F(1), selminCol_F(2))
				DgvTall.Rows(selrow).Cells(3).Style.ForeColor = Color.FromArgb(selMajCol_F(0), selMajCol_F(1), selMajCol_F(2))
				DgvTall.Rows(selrow).Cells(4).Style.ForeColor = Color.FromArgb(selPerfCol_F(0), selPerfCol_F(1), selPerfCol_F(2))
				DgvTall.Rows(selrow).Cells(5).Style.ForeColor = Color.FromArgb(seldimCol_F(0), seldimCol_F(1), seldimCol_F(2))
				DgvTall.Rows(selrow).Cells(6).Style.ForeColor = Color.FromArgb(selminCol_F(0), selminCol_F(1), selminCol_F(2))
				DgvTall.Rows(selrow).Cells(7).Style.ForeColor = Color.FromArgb(selMajCol_F(0), selMajCol_F(1), selMajCol_F(2))
				DgvTall.Rows(selrow).Cells(8).Style.ForeColor = Color.FromArgb(selPerfCol_F(0), selPerfCol_F(1), selPerfCol_F(2))
				DgvTall.Rows(selrow).Cells(9).Style.ForeColor = Color.FromArgb(selminCol_F(0), selminCol_F(1), selminCol_F(2))
				DgvTall.Rows(selrow).Cells(10).Style.ForeColor = Color.FromArgb(selMajCol_F(0), selMajCol_F(1), selMajCol_F(2))
				DgvTall.Rows(selrow).Cells(11).Style.ForeColor = Color.FromArgb(selMajCol_F(0), selMajCol_F(1), selMajCol_F(2))
				DgvTall.Rows(selrow).Cells(12).Style.ForeColor = Color.FromArgb(selminCol_F(0), selminCol_F(1), selminCol_F(2))

				'paint the refs
				If varFund = 1 Then
						DgvTall.Invalidate(core_Blue)
				End If
				If varFG = 1 Then
						DgvTall.Invalidate(fg_Blue)
				End If
				If varRels = 1 Then
						DgvTall.Invalidate(rel_Red)
				End If
				If varSubs = 1 Then
						DgvTall.Invalidate(sub_Orange)
				End If
		End Sub

		Public Sub Select_None(e As DataGridViewCellMouseEventArgs)
				DgvTall.ClearSelection()
				DgvTall.CurrentCell = Nothing
				'reset row selection

				For rs = 1 To 14 Step 1
						If rs = 7 Or rs = 8 Then
								rs += 1
						Else
								DgvTall.Rows(rs).Cells(0).Style.BackColor = Color.FromArgb(chordCol(0), chordCol(1), chordCol(2))
								DgvTall.Rows(rs).Cells(1).Style.BackColor = Color.FromArgb(KeyCol(0), KeyCol(1), KeyCol(2))
								DgvTall.Rows(rs).Cells(2).Style.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))
								DgvTall.Rows(rs).Cells(3).Style.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))
								DgvTall.Rows(rs).Cells(4).Style.BackColor = Color.FromArgb(perfCol(0), perfCol(1), perfCol(2))
								DgvTall.Rows(rs).Cells(5).Style.BackColor = Color.FromArgb(dimCol(0), dimCol(1), dimCol(2))
								DgvTall.Rows(rs).Cells(6).Style.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))
								DgvTall.Rows(rs).Cells(7).Style.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))
								DgvTall.Rows(rs).Cells(8).Style.BackColor = Color.FromArgb(perfCol(0), perfCol(1), perfCol(2))
								DgvTall.Rows(rs).Cells(9).Style.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))
								DgvTall.Rows(rs).Cells(10).Style.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))
								DgvTall.Rows(rs).Cells(11).Style.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))
								DgvTall.Rows(rs).Cells(12).Style.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))

								For c = 1 To 14 Step 1
										If c = 7 Or c = 8 Then
												c += 1
										Else
												DgvTall.Rows(c).Cells(e.ColumnIndex).Style.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))
												DgvTall.Rows(c).Cells(e.ColumnIndex).Style.ForeColor = Color.FromArgb(selCellC_F(0), selCellC_F(1), selCellC_F(2))
										End If
								Next c
						End If
				Next rs

		End Sub

		Private Sub shouldIHide()
				If varOrientT = 1 Then
						FrmwMain.Hide()
						Show()
				ElseIf varOrientT = 0 Then
						FrmwMain.Show()
						Hide()
				End If

		End Sub

		Private Sub TsmGlobes_Click(sender As Object, e As EventArgs) Handles TsmGlobes.Click
				If FrmGlobals.Visible = False Then
						FrmGlobals.Show()
						TsmGlobes.Checked = True
				Else
						FrmGlobals.Hide()
						TsmGlobes.Checked = False
				End If

		End Sub

		Private Sub FrmTMain_Shown(sender As Object, e As EventArgs) Handles Me.Shown
				resizeContents()
				shouldIHide()

		End Sub

		'____________________________________
		'SELECTION OPTIONS: cell and row
		'datagridview.CurrentCell.RowIndex
		'DataGridView1.CurrentCellAddress
		'dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value

		':::::::::::::::::::::::::::::::: reChorder NOTES & TODO ::::::::::::::::::::::::::::::::
		'ALPHA FEATURES
		'TODO.a-b Wheel Window

		'-----------------------------------------------------------------------------------------------------
		'MASTER BETA FEATURES:
		'TODO.b: if column(1) is selected, signifies key relationships
		'TODO.ish: thicker lines as necessary on columns 0,1,3,5,7,8,10
		'TODO.ish: set styles for each area and apply
		'TODO.b: possibly a dream feature or maybe not, cellselect is done by mouse, but a temporary zoom selection is made by mousehover
		'-----------------------------------------------------------------------------------------------------

End Class