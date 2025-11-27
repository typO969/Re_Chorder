Imports reChording.World.exceptionalErrors
Imports reChording.World.Vars
Imports reChording.World.Vars.vMain
Imports reChording.World.Vars.vTrans
Imports reChording.World.Vars.vErrors
Imports reChording.Theory.keyClass

Namespace Transpose
		Friend Class Functions

				Public Function FontSizer(fSize As Integer) As Integer
						If fSize < 7 Then
								fSize = CInt(fSize * pM)
						End If
						If fSize >= 7 Then
								fSize = CInt(fSize * pM)
						End If
						Return fSize
				End Function

				Public Shared Sub setAOT(source As Form, switch As Integer)

						If switch = 1 Then
								source.TopMost = True
								varAOT = 1
						ElseIf switch = 0 Then
								source.TopMost = False
								varAOT = 0
						End If

						My.Settings.cfgAOT = varAOT
						My.Settings.Save()

				End Sub

				Public Shared Function getAOT(source As Form) As Integer
						Dim tempTop As Integer = Math.Abs(CInt(source.TopMost))

						If varAOT = tempTop Then
								If varAOT = 1 Then
										Return 1
								ElseIf varAOT = 0 Then
										Return 0
								End If
						End If

						Return -1
				End Function

				Public Sub fixAOT(source As Form, switch As Integer)

						If varAOT = 1 Then
								setAOT(source, switch)
						ElseIf varAOT = 0 Then
								setAOT(source, switch)
						End If
				End Sub

				Public Sub keyMaster(source As Integer, dest As Integer)

						Dim Keys As New Dictionary(Of Integer, Integer) From {
								{lbKey.Gb, key.Gb},
								{lbKey.Db, key.Db},
								{lbKey.Ab, key.Ab},
								{lbKey.Eb, key.Eb},
								{lbKey.Bb, key.Bb},
								{lbKey.F, key.F},
								{lbKey.C, key.C},
								{lbKey.G, key.G},
								{lbKey.D, key.D},
								{lbKey.A, key.A},
								{lbKey.E, key.E},
								{lbKey.B, key.B},
								{lbKey.Fsh, key.Fsh},
								{lbKey.Csh, key.Db}
						}

						If IsNumeric(source) And IsNumeric(dest) Then
								'if errorcode = -1 then input was empty
								If source = -1 Or dest = -1 Then encOrigKey = err8  'empty
								If source > 99 Or dest > 99 Then encOrigKey = err1  'some other error
								If source < 99 And dest < 99 Then

										If Keys.ContainsKey(source) Then encOrigKey = Keys(source)
										If Keys.ContainsKey(dest) Then encDestKey = Keys(dest)
										'output name of keys to debug to verify
										'Dim kHome As String = If(FrmChange.cmbInputKey.SelectedItem IsNot Nothing, FrmChange.cmbInputKey.SelectedItem.ToString(), "")
										'Dim kDest As String = If(FrmChange.cmbOutKey.SelectedItem IsNot Nothing, FrmChange.cmbOutKey.SelectedItem.ToString(), "")
										steps = encDestKey - encOrigKey
								End If
						Else
								'init error code
						End If
				End Sub

				Public Class Chord
						Private Shared ReadOnly rootNotes As String() = {"C", "C#", "Db", "D", "D#", "Eb", "E", "F", "F#", "Gb", "G", "G#", "Ab", "A", "A#", "Bb", "B"}
						Private Shared ReadOnly noteNums As Integer() = {1, 2, 2, 3, 4, 4, 5, 6, 7, 7, 8, 9, 9, 10, 11, 11, 12}

						Public Shared accidental As String = ""
						Public Shared quality As String = ""

						Public Property Name As String

						Public Property chordNum As Integer

						Public Sub New(Name As String)
								Me.Name = Name
								chordNum = chord2Num(Me.Name)
						End Sub

						Private Function chord2Num(chord As String) As Integer
								Dim rootNote As String = If(chord.Length > 0, chord(0), "")

								If chord.Length > 1 Then
										If chord(1) = "#" Then
												accidental = "#"
										ElseIf chord(1) = "b" Then
												accidental = "b"
										End If
								End If

								quality = getQuality(chord)
								Dim rootNoteIndex As Integer = Array.IndexOf(rootNotes, rootNote)
								If rootNoteIndex >= 0 Then
										Dim noteNumber As Integer = noteNums(rootNoteIndex)
										Return noteNumber
								Else
										Return Nothing
								End If

								Return Nothing
						End Function

						Private Function getQuality(chord As String) As String
								If chord.Contains("m"c) Then
										quality = "m"
								ElseIf chord.Contains("dim") Or chord.Contains("d"c) Then
										quality = "dim"
								ElseIf chord.Contains("aug") Or chord.Contains("a"c) Then
										quality = "aug"
								ElseIf chord.Contains("sus") Or chord.Contains("s"c) Then
										quality = "sus"
								End If

								Return quality
						End Function

						Friend Function [mod](x As Single, m As Integer) As Single
								Dim r As Single = x Mod m
								Return If(r < 0, r + m, r)
						End Function

						'new_number = (old_number + key_change) mod 12
						Public Function transpose(chord As String, steps As Integer) As String
								Dim newNoteNumber As Integer = CInt([mod](chordNum + steps, 12))
								If newNoteNumber = 0 Then newNoteNumber = 12
								Dim newRootNote As Integer = newNoteNumber
								Dim newChord As String = num2Chord(newRootNote)
								newChord += getMods(chord)

								accidental = ""
								quality = ""
								Return newChord
						End Function

						Private Function num2Chord(noteNumber As Integer) As String
								Dim index As Integer = Array.IndexOf(noteNums, noteNumber)

								If index >= 0 AndAlso index <= rootNotes.Length Then
										Dim rootNote As String = rootNotes(index)
										Return rootNote
								Else
										If index < 0 Then Return "ern"
										If index > rootNotes.Length Then Return "erb"

										Return "i"
								End If
						End Function

						Private Function getMods(chord As String) As String
								Dim modifiers As String = ""

								If chord.Length > 1 Then
										If accidental <> "" And accidental.Length < 2 Then modifiers += accidental
										If quality <> "" And quality.Length < 4 Then modifiers += quality
								End If

								Return modifiers
						End Function

				End Class

		End Class
End Namespace