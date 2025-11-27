Imports reChording
Imports reChording.World.vErrors
Imports reChording.Transpose.Functions


Namespace World

    Module exceptionalErrors

        Dim appFn As New Transpose.Functions()
        Dim appErrs As New vErrors()

        <Serializable>
        Public Class tooManyStepsException
            Inherits Exception
            Public ReadOnly Property errorName As String
            Public Sub New()
            End Sub
            Public Sub New(message As String)
                MyBase.New(message)
            End Sub
            Public Sub New(message As String, errorName As String)
                Me.New(message)
                errorName = "Too Many Steps"
                appErrs.err_NAME = errorName
                appErrs.err_CODE = 100
                MsgBox("Error " & appErrs.err_NAME & appErrs.err_CODE.ToString() & ": Input Out of Bounds for Transposing. (int < 12)")
            End Sub
        End Class

        Public Class invalidChordException
            Inherits Exception
            Public ReadOnly Property errorName As String
            Public Sub New()
            End Sub
            Public Sub New(message As String)
                MyBase.New(message)
            End Sub
            Public Sub New(message As String, errorName As String)
                Me.New(message)
                errorName = "Invalid Chord Number"
                appErrs.err_NAME = errorName
                appErrs.err_CODE = 101
                MsgBox("Error " & appErrs.err_NAME & appErrs.err_CODE.ToString() & ": Input Out of Bounds. (int < 1)")
            End Sub
        End Class

        Public Class invalidChordHighException
            Inherits Exception
            Public ReadOnly Property errorName As String
            Public Sub New()
            End Sub
            Public Sub New(message As String)
                MyBase.New(message)
            End Sub
            Public Sub New(message As String, errorName As String)
                Me.New(message)
                errorName = "Bad Chord Number"
                appErrs.err_NAME = errorName
                appErrs.err_CODE = 102
                MsgBox("Error " & appErrs.err_NAME & appErrs.err_CODE.ToString() & ": Chord Number is Too Big.			 (int > 12)")
            End Sub
        End Class

        Public Class nonNumberChordsException
            Inherits Exception
            Public ReadOnly Property errorName As String
            Public Sub New()
            End Sub
            Public Sub New(message As String)
                MyBase.New(message)
            End Sub
            Public Sub New(message As String, errorName As String)
                Me.New(message)
                errorName = "Chord Non-Number Mismatch"
                appErrs.err_NAME = errorName
                appErrs.err_CODE = 103
                MsgBox("Error " & appErrs.err_NAME & appErrs.err_CODE.ToString() & ": Chord Number input as non-integer.")
            End Sub
        End Class

        Public Class badKeyIndexException
            Inherits Exception
            Public ReadOnly Property errorName As String
            Public Sub New()
            End Sub
            Public Sub New(message As String)
                MyBase.New(message)
            End Sub
            Public Sub New(message As String, errorName As String)
                Me.New(message)
                errorName = "Bad Key Index"
                appErrs.err_NAME = errorName
                appErrs.err_CODE = 104
                MsgBox("Error " & appErrs.err_NAME & appErrs.err_CODE.ToString() & ": Invalid Index number entered.	(0 < int < 12)")
            End Sub
        End Class

        Public Class badIndexException
            Inherits Exception
            Public ReadOnly Property errorName As String
            Public Sub New()
            End Sub
            Public Sub New(message As String)
                MyBase.New(message)
            End Sub
            Public Sub New(message As String, errorName As String)
                Me.New(message)
                errorName = "Bad Index"
                appErrs.err_NAME = errorName
                appErrs.err_CODE = 105
                MsgBox("Error " & appErrs.err_NAME & appErrs.err_CODE.ToString() & ": Bad Index number entered. (1 < int < 12.5)")
            End Sub
        End Class

        Public Class notFoundException
            Inherits Exception
            Public ReadOnly Property errorName As String
            Public Sub New()
            End Sub
            Public Sub New(message As String)
                MyBase.New(message)
            End Sub
            Public Sub New(message As String, errorName As String)
                Me.New(message)
                errorName = "Not Found"
                appErrs.err_NAME = errorName
                appErrs.err_CODE = 106
                MsgBox("Error " & appErrs.err_NAME & appErrs.err_CODE.ToString() & ": Index number input returned no value.	(404, Not found)")
            End Sub
        End Class

        Public Class nonNumberException
            Inherits Exception
            Public ReadOnly Property errorName As String
            Public Sub New()
            End Sub
            Public Sub New(message As String)
                MyBase.New(message)
            End Sub
            Public Sub New(message As String, errorName As String)
                Me.New(message)
                errorName = "Non-Number"
                appErrs.err_NAME = errorName
                appErrs.err_CODE = 107
                MsgBox("Error " & appErrs.err_NAME & appErrs.err_CODE.ToString() & ": Number input non-number.	(input integers only)")
            End Sub
        End Class

        Public Class unknownException
            Inherits Exception
            Public ReadOnly Property errorName As String
            Public Sub New()
            End Sub
            Public Sub New(message As String)
                MyBase.New(message)
            End Sub
            Public Sub New(message As String, errorName As String)
                Me.New(message)
                errorName = "Unknown"
                appErrs.err_NAME = errorName
                appErrs.err_CODE = 108
                MsgBox("Error " & appErrs.err_NAME & appErrs.err_CODE.ToString() & ": Input indecipherable.")
            End Sub
        End Class

        'MASTER ERROR LIST - ERRORS ARE CODED 100-199
        '  -100: Too many steps input For transposing. (int < 12)
        '  -101: Invalid Chord number input.			 (int < 1)
        '  -102: Invalid Chord number input Is.			 (int > 12)
        '  -103: Chord number input non-number.		 	 (input integers only)
        '  -104: Invalid Index number input Is.			 (0 < int < 12)
        '  -105: Invalid Index number input Is.			 (1 < int < 12.5)
        '  -106: Index number input returned no value.	 (404, Not found)
        '  -107: Key number input non-number.			 (input integers only)
        '  -108: An Unknown Error has Occurred.			 (input = ??)

    End Module

End Namespace