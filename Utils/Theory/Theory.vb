Imports System.ComponentModel
Imports System.Runtime.CompilerServices
Imports reChording.Theory.EnumExtensions
Imports reChording.Annotations

Namespace Annotations

		<AttributeUsage(AttributeTargets.Field, AllowMultiple:=True)>
		Public Class AliasAttribute
				Inherits Attribute
				Public Property Name() As String
		End Class

		<AttributeUsage(AttributeTargets.Field, AllowMultiple:=True)>
		Public Class MultiAttribute
				Inherits Attribute
				Public Property Descriptions As New List(Of String)
				Public Sub New(description As String)
						Descriptions.Add(description)
				End Sub
				Public Sub AddDescription(description As String)
						Descriptions.Add(description)
				End Sub
		End Class

End Namespace

Namespace Theory
		Public Class keyClass
				Public Enum lbKey
						<Multi("Gb"), Multi("Ebm")> Gb = 0
						<Multi("F#"), Multi("D#m")> Fsh = 12
						<Multi("Db"), Multi("Bbm")> Db = 1
						<Multi("C#"), Multi("A#m")> Csh = 13
						<Multi("Ab"), Multi("Fm")> Ab = 2
						<Multi("Eb"), Multi("Cm")> Eb = 3
						<Multi("Bb"), Multi("Gm")> Bb = 4
						<Multi("F"), Multi("Dm")> F = 5
						<Multi("C"), Multi("Am")> C = 6
						<Multi("G"), Multi("Em")> G = 7
						<Multi("D"), Multi("Bm")> D = 8
						<Multi("A"), Multi("F#m")> A = 9
						<Multi("E"), Multi("C#m")> E = 10
						<Multi("B"), Multi("G#m")> B = 11
				End Enum

				Public Enum key
						<Multi("Gb"), Multi("Ebm")> Gb = 7
						<Multi("F#"), Multi("D#m")> Fsh = 7
						<Multi("Db"), Multi("Bbm")> Db = 2
						<Multi("C#"), Multi("A#m")> Csh = 2
						<Multi("Ab"), Multi("Fm")> Ab = 9
						<Multi("Eb"), Multi("Cm")> Eb = 4
						<Multi("Bb"), Multi("Gm")> Bb = 11
						<Multi("F"), Multi("Dm")> F = 6
						<Multi("C"), Multi("Am")> C = 1
						<Multi("G"), Multi("Em")> G = 8
						<Multi("D"), Multi("Bm")> D = 3
						<Multi("A"), Multi("F#m")> A = 10
						<Multi("E"), Multi("C#m")> E = 5
						<Multi("B"), Multi("G#m")> B = 12
				End Enum

		End Class

		Public Module EnumExtensions
				''' Retrieve description field from specific enum.
				<Extension()>
				Public Function GetDescription(value As [Enum]) As String
						Dim enumType = value.GetType()
						Dim field = enumType.GetField(value.ToString())
						Dim attributes = field.GetCustomAttributes(GetType(DescriptionAttribute), False)
						Return If(attributes.Length = 0, value.ToString(), CType(attributes(0), DescriptionAttribute).Description)
				End Function

		End Module

End Namespace

'root	abcdefg
'quality	Mmad7
'accidental	♮ ♯ ♭ 𝄫 𝄪
'bass	abcdefg