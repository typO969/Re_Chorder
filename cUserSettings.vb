Imports System.Configuration

Public Class cUserSettings

    Public CustomSettings As New MyUserSettings
    Public Class MyUserSettings : Inherits ApplicationSettingsBase

        <UserScopedSetting()>
        <DefaultSettingValue("1")>
        Public Property cfgTall() As Integer
            Get
                Return CType(Me(NameOf(cfgTall)), Integer)
            End Get
            Set
                Me(NameOf(cfgTall)) = Value
            End Set
        End Property

        <UserScopedSetting()>
        <DefaultSettingValue("0")>
        Public Property cfgFund() As Integer
            Get
                Return CType(Me(NameOf(cfgFund)), Integer)
            End Get
            Set
                Me(NameOf(cfgFund)) = Value
            End Set
        End Property

        <UserScopedSetting()>
        <DefaultSettingValue("0")>
        Public Property cfgFG() As Integer
            Get
                Return CType(Me(NameOf(cfgFG)), Integer)
            End Get
            Set
                Me(NameOf(cfgFG)) = Value
            End Set
        End Property

        <UserScopedSetting()>
        <DefaultSettingValue("0")>
        Public Property cfgRels() As Integer
            Get
                Return CType(Me(NameOf(cfgRels)), Integer)
            End Get
            Set
                Me(NameOf(cfgRels)) = Value
            End Set
        End Property

        <UserScopedSetting()>
        <DefaultSettingValue("0")>
        Public Property cfgSubs() As Integer
            Get
                Return CType(Me(NameOf(cfgSubs)), Integer)
            End Get
            Set
                Me(NameOf(cfgSubs)) = Value
            End Set
        End Property

        <UserScopedSetting()>
        <DefaultSettingValue("0")>
        Public Property cfgAOT() As Integer
            Get
                Return CType(Me(NameOf(cfgAOT)), Integer)
            End Get
            Set
                Me(NameOf(cfgAOT)) = Value
            End Set
        End Property

        <UserScopedSetting()>
        <DefaultSettingValue("0")>
        Public Property cfgChange() As Integer
            Get
                Return CType(Me(NameOf(cfgChange)), Integer)
            End Get
            Set
                Me(NameOf(cfgChange)) = Value
            End Set
        End Property

        <UserScopedSetting()>
        <DefaultSettingValue("0")>
        Public Property cfgWheel() As Integer
            Get
                Return CType(Me(NameOf(cfgWheel)), Integer)
            End Get
            Set
                Me(NameOf(cfgWheel)) = Value
            End Set
        End Property

        <UserScopedSetting()>
        <DefaultSettingValue("0")>
        Public Property cfgNegHarms() As Integer
            Get
                Return CType(Me(NameOf(cfgNegHarms)), Integer)
            End Get
            Set
                Me(NameOf(cfgNegHarms)) = Value
            End Set
        End Property

    End Class
End Class
