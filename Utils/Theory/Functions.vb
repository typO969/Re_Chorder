Imports reChording.World.exceptionalErrors
Imports reChording.World.Vars
Imports reChording.World.Vars.vMain
Imports reChording.World.Vars.vTrans
Imports reChording.World.Vars.vErrors
Imports reChording.Theory.keyClass
Imports System.Text.RegularExpressions

Namespace Transpose
	Friend Class Functions

		Private Shared ReadOnly noteToPitch As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase) From {
			{"C", 0}, {"B#", 0},
			{"C#", 1}, {"Db", 1},
			{"D", 2},
			{"D#", 3}, {"Eb", 3},
			{"E", 4}, {"Fb", 4},
			{"F", 5}, {"E#", 5},
			{"F#", 6}, {"Gb", 6},
			{"G", 7},
			{"G#", 8}, {"Ab", 8},
			{"A", 9},
			{"A#", 10}, {"Bb", 10},
			{"B", 11}, {"Cb", 11}
		}

		Private Shared ReadOnly sharpPitchNames As String() = {"C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"}
		Private Shared ReadOnly flatPitchNames As String() = {"C", "Db", "D", "Eb", "E", "F", "Gb", "G", "Ab", "A", "Bb", "B"}
		Private Shared ReadOnly circleOfFifthsPitches As Integer() = {6, 1, 8, 3, 10, 5, 0, 7, 2, 9, 4, 11}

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

		Public Function NegativeHarmonyText(input As String, keyIndex As Integer) As String
			If String.IsNullOrWhiteSpace(input) Then Return input

			Dim tonicPitch As Integer = KeyIndexToPitch(keyIndex)
			Dim axisRootIndex As Integer = Array.IndexOf(circleOfFifthsPitches, tonicPitch)
			Dim preferFlats As Boolean = (keyIndex <= 6)
			Dim lines As String() = input.Split(New String() {Environment.NewLine}, StringSplitOptions.None)
			Dim outLines As New List(Of String)()

			For Each rawLine As String In lines
				If String.IsNullOrWhiteSpace(rawLine) Then
					outLines.Add("")
					Continue For
				End If

				If rawLine.StartsWith("[") AndAlso rawLine.EndsWith("]") Then
					outLines.Add(rawLine)
					Continue For
				End If

				Dim tokens As String() = Regex.Split(rawLine.Trim(), "\s+")
				Dim outTokens As New List(Of String)()

				For Each token As String In tokens
					If token.Length = 0 Then Continue For
					outTokens.Add(NegativeHarmonyChord(token, axisRootIndex, preferFlats))
				Next

				outLines.Add(String.Join(" ", outTokens))
			Next

			Return String.Join(Environment.NewLine, outLines)
		End Function

		Private Function NegativeHarmonyChord(token As String, tonicPitch As Integer, preferFlats As Boolean) As String
			If String.IsNullOrWhiteSpace(token) Then Return token

			If token.Contains("/") Then
				Dim slashParts As String() = token.Split("/"c)
				For i As Integer = 0 To slashParts.Length - 1
					slashParts(i) = NegativeHarmonySingleChord(slashParts(i), tonicPitch, preferFlats)
				Next
				Return String.Join("/", slashParts)
			End If

			Return NegativeHarmonySingleChord(token, tonicPitch, preferFlats)
		End Function

		Private Function NegativeHarmonySingleChord(chord As String, axisRootIndex As Integer, preferFlats As Boolean) As String
			Dim rootLen As Integer = GetRootLengthLocal(chord)
			If rootLen = 0 OrElse chord.Length < rootLen Then Return chord

			Dim root As String = chord.Substring(0, rootLen)
			root = root.Replace("♯", "#").Replace("♭", "b").Replace("♮", "")

			Dim chordPitch As Integer
			If Not noteToPitch.TryGetValue(root, chordPitch) Then
				Return chord
			End If

			Dim chordCircleIndex As Integer = Array.IndexOf(circleOfFifthsPitches, chordPitch)
			If chordCircleIndex < 0 OrElse axisRootIndex < 0 Then Return chord

			Dim negCircleIndex As Integer = (2 * axisRootIndex + 1 - chordCircleIndex) Mod 12
			If negCircleIndex < 0 Then negCircleIndex += 12
			Dim negPitch As Integer = circleOfFifthsPitches(negCircleIndex)

			Dim negRoot As String = If(preferFlats, flatPitchNames(negPitch), sharpPitchNames(negPitch))
			negRoot = negRoot.Replace("#", "♯").Replace("b", "♭")

			Dim mods As String = If(chord.Length > rootLen, chord.Substring(rootLen), "")
			Dim flippedMods As String = FlipChordQuality(mods)
			Return negRoot & flippedMods
		End Function

		Private Function FlipChordQuality(mods As String) As String
			If String.IsNullOrEmpty(mods) Then Return "m"

			Dim remaining As String = ""
			If StartsWithIgnoreCase(mods, "maj7", remaining) Then Return "min(b6)" & remaining
			If StartsWithIgnoreCase(mods, "m7", remaining) Then Return "Maj6" & remaining
			If StartsWithIgnoreCase(mods, "min7", remaining) Then Return "Maj6" & remaining
			If StartsWithIgnoreCase(mods, "maj6", remaining) Then Return "min7" & remaining
			If StartsWithIgnoreCase(mods, "m6", remaining) Then Return "7" & remaining
			If StartsWithIgnoreCase(mods, "min6", remaining) Then Return "7" & remaining
			If StartsWithIgnoreCase(mods, "7", remaining) Then Return "min6" & remaining
			If StartsWithIgnoreCase(mods, "maj", remaining) Then Return "m" & remaining
			If StartsWithIgnoreCase(mods, "min", remaining) Then Return remaining
			If StartsWithIgnoreCase(mods, "m", remaining) Then Return remaining
			If StartsWithIgnoreCase(mods, "M", remaining) Then Return "m" & remaining

			Return mods
		End Function

		Private Function StartsWithIgnoreCase(value As String, prefix As String, ByRef remaining As String) As Boolean
			If value.Length >= prefix.Length AndAlso value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) Then
				remaining = value.Substring(prefix.Length)
				Return True
			End If

			remaining = value
			Return False
		End Function

		Private Function GetRootLengthLocal(chord As String) As Integer
			If String.IsNullOrEmpty(chord) Then Return 0
			If chord.Length > 1 Then
				Dim acc As Char = chord(1)
				If acc = "#"c OrElse acc = "♯"c OrElse acc = "b"c OrElse acc = "♭"c OrElse acc = "♮"c Then
					Return 2
				End If
			End If
			Return 1
		End Function

		Private Function KeyIndexToPitch(keyIndex As Integer) As Integer
			Select Case keyIndex
				Case 0, 12 ' Gb / F#
					Return 6
				Case 1, 13 ' Db / C#
					Return 1
				Case 2 ' Ab
					Return 8
				Case 3 ' Eb
					Return 3
				Case 4 ' Bb
					Return 10
				Case 5 ' F
					Return 5
				Case 6 ' C
					Return 0
				Case 7 ' G
					Return 7
				Case 8 ' D
					Return 2
				Case 9 ' A
					Return 9
				Case 10 ' E
					Return 4
				Case 11 ' B
					Return 11
				Case Else
					Return 0
			End Select
		End Function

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

			Public Property Name As String

			Public Property chordNum As Integer

			Public Sub New(Name As String)
				Me.Name = Name
				chordNum = chord2Num(Me.Name)
			End Sub

			Private Function chord2Num(chord As String) As Integer
				If String.IsNullOrWhiteSpace(chord) Then Return 0

				Dim rootLen As Integer = getRootLength(chord)
				Dim rootNote As String = chord.Substring(0, rootLen)
				rootNote = rootNote.Replace("♯", "#").Replace("♭", "b").Replace("♮", "")

				Dim rootNoteIndex As Integer = Array.IndexOf(rootNotes, rootNote)
				If rootNoteIndex >= 0 Then
					Dim noteNumber As Integer = noteNums(rootNoteIndex)
					Return noteNumber
				Else
					Return 0
				End If
			End Function

			Friend Function [mod](x As Single, m As Integer) As Single
				Dim r As Single = x Mod m
				Return If(r < 0, r + m, r)
			End Function

			'new_number = (old_number + key_change) mod 12
			Public Function transpose(chord As String, steps As Integer) As String
				If chordNum <= 0 Then Return chord

				Dim newNoteNumber As Integer = CInt([mod](chordNum + steps, 12))
				If newNoteNumber = 0 Then newNoteNumber = 12
				Dim newRootNote As Integer = newNoteNumber
				Dim newChord As String = num2Chord(newRootNote)
				newChord += getMods(chord)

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
				Dim rootLen As Integer = getRootLength(chord)
				If chord.Length <= rootLen Then Return ""
				Return chord.Substring(rootLen)
			End Function

			Private Function getRootLength(chord As String) As Integer
				If String.IsNullOrEmpty(chord) Then Return 0
				If chord.Length > 1 Then
					Dim acc As Char = chord(1)
					If acc = "#"c OrElse acc = "♯"c OrElse acc = "b"c OrElse acc = "♭"c OrElse acc = "♮"c Then
						Return 2
					End If
				End If
				Return 1
			End Function

		End Class

	End Class

	Public Class ClickFilter
		Implements IMessageFilter

		Public Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
			Const WM_LBUTTONDOWN As Integer = &H201
			Const WM_RBUTTONDOWN As Integer = &H204
			'Const WM_MBUTTONDOWN As Integer = &H207

			If m.Msg = WM_LBUTTONDOWN OrElse m.Msg = WM_RBUTTONDOWN Then 'OrElse m.Msg = WM_MBUTTONDOWN Then
				' Click detected inside the app
				Debug.WriteLine("Mouse click detected")
			End If

			Return False ' do not swallow the event
		End Function

	End Class

End Namespace