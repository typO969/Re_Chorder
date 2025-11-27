Imports reChording.World.Vars
Imports reChording.addon.Colors

Namespace addon
    Module Colors
        'RESERVED
        Public ReadOnly deepRed As Integer() = {125, 29, 17}
        Public ReadOnly airRed As Integer() = {255, 202, 195}
        'FUNCTIONAL GRADE-CORE
        Public ReadOnly deepBlue As Integer() = {19, 36, 85}
        Public ReadOnly darkBlue As Integer() = {44, 61, 114}
        Public ReadOnly midBlue As Integer() = {72, 89, 140}
        'FUNCTIONAL GRADE
        Public ReadOnly liteBlue As Integer() = {109, 124, 167}
        Public ReadOnly airBlue As Integer() = {159, 170, 201}
        'RELATIONSHIPS-CORE
        Public ReadOnly darkRed As Integer() = {169, 65, 52}
        'RELATIONSHIPS
        Public ReadOnly midRed As Integer() = {207, 106, 93}
        Public ReadOnly liteRed As Integer() = {247, 162, 151}
        'SUBSETS
        Public ReadOnly liteOrange As Integer() = {247, 217, 151}
        Public ReadOnly airOrange As Integer() = {255, 235, 195}
        'FRAGILITY-CORE
        Public ReadOnly deepOrange As Integer() = {125, 91, 17}
        'FRAGILITY
        Public ReadOnly darkOrange As Integer() = {169, 132, 52}
        Public ReadOnly midOrange As Integer() = {207, 171, 93}
        'RESERVED
        '  deepRed  125,29,17		7d1d11
        '  airRed   255,202,195		ffcac3        'RELATIONSHIPS-CORE-RED
        'CORE-Dk.BLUE                             '  darkRed  169,65,52		a94134
        '  deepBlue 19,36,85		132455        'RELATIONSHIPS-RED
        '  darkBlue 44,61,114		2c3d72        '  midRed   207,106,93		cf6a5d
        '  midBlue  72,89,140		48598c        '  liteRed  247,162,151		f7a297
        'FUNCTIONAL GRADE-Lt.BLUE                 'SUBSETS-ORANGE
        '  liteBlue 109,124,167		6d7ca7        '  liteOrange  247,217,151	f7d997
        '  airBlue  159,170,201		9faac9        '  airOrange   255,235,195	ffecc3

        'FRAGILITY-CORE-ORANGE
        '  deepOrange  125,91,17	7d5b11
        'FRAGILITY-ORANGE
        '  darkOrange  169,132,52	a98434
        '  midOrange   207,171,93	cfab5d
        Public core_Blue As New Rectangle
        Public fg_Blue As New Rectangle
        Public rel_Red As New Rectangle
        Public sub_Orange As New Rectangle

        Public ReadOnly blackening As Integer() = {40, 1, 40}
        Public maj_Dark As New Rectangle
        Public min_Dark As New Rectangle
        Public maj_DarkMin As New Rectangle
        Public min_DarkMin As New Rectangle
        Public blackenMaj As New List(Of Rectangle) From {}
        Public blackenMin As New List(Of Rectangle) From {}
        Public blueminMaj As New List(Of Rectangle) From {}
        Public blueminMin As New List(Of Rectangle) From {}

        'Ab/Abm
        Public funcGradeAb As New List(Of Rectangle) From {}
        Public relationsAb As New List(Of Rectangle) From {}
        Public subsetAb As New List(Of Rectangle) From {}
        Public coreAb As New List(Of Rectangle) From {}
        'Public funcGradeAbm As New List(Of Rectangle) From {}
        'Public relationsAbm As New List(Of Rectangle) From {}
        'Public subsetAbm As New List(Of Rectangle) From {}
        'Public coreAbm As New List(Of Rectangle) From {}
        'Public fgAbm_Blue As New Rectangle
        'Public rAbm_Red As New Rectangle
        'Public sAbm_Orange As New Rectangle
        'A/Am
        Public funcGradeA As New List(Of Rectangle) From {}
        Public relationsA As New List(Of Rectangle) From {}
        Public subsetA As New List(Of Rectangle) From {}
        Public coreA As New List(Of Rectangle) From {}
        'Public funcGradeAm As New List(Of Rectangle) From {}
        'Public relationsAm As New List(Of Rectangle) From {}
        'Public subsetAm As New List(Of Rectangle) From {}
        'Public coreAm As New List(Of Rectangle) From {}
        'Public fgAm_Blue As New Rectangle
        'Public rAm_Red As New Rectangle
        'Public sAm_Orange As New Rectangle
        'Bb/Bbm
        Public funcGradeBb As New List(Of Rectangle) From {}
        Public relationsBb As New List(Of Rectangle) From {}
        Public subsetBb As New List(Of Rectangle) From {}
        Public coreBb As New List(Of Rectangle) From {}
        'Public funcGradeBbm As New List(Of Rectangle) From {}
        'Public relationsBbm As New List(Of Rectangle) From {}
        'Public subsetBbm As New List(Of Rectangle) From {}
        'Public coreBbm As New List(Of Rectangle) From {}
        'Public fgBbm_Blue As New Rectangle
        'Public rBbm_Red As New Rectangle
        'Public sBbm_Orange As New Rectangle
        'B/Bm
        Public funcGradeB As New List(Of Rectangle) From {}
        Public relationsB As New List(Of Rectangle) From {}
        Public subsetB As New List(Of Rectangle) From {}
        Public coreB As New List(Of Rectangle) From {}
        'Public funcGradeBm As New List(Of Rectangle) From {}
        'Public relationsBm As New List(Of Rectangle) From {}
        'Public subsetBm As New List(Of Rectangle) From {}
        'Public coreBm As New List(Of Rectangle) From {}
        'Public fgBm_Blue As New Rectangle
        'Public rBm_Red As New Rectangle
        'Public sBm_Orange As New Rectangle
        'C/Cm
        Public funcGradeC As New List(Of Rectangle) From {}
        Public relationsC As New List(Of Rectangle) From {}
        Public subsetC As New List(Of Rectangle) From {}
        Public coreC As New List(Of Rectangle) From {}
        'Public funcGradeCm As New List(Of Rectangle) From {}
        'Public relationsCm As New List(Of Rectangle) From {}
        'Public subsetCm As New List(Of Rectangle) From {}
        'Public coreCm As New List(Of Rectangle) From {}
        'Public fgCm_Blue As New Rectangle
        'Public rCm_Red As New Rectangle
        'Public sCm_Orange As New Rectangle
        'Db/Dbm
        Public funcGradeDb As New List(Of Rectangle) From {}
        Public relationsDb As New List(Of Rectangle) From {}
        Public subsetDb As New List(Of Rectangle) From {}
        Public coreDb As New List(Of Rectangle) From {}
        'Public funcGradeDbm As New List(Of Rectangle) From {}
        'Public relationsDbm As New List(Of Rectangle) From {}
        'Public subsetDbm As New List(Of Rectangle) From {}
        'Public coreDbm As New List(Of Rectangle) From {}
        'Public fgDbm_Blue As New Rectangle
        'Public rDbm_Red As New Rectangle
        'Public sDbm_Orange As New Rectangle
        'D/Dm
        Public funcGradeD As New List(Of Rectangle) From {}
        Public relationsD As New List(Of Rectangle) From {}
        Public subsetD As New List(Of Rectangle) From {}
        Public coreD As New List(Of Rectangle) From {}
        'Public funcGradeDm As New List(Of Rectangle) From {}
        'Public relationsDm As New List(Of Rectangle) From {}
        'Public subsetDm As New List(Of Rectangle) From {}
        'Public coreDm As New List(Of Rectangle) From {}
        'Public fgDm_Blue As New Rectangle
        'Public rADm_Red As New Rectangle
        'Public sDm_Orange As New Rectangle
        'Eb/Ebm
        Public funcGradeEb As New List(Of Rectangle) From {}
        Public relationsEb As New List(Of Rectangle) From {}
        Public subsetEb As New List(Of Rectangle) From {}
        Public coreEb As New List(Of Rectangle) From {}
        'Public funcGradeEbm As New List(Of Rectangle) From {}
        'Public relationsEbm As New List(Of Rectangle) From {}
        'Public subsetEbm As New List(Of Rectangle) From {}
        'Public coreEbm As New List(Of Rectangle) From {}
        'Public fgEbm_Blue As New Rectangle
        'Public rEbm_Red As New Rectangle
        'Public sEbm_Orange As New Rectangle
        'E/Em
        Public funcGradeE As New List(Of Rectangle) From {}
        Public relationsE As New List(Of Rectangle) From {}
        Public subsetE As New List(Of Rectangle) From {}
        Public coreE As New List(Of Rectangle) From {}
        'Public funcGradeEm As New List(Of Rectangle) From {}
        'Public relationsEm As New List(Of Rectangle) From {}
        'Public subsetEm As New List(Of Rectangle) From {}
        'Public coreEm As New List(Of Rectangle) From {}
        'Public fgEm_Blue As New Rectangle
        'Public rEm_Red As New Rectangle
        'Public sEm_Orange As New Rectangle
        'F/Fm
        Public funcGradeF As New List(Of Rectangle) From {}
        Public relationsF As New List(Of Rectangle) From {}
        Public subsetF As New List(Of Rectangle) From {}
        Public coreF As New List(Of Rectangle) From {}
        'Public funcGradeFm As New List(Of Rectangle) From {}
        'Public relationsFm As New List(Of Rectangle) From {}
        'Public subsetFm As New List(Of Rectangle) From {}
        'Public coreFm As New List(Of Rectangle) From {}
        'Public fgFm_Blue As New Rectangle
        'Public rFm_Red As New Rectangle
        'Public sFm_Orange As New Rectangle
        'Gb/Gbm
        Public funcGradeGb As New List(Of Rectangle) From {}
        Public relationsGb As New List(Of Rectangle) From {}
        Public subsetGb As New List(Of Rectangle) From {}
        Public coreGb As New List(Of Rectangle) From {}
        'Public funcGradeGbm As New List(Of Rectangle) From {}
        'Public relationsGbm As New List(Of Rectangle) From {}
        'Public subsetGbm As New List(Of Rectangle) From {}
        'Public coreGbm As New List(Of Rectangle) From {}
        'Public fgGbm_Blue As New Rectangle
        'Public rGbm_Red As New Rectangle
        'Public sGbm_Orange As New Rectangle
        'G/Gm
        Public funcGradeG As New List(Of Rectangle) From {}
        Public relationsG As New List(Of Rectangle) From {}
        Public subsetG As New List(Of Rectangle) From {}
        Public coreG As New List(Of Rectangle) From {}
        'Public funcGradeGm As New List(Of Rectangle) From {}
        'Public relationsGm As New List(Of Rectangle) From {}
        'Public subsetGm As New List(Of Rectangle) From {}
        'Public coreGm As New List(Of Rectangle) From {}
        'Public fgGm_Blue As New Rectangle
        'Public rGm_Red As New Rectangle
        'Public sGm_Orange As New Rectangle
        Public hRowHeight As Integer = FrmTMain.DgvTall.ColumnHeadersHeight
        Public hRowWidth As Integer = FrmTMain.DgvTall.Width
        Public headerRow As New Rectangle(New Point(0, 0), New Size(hRowWidth, hRowHeight))

        Public hWRowHeight As Integer = FrmwMain.DgvWide.ColumnHeadersHeight
        Public hWRowWidth As Integer = FrmwMain.DgvWide.Width
        Public WheaderRow As New Rectangle(New Point(0, 0), New Size(hWRowWidth, hWRowHeight))

        Public Sub PaintTargets_Load(orient As String)
            orient = orient.ToUpper()

            If orient = "T" Then
                With FrmTMain.DgvTall
                    'MAJOR/MINOR DARKEN

                    blackenMin.Add(.GetColumnDisplayRectangle(3, False))
                    blackenMin.Add(.GetColumnDisplayRectangle(5, False))
                    blackenMin.Add(.GetColumnDisplayRectangle(6, False))
                    blackenMin.Add(.GetColumnDisplayRectangle(10, False))
                    blackenMin.Add(.GetColumnDisplayRectangle(11, False))
                    blackenMin.Add(headerRow)

                    blackenMaj.Add(.GetColumnDisplayRectangle(2, False))
                    blackenMaj.Add(.GetColumnDisplayRectangle(5, False))
                    blackenMaj.Add(.GetColumnDisplayRectangle(6, False))
                    blackenMaj.Add(.GetColumnDisplayRectangle(9, False))
                    blackenMaj.Add(.GetColumnDisplayRectangle(12, False))
                    blackenMaj.Add(.GetRowDisplayRectangle(16, False))


                    blueminMin.Add(.GetColumnDisplayRectangle(4, False))
                    blueminMin.Add(.GetColumnDisplayRectangle(7, False))
                    blueminMin.Add(.GetColumnDisplayRectangle(8, False))

                    blueminMaj.Add(.GetColumnDisplayRectangle(3, False))
                    blueminMaj.Add(.GetColumnDisplayRectangle(7, False))
                    blueminMaj.Add(.GetColumnDisplayRectangle(10, False))
                    blueminMaj.Add(.GetColumnDisplayRectangle(11, False))

                    'CORE
                    'Ab 0,11
                    coreAb.Add(.GetCellDisplayRectangle(0, 11, False))
                    coreAb.Add(.GetCellDisplayRectangle(7, 11, False))
                    coreAb.Add(.GetCellDisplayRectangle(3, 11, False))
                    coreAb.Add(.GetCellDisplayRectangle(8, 11, False))
                    coreAb.Add(.GetCellDisplayRectangle(4, 11, False))
                    coreAb.Add(.GetCellDisplayRectangle(11, 11, False))
                    coreAb.Add(.GetCellDisplayRectangle(10, 11, False))
                    'A  0,12
                    coreA.Add(.GetCellDisplayRectangle(0, 12, False))
                    coreA.Add(.GetCellDisplayRectangle(7, 12, False))
                    coreA.Add(.GetCellDisplayRectangle(3, 12, False))
                    coreA.Add(.GetCellDisplayRectangle(8, 12, False))
                    coreA.Add(.GetCellDisplayRectangle(4, 12, False))
                    coreA.Add(.GetCellDisplayRectangle(11, 12, False))
                    coreA.Add(.GetCellDisplayRectangle(10, 12, False))
                    'Bb 0,13
                    coreBb.Add(.GetCellDisplayRectangle(0, 13, False))
                    coreBb.Add(.GetCellDisplayRectangle(7, 13, False))
                    coreBb.Add(.GetCellDisplayRectangle(3, 13, False))
                    coreBb.Add(.GetCellDisplayRectangle(8, 13, False))
                    coreBb.Add(.GetCellDisplayRectangle(4, 13, False))
                    coreBb.Add(.GetCellDisplayRectangle(11, 13, False))
                    coreBb.Add(.GetCellDisplayRectangle(10, 13, False))
                    'B  0,14
                    coreB.Add(.GetCellDisplayRectangle(0, 14, False))
                    coreB.Add(.GetCellDisplayRectangle(7, 14, False))
                    coreB.Add(.GetCellDisplayRectangle(3, 14, False))
                    coreB.Add(.GetCellDisplayRectangle(8, 14, False))
                    coreB.Add(.GetCellDisplayRectangle(4, 14, False))
                    coreB.Add(.GetCellDisplayRectangle(11, 14, False))
                    'C  0,1
                    coreC.Add(.GetCellDisplayRectangle(0, 1, False))
                    coreC.Add(.GetCellDisplayRectangle(7, 1, False))
                    coreC.Add(.GetCellDisplayRectangle(3, 1, False))
                    coreC.Add(.GetCellDisplayRectangle(8, 1, False))
                    coreC.Add(.GetCellDisplayRectangle(4, 1, False))
                    coreC.Add(.GetCellDisplayRectangle(11, 1, False))
                    coreC.Add(.GetCellDisplayRectangle(10, 1, False))
                    'Db 0,2
                    coreDb.Add(.GetCellDisplayRectangle(0, 2, False))
                    coreDb.Add(.GetCellDisplayRectangle(7, 2, False))
                    coreDb.Add(.GetCellDisplayRectangle(3, 2, False))
                    coreDb.Add(.GetCellDisplayRectangle(8, 2, False))
                    coreDb.Add(.GetCellDisplayRectangle(4, 2, False))
                    coreDb.Add(.GetCellDisplayRectangle(11, 2, False))
                    coreDb.Add(.GetCellDisplayRectangle(10, 2, False))
                    'D  0,3
                    coreD.Add(.GetCellDisplayRectangle(0, 3, False))
                    coreD.Add(.GetCellDisplayRectangle(7, 3, False))
                    coreD.Add(.GetCellDisplayRectangle(3, 3, False))
                    coreD.Add(.GetCellDisplayRectangle(8, 3, False))
                    coreD.Add(.GetCellDisplayRectangle(4, 3, False))
                    coreD.Add(.GetCellDisplayRectangle(11, 3, False))
                    coreD.Add(.GetCellDisplayRectangle(10, 3, False))
                    'Eb 0,4
                    coreEb.Add(.GetCellDisplayRectangle(0, 4, False))
                    coreEb.Add(.GetCellDisplayRectangle(7, 4, False))
                    coreEb.Add(.GetCellDisplayRectangle(3, 4, False))
                    coreEb.Add(.GetCellDisplayRectangle(8, 4, False))
                    coreEb.Add(.GetCellDisplayRectangle(4, 4, False))
                    coreEb.Add(.GetCellDisplayRectangle(11, 4, False))
                    coreEb.Add(.GetCellDisplayRectangle(10, 4, False))
                    'E  0,5
                    coreE.Add(.GetCellDisplayRectangle(0, 5, False))
                    coreE.Add(.GetCellDisplayRectangle(7, 5, False))
                    coreE.Add(.GetCellDisplayRectangle(3, 5, False))
                    coreE.Add(.GetCellDisplayRectangle(8, 5, False))
                    coreE.Add(.GetCellDisplayRectangle(4, 5, False))
                    coreE.Add(.GetCellDisplayRectangle(11, 5, False))
                    coreE.Add(.GetCellDisplayRectangle(10, 5, False))
                    'F  0,6
                    coreF.Add(.GetCellDisplayRectangle(0, 6, False))
                    coreF.Add(.GetCellDisplayRectangle(7, 6, False))
                    coreF.Add(.GetCellDisplayRectangle(3, 6, False))
                    coreF.Add(.GetCellDisplayRectangle(8, 6, False))
                    coreF.Add(.GetCellDisplayRectangle(4, 6, False))
                    coreF.Add(.GetCellDisplayRectangle(11, 6, False))
                    coreF.Add(.GetCellDisplayRectangle(10, 6, False))
                    'Gb 0,9
                    coreGb.Add(.GetCellDisplayRectangle(0, 9, False))
                    coreGb.Add(.GetCellDisplayRectangle(7, 9, False))
                    coreGb.Add(.GetCellDisplayRectangle(3, 9, False))
                    coreGb.Add(.GetCellDisplayRectangle(8, 9, False))
                    coreGb.Add(.GetCellDisplayRectangle(4, 9, False))
                    coreGb.Add(.GetCellDisplayRectangle(11, 9, False))
                    coreGb.Add(.GetCellDisplayRectangle(10, 9, False))
                    'G  0,10
                    coreG.Add(.GetCellDisplayRectangle(0, 10, False))
                    coreG.Add(.GetCellDisplayRectangle(7, 10, False))
                    coreG.Add(.GetCellDisplayRectangle(3, 10, False))
                    coreG.Add(.GetCellDisplayRectangle(8, 10, False))
                    coreG.Add(.GetCellDisplayRectangle(4, 10, False))
                    coreG.Add(.GetCellDisplayRectangle(11, 10, False))
                    coreG.Add(.GetCellDisplayRectangle(10, 10, False))

                    'FUNCTIONAL GRADE
                    'Ab 0,11
                    funcGradeAb.Add(.GetCellDisplayRectangle(7, 9, False))
                    funcGradeAb.Add(.GetCellDisplayRectangle(10, 10, False))
                    funcGradeAb.Add(.GetCellDisplayRectangle(9, 12, False))
                    funcGradeAb.Add(.GetCellDisplayRectangle(5, 9, False))
                    funcGradeAb.Add(.GetCellDisplayRectangle(8, 9, False))
                    'A  0,12
                    funcGradeA.Add(.GetCellDisplayRectangle(2, 11, False))
                    funcGradeA.Add(.GetCellDisplayRectangle(11, 13, False))
                    funcGradeA.Add(.GetCellDisplayRectangle(9, 13, False))
                    'Bb 0,13
                    funcGradeBb.Add(.GetCellDisplayRectangle(12, 12, False))
                    funcGradeBb.Add(.GetCellDisplayRectangle(10, 12, False))
                    funcGradeBb.Add(.GetCellDisplayRectangle(7, 14, False))
                    funcGradeBb.Add(.GetCellDisplayRectangle(5, 11, False))
                    funcGradeBb.Add(.GetCellDisplayRectangle(6, 14, False))
                    'B  0,14
                    funcGradeB.Add(.GetCellDisplayRectangle(9, 13, False))
                    funcGradeB.Add(.GetCellDisplayRectangle(8, 13, False))
                    funcGradeB.Add(.GetCellDisplayRectangle(3, 1, False))
                    funcGradeB.Add(.GetCellDisplayRectangle(11, 13, False))
                    funcGradeB.Add(.GetCellDisplayRectangle(7, 1, False))
                    funcGradeB.Add(.GetCellDisplayRectangle(4, 13, False))
                    'C  0,1
                    funcGradeC.Add(.GetCellDisplayRectangle(2, 14, False))
                    funcGradeC.Add(.GetCellDisplayRectangle(12, 2, False))
                    funcGradeC.Add(.GetCellDisplayRectangle(11, 2, False))
                    funcGradeC.Add(.GetCellDisplayRectangle(2, 2, False))
                    funcGradeC.Add(.GetCellDisplayRectangle(11, 14, False))
                    'Db 0,2
                    funcGradeDb.Add(.GetCellDisplayRectangle(6, 3, False))
                    funcGradeDb.Add(.GetCellDisplayRectangle(9, 1, False))
                    funcGradeDb.Add(.GetCellDisplayRectangle(5, 1, False))
                    funcGradeDb.Add(.GetCellDisplayRectangle(5, 3, False))
                    'D  0,3
                    funcGradeD.Add(.GetCellDisplayRectangle(10, 2, False))
                    funcGradeD.Add(.GetCellDisplayRectangle(9, 2, False))
                    funcGradeD.Add(.GetCellDisplayRectangle(3, 4, False))
                    funcGradeD.Add(.GetCellDisplayRectangle(2, 2, False))
                    funcGradeD.Add(.GetCellDisplayRectangle(4, 4, False))
                    funcGradeD.Add(.GetCellDisplayRectangle(4, 2, False))
                    'Eb 0,4
                    funcGradeEb.Add(.GetCellDisplayRectangle(2, 5, False))
                    funcGradeEb.Add(.GetCellDisplayRectangle(3, 5, False))
                    funcGradeEb.Add(.GetCellDisplayRectangle(2, 3, False))
                    funcGradeEb.Add(.GetCellDisplayRectangle(12, 3, False))
                    funcGradeEb.Add(.GetCellDisplayRectangle(7, 3, False))
                    'E  0,5
                    funcGradeE.Add(.GetCellDisplayRectangle(9, 4, False))
                    funcGradeE.Add(.GetCellDisplayRectangle(3, 6, False))
                    funcGradeE.Add(.GetCellDisplayRectangle(10, 4, False))
                    'F  0,6
                    funcGradeF.Add(.GetCellDisplayRectangle(11, 9, False))
                    funcGradeF.Add(.GetCellDisplayRectangle(5, 9, False))
                    funcGradeF.Add(.GetCellDisplayRectangle(4, 9, False))
                    funcGradeF.Add(.GetCellDisplayRectangle(11, 5, False))
                    'Gb 0,9
                    funcGradeGb.Add(.GetCellDisplayRectangle(12, 10, False))
                    funcGradeGb.Add(.GetCellDisplayRectangle(4, 10, False))
                    funcGradeGb.Add(.GetCellDisplayRectangle(8, 6, False))
                    funcGradeGb.Add(.GetCellDisplayRectangle(3, 6, False))
                    'G  0,10
                    funcGradeG.Add(.GetCellDisplayRectangle(3, 9, False))
                    funcGradeG.Add(.GetCellDisplayRectangle(5, 9, False))
                    funcGradeG.Add(.GetCellDisplayRectangle(6, 11, False))
                    funcGradeG.Add(.GetCellDisplayRectangle(4, 11, False))
                    funcGradeG.Add(.GetCellDisplayRectangle(10, 9, False))
                    funcGradeG.Add(.GetCellDisplayRectangle(5, 9, False))

                    'RELATIONSHIP
                    'Ab 0,11
                    relationsAb.Add(.GetCellDisplayRectangle(3, 11, False))
                    relationsAb.Add(.GetCellDisplayRectangle(4, 11, False))
                    relationsAb.Add(.GetCellDisplayRectangle(2, 11, False))
                    relationsAb.Add(.GetCellDisplayRectangle(9, 11, False))
                    relationsAb.Add(.GetCellDisplayRectangle(5, 11, False))
                    'A  0,12:
                    relationsA.Add(.GetCellDisplayRectangle(11, 13, False))
                    relationsA.Add(.GetCellDisplayRectangle(3, 12, False))
                    relationsA.Add(.GetCellDisplayRectangle(4, 12, False))
                    relationsA.Add(.GetCellDisplayRectangle(8, 12, False))
                    relationsA.Add(.GetCellDisplayRectangle(5, 14, False))
                    'Bb 0,13
                    relationsBb.Add(.GetCellDisplayRectangle(11, 14, False))
                    relationsBb.Add(.GetCellDisplayRectangle(3, 13, False))
                    relationsBb.Add(.GetCellDisplayRectangle(6, 13, False))
                    relationsBb.Add(.GetCellDisplayRectangle(2, 13, False))
                    relationsBb.Add(.GetCellDisplayRectangle(8, 13, False))
                    'B  0,14
                    relationsB.Add(.GetCellDisplayRectangle(3, 14, False))
                    relationsB.Add(.GetCellDisplayRectangle(11, 14, False))
                    'C  0,1
                    relationsC.Add(.GetCellDisplayRectangle(3, 1, False))
                    relationsC.Add(.GetCellDisplayRectangle(4, 1, False))
                    relationsC.Add(.GetCellDisplayRectangle(10, 1, False))
                    relationsC.Add(.GetCellDisplayRectangle(2, 1, False))
                    'Db 0,2:
                    relationsDb.Add(.GetCellDisplayRectangle(11, 2, False))
                    relationsDb.Add(.GetCellDisplayRectangle(4, 2, False))
                    relationsDb.Add(.GetCellDisplayRectangle(9, 4, False))
                    relationsDb.Add(.GetCellDisplayRectangle(10, 4, False))
                    relationsDb.Add(.GetCellDisplayRectangle(3, 2, False))
                    relationsDb.Add(.GetCellDisplayRectangle(7, 2, False))
                    'D  0,3
                    relationsD.Add(.GetCellDisplayRectangle(3, 3, False))
                    relationsD.Add(.GetCellDisplayRectangle(4, 3, False))
                    relationsD.Add(.GetCellDisplayRectangle(10, 3, False))
                    relationsD.Add(.GetCellDisplayRectangle(8, 3, False))
                    relationsD.Add(.GetCellDisplayRectangle(5, 4, False))
                    'Eb 0,4
                    relationsEb.Add(.GetCellDisplayRectangle(3, 4, False))
                    relationsEb.Add(.GetCellDisplayRectangle(10, 4, False))
                    relationsEb.Add(.GetCellDisplayRectangle(12, 4, False))
                    relationsEb.Add(.GetCellDisplayRectangle(4, 4, False))
                    relationsEb.Add(.GetCellDisplayRectangle(6, 4, False))
                    'E  0,5
                    relationsE.Add(.GetCellDisplayRectangle(11, 5, False))
                    relationsE.Add(.GetCellDisplayRectangle(12, 5, False))
                    relationsE.Add(.GetCellDisplayRectangle(2, 5, False))
                    relationsE.Add(.GetCellDisplayRectangle(8, 5, False))
                    relationsE.Add(.GetCellDisplayRectangle(4, 5, False))
                    relationsE.Add(.GetCellDisplayRectangle(9, 5, False))
                    'F  0,6
                    relationsF.Add(.GetCellDisplayRectangle(3, 6, False))
                    relationsF.Add(.GetCellDisplayRectangle(7, 6, False))
                    relationsF.Add(.GetCellDisplayRectangle(11, 6, False))
                    relationsF.Add(.GetCellDisplayRectangle(12, 6, False))
                    relationsF.Add(.GetCellDisplayRectangle(2, 6, False))
                    'Gb 0,9
                    relationsGb.Add(.GetCellDisplayRectangle(6, 9, False))
                    relationsGb.Add(.GetCellDisplayRectangle(12, 9, False))
                    relationsGb.Add(.GetCellDisplayRectangle(4, 9, False))
                    relationsGb.Add(.GetCellDisplayRectangle(8, 9, False))
                    relationsGb.Add(.GetCellDisplayRectangle(9, 9, False))
                    relationsGb.Add(.GetCellDisplayRectangle(2, 9, False))
                    'G  0,10
                    relationsG.Add(.GetCellDisplayRectangle(2, 10, False))
                    relationsG.Add(.GetCellDisplayRectangle(11, 9, False))
                    relationsG.Add(.GetCellDisplayRectangle(8, 9, False))

                    'SUBSET
                    'Ab 0,11
                    subsetAb.Add(.GetCellDisplayRectangle(11, 11, False))
                    subsetAb.Add(.GetCellDisplayRectangle(2, 11, False))
                    subsetAb.Add(.GetCellDisplayRectangle(3, 11, False))
                    subsetAb.Add(.GetCellDisplayRectangle(10, 11, False))
                    subsetAb.Add(.GetCellDisplayRectangle(6, 11, False))
                    'A  0,12
                    subsetA.Add(.GetCellDisplayRectangle(12, 12, False))
                    subsetA.Add(.GetCellDisplayRectangle(3, 12, False))
                    subsetA.Add(.GetCellDisplayRectangle(6, 11, False))
                    subsetA.Add(.GetCellDisplayRectangle(5, 12, False))
                    subsetA.Add(.GetCellDisplayRectangle(4, 12, False))
                    'Bb 0,13
                    subsetBb.Add(.GetCellDisplayRectangle(4, 13, False))
                    subsetBb.Add(.GetCellDisplayRectangle(6, 12, False))
                    subsetBb.Add(.GetCellDisplayRectangle(3, 13, False))
                    'B  0,14
                    subsetB.Add(.GetCellDisplayRectangle(11, 14, False))
                    subsetB.Add(.GetCellDisplayRectangle(3, 14, False))
                    subsetB.Add(.GetCellDisplayRectangle(9, 14, False))
                    'C  0,1
                    subsetC.Add(.GetCellDisplayRectangle(11, 1, False))
                    subsetC.Add(.GetCellDisplayRectangle(2, 1, False))
                    subsetC.Add(.GetCellDisplayRectangle(5, 1, False))
                    subsetC.Add(.GetCellDisplayRectangle(2, 5, False))
                    subsetC.Add(.GetCellDisplayRectangle(8, 3, False))
                    'Db 0,2
                    subsetDb.Add(.GetCellDisplayRectangle(3, 2, False))
                    subsetDb.Add(.GetCellDisplayRectangle(4, 2, False))
                    subsetDb.Add(.GetCellDisplayRectangle(6, 2, False))
                    subsetDb.Add(.GetCellDisplayRectangle(10, 3, False))
                    subsetDb.Add(.GetCellDisplayRectangle(5, 2, False))
                    subsetDb.Add(.GetCellDisplayRectangle(9, 2, False))
                    subsetDb.Add(.GetCellDisplayRectangle(8, 2, False))
                    'D  0,3
                    subsetD.Add(.GetCellDisplayRectangle(3, 3, False))
                    subsetD.Add(.GetCellDisplayRectangle(9, 3, False))
                    subsetD.Add(.GetCellDisplayRectangle(4, 3, False))
                    subsetD.Add(.GetCellDisplayRectangle(11, 3, False))
                    subsetD.Add(.GetCellDisplayRectangle(2, 3, False))
                    'Eb 0,4
                    subsetEb.Add(.GetCellDisplayRectangle(8, 4, False))
                    subsetEb.Add(.GetCellDisplayRectangle(12, 4, False))
                    subsetEb.Add(.GetCellDisplayRectangle(3, 4, False))
                    subsetEb.Add(.GetCellDisplayRectangle(6, 4, False))
                    subsetEb.Add(.GetCellDisplayRectangle(9, 4, False))
                    'E  0,5
                    subsetE.Add(.GetCellDisplayRectangle(9, 5, False))
                    subsetE.Add(.GetCellDisplayRectangle(2, 5, False))
                    subsetE.Add(.GetCellDisplayRectangle(11, 5, False))
                    subsetE.Add(.GetCellDisplayRectangle(7, 5, False))
                    subsetE.Add(.GetCellDisplayRectangle(8, 5, False))
                    subsetE.Add(.GetCellDisplayRectangle(3, 5, False))
                    'F  0,6
                    subsetF.Add(.GetCellDisplayRectangle(11, 6, False))
                    subsetF.Add(.GetCellDisplayRectangle(4, 6, False))
                    subsetF.Add(.GetCellDisplayRectangle(8, 6, False))
                    subsetF.Add(.GetCellDisplayRectangle(9, 6, False))
                    subsetF.Add(.GetCellDisplayRectangle(5, 6, False))
                    'Gb 0,9
                    subsetGb.Add(.GetCellDisplayRectangle(2, 9, False))
                    subsetGb.Add(.GetCellDisplayRectangle(9, 9, False))
                    subsetGb.Add(.GetCellDisplayRectangle(5, 9, False))
                    subsetGb.Add(.GetCellDisplayRectangle(8, 9, False))
                    subsetGb.Add(.GetCellDisplayRectangle(11, 9, False))
                    'G  0,10
                    subsetG.Add(.GetCellDisplayRectangle(11, 10, False))
                    subsetG.Add(.GetCellDisplayRectangle(6, 9, False))
                    subsetG.Add(.GetCellDisplayRectangle(2, 10, False))
                    subsetG.Add(.GetCellDisplayRectangle(8, 10, False))
                    subsetG.Add(.GetCellDisplayRectangle(4, 10, False))
                End With

                '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                '###################################################
                '@@@@@@@@@@@@@@   E N D    T A L L   @@@@@@@@@@@@@@@
                '###################################################
                '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

            ElseIf orient = "W" Then
                With FrmwMain.DgvWide
                    'MAJOR/MINOR DARKEN

                    blackenMin.Add(.GetColumnDisplayRectangle(3, False))
                    blackenMin.Add(.GetColumnDisplayRectangle(5, False))
                    blackenMin.Add(.GetColumnDisplayRectangle(6, False))
                    blackenMin.Add(.GetColumnDisplayRectangle(10, False))
                    blackenMin.Add(.GetColumnDisplayRectangle(11, False))
                    blackenMin.Add(WheaderRow)

                    blackenMaj.Add(.GetColumnDisplayRectangle(2, False))
                    blackenMaj.Add(.GetColumnDisplayRectangle(5, False))
                    blackenMaj.Add(.GetColumnDisplayRectangle(6, False))
                    blackenMaj.Add(.GetColumnDisplayRectangle(9, False))
                    blackenMaj.Add(.GetColumnDisplayRectangle(12, False))
                    blackenMaj.Add(.GetRowDisplayRectangle(16, False))


                    blueminMin.Add(.GetColumnDisplayRectangle(4, False))
                    blueminMin.Add(.GetColumnDisplayRectangle(7, False))
                    blueminMin.Add(.GetColumnDisplayRectangle(8, False))

                    blueminMaj.Add(.GetColumnDisplayRectangle(3, False))
                    blueminMaj.Add(.GetColumnDisplayRectangle(7, False))
                    blueminMaj.Add(.GetColumnDisplayRectangle(10, False))
                    blueminMaj.Add(.GetColumnDisplayRectangle(11, False))

                    'CORE
                    'Ab 0,11
                    coreAb.Add(.GetCellDisplayRectangle(0, 11, False))
                    coreAb.Add(.GetCellDisplayRectangle(7, 11, False))
                    coreAb.Add(.GetCellDisplayRectangle(3, 11, False))
                    coreAb.Add(.GetCellDisplayRectangle(8, 11, False))
                    coreAb.Add(.GetCellDisplayRectangle(4, 11, False))
                    coreAb.Add(.GetCellDisplayRectangle(11, 11, False))
                    coreAb.Add(.GetCellDisplayRectangle(10, 11, False))
                    'A  0,12
                    coreA.Add(.GetCellDisplayRectangle(0, 12, False))
                    coreA.Add(.GetCellDisplayRectangle(7, 12, False))
                    coreA.Add(.GetCellDisplayRectangle(3, 12, False))
                    coreA.Add(.GetCellDisplayRectangle(8, 12, False))
                    coreA.Add(.GetCellDisplayRectangle(4, 12, False))
                    coreA.Add(.GetCellDisplayRectangle(11, 12, False))
                    coreA.Add(.GetCellDisplayRectangle(10, 12, False))
                    'Bb 0,13
                    coreBb.Add(.GetCellDisplayRectangle(0, 13, False))
                    coreBb.Add(.GetCellDisplayRectangle(7, 13, False))
                    coreBb.Add(.GetCellDisplayRectangle(3, 13, False))
                    coreBb.Add(.GetCellDisplayRectangle(8, 13, False))
                    coreBb.Add(.GetCellDisplayRectangle(4, 13, False))
                    coreBb.Add(.GetCellDisplayRectangle(11, 13, False))
                    coreBb.Add(.GetCellDisplayRectangle(10, 13, False))
                    'B  0,14
                    coreB.Add(.GetCellDisplayRectangle(0, 14, False))
                    coreB.Add(.GetCellDisplayRectangle(7, 14, False))
                    coreB.Add(.GetCellDisplayRectangle(3, 14, False))
                    coreB.Add(.GetCellDisplayRectangle(8, 14, False))
                    coreB.Add(.GetCellDisplayRectangle(4, 14, False))
                    coreB.Add(.GetCellDisplayRectangle(11, 14, False))
                    'C  0,1
                    coreC.Add(.GetCellDisplayRectangle(0, 1, False))
                    coreC.Add(.GetCellDisplayRectangle(7, 1, False))
                    coreC.Add(.GetCellDisplayRectangle(3, 1, False))
                    coreC.Add(.GetCellDisplayRectangle(8, 1, False))
                    coreC.Add(.GetCellDisplayRectangle(4, 1, False))
                    coreC.Add(.GetCellDisplayRectangle(11, 1, False))
                    coreC.Add(.GetCellDisplayRectangle(10, 1, False))
                    'Db 0,2
                    coreDb.Add(.GetCellDisplayRectangle(0, 2, False))
                    coreDb.Add(.GetCellDisplayRectangle(7, 2, False))
                    coreDb.Add(.GetCellDisplayRectangle(3, 2, False))
                    coreDb.Add(.GetCellDisplayRectangle(8, 2, False))
                    coreDb.Add(.GetCellDisplayRectangle(4, 2, False))
                    coreDb.Add(.GetCellDisplayRectangle(11, 2, False))
                    coreDb.Add(.GetCellDisplayRectangle(10, 2, False))
                    'D  0,3
                    coreD.Add(.GetCellDisplayRectangle(0, 3, False))
                    coreD.Add(.GetCellDisplayRectangle(7, 3, False))
                    coreD.Add(.GetCellDisplayRectangle(3, 3, False))
                    coreD.Add(.GetCellDisplayRectangle(8, 3, False))
                    coreD.Add(.GetCellDisplayRectangle(4, 3, False))
                    coreD.Add(.GetCellDisplayRectangle(11, 3, False))
                    coreD.Add(.GetCellDisplayRectangle(10, 3, False))
                    'Eb 0,4
                    coreEb.Add(.GetCellDisplayRectangle(0, 4, False))
                    coreEb.Add(.GetCellDisplayRectangle(7, 4, False))
                    coreEb.Add(.GetCellDisplayRectangle(3, 4, False))
                    coreEb.Add(.GetCellDisplayRectangle(8, 4, False))
                    coreEb.Add(.GetCellDisplayRectangle(4, 4, False))
                    coreEb.Add(.GetCellDisplayRectangle(11, 4, False))
                    coreEb.Add(.GetCellDisplayRectangle(10, 4, False))
                    'E  0,5
                    coreE.Add(.GetCellDisplayRectangle(0, 5, False))
                    coreE.Add(.GetCellDisplayRectangle(7, 5, False))
                    coreE.Add(.GetCellDisplayRectangle(3, 5, False))
                    coreE.Add(.GetCellDisplayRectangle(8, 5, False))
                    coreE.Add(.GetCellDisplayRectangle(4, 5, False))
                    coreE.Add(.GetCellDisplayRectangle(11, 5, False))
                    coreE.Add(.GetCellDisplayRectangle(10, 5, False))
                    'F  0,6
                    coreF.Add(.GetCellDisplayRectangle(0, 6, False))
                    coreF.Add(.GetCellDisplayRectangle(7, 6, False))
                    coreF.Add(.GetCellDisplayRectangle(3, 6, False))
                    coreF.Add(.GetCellDisplayRectangle(8, 6, False))
                    coreF.Add(.GetCellDisplayRectangle(4, 6, False))
                    coreF.Add(.GetCellDisplayRectangle(11, 6, False))
                    coreF.Add(.GetCellDisplayRectangle(10, 6, False))
                    'Gb 0,9
                    coreGb.Add(.GetCellDisplayRectangle(0, 9, False))
                    coreGb.Add(.GetCellDisplayRectangle(7, 9, False))
                    coreGb.Add(.GetCellDisplayRectangle(3, 9, False))
                    coreGb.Add(.GetCellDisplayRectangle(8, 9, False))
                    coreGb.Add(.GetCellDisplayRectangle(4, 9, False))
                    coreGb.Add(.GetCellDisplayRectangle(11, 9, False))
                    coreGb.Add(.GetCellDisplayRectangle(10, 9, False))
                    'G  0,10
                    coreG.Add(.GetCellDisplayRectangle(0, 10, False))
                    coreG.Add(.GetCellDisplayRectangle(7, 10, False))
                    coreG.Add(.GetCellDisplayRectangle(3, 10, False))
                    coreG.Add(.GetCellDisplayRectangle(8, 10, False))
                    coreG.Add(.GetCellDisplayRectangle(4, 10, False))
                    coreG.Add(.GetCellDisplayRectangle(11, 10, False))
                    coreG.Add(.GetCellDisplayRectangle(10, 10, False))

                    'FUNCTIONAL GRADE
                    'Ab 0,11
                    funcGradeAb.Add(.GetCellDisplayRectangle(7, 9, False))
                    funcGradeAb.Add(.GetCellDisplayRectangle(10, 10, False))
                    funcGradeAb.Add(.GetCellDisplayRectangle(9, 12, False))
                    funcGradeAb.Add(.GetCellDisplayRectangle(5, 9, False))
                    funcGradeAb.Add(.GetCellDisplayRectangle(8, 9, False))
                    'A  0,12
                    funcGradeA.Add(.GetCellDisplayRectangle(2, 11, False))
                    funcGradeA.Add(.GetCellDisplayRectangle(11, 13, False))
                    funcGradeA.Add(.GetCellDisplayRectangle(9, 13, False))
                    'Bb 0,13
                    funcGradeBb.Add(.GetCellDisplayRectangle(12, 12, False))
                    funcGradeBb.Add(.GetCellDisplayRectangle(10, 12, False))
                    funcGradeBb.Add(.GetCellDisplayRectangle(7, 14, False))
                    funcGradeBb.Add(.GetCellDisplayRectangle(5, 11, False))
                    funcGradeBb.Add(.GetCellDisplayRectangle(6, 14, False))
                    'B  0,14
                    funcGradeB.Add(.GetCellDisplayRectangle(9, 13, False))
                    funcGradeB.Add(.GetCellDisplayRectangle(8, 13, False))
                    funcGradeB.Add(.GetCellDisplayRectangle(3, 1, False))
                    funcGradeB.Add(.GetCellDisplayRectangle(11, 13, False))
                    funcGradeB.Add(.GetCellDisplayRectangle(7, 1, False))
                    funcGradeB.Add(.GetCellDisplayRectangle(4, 13, False))
                    'C  0,1
                    funcGradeC.Add(.GetCellDisplayRectangle(2, 14, False))
                    funcGradeC.Add(.GetCellDisplayRectangle(12, 2, False))
                    funcGradeC.Add(.GetCellDisplayRectangle(11, 2, False))
                    funcGradeC.Add(.GetCellDisplayRectangle(2, 2, False))
                    funcGradeC.Add(.GetCellDisplayRectangle(11, 14, False))
                    'Db 0,2
                    funcGradeDb.Add(.GetCellDisplayRectangle(6, 3, False))
                    funcGradeDb.Add(.GetCellDisplayRectangle(9, 1, False))
                    funcGradeDb.Add(.GetCellDisplayRectangle(5, 1, False))
                    funcGradeDb.Add(.GetCellDisplayRectangle(5, 3, False))
                    'D  0,3
                    funcGradeD.Add(.GetCellDisplayRectangle(10, 2, False))
                    funcGradeD.Add(.GetCellDisplayRectangle(9, 2, False))
                    funcGradeD.Add(.GetCellDisplayRectangle(3, 4, False))
                    funcGradeD.Add(.GetCellDisplayRectangle(2, 2, False))
                    funcGradeD.Add(.GetCellDisplayRectangle(4, 4, False))
                    funcGradeD.Add(.GetCellDisplayRectangle(4, 2, False))
                    'Eb 0,4
                    funcGradeEb.Add(.GetCellDisplayRectangle(2, 5, False))
                    funcGradeEb.Add(.GetCellDisplayRectangle(3, 5, False))
                    funcGradeEb.Add(.GetCellDisplayRectangle(2, 3, False))
                    funcGradeEb.Add(.GetCellDisplayRectangle(12, 3, False))
                    funcGradeEb.Add(.GetCellDisplayRectangle(7, 3, False))
                    'E  0,5
                    funcGradeE.Add(.GetCellDisplayRectangle(9, 4, False))
                    funcGradeE.Add(.GetCellDisplayRectangle(3, 6, False))
                    funcGradeE.Add(.GetCellDisplayRectangle(10, 4, False))
                    'F  0,6
                    funcGradeF.Add(.GetCellDisplayRectangle(11, 9, False))
                    funcGradeF.Add(.GetCellDisplayRectangle(5, 9, False))
                    funcGradeF.Add(.GetCellDisplayRectangle(4, 9, False))
                    funcGradeF.Add(.GetCellDisplayRectangle(11, 5, False))
                    'Gb 0,9
                    funcGradeGb.Add(.GetCellDisplayRectangle(12, 10, False))
                    funcGradeGb.Add(.GetCellDisplayRectangle(4, 10, False))
                    funcGradeGb.Add(.GetCellDisplayRectangle(8, 6, False))
                    funcGradeGb.Add(.GetCellDisplayRectangle(3, 6, False))
                    'G  0,10
                    funcGradeG.Add(.GetCellDisplayRectangle(3, 9, False))
                    funcGradeG.Add(.GetCellDisplayRectangle(5, 9, False))
                    funcGradeG.Add(.GetCellDisplayRectangle(6, 11, False))
                    funcGradeG.Add(.GetCellDisplayRectangle(4, 11, False))
                    funcGradeG.Add(.GetCellDisplayRectangle(10, 9, False))
                    funcGradeG.Add(.GetCellDisplayRectangle(5, 9, False))

                    'RELATIONSHIP
                    'Ab 0,11
                    relationsAb.Add(.GetCellDisplayRectangle(3, 11, False))
                    relationsAb.Add(.GetCellDisplayRectangle(4, 11, False))
                    relationsAb.Add(.GetCellDisplayRectangle(2, 11, False))
                    relationsAb.Add(.GetCellDisplayRectangle(9, 11, False))
                    relationsAb.Add(.GetCellDisplayRectangle(5, 11, False))
                    'A  0,12:
                    relationsA.Add(.GetCellDisplayRectangle(11, 13, False))
                    relationsA.Add(.GetCellDisplayRectangle(3, 12, False))
                    relationsA.Add(.GetCellDisplayRectangle(4, 12, False))
                    relationsA.Add(.GetCellDisplayRectangle(8, 12, False))
                    relationsA.Add(.GetCellDisplayRectangle(5, 14, False))
                    'Bb 0,13
                    relationsBb.Add(.GetCellDisplayRectangle(11, 14, False))
                    relationsBb.Add(.GetCellDisplayRectangle(3, 13, False))
                    relationsBb.Add(.GetCellDisplayRectangle(6, 13, False))
                    relationsBb.Add(.GetCellDisplayRectangle(2, 13, False))
                    relationsBb.Add(.GetCellDisplayRectangle(8, 13, False))
                    'B  0,14
                    relationsB.Add(.GetCellDisplayRectangle(3, 14, False))
                    relationsB.Add(.GetCellDisplayRectangle(11, 14, False))
                    'C  0,1
                    relationsC.Add(.GetCellDisplayRectangle(3, 1, False))
                    relationsC.Add(.GetCellDisplayRectangle(4, 1, False))
                    relationsC.Add(.GetCellDisplayRectangle(10, 1, False))
                    relationsC.Add(.GetCellDisplayRectangle(2, 1, False))
                    'Db 0,2:
                    relationsDb.Add(.GetCellDisplayRectangle(11, 2, False))
                    relationsDb.Add(.GetCellDisplayRectangle(4, 2, False))
                    relationsDb.Add(.GetCellDisplayRectangle(9, 4, False))
                    relationsDb.Add(.GetCellDisplayRectangle(10, 4, False))
                    relationsDb.Add(.GetCellDisplayRectangle(3, 2, False))
                    relationsDb.Add(.GetCellDisplayRectangle(7, 2, False))
                    'D  0,3
                    relationsD.Add(.GetCellDisplayRectangle(3, 3, False))
                    relationsD.Add(.GetCellDisplayRectangle(4, 3, False))
                    relationsD.Add(.GetCellDisplayRectangle(10, 3, False))
                    relationsD.Add(.GetCellDisplayRectangle(8, 3, False))
                    relationsD.Add(.GetCellDisplayRectangle(5, 4, False))
                    'Eb 0,4
                    relationsEb.Add(.GetCellDisplayRectangle(3, 4, False))
                    relationsEb.Add(.GetCellDisplayRectangle(10, 4, False))
                    relationsEb.Add(.GetCellDisplayRectangle(12, 4, False))
                    relationsEb.Add(.GetCellDisplayRectangle(4, 4, False))
                    relationsEb.Add(.GetCellDisplayRectangle(6, 4, False))
                    'E  0,5
                    relationsE.Add(.GetCellDisplayRectangle(11, 5, False))
                    relationsE.Add(.GetCellDisplayRectangle(12, 5, False))
                    relationsE.Add(.GetCellDisplayRectangle(2, 5, False))
                    relationsE.Add(.GetCellDisplayRectangle(8, 5, False))
                    relationsE.Add(.GetCellDisplayRectangle(4, 5, False))
                    relationsE.Add(.GetCellDisplayRectangle(9, 5, False))
                    'F  0,6
                    relationsF.Add(.GetCellDisplayRectangle(3, 6, False))
                    relationsF.Add(.GetCellDisplayRectangle(7, 6, False))
                    relationsF.Add(.GetCellDisplayRectangle(11, 6, False))
                    relationsF.Add(.GetCellDisplayRectangle(12, 6, False))
                    relationsF.Add(.GetCellDisplayRectangle(2, 6, False))
                    'Gb 0,9
                    relationsGb.Add(.GetCellDisplayRectangle(6, 9, False))
                    relationsGb.Add(.GetCellDisplayRectangle(12, 9, False))
                    relationsGb.Add(.GetCellDisplayRectangle(4, 9, False))
                    relationsGb.Add(.GetCellDisplayRectangle(8, 9, False))
                    relationsGb.Add(.GetCellDisplayRectangle(9, 9, False))
                    relationsGb.Add(.GetCellDisplayRectangle(2, 9, False))
                    'G  0,10
                    relationsG.Add(.GetCellDisplayRectangle(2, 10, False))
                    relationsG.Add(.GetCellDisplayRectangle(11, 9, False))
                    relationsG.Add(.GetCellDisplayRectangle(8, 9, False))

                    'SUBSET
                    'Ab 0,11
                    subsetAb.Add(.GetCellDisplayRectangle(11, 11, False))
                    subsetAb.Add(.GetCellDisplayRectangle(2, 11, False))
                    subsetAb.Add(.GetCellDisplayRectangle(3, 11, False))
                    subsetAb.Add(.GetCellDisplayRectangle(10, 11, False))
                    subsetAb.Add(.GetCellDisplayRectangle(6, 11, False))
                    'A  0,12
                    subsetA.Add(.GetCellDisplayRectangle(12, 12, False))
                    subsetA.Add(.GetCellDisplayRectangle(3, 12, False))
                    subsetA.Add(.GetCellDisplayRectangle(6, 11, False))
                    subsetA.Add(.GetCellDisplayRectangle(5, 12, False))
                    subsetA.Add(.GetCellDisplayRectangle(4, 12, False))
                    'Bb 0,13
                    subsetBb.Add(.GetCellDisplayRectangle(4, 13, False))
                    subsetBb.Add(.GetCellDisplayRectangle(6, 12, False))
                    subsetBb.Add(.GetCellDisplayRectangle(3, 13, False))
                    'B  0,14
                    subsetB.Add(.GetCellDisplayRectangle(11, 14, False))
                    subsetB.Add(.GetCellDisplayRectangle(3, 14, False))
                    subsetB.Add(.GetCellDisplayRectangle(9, 14, False))
                    'C  0,1
                    subsetC.Add(.GetCellDisplayRectangle(11, 1, False))
                    subsetC.Add(.GetCellDisplayRectangle(2, 1, False))
                    subsetC.Add(.GetCellDisplayRectangle(5, 1, False))
                    subsetC.Add(.GetCellDisplayRectangle(2, 5, False))
                    subsetC.Add(.GetCellDisplayRectangle(8, 3, False))
                    'Db 0,2
                    subsetDb.Add(.GetCellDisplayRectangle(3, 2, False))
                    subsetDb.Add(.GetCellDisplayRectangle(4, 2, False))
                    subsetDb.Add(.GetCellDisplayRectangle(6, 2, False))
                    subsetDb.Add(.GetCellDisplayRectangle(10, 3, False))
                    subsetDb.Add(.GetCellDisplayRectangle(5, 2, False))
                    subsetDb.Add(.GetCellDisplayRectangle(9, 2, False))
                    subsetDb.Add(.GetCellDisplayRectangle(8, 2, False))
                    'D  0,3
                    subsetD.Add(.GetCellDisplayRectangle(3, 3, False))
                    subsetD.Add(.GetCellDisplayRectangle(9, 3, False))
                    subsetD.Add(.GetCellDisplayRectangle(4, 3, False))
                    subsetD.Add(.GetCellDisplayRectangle(11, 3, False))
                    subsetD.Add(.GetCellDisplayRectangle(2, 3, False))
                    'Eb 0,4
                    subsetEb.Add(.GetCellDisplayRectangle(8, 4, False))
                    subsetEb.Add(.GetCellDisplayRectangle(12, 4, False))
                    subsetEb.Add(.GetCellDisplayRectangle(3, 4, False))
                    subsetEb.Add(.GetCellDisplayRectangle(6, 4, False))
                    subsetEb.Add(.GetCellDisplayRectangle(9, 4, False))
                    'E  0,5
                    subsetE.Add(.GetCellDisplayRectangle(9, 5, False))
                    subsetE.Add(.GetCellDisplayRectangle(2, 5, False))
                    subsetE.Add(.GetCellDisplayRectangle(11, 5, False))
                    subsetE.Add(.GetCellDisplayRectangle(7, 5, False))
                    subsetE.Add(.GetCellDisplayRectangle(8, 5, False))
                    subsetE.Add(.GetCellDisplayRectangle(3, 5, False))
                    'F  0,6
                    subsetF.Add(.GetCellDisplayRectangle(11, 6, False))
                    subsetF.Add(.GetCellDisplayRectangle(4, 6, False))
                    subsetF.Add(.GetCellDisplayRectangle(8, 6, False))
                    subsetF.Add(.GetCellDisplayRectangle(9, 6, False))
                    subsetF.Add(.GetCellDisplayRectangle(5, 6, False))
                    'Gb 0,9
                    subsetGb.Add(.GetCellDisplayRectangle(2, 9, False))
                    subsetGb.Add(.GetCellDisplayRectangle(9, 9, False))
                    subsetGb.Add(.GetCellDisplayRectangle(5, 9, False))
                    subsetGb.Add(.GetCellDisplayRectangle(8, 9, False))
                    subsetGb.Add(.GetCellDisplayRectangle(11, 9, False))
                    'G  0,10
                    subsetG.Add(.GetCellDisplayRectangle(11, 10, False))
                    subsetG.Add(.GetCellDisplayRectangle(6, 9, False))
                    subsetG.Add(.GetCellDisplayRectangle(2, 10, False))
                    subsetG.Add(.GetCellDisplayRectangle(8, 10, False))
                    subsetG.Add(.GetCellDisplayRectangle(4, 10, False))
                End With

            Else
                'do nothing
            End If

        End Sub

    End Module

End Namespace