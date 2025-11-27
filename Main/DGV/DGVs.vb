Imports reChording.World.Vars
Imports reChording.World.Vars.vMain
Imports reChording.World.Vars.vTable
Imports reChording.Transpose.Functions
Imports reChording.World.exceptionalErrors
Imports reChording.addon.Colors

Module DGVs

    Dim appFn As New Transpose.Functions()

    Public Sub SetupDG()

        If Debug_On = 0 Then

            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
            '########################################
            '@@@@@@@@@   T A L L  C O D E   @@@@@@@@@
            '@@@@@@@@@   H E R E  DB = 0    @@@@@@@@@
            '########################################
            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

            With FrmTMain.DgvTall
                '          COLUMN SETTINGS!
                'Set the widths                 0-30      1-32      2-28
                .Columns(0).Width = CInt(colWidth(0) * pM)
                .Columns(1).Width = CInt(colWidth(2) * pM)

                For w = 2 To 12 Step 1
                    .Columns(w).Width = CInt(colWidth(1) * pM)
                Next w

                For c = 0 To 12 Step 1
                    .Columns(c).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    .Columns(c).ReadOnly = True
                    .Columns(c).Resizable = DataGridViewTriState.False
                    .Columns(c).SortMode = DataGridViewColumnSortMode.NotSortable
                Next c

                .BorderStyle = BorderStyle.None
                .AllowUserToAddRows = False
                .AllowUserToDeleteRows = False
                .AllowUserToResizeRows = False
                .AllowUserToOrderColumns = False
                .AllowUserToResizeColumns = False
                .SelectionMode = DataGridViewSelectionMode.CellSelect     'FullRowSelect
                .CellBorderStyle = DataGridViewCellBorderStyle.Single
                .ColumnHeadersHeight = CInt(rowHeight(0) * pM)
                .RowHeadersVisible = False
                '.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
            End With
            '------------------------------------------------------------------------
            '           ROW SETTINGS!
            'Define the first row in the string
            Dim row As String() = {"p1", "♭♮♯", "m3", "∆3", "P5", "d5", "m2", "∆2", "p4", "m7", "∆7", "∆6", "m6"}
            With FrmTMain.DgvTall.Rows
                .Add(row)
                'Create New Rows, fill with this data
                row = {"C", "♮", "e♭", "E", "G", "g♭", "c♯", "d", "f", "B♭", "b", "A", "g♯"}
                .Add(row)
                row = {"C♯ D♭", "♭♭ ♭♭♭", "e f♭", "E♯ F", "G♯ A♭", "g a♬", "d e♬", "d♯ e♭", "f♯ g♭", "B C♭", "b♯ c", "A♯ B♭", "g♩ a"}
                .Add(row)
                row = {"D", "♯♯", "f", "F♯", "A", "a♭", "d♯", "e", "g", "C", "c♯", "B", "a♯"}
                .Add(row)
                row = {"D♯ E♭", "♭  ♭♭", "f♯ g♭", "F♩ G", "A♯ B♭", "a b♬", "e f♭", "e♯ f", "g♯ a♭", "C♯ D♭", "c♩ d", "B♯ C", "a♩ b"}
                .Add(row)
                row = {"E", "♯♯ ♯♯", "g", "G♯", "B", "b♭", "f", "f♯", "a", "D", "d♯", "C♯", "b♯"}
                .Add(row)
                row = {"F", "♭", "a♭", "A", "C", "c♭", "g♭", "g", "b♭", "E♭", "e", "D", "c♯"}
                .Add(row)
                row = {"p1", "acc.", "♭3", "3", "5", "°5", "♭2", "Su2", "Su4", "♭7", "7M", "°7", "+5"}
                .Add(row)
                row = {" ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " "}
                .Add(row)
                row = {"F♯ G♭", "♭♭♭ ♭♭♭", "a b♬", "A♯ B♭", "C♯ D♭", "c d♬", "g a♬", "g♯ a♭", "b c♭", "E F♭", "e♯ f", "D♯ E♭", "c♩ d"}
                .Add(row)
                row = {"G", "♯", "b♭", "B", "D", "d♭", "g♯", "a", "c", "F", "f♯", "E", "d♯"}
                .Add(row)
                row = {"G♯ A♭", "♭♭ ♭♭", "b c♭", "B♯ C", "D♯ E♭", "d e♬", "a b♬", "a♯ b♭", "c♯ d♭", "F♯ G♭", "f♩ g", "E♯ F", "d♩ e"}
                .Add(row)
                row = {"A", "♯♯ ♯", "c", "C♯", "E", "e♭", "a♯", "b", "d", "G", "g♯", "F♯", "e♯"}
                .Add(row)
                row = {"A♯ B♭", "♭♭", "c♯ d♭", "C♩ D", "E♯ F", "e f♭", "b c♭", "b♯ c", "d♯ e♭", "G♯ A♭", "g♩ a", "F♩ G", "e♩ f♯"}
                .Add(row)
                row = {"B", "♯♯ ♯♯♯", "d", "D♯", "F♯", "f", "c", "c♯", "e", "A", "a♯", "G♯", "f♩"}
                .Add(row)
                row = {"r", "♭♮♯", "+2", "3", "5", "+4", "♭9", "9", "11", "+6", "7", "13", "♭13"}
                .Add(row)
                row = {"m", "→", "III", "", "v", "", "", "ii°d", "iv", "VII", "", "Rm", "VI"}
                .Add(row)
                'row = {"", "", "", "", "", "", "", "", "", "", "", "", ""}
                '.Add(row)
            End With

            With FrmTMain.DgvTall
                'Set the heights           0-26      1-63      2-38
                .Rows(0).Height = CInt(rowHeight(0) * pM)
                .Rows(1).Height = CInt(rowHeight(2) * pM)
                .Rows(2).Height = CInt(rowHeight(1) * pM)
                .Rows(3).Height = CInt(rowHeight(2) * pM)
                .Rows(4).Height = CInt(rowHeight(1) * pM)
                .Rows(5).Height = CInt(rowHeight(2) * pM)
                .Rows(6).Height = CInt(rowHeight(2) * pM)
                .Rows(7).Height = CInt(rowHeight(0) * pM)
                .Rows(8).Height = CInt(rowHeight(0) * pM)
                .Rows(9).Height = CInt(rowHeight(1) * pM)
                .Rows(10).Height = CInt(rowHeight(2) * pM)
                .Rows(11).Height = CInt(rowHeight(1) * pM)
                .Rows(12).Height = CInt(rowHeight(2) * pM)
                .Rows(13).Height = CInt(rowHeight(1) * pM)
                .Rows(14).Height = CInt(rowHeight(2) * pM)
                .Rows(15).Height = CInt(rowHeight(0) * pM)
                .Rows(16).Height = CInt(rowHeight(0) * pM)

                'ALIGNMENT SETTINGS
                .Rows(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(11).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(12).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(13).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(14).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(15).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(16).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

                .Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft

                'wrap modes set
                For r = 1 To 14 Step 1
                    If r = 7 Or r = 8 Then
                        r += 1
                    Else
                        .Rows(r).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    End If
                Next r

                .Rows(0).DefaultCellStyle.WrapMode = DataGridViewTriState.False
                .Rows(7).DefaultCellStyle.WrapMode = DataGridViewTriState.False
                .Rows(15).DefaultCellStyle.WrapMode = DataGridViewTriState.False
                .Rows(16).DefaultCellStyle.WrapMode = DataGridViewTriState.False
            End With

            '  ElseIf varOrientT = 0 And Debug_On = 0 Then

            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
            '########################################
            '@@@@@@@@@   W I D E  C O D E   @@@@@@@@@
            '@@@@@@@@@   H E R E  DB = 0    @@@@@@@@@
            '########################################
            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

            With FrmwMain.DgvWide
                '          COLUMN SETTINGS!
                'Set the widths                 0-30      1-32      2-28
                .Columns(0).Width = CInt(WcolWidth(0) * pM)
                .Columns(1).Width = CInt(WcolWidth(2) * pM)

                For w = 2 To 12 Step 1
                    .Columns(w).Width = CInt(WcolWidth(1) * pM)
                Next w

                For c = 0 To 12 Step 1
                    .Columns(c).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    .Columns(c).ReadOnly = True
                    .Columns(c).Resizable = DataGridViewTriState.False
                    .Columns(c).SortMode = DataGridViewColumnSortMode.NotSortable
                Next c

                .BorderStyle = BorderStyle.None
                .AllowUserToAddRows = False
                .AllowUserToDeleteRows = False
                .AllowUserToResizeRows = False
                .AllowUserToOrderColumns = False
                .AllowUserToResizeColumns = False
                .SelectionMode = DataGridViewSelectionMode.CellSelect     'FullRowSelect
                .CellBorderStyle = DataGridViewCellBorderStyle.Single
                .ColumnHeadersHeight = CInt(WrowHeight(0) * pM)
                .RowHeadersVisible = False
                '.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
            End With
            '------------------------------------------------------------------------
            '           ROW SETTINGS!
            'Define the first row in the string
            Dim rowW As String() = {"p1", "♭♮♯", "m3", "∆3", "P5", "d5", "m2", "∆2", "p4", "m7", "∆7", "∆6", "m6"}
            With FrmwMain.DgvWide.Rows
                .Add(rowW)
                'Create New Rows, fill with this data
                rowW = {"C", "♮", "e♭", "E", "G", "g♭", "c♯", "d", "f", "B♭", "b", "A", "g♯"}
                .Add(rowW)
                rowW = {"C♯/D♭", "♭♭/♭♭♭", "e/f♭", "E♯/F", "G♯/A♭", "g/a♬", "d/e♬", "d♯/e♭", "f♯/g♭", "B/C♭", "b♯/c", "A♯/B♭", "g♩/a"}
                .Add(rowW)
                rowW = {"D", "♯♯", "f", "F♯", "A", "a♭", "d♯", "e", "g", "C", "c♯", "B", "a♯"}
                .Add(rowW)
                rowW = {"D♯/E♭", "♭/♭♭", "f♯/g♭", "F♩/G", "A♯/B♭", "a/b♬", "e/f♭", "e♯/f", "g♯/a♭", "C♯/D♭", "c♩/d", "B♯/C", "a♩/b"}
                .Add(rowW)
                rowW = {"E", "♯♯/♯♯", "g", "G♯", "B", "b♭", "f", "f♯", "a", "D", "d♯", "C♯", "b♯"}
                .Add(rowW)
                rowW = {"F", "♭", "a♭", "A", "C", "c♭", "g♭", "g", "b♭", "E♭", "e", "D", "c♯"}
                .Add(rowW)
                rowW = {"p1", "acc.", "♭3", "3", "5", "°5", "♭2", "Su2", "Su4", "♭7", "7M", "°7", "+5"}
                .Add(rowW)
                rowW = {" ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " "}
                .Add(rowW)
                rowW = {"F♯/G♭", "♭♭♭/♭♭♭", "a/b♬", "A♯/B♭", "C♯/D♭", "c/d♬", "g/a♬", "g♯/a♭", "b/c♭", "E/F♭", "e♯/f", "D♯/E♭", "c♩/d"}
                .Add(rowW)
                rowW = {"G", "♯", "b♭", "B", "D", "d♭", "g♯", "a", "c", "F", "f♯", "E", "d♯"}
                .Add(rowW)
                rowW = {"G♯/A♭", "♭♭/♭♭", "b/c♭", "B♯/C", "D♯/E♭", "d/e♬", "a/b♬", "a♯/b♭", "c♯/d♭", "F♯/G♭", "f♩/g", "E♯/F", "d♩/e"}
                .Add(rowW)
                rowW = {"A", "♯♯/♯", "c", "C♯", "E", "e♭", "a♯", "b", "d", "G", "g♯", "F♯", "e♯"}
                .Add(rowW)
                rowW = {"A♯/B♭", "♭♭", "c♯/d♭", "C♩/D", "E♯/F", "e/f♭", "b/c♭", "b♯/c", "d♯/e♭", "G♯/A♭", "g♩/a", "F♩/G", "e♩/f♯"}
                .Add(rowW)
                rowW = {"B", "♯♯ ♯♯♯", "d", "D♯", "F♯", "f", "c", "c♯", "e", "A", "a♯", "G♯", "f♩"}
                .Add(rowW)
                rowW = {"r", "♭♮♯", "+2", "3", "5", "+4", "♭9", "9", "11", "+6", "7", "13", "♭13"}
                .Add(rowW)
                rowW = {"m", "→", "III", "", "v", "", "", "ii°d", "iv", "VII", "", "Rm", "VI"}
                .Add(rowW)
                'row = {"", "", "", "", "", "", "", "", "", "", "", "", ""}
                '.Add(row)
            End With

            With FrmwMain.DgvWide
                'Set the heights           0-26      1-63      2-38
                .Rows(0).Height = CInt(WrowHeight(0) * pM)
                .Rows(1).Height = CInt(WrowHeight(2) * pM)
                .Rows(2).Height = CInt(WrowHeight(1) * pM)
                .Rows(3).Height = CInt(WrowHeight(2) * pM)
                .Rows(4).Height = CInt(WrowHeight(1) * pM)
                .Rows(5).Height = CInt(WrowHeight(2) * pM)
                .Rows(6).Height = CInt(WrowHeight(2) * pM)
                .Rows(7).Height = CInt(WrowHeight(0) * pM)
                .Rows(8).Height = CInt(WrowHeight(0) * pM)
                .Rows(9).Height = CInt(WrowHeight(1) * pM)
                .Rows(10).Height = CInt(WrowHeight(2) * pM)
                .Rows(11).Height = CInt(WrowHeight(1) * pM)
                .Rows(12).Height = CInt(WrowHeight(2) * pM)
                .Rows(13).Height = CInt(WrowHeight(1) * pM)
                .Rows(14).Height = CInt(WrowHeight(2) * pM)
                .Rows(15).Height = CInt(WrowHeight(0) * pM)
                .Rows(16).Height = CInt(WrowHeight(0) * pM)

                'ALIGNMENT SETTINGS
                .Rows(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(11).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(12).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(13).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(14).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(15).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(16).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter

                '.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft

                'wrap modes set
                For r = 1 To 14 Step 1
                    If r = 7 Or r = 8 Then
                        r += 1
                    Else
                        .Rows(r).DefaultCellStyle.WrapMode = DataGridViewTriState.False
                        FrmwMain.DgvWide(1, r).Style.WrapMode = DataGridViewTriState.True
                    End If
                Next r

                '.Rows(0).DefaultCellStyle.WrapMode = DataGridViewTriState.False
                '.Rows(7).DefaultCellStyle.WrapMode = DataGridViewTriState.False
                '.Rows(15).DefaultCellStyle.WrapMode = DataGridViewTriState.False
                '.Rows(16).DefaultCellStyle.WrapMode = DataGridViewTriState.False
            End With

        ElseIf Debug_On = 1 Then

            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
            '########################################
            '@@@@@@@@@   T A L L  C O D E   @@@@@@@@@
            '@@@@@@@@@   H E R E  DB = 1    @@@@@@@@@
            '########################################
            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

            With FrmTMain.DgvTall
                '          COLUMN SETTINGS!
                'Set the widths                 0-30      1-32      2-28
                .Columns(0).Width = CInt(colWidth(0) * pM)
                .Columns(1).Width = CInt(colWidth(2) * pM)
                For w = 2 To 12 Step 1
                    .Columns(w).Width = CInt(colWidth(1) * pM)
                Next w

                For c = 0 To 12 Step 1
                    'FrmTMain.DgvTall.Columns(c).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    'FrmTMain.DgvTall.Columns(c).ReadOnly = True
                    'FrmTMain.DgvTall.Columns(c).Resizable = DataGridViewTriState.False
                    .Columns(c).SortMode = DataGridViewColumnSortMode.NotSortable
                Next c

                .BorderStyle = BorderStyle.None
                .AllowUserToAddRows = False
                .AllowUserToDeleteRows = False
                .AllowUserToResizeRows = False
                .AllowUserToOrderColumns = False
                .AllowUserToResizeColumns = False
                .SelectionMode = DataGridViewSelectionMode.CellSelect     'FullRowSelect
                .CellBorderStyle = DataGridViewCellBorderStyle.Single
                .ColumnHeadersHeight = CInt(rowHeight(0) * pM)
                .RowHeadersVisible = False
                '.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
            End With
            '------------------------------------------------------------------------
            '           ROW SETTINGS!
            'Define the first row in the string
            Dim row As String() = {"p1", "♭♮♯", "m3", "∆3", "P5", "d5", "m2", "∆2", "p4", "m7", "∆7", "∆6", "m6"}
            With FrmTMain.DgvTall.Rows
                .Add(row)
                'Create New Rows, fill with this data
                row = {"C   0,1", "♮   1,1", "e♭   2,1", "E   3,1", "G   4,1", "g♭   5,1", "c♯   6,1", "d   7,1", "f   8,1", "B♭   9,1", "b   10,1", "A   11,1", "g♯   12,1"}
                .Add(row)
                row = {"C♯/D♭   0,2", "♭♭/♭♭♭", "e/f♭   2,2", "E♯/F   3,2", "G♯/A♭   4,2", "g/a♬   5,2", "d/e♬   6,2", "d♯/e♭   7,2", "f♯/g♭   8,2", "B/C♭   9,2", "b♯/c   10,2", "A♯/B♭   11,2", "g♩/a   12,2"}
                .Add(row)
                row = {"D   0,3", "♯♯   1,3", "f   2,3", "F♯   3,3", "A   4,3", "a♭   5,3", "d♯   6,3", "e   7,3", "g   8,3", "C   9,3", "c♯   10,3", "B   11,3", "a♯  ,3"}
                .Add(row)
                row = {"D♯/E♭   0,4", "♭/♭♭   1,4", "f♯/g♭   2,4", "F♩/G   3,4", "A♯/B♭   4,4", "a/b♬   5,4", "e/f♭   6,4", "e♯/f   7,4", "g♯/a♭   8,4", "C♯/D♭   9,4", "c♩/d   10,4", "B♯/C   11,4", "a♩/b   12,4"}
                .Add(row)
                row = {"E   0,5", "♯♯/♯♯   1,5", "g   2,5", "G♯   3,5", "B   4,5", "b♭   5,5", "f   6,5", "f♯   7,5", "a   8,5", "D   9,5", "d♯   10,5", "C♯   11,5", "b♯   12,5"}
                .Add(row)
                row = {"F   0,6", "♭   1,6", "a♭   2,6", "A   3,6", "C   4,6", "c♭   5,6", "g♭   6,6", "g   7,6", "b♭   8,6", "E♭   9,6", "e   10,6", "D   11,6", "c♯   12,6"}
                .Add(row)
                row = {"p1   0,7", "acc.   1,7", "♭3   2,7", "3   3,7", "5   4,7", "°5   5,7", "♭2   6,7", "2 / Su2   7,7", "4 / Su4   8,7", "♭7   9,7", "7M   10,7", "°7   11,7", "+5   12,7"}
                .Add(row)
                row = {" ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " "}
                .Add(row)
                row = {"F♯/G♭   0,9", "♭♭♭/♭♭♭   1,9", "a/b♬   2,9", "A♯/B♭   3,9", "C♯/D♭   4,9", "c/d♬   5,9", "g/a♬   6,9", "g♯/a♭   7,9", "b/c♭   8,9", "e/F♭   9,9", "e♯/f   10,9", "D♯/E♭   11,9", "c♩/d   12,9"}
                .Add(row)
                row = {"G  0,10", "♯  1,10", "b♭  2,10", "B  3,10", "D  4,10", "d♭  5,10", "g♯  6,10", "a  7,10", "c  8,10", "F  9,10", "f♯  10,10", "E  11,10", "d♯   12,10"}
                .Add(row)
                row = {"G♯/A♭  0,11", "♭♭/♭♭  1,11", "b/c♭  2,11", "B♯/C  3,11", "D♯/E♭  4,11", "d/e♬  5,11", "a/b♬  6,11", "a♯/b♭  7,11", "c♯/d♭  8,11", "F♯/G♭  9,11", "f♩/g  10,11", "E♯/F  11,11", "d♩/e   12,11"}
                .Add(row)
                row = {"A  0,12", "♯♯/♯  1,12", "c  2,12", "C♯  3,12", "E  4,12", "e♭  5,12", "a♯  6,12", "b  7,12", "d  8,12", "G  9,12", "g♯  10,12", "F♯  11,12", "e♯   12,12"}
                .Add(row)
                row = {"A♯/B♭  0,13", "♭♭  1,13", "c♯/d♭  2,13", "C♩/D  3,13", "E♯/F  4,13", "e/f♭  5,13", "b/c♭  6,13", "b♯/c  7,13", "d♯/e♭  8,13", "G♯/A♭  9,13", "g♩/a  10,13", "F♩/G  11,13", "e♩/f♯   12,13"}
                .Add(row)
                row = {"B  0,14", "♯♯/♯♯♯  1,14", "d  2,14", "D♯  3,14", "F♯  4,14", "f  5,14", "c  6,14", "c♯  7,14", "e  8,14", "A  9,14", "a♯  10,14", "G♯  11,14", "f♩   12,14"}
                .Add(row)
                row = {"r  0,15", "♭♮♯  1,15", "+2  2,15", "3  3,15", "5  4,15", "+4  5,15", "♭9  6,15", "9  7,15", "11  8,15", "+6  9,15", "7  10,15", "13  11,15", "♭13   12,15"}
                .Add(row)
                row = {"m", "→", "III", "", "iv", "", "", "ii°", "v", "VII", "", "", "VI"}
                .Add(row)
                'row = {"", "", "", "", "", "", "", "", "", "", "", "", ""}
                '.Add(row)
            End With

            With FrmTMain.DgvTall
                'Set the heights           0-26      1-63      2-38
                .Rows(0).Height = CInt(rowHeight(0) * pM)
                .Rows(1).Height = CInt(rowHeight(3) * pM)
                .Rows(2).Height = CInt(rowHeight(3) * pM)
                .Rows(3).Height = CInt(rowHeight(3) * pM)
                .Rows(4).Height = CInt(rowHeight(3) * pM)
                .Rows(5).Height = CInt(rowHeight(3) * pM)
                .Rows(6).Height = CInt(rowHeight(3) * pM)
                .Rows(7).Height = CInt(rowHeight(2) * pM)
                .Rows(8).Height = CInt(rowHeight(0) * pM)
                .Rows(9).Height = CInt(rowHeight(3) * pM)
                .Rows(10).Height = CInt(rowHeight(3) * pM)
                .Rows(11).Height = CInt(rowHeight(3) * pM)
                .Rows(12).Height = CInt(rowHeight(3) * pM)
                .Rows(13).Height = CInt(rowHeight(3) * pM)
                .Rows(14).Height = CInt(rowHeight(3) * pM)
                .Rows(15).Height = CInt(rowHeight(0) * pM)
                .Rows(16).Height = CInt(rowHeight(0) * pM)

                'ALIGNMENT SETTINGS
                .Rows(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(11).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(12).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(13).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(14).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Rows(15).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
                .Rows(16).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter

                .Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter

                'wrap modes set
                For r = 1 To 14 Step 1
                    If r = 7 Or r = 8 Then
                        r += 1
                    Else
                        .Rows(r).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    End If
                Next r

                .Rows(0).DefaultCellStyle.WrapMode = DataGridViewTriState.False
                .Rows(7).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Rows(8).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Rows(15).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Rows(16).DefaultCellStyle.WrapMode = DataGridViewTriState.False
            End With

            'ElseIf orient = "W" And debugval = 1 Then

            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
            '########################################
            '@@@@@@@@@   W I D E  C O D E   @@@@@@@@@
            '@@@@@@@@@   H E R E  DB = 1    @@@@@@@@@
            '########################################
            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

            With FrmwMain.DgvWide
                '          COLUMN SETTINGS!
                'Set the widths                 0-30      1-32      2-28
                .Columns(0).Width = CInt(WcolWidth(0) * pM)
                .Columns(1).Width = CInt(WcolWidth(2) * pM)
                For w = 2 To 12 Step 1
                    FrmwMain.DgvWide.Columns(w).Width = CInt(WcolWidth(1) * pM)
                Next w

                For c = 0 To 12 Step 1
                    'FrmWMain.DgvWide.Columns(c).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    'FrmWMain.DgvWide.Columns(c).ReadOnly = True
                    'FrmWMain.DgvWide.Columns(c).Resizable = DataGridViewTriState.False
                    .Columns(c).SortMode = DataGridViewColumnSortMode.NotSortable
                Next c

                .BorderStyle = BorderStyle.None
                .AllowUserToAddRows = False
                .AllowUserToDeleteRows = False
                .AllowUserToResizeRows = False
                .AllowUserToOrderColumns = False
                .AllowUserToResizeColumns = False
                .SelectionMode = DataGridViewSelectionMode.CellSelect     'FullRowSelect
                .CellBorderStyle = DataGridViewCellBorderStyle.Single
                .ColumnHeadersHeight = CInt(WrowHeight(0) * pM)
                .RowHeadersVisible = False
                '.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
            End With
            '------------------------------------------------------------------------
            '           ROW SETTINGS!
            'Define the first row in the string
            Dim rowW As String() = {"p1", "♭♮♯", "m3", "∆3", "P5", "d5", "m2", "∆2", "p4", "m7", "∆7", "∆6", "m6"}
            With FrmwMain.DgvWide.Rows
                .Add(rowW)
                'Create New Rows, fill with this data
                rowW = {"C   0,1", "♮   1,1", "e♭   2,1", "E   3,1", "G   4,1", "g♭   5,1", "c♯   6,1", "d   7,1", "f   8,1", "B♭   9,1", "b   10,1", "A   11,1", "g♯   12,1"}
                .Add(rowW)
                rowW = {"C♯/D♭   0,2", "♭♭/♭♭♭", "e/f♭   2,2", "E♯/F   3,2", "G♯/A♭   4,2", "g/a♬   5,2", "d/e♬   6,2", "d♯/e♭   7,2", "f♯/g♭   8,2", "B/C♭   9,2", "b♯/c   10,2", "A♯/B♭   11,2", "g♩/a   12,2"}
                .Add(rowW)
                rowW = {"D   0,3", "♯♯   1,3", "f   2,3", "F♯   3,3", "A   4,3", "a♭   5,3", "d♯   6,3", "e   7,3", "g   8,3", "C   9,3", "c♯   10,3", "B   11,3", "a♯  ,3"}
                .Add(rowW)
                rowW = {"D♯/E♭   0,4", "♭/♭♭   1,4", "f♯/g♭   2,4", "F♩/G   3,4", "A♯/B♭   4,4", "a/b♬   5,4", "e/f♭   6,4", "e♯/f   7,4", "g♯/a♭   8,4", "C♯/D♭   9,4", "c♩/d   10,4", "B♯/C   11,4", "a♩/b   12,4"}
                .Add(rowW)
                rowW = {"E   0,5", "♯♯/♯♯   1,5", "g   2,5", "G♯   3,5", "B   4,5", "b♭   5,5", "f   6,5", "f♯   7,5", "a   8,5", "D   9,5", "d♯   10,5", "C♯   11,5", "b♯   12,5"}
                .Add(rowW)
                rowW = {"F   0,6", "♭   1,6", "a♭   2,6", "A   3,6", "C   4,6", "c♭   5,6", "g♭   6,6", "g   7,6", "b♭   8,6", "E♭   9,6", "e   10,6", "D   11,6", "c♯   12,6"}
                .Add(rowW)
                rowW = {"p1   0,7", "acc.   1,7", "♭3   2,7", "3   3,7", "5   4,7", "°5   5,7", "♭2   6,7", "2 / Su2   7,7", "4 / Su4   8,7", "♭7   9,7", "7M   10,7", "°7   11,7", "+5   12,7"}
                .Add(rowW)
                rowW = {" ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " "}
                .Add(rowW)
                rowW = {"F♯/G♭   0,9", "♭♭♭/♭♭♭   1,9", "a/b♬   2,9", "A♯/B♭   3,9", "C♯/D♭   4,9", "c/d♬   5,9", "g/a♬   6,9", "g♯/a♭   7,9", "b/c♭   8,9", "e/F♭   9,9", "e♯/f   10,9", "D♯/E♭   11,9", "c♩/d   12,9"}
                .Add(rowW)
                rowW = {"G  0,10", "♯  1,10", "b♭  2,10", "B  3,10", "D  4,10", "d♭  5,10", "g♯  6,10", "a  7,10", "c  8,10", "F  9,10", "f♯  10,10", "E  11,10", "d♯   12,10"}
                .Add(rowW)
                rowW = {"G♯/A♭  0,11", "♭♭/♭♭  1,11", "b/c♭  2,11", "B♯/C  3,11", "D♯/E♭  4,11", "d/e♬  5,11", "a/b♬  6,11", "a♯/b♭  7,11", "c♯/d♭  8,11", "F♯/G♭  9,11", "f♩/g  10,11", "E♯/F  11,11", "d♩/e   12,11"}
                .Add(rowW)
                rowW = {"A  0,12", "♯♯/♯  1,12", "c  2,12", "C♯  3,12", "E  4,12", "e♭  5,12", "a♯  6,12", "b  7,12", "d  8,12", "G  9,12", "g♯  10,12", "F♯  11,12", "e♯   12,12"}
                .Add(rowW)
                rowW = {"A♯/B♭  0,13", "♭♭  1,13", "c♯/d♭  2,13", "C♩/D  3,13", "E♯/F  4,13", "e/f♭  5,13", "b/c♭  6,13", "b♯/c  7,13", "d♯/e♭  8,13", "G♯/A♭  9,13", "g♩/a  10,13", "F♩/G  11,13", "e♩/f♯   12,13"}
                .Add(rowW)
                rowW = {"B  0,14", "♯♯/♯♯♯  1,14", "d  2,14", "D♯  3,14", "F♯  4,14", "f  5,14", "c  6,14", "c♯  7,14", "e  8,14", "A  9,14", "a♯  10,14", "G♯  11,14", "f♩   12,14"}
                .Add(rowW)
                rowW = {"r  0,15", "♭♮♯  1,15", "+2  2,15", "3  3,15", "5  4,15", "+4  5,15", "♭9  6,15", "9  7,15", "11  8,15", "+6  9,15", "7  10,15", "13  11,15", "♭13   12,15"}
                .Add(rowW)
                rowW = {"m", "→", "III", "", "iv", "", "", "ii°", "v", "VII", "", "", "VI"}
                .Add(rowW)
                'row = {"", "", "", "", "", "", "", "", "", "", "", "", ""}
                '.Add(row)
            End With

            With FrmwMain.DgvWide
                'Set the heights           0-26      1-63      2-38
                .Rows(0).Height = CInt(WrowHeight(0) * pM)
                .Rows(1).Height = CInt(WrowHeight(1) * pM)
                .Rows(2).Height = CInt(WrowHeight(1) * pM)
                .Rows(3).Height = CInt(WrowHeight(1) * pM)
                .Rows(4).Height = CInt(WrowHeight(1) * pM)
                .Rows(5).Height = CInt(WrowHeight(1) * pM)
                .Rows(6).Height = CInt(WrowHeight(1) * pM)
                .Rows(7).Height = CInt(WrowHeight(2) * pM)
                .Rows(8).Height = CInt(WrowHeight(0) * pM)
                .Rows(9).Height = CInt(WrowHeight(1) * pM)
                .Rows(10).Height = CInt(WrowHeight(1) * pM)
                .Rows(11).Height = CInt(WrowHeight(1) * pM)
                .Rows(12).Height = CInt(WrowHeight(1) * pM)
                .Rows(13).Height = CInt(WrowHeight(1) * pM)
                .Rows(14).Height = CInt(WrowHeight(1) * pM)
                .Rows(15).Height = CInt(WrowHeight(0) * pM)
                .Rows(16).Height = CInt(WrowHeight(0) * pM)

                'ALIGNMENT SETTINGS
                .Rows(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft
                .Rows(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(11).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(12).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(13).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(14).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Rows(15).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft
                .Rows(16).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft

                .Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft

                'wrap modes set
                For r = 1 To 14 Step 1
                    If r = 7 Or r = 8 Then
                        r += 1
                    Else
                        .Rows(r).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    End If
                Next r

                .Rows(0).DefaultCellStyle.WrapMode = DataGridViewTriState.False
                .Rows(7).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Rows(8).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Rows(15).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Rows(16).DefaultCellStyle.WrapMode = DataGridViewTriState.False
            End With

        End If

    End Sub

    Public Sub FormatDG()

        If Debug_On = 0 Then

            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
            '########################################
            '@@@@@@@@@   T A L L  C O D E   @@@@@@@@@
            '@@@@@@@@@   H E R E  DB = 0    @@@@@@@@@
            '########################################
            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

            With FrmTMain.DgvTall
                'FONT SETTINGS!
                .Rows(0).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_TKeyG), FontStyle.Bold)
                .Rows(1).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellLg), FontStyle.Regular)
                .Rows(2).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellLg), FontStyle.Regular)
                .Rows(3).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellLg), FontStyle.Regular)
                .Rows(4).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellLg), FontStyle.Regular)
                .Rows(5).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellLg), FontStyle.Regular)
                .Rows(6).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellLg), FontStyle.Regular)
                .Rows(7).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_TKeyG), FontStyle.Bold)
                '.Rows(8).DefaultCellStyle.Font = New Font("Times New Roman", FontSizer(fs_TKeyG), FontStyle.Bold)
                .Rows(9).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellLg), FontStyle.Regular)
                .Rows(10).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellLg), FontStyle.Regular)
                .Rows(11).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellLg), FontStyle.Regular)
                .Rows(12).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellLg), FontStyle.Regular)
                .Rows(13).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellLg), FontStyle.Regular)
                .Rows(14).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellLg), FontStyle.Regular)
                .Rows(15).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_TKeyG), FontStyle.Bold)
                .Rows(16).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_TKeyG), FontStyle.Bold)

                'set accidentalals font/size
                'set chord font/size
                For b = 1 To 14 Step 1
                    If b = 7 Or b = 8 Then
                        b += 1
                    Else
                        FrmTMain.DgvTall(0, b).Style.Font = New Font("Arial Black", appFn.FontSizer(fs_TChordBl), FontStyle.Regular)
                        FrmTMain.DgvTall(1, b).Style.Font = New Font("Arial", appFn.FontSizer(fs_TAccSm), FontStyle.Regular)
                    End If
                Next b

                .ColumnHeadersDefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_TKeyG), FontStyle.Bold)
            End With

            'ElseIf orient = "W" And debugVal = 0 Then

            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
            '########################################
            '@@@@@@@@@   W I D E  C O D E   @@@@@@@@@
            '@@@@@@@@@   H E R E  DB = 0    @@@@@@@@@
            '########################################
            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

            With FrmwMain.DgvWide
                'FONT SETTINGS!
                .Rows(0).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_WKeyG), FontStyle.Bold)
                .Rows(1).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellLg), FontStyle.Regular)
                .Rows(2).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellMd), FontStyle.Regular)
                .Rows(3).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellLg), FontStyle.Regular)
                .Rows(4).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellMd), FontStyle.Regular)
                .Rows(5).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellLg), FontStyle.Regular)
                .Rows(6).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellLg), FontStyle.Regular)
                .Rows(7).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_WKeyG), FontStyle.Bold)
                '.Rows(8).DefaultCellStyle.Font = New Font("Times New Roman", FontSizer(fs_WKeyG), FontStyle.Bold)
                .Rows(9).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellMd), FontStyle.Regular)
                .Rows(10).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellLg), FontStyle.Regular)
                .Rows(11).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellMd), FontStyle.Regular)
                .Rows(12).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellLg), FontStyle.Regular)
                .Rows(13).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellMd), FontStyle.Regular)
                .Rows(14).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellLg), FontStyle.Regular)
                .Rows(15).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_WKeyG), FontStyle.Bold)
                .Rows(16).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_WKeyG), FontStyle.Bold)

                'set accidentalals font/size
                FrmwMain.DgvWide(1, 1).Style.Font = New Font("Arial", appFn.FontSizer(fs_WAccMd), FontStyle.Regular)
                FrmwMain.DgvWide(1, 2).Style.Font = New Font("Arial", appFn.FontSizer(fs_WAccMd), FontStyle.Regular)
                FrmwMain.DgvWide(1, 3).Style.Font = New Font("Arial", appFn.FontSizer(fs_WAccMd), FontStyle.Regular)
                FrmwMain.DgvWide(1, 4).Style.Font = New Font("Arial", appFn.FontSizer(fs_WAccMd), FontStyle.Regular)
                FrmwMain.DgvWide(1, 5).Style.Font = New Font("Arial", appFn.FontSizer(fs_WAccMd), FontStyle.Regular)
                FrmwMain.DgvWide(1, 6).Style.Font = New Font("Arial", appFn.FontSizer(fs_WAccMd), FontStyle.Regular)

                FrmwMain.DgvWide(1, 9).Style.Font = New Font("Arial", appFn.FontSizer(fs_WAccMd), FontStyle.Regular)
                FrmwMain.DgvWide(1, 10).Style.Font = New Font("Arial", appFn.FontSizer(fs_WAccMd), FontStyle.Regular)
                FrmwMain.DgvWide(1, 11).Style.Font = New Font("Arial", appFn.FontSizer(fs_WAccMd), FontStyle.Regular)
                FrmwMain.DgvWide(1, 12).Style.Font = New Font("Arial", appFn.FontSizer(fs_WAccMd), FontStyle.Regular)
                FrmwMain.DgvWide(1, 13).Style.Font = New Font("Arial", appFn.FontSizer(fs_WAccMd), FontStyle.Regular)
                FrmwMain.DgvWide(1, 14).Style.Font = New Font("Arial", appFn.FontSizer(fs_WAccMd), FontStyle.Regular)

                'set chord font/size
                For b = 1 To 14 Step 1
                    If b = 7 Or b = 8 Then
                        b += 1
                    Else
                        FrmwMain.DgvWide(0, b).Style.Font = New Font("Arial Black", appFn.FontSizer(fs_WChordBl), FontStyle.Regular)
                    End If
                Next b

                .ColumnHeadersDefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_WKeyG), FontStyle.Bold)
            End With

        ElseIf Debug_On = 1 Then

            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
            '########################################
            '@@@@@@@@@   T A L L  C O D E   @@@@@@@@@
            '@@@@@@@@@   H E R E  DB = 1    @@@@@@@@@
            '########################################
            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

            With FrmTMain.DgvTall
                'DEBUG FONT SETTINGS!
                .Rows(0).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(1).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(2).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(3).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(4).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(5).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(6).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(7).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(8).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(9).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(10).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(11).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(12).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(13).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(14).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(15).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                .Rows(16).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)

                'set chord font/size
                For b = 1 To 14 Step 1
                    If b = 7 Or b = 8 Then
                        b += 1
                    Else
                        FrmTMain.DgvTall(0, b).Style.Font = New Font("Arial", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                        FrmTMain.DgvTall(1, b).Style.Font = New Font("Arial", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
                    End If
                Next b

                'set accidentalals font/size
                FrmTMain.DgvTall(1, 1).Style.Font = New Font("Arial", appFn.FontSizer(fs_TAccMd), FontStyle.Bold)

                .ColumnHeadersDefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_TCellSm), FontStyle.Bold)
            End With



            'ElseIf orient = "W" And debugVal = 1 Then

            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
            '########################################
            '@@@@@@@@@   W I D E  C O D E   @@@@@@@@@
            '@@@@@@@@@   H E R E  DB = 1    @@@@@@@@@
            '########################################
            '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

            With FrmwMain.DgvWide
                'DEBUG FONT SETTINGS!
                .Rows(0).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(1).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(2).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(3).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(4).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(5).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(6).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(7).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(8).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(9).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(10).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(11).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(12).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(13).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(14).DefaultCellStyle.Font = New Font("Annie Music Charts", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(15).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                .Rows(16).DefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)

                'set chord font/size
                For b = 1 To 14 Step 1
                    If b = 7 Or b = 8 Then
                        b += 1
                    Else
                        FrmwMain.DgvWide(0, b).Style.Font = New Font("Arial", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                        FrmwMain.DgvWide(1, b).Style.Font = New Font("Arial", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
                    End If
                Next b

                'set accidentalals font/size
                FrmwMain.DgvWide(1, 1).Style.Font = New Font("Arial", appFn.FontSizer(fs_WAccMd), FontStyle.Bold)

                .ColumnHeadersDefaultCellStyle.Font = New Font("Times New Roman", appFn.FontSizer(fs_WCellSm), FontStyle.Bold)
            End With

        End If

        'If varOrientT = 1 Then
        With FrmTMain.DgvTall
            '  --+<<::::::::| COLORS SETTINGS |:::::::>>+--
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(minMajGuide(0), minMajGuide(1), minMajGuide(2))
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(minMajGuide_F(0), minMajGuide_F(1), minMajGuide_F(2))
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(selminMajG(0), selminMajG(1), selminMajG(2))

            'set selection.back/fore-colors
            .Columns(0).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selChordCol(0), selChordCol(1), selChordCol(2))    'chord
            .Columns(1).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selKeyCol(0), selKeyCol(1), selKeyCol(2))  'Acc
            .Columns(2).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selminCol(0), selminCol(1), selminCol(2))  'm3
            .Columns(3).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selMajCol(0), selMajCol(1), selMajCol(2))  'M3
            .Columns(4).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selPerfCol(0), selPerfCol(1), selPerfCol(2))  'p5
            .Columns(5).DefaultCellStyle.SelectionBackColor = Color.FromArgb(seldimCol(0), seldimCol(1), seldimCol(2))  'd5
            .Columns(6).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selminCol(0), selminCol(1), selminCol(2))  'm2
            .Columns(7).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selMajCol(0), selMajCol(1), selMajCol(2))  'M2
            .Columns(8).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selPerfCol(0), selPerfCol(1), selPerfCol(2))  'p5
            .Columns(9).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selminCol(0), selminCol(1), selminCol(2))  'm7
            .Columns(10).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selMajCol(0), selMajCol(1), selMajCol(2)) 'M7
            .Columns(11).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selMajCol(0), selMajCol(1), selMajCol(2)) 'M6
            .Columns(12).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selminCol(0), selminCol(1), selminCol(2)) 'm6

            .Columns(0).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selChordCol_F(0), selChordCol_F(1), selChordCol_F(2))
            'chord
            .Columns(1).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selKeyCol_F(0), selKeyCol_F(1), selKeyCol_F(2))  'Acc
            .Columns(2).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selminCol_F(0), selminCol_F(1), selminCol_F(2))  'm3
            .Columns(3).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selMajCol_F(0), selMajCol_F(1), selMajCol_F(2))  'M3
            .Columns(4).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selPerfCol_F(0), selPerfCol_F(1), selPerfCol_F(2))  'p5
            .Columns(5).DefaultCellStyle.SelectionForeColor = Color.FromArgb(seldimCol_F(0), seldimCol_F(1), seldimCol_F(2))  'd5
            .Columns(6).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selminCol_F(0), selminCol_F(1), selminCol_F(2))  'm2
            .Columns(7).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selMajCol_F(0), selMajCol_F(1), selMajCol_F(2))  'M2
            .Columns(8).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selPerfCol_F(0), selPerfCol_F(1), selPerfCol_F(2))  'p5
            .Columns(9).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selminCol_F(0), selminCol_F(1), selminCol_F(2))  'm7
            .Columns(10).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selMajCol_F(0), selMajCol_F(1), selMajCol_F(2)) 'M7
            .Columns(11).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selMajCol_F(0), selMajCol_F(1), selMajCol_F(2)) 'M6
            .Columns(12).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selminCol_F(0), selminCol_F(1), selminCol_F(2)) 'm6

            .GridColor = Color.White

            .Columns(0).DefaultCellStyle.BackColor = Color.FromArgb(chordCol(0), chordCol(1), chordCol(2))               'Chord
            .Columns(1).DefaultCellStyle.BackColor = Color.FromArgb(KeyCol(0), KeyCol(1), KeyCol(2))   'Acc
            .Columns(2).DefaultCellStyle.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))   'min3
            .Columns(3).DefaultCellStyle.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))   'Maj3
            .Columns(4).DefaultCellStyle.BackColor = Color.FromArgb(perfCol(0), perfCol(1), perfCol(2))   'Per5
            .Columns(5).DefaultCellStyle.BackColor = Color.FromArgb(dimCol(0), dimCol(1), dimCol(2))         'dim5
            .Columns(6).DefaultCellStyle.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))   'min2
            .Columns(7).DefaultCellStyle.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))   'Maj2
            .Columns(8).DefaultCellStyle.BackColor = Color.FromArgb(perfCol(0), perfCol(1), perfCol(2))            'per4
            .Columns(9).DefaultCellStyle.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))   'min7
            .Columns(10).DefaultCellStyle.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))  'Maj7
            .Columns(11).DefaultCellStyle.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))  'Maj6
            .Columns(12).DefaultCellStyle.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))  'min6

            .Columns(0).DefaultCellStyle.ForeColor = Color.FromArgb(chordCol_F(0), chordCol_F(1), chordCol_F(2))          'Chord FORE
            .Columns(1).DefaultCellStyle.ForeColor = Color.FromArgb(KeyCol_F(0), KeyCol_F(1), KeyCol_F(2))             'Acc FORE
            .Columns(2).DefaultCellStyle.ForeColor = Color.FromArgb(minCol_F(0), minCol_F(1), minCol_F(2))   'min3
            .Columns(3).DefaultCellStyle.ForeColor = Color.FromArgb(MajCol_F(0), MajCol_F(1), MajCol_F(2))   'Maj3
            .Columns(4).DefaultCellStyle.ForeColor = Color.FromArgb(perfCol_F(0), perfCol_F(1), perfCol_F(2))   'Per5
            .Columns(5).DefaultCellStyle.ForeColor = Color.FromArgb(dimCol_F(0), dimCol_F(1), dimCol_F(2))         'dim5
            .Columns(6).DefaultCellStyle.ForeColor = Color.FromArgb(minCol_F(0), minCol_F(1), minCol_F(2))   'min2
            .Columns(7).DefaultCellStyle.ForeColor = Color.FromArgb(MajCol_F(0), MajCol_F(1), MajCol_F(2))   'Maj2
            .Columns(8).DefaultCellStyle.ForeColor = Color.FromArgb(perfCol_F(0), perfCol_F(1), perfCol_F(2))            'per4
            .Columns(9).DefaultCellStyle.ForeColor = Color.FromArgb(minCol_F(0), minCol_F(1), minCol_F(2))   'min7
            .Columns(10).DefaultCellStyle.ForeColor = Color.FromArgb(MajCol_F(0), MajCol_F(1), MajCol_F(2))  'Maj7
            .Columns(11).DefaultCellStyle.ForeColor = Color.FromArgb(MajCol_F(0), MajCol_F(1), MajCol_F(2))  'Maj6
            .Columns(12).DefaultCellStyle.ForeColor = Color.FromArgb(minCol_F(0), minCol_F(1), minCol_F(2))  'min6

            'Set the colors -
            .Rows(0).DefaultCellStyle.BackColor = Color.FromArgb(TypeGuide(0), TypeGuide(1), TypeGuide(2))   'Gu
            .Rows(0).DefaultCellStyle.ForeColor = Color.FromArgb(typeGuide_F(0), typeGuide_F(1), typeGuide_F(2))   'Gu
            .Rows(7).DefaultCellStyle.BackColor = Color.FromArgb(TypeGuide(0), TypeGuide(1), TypeGuide(2))   'Gu
            .Rows(7).DefaultCellStyle.ForeColor = Color.FromArgb(typeGuide_F(0), typeGuide_F(1), typeGuide_F(2))   'Gu
            .Rows(8).DefaultCellStyle.BackColor = Color.FromArgb(TypeGuide(0), TypeGuide(1), TypeGuide(2))   'Gu
            .Rows(8).DefaultCellStyle.ForeColor = Color.FromArgb(typeGuide_F(0), typeGuide_F(1), typeGuide_F(2))   'Gu
            .Rows(15).DefaultCellStyle.BackColor = Color.FromArgb(TypeGuide(0), TypeGuide(1), TypeGuide(2))  'Gu
            .Rows(15).DefaultCellStyle.ForeColor = Color.FromArgb(typeGuide_F(0), typeGuide_F(1), typeGuide_F(2))  'Gu
            .Rows(16).DefaultCellStyle.BackColor = Color.FromArgb(minMajGuide(0), minMajGuide(1), minMajGuide(2))  'botGu
            .Rows(16).DefaultCellStyle.ForeColor = Color.FromArgb(minMajGuide_F(0), minMajGuide_F(1), minMajGuide_F(2))        'botGu FORE
        End With
        'End If

        'If varOrientT = 0 Then
        With FrmwMain.DgvWide
            '  --+<<::::::::| COLORS SETTINGS |:::::::>>+--
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(minMajGuide(0), minMajGuide(1), minMajGuide(2))
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(minMajGuide_F(0), minMajGuide_F(1), minMajGuide_F(2))
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(selminMajG(0), selminMajG(1), selminMajG(2))

            'set selection.back/fore-colors
            .Columns(0).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selChordCol(0), selChordCol(1), selChordCol(2))    'chord
            .Columns(1).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selKeyCol(0), selKeyCol(1), selKeyCol(2))  'Acc
            .Columns(2).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selminCol(0), selminCol(1), selminCol(2))  'm3
            .Columns(3).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selMajCol(0), selMajCol(1), selMajCol(2))  'M3
            .Columns(4).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selPerfCol(0), selPerfCol(1), selPerfCol(2))  'p5
            .Columns(5).DefaultCellStyle.SelectionBackColor = Color.FromArgb(seldimCol(0), seldimCol(1), seldimCol(2))  'd5
            .Columns(6).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selminCol(0), selminCol(1), selminCol(2))  'm2
            .Columns(7).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selMajCol(0), selMajCol(1), selMajCol(2))  'M2
            .Columns(8).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selPerfCol(0), selPerfCol(1), selPerfCol(2))  'p5
            .Columns(9).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selminCol(0), selminCol(1), selminCol(2))  'm7
            .Columns(10).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selMajCol(0), selMajCol(1), selMajCol(2)) 'M7
            .Columns(11).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selMajCol(0), selMajCol(1), selMajCol(2)) 'M6
            .Columns(12).DefaultCellStyle.SelectionBackColor = Color.FromArgb(selminCol(0), selminCol(1), selminCol(2)) 'm6

            .Columns(0).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selChordCol_F(0), selChordCol_F(1), selChordCol_F(2))    'chord
            .Columns(1).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selKeyCol_F(0), selKeyCol_F(1), selKeyCol_F(2))  'Acc
            .Columns(2).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selminCol_F(0), selminCol_F(1), selminCol_F(2))  'm3
            .Columns(3).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selMajCol_F(0), selMajCol_F(1), selMajCol_F(2))  'M3
            .Columns(4).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selPerfCol_F(0), selPerfCol_F(1), selPerfCol_F(2))  'p5
            .Columns(5).DefaultCellStyle.SelectionForeColor = Color.FromArgb(seldimCol_F(0), seldimCol_F(1), seldimCol_F(2))  'd5
            .Columns(6).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selminCol_F(0), selminCol_F(1), selminCol_F(2))  'm2
            .Columns(7).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selMajCol_F(0), selMajCol_F(1), selMajCol_F(2))  'M2
            .Columns(8).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selPerfCol_F(0), selPerfCol_F(1), selPerfCol_F(2))  'p5
            .Columns(9).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selminCol_F(0), selminCol_F(1), selminCol_F(2))  'm7
            .Columns(10).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selMajCol_F(0), selMajCol_F(1), selMajCol_F(2)) 'M7
            .Columns(11).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selMajCol_F(0), selMajCol_F(1), selMajCol_F(2)) 'M6
            .Columns(12).DefaultCellStyle.SelectionForeColor = Color.FromArgb(selminCol_F(0), selminCol_F(1), selminCol_F(2)) 'm6

            .GridColor = Color.White

            .Columns(0).DefaultCellStyle.BackColor = Color.FromArgb(chordCol(0), chordCol(1), chordCol(2))               'Chord
            .Columns(1).DefaultCellStyle.BackColor = Color.FromArgb(KeyCol(0), KeyCol(1), KeyCol(2))   'Acc
            .Columns(2).DefaultCellStyle.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))   'min3
            .Columns(3).DefaultCellStyle.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))   'Maj3
            .Columns(4).DefaultCellStyle.BackColor = Color.FromArgb(perfCol(0), perfCol(1), perfCol(2))   'Per5
            .Columns(5).DefaultCellStyle.BackColor = Color.FromArgb(dimCol(0), dimCol(1), dimCol(2))         'dim5
            .Columns(6).DefaultCellStyle.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))   'min2
            .Columns(7).DefaultCellStyle.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))   'Maj2
            .Columns(8).DefaultCellStyle.BackColor = Color.FromArgb(perfCol(0), perfCol(1), perfCol(2))            'per4
            .Columns(9).DefaultCellStyle.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))   'min7
            .Columns(10).DefaultCellStyle.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))  'Maj7
            .Columns(11).DefaultCellStyle.BackColor = Color.FromArgb(MajCol(0), MajCol(1), MajCol(2))  'Maj6
            .Columns(12).DefaultCellStyle.BackColor = Color.FromArgb(minCol(0), minCol(1), minCol(2))  'min6

            .Columns(0).DefaultCellStyle.ForeColor = Color.FromArgb(chordCol_F(0), chordCol_F(1), chordCol_F(2))          'Chord FORE
            .Columns(1).DefaultCellStyle.ForeColor = Color.FromArgb(KeyCol_F(0), KeyCol_F(1), KeyCol_F(2))             'Acc FORE
            .Columns(2).DefaultCellStyle.ForeColor = Color.FromArgb(minCol_F(0), minCol_F(1), minCol_F(2))   'min3
            .Columns(3).DefaultCellStyle.ForeColor = Color.FromArgb(MajCol_F(0), MajCol_F(1), MajCol_F(2))   'Maj3
            .Columns(4).DefaultCellStyle.ForeColor = Color.FromArgb(perfCol_F(0), perfCol_F(1), perfCol_F(2))   'Per5
            .Columns(5).DefaultCellStyle.ForeColor = Color.FromArgb(dimCol_F(0), dimCol_F(1), dimCol_F(2))         'dim5
            .Columns(6).DefaultCellStyle.ForeColor = Color.FromArgb(minCol_F(0), minCol_F(1), minCol_F(2))   'min2
            .Columns(7).DefaultCellStyle.ForeColor = Color.FromArgb(MajCol_F(0), MajCol_F(1), MajCol_F(2))   'Maj2
            .Columns(8).DefaultCellStyle.ForeColor = Color.FromArgb(perfCol_F(0), perfCol_F(1), perfCol_F(2))            'per4
            .Columns(9).DefaultCellStyle.ForeColor = Color.FromArgb(minCol_F(0), minCol_F(1), minCol_F(2))   'min7
            .Columns(10).DefaultCellStyle.ForeColor = Color.FromArgb(MajCol_F(0), MajCol_F(1), MajCol_F(2))  'Maj7
            .Columns(11).DefaultCellStyle.ForeColor = Color.FromArgb(MajCol_F(0), MajCol_F(1), MajCol_F(2))  'Maj6
            .Columns(12).DefaultCellStyle.ForeColor = Color.FromArgb(minCol_F(0), minCol_F(1), minCol_F(2))  'min6

            'Set the colors -
            .Rows(0).DefaultCellStyle.BackColor = Color.FromArgb(TypeGuide(0), TypeGuide(1), TypeGuide(2))   'Gu
            .Rows(0).DefaultCellStyle.ForeColor = Color.FromArgb(typeGuide_F(0), typeGuide_F(1), typeGuide_F(2))   'Gu
            .Rows(7).DefaultCellStyle.BackColor = Color.FromArgb(TypeGuide(0), TypeGuide(1), TypeGuide(2))   'Gu
            .Rows(7).DefaultCellStyle.ForeColor = Color.FromArgb(typeGuide_F(0), typeGuide_F(1), typeGuide_F(2))   'Gu
            .Rows(8).DefaultCellStyle.BackColor = Color.FromArgb(TypeGuide(0), TypeGuide(1), TypeGuide(2))   'Gu
            .Rows(8).DefaultCellStyle.ForeColor = Color.FromArgb(typeGuide_F(0), typeGuide_F(1), typeGuide_F(2))   'Gu
            .Rows(15).DefaultCellStyle.BackColor = Color.FromArgb(TypeGuide(0), TypeGuide(1), TypeGuide(2))  'Gu
            .Rows(15).DefaultCellStyle.ForeColor = Color.FromArgb(typeGuide_F(0), typeGuide_F(1), typeGuide_F(2))  'Gu
            .Rows(16).DefaultCellStyle.BackColor = Color.FromArgb(minMajGuide(0), minMajGuide(1), minMajGuide(2))  'botGu
            .Rows(16).DefaultCellStyle.ForeColor = Color.FromArgb(minMajGuide_F(0), minMajGuide_F(1), minMajGuide_F(2))        'botGu FORE
        End With
        'End If

    End Sub

End Module
