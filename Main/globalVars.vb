

Namespace World

    Module Vars

        Public Class vMain
            'Debug On or Off?
            Public Shared Debug_On As Integer = 0
            'Form Sizing variables
            Public Shared sizeSmall As Integer = 0
            Public Shared pM As Double = 1

            'Tall Standards
            Public Shared frmTallSm As Integer() = {555, 788}   '<---TALL, SMALL W x H
            Public Shared frmTall As Integer() = {540, 775}     '<---TALL, LARGE W x H
            Public Shared hubTHold As Integer() = {0, 353}
            Public Shared hubTHUD1 As Integer() = {115, 26}
            Public Shared hubTHUD2 As Integer() = {403, 26}
            'Wide Standards
            Public Shared frmWideSm As Integer() = {971, 590}   '<---WIDE, SMALL W x H
            Public Shared frmWide As Integer() = {984, 570}     '<---WIDE, LARGE W x H
            Public Shared hubWHold As Integer() = {0, 270}
            Public Shared hubWHUD1 As Integer() = {420, 35}
            Public Shared hubWHUD2 As Integer() = {537, 35}
            'Initial Numbers
            Public Shared frmTWidth As Single = frmTall(0) '540
            Public Shared frmTHeight As Single = frmTall(1) '775
            Public Shared frmWWidth As Single = frmWide(0) '990
            Public Shared frmWHeight As Single = frmWide(1) '310
            Public Shared frmChWidth As Single = frmChng '400
            Public Shared frmChHeight As Single = 1250
            'Public Shared frmChContW As Integer = 40 '40
            Public Shared screenWidth As Integer = Screen.PrimaryScreen.Bounds.Width
            Public Shared screenHeight As Integer = Screen.PrimaryScreen.Bounds.Height
            'Program settings
            Public Shared varOrientT As Integer
            Public Shared varFund As Integer
            Public Shared varFG As Integer
            Public Shared varRels As Integer
            Public Shared varSubs As Integer
            Public Shared varAOT As Integer
            Public Shared varMajOn As Integer = 0
            Public Shared varMinOn As Integer = 0
            'Public Shared varNegHarm As Integer = 0
            'Child Forms
            Public Shared varChange As Integer = 0
            Public Shared frmChng As Integer = 575              '<---frmChange, WIDTH
            Public Shared varWheel As Integer = 0

            'housekeeping
            Public Shared rowHeight As Integer() = {26, 63, 38, 44}
            Public Shared colWidth As Integer() = {39, 41, 37}
            Public Shared WrowHeight As Integer() = {26, 33, 31}
            Public Shared WcolWidth As Integer() = {71, 69, 67}
            'Public colWidth As Integer() = {30, 32, 28}
            Public Shared iCurSelCell As Integer() = {0, 0}
            Public Shared selKey As String = ""
            Public Shared selChord As String = ""

            'font sizes regulation
            Public Shared ReadOnly fontSizeV As Integer() = {5, 5, 5, 5, 5, 6, 7, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29}

            'wide font sizes (no magic numbers!)
            Public Const fs_WCellSm As Integer = 7
            Public Const fs_WHud2 As Integer = 9
            Public Const fs_WHud1 As Integer = 10
            Public Const fs_WKeyG As Integer = 10
            Public Const fs_WAccSm As Integer = 11
            Public Const fs_WCell As Integer = 12
            Public Const fs_WAccMd As Integer = 13
            Public Const fs_WChordBl As Integer = 14
            Public Const fs_WCellMd As Integer = 16
            Public Const fs_WCellLg As Integer = 20

            'tall font sizes
            Public Const fs_TCellSm As Integer = 7
            Public Const fs_THud2 As Integer = 9
            Public Const fs_THud1 As Integer = 10
            Public Const fs_TKeyG As Integer = 10
            Public Const fs_TAccSm As Integer = 11
            Public Const fs_TCell As Integer = 12
            Public Const fs_TAccMd As Integer = 13
            Public Const fs_TChordBl As Integer = 14
            Public Const fs_TCellMd As Integer = 16
            Public Const fs_TCellLg As Integer = 20
        End Class

        Public Class vErrors
            ''Custom Errors
            Public err_NAME As String
            Public err_CODE As Integer
            Public Const err0 As Integer = 100
            Public Const err1 As Integer = 101
            Public Const err2 As Integer = 102
            Public Const err3 As Integer = 103
            Public Const err4 As Integer = 104
            Public Const err5 As Integer = 105
            Public Const err6 As Integer = 106
            Public Const err7 As Integer = 107
            Public Const err8 As Integer = 108
        End Class

        Public Class vTrans
            'KEYCHANGER SETTINGS
            Public Shared origKey As Integer = 0
            Public Shared destKey As Integer = 0
            Public Shared encOrigKey As Integer = 0
            Public Shared encDestKey As Integer = 0
            Public Shared steps As Integer = 0
        End Class

        Public Class vTable
            'hover vars
            'Public cellBGColor As Color()
            'Public DarkerColor As Color()

            'selection vars
            Public Shared selCell As Integer() = {0, 0}
            Public Shared currKey As Integer() = {0, 0}
            Public Shared prevKey As Integer

            'Color variables - BACKCOLORS
            Public Shared ReadOnly minMajGuide As Integer() = {248, 219, 156}
            Public Shared ReadOnly TypeGuide As Integer() = {249, 162, 152}
            Public Shared ReadOnly chordCol As Integer() = {125, 29, 17}
            Public Shared ReadOnly KeyCol As Integer() = {150, 150, 46}
            Public Shared ReadOnly MajCol As Integer() = {100, 100, 100}
            Public Shared ReadOnly minCol As Integer() = {160, 160, 160}
            Public Shared ReadOnly perfCol As Integer() = {190, 190, 190}
            Public Shared ReadOnly dimCol As Integer() = {130, 130, 130}
            'Color variables - FORECOLORS
            Public Shared ReadOnly minMajGuide_F As Integer() = {0, 0, 0}
            Public Shared ReadOnly typeGuide_F As Integer() = {0, 0, 0}
            Public Shared ReadOnly chordCol_F As Integer() = {255, 255, 255}
            Public Shared ReadOnly KeyCol_F As Integer() = {255, 255, 255}
            Public Shared ReadOnly MajCol_F As Integer() = {255, 255, 255}
            Public Shared ReadOnly minCol_F As Integer() = {255, 255, 255}
            Public Shared ReadOnly perfCol_F As Integer() = {255, 255, 255}
            Public Shared ReadOnly dimCol_F As Integer() = {255, 255, 255}

            Public Shared ReadOnly nonSelCellC_F As Integer() = {255, 255, 255}

            '  --+<<::::::::| REVISED COLORS |:::::::>>+--            
            '
            'ITEM		    SELECTED		        NOT SELECTED
            '--------   -------------       -------------
            'Tone Gd	  b:{126,91,27}		    b:{248,219,156}
            'Tech. Gd	  b:{255,255,255}     b:{249,162,152}
            'Chord C	  b:{207,106,93}	    b:{125,29,17}
            'Key Co		  b:{205,207,93}	    b:{150,150,46}

            'Maj C		  b:{165,165,165}		  b:{100,100,100}
            'Dim C		  b:{195,195,195}		  b:{130,130,130}
            'min C		  b:{225,225,225}		  b:{160,160,160}
            'Perf C		  b:{255,255,255}		  b:{190,190,190}
            '		
            'SelCell	b:{71,89,138}

            'Selected Color Vars - BACKCOLORS
            Public Shared ReadOnly selminMajG As Integer() = {126, 91, 27}
            Public Shared ReadOnly seltypeG As Integer() = {255, 255, 255}
            Public Shared ReadOnly selChordCol As Integer() = {207, 106, 93}
            Public Shared ReadOnly selKeyCol As Integer() = {205, 207, 93}
            Public Shared ReadOnly selMajCol As Integer() = {165, 165, 165}
            Public Shared ReadOnly selminCol As Integer() = {225, 225, 225}
            Public Shared ReadOnly selPerfCol As Integer() = {255, 255, 255}
            Public Shared ReadOnly seldimCol As Integer() = {195, 195, 195}
            Public Shared ReadOnly selCellC As Integer() = {71, 89, 138}
            'Selected Color Vars - FORECOLORS
            Public Shared ReadOnly selminMajG_F As Integer() = {255, 255, 255}
            Public Shared ReadOnly selTypeG_F As Integer() = {0, 0, 0}
            Public Shared ReadOnly selChordCol_F As Integer() = {0, 0, 0}
            Public Shared ReadOnly selKeyCol_F As Integer() = {0, 0, 0}
            Public Shared ReadOnly selMajCol_F As Integer() = {0, 0, 0}
            Public Shared ReadOnly selminCol_F As Integer() = {0, 0, 0}
            Public Shared ReadOnly selPerfCol_F As Integer() = {0, 0, 0}
            Public Shared ReadOnly seldimCol_F As Integer() = {0, 0, 0}
            Public Shared ReadOnly selCellC_F As Integer() = {255, 255, 255}

        End Class

    End Module

    '			ST	NAME	 		  ABBR.   CHORD
    ' 0 Unison |dim2nd	   P1|D2   C |Dbb
    ' 1 aug.1st|min.2nd	  A1|m2   C#|Db
    ' 2 Maj.2nd|dim.3rd   M2|D3   D |Ebb
    ' 3 aug.2rd|min.3rd	  A2|m3   D#|Eb
    ' 4 Maj.3rd|dim.4th   M3|D4   E |Fb
    ' 5 aug.3rd|Per.4th   A3|P4   E#|F
    ' 6 aug.4th|dim.5th   A4|D5   F#|Gb
    ' 7 Per.5th|dim.6th   P5|D6   G |Abb
    ' 8 aug.5th|min.6th	  A5|m6   G#|Ab
    ' 9 Maj.6th|dim.7th   M6|D7   A |Bbb
    '10 aug.6th|min.7th	  A6|m7   A#|Bb
    '11 Maj.7th|dim.Oct	  M7|D 	  B |Cb
    '12 aug.7th|Octave 	  A7|P8   C |Dbb
    '#b♮

End Namespace