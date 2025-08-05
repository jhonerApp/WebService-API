Imports System.ComponentModel.DataAnnotations

Public Class Adjusment

    Public Class AdjustFan
        Public Property MinFansFlow As Double
        Public Property MaxFansFlow As Double
        Public Property AdjustedMinFansFlow As Double
        Public Property AdjustedMaxFansFlow As Double
        Public Property CalculFansFlow As Double
        Public Property AdjustedFansFlow As Double
        Public Property Fans As Int32
        Public Property FanModel As String

        'New Value
        Public Property NewCapacity As Double
        Public Property NewAirFlow As Double

    End Class

    Public Class AdjustCapacity
        Public Property FanModel As String
        Public Property NewCapacity As Double
        Public Property NewAirFlow As Double

    End Class

    Public Class AdjustQuery

        <Required(ErrorMessage:="CondenserId is required.")>
        Public Property ConderserId As Integer?

        <Required(ErrorMessage:="CondenserModel is required.")>
        Public Property CondenserModel As String

        <Required(ErrorMessage:="RefType is required.")>
        Public Property RefType As String

        <Required(ErrorMessage:="UnitsType is required.")>
        Public Property UnitsType As String

        <Required(ErrorMessage:="Condensing is required.")>
        Public Property Condensing As Double?

        <Required(ErrorMessage:="PercentAdjustment is required.")>
        Public Property PercentAdjustment As Integer?

        <Required(ErrorMessage:="Compressor is required.")>
        Public Property Compressor As Double?

        <Required(ErrorMessage:="SubCooling is required.")>
        Public Property SubCooling As Double?

        <Required(ErrorMessage:="DryBulb is required.")>
        Public Property DryBulb As Double?

        <Required(ErrorMessage:="AtmPressureInMetric is required.")>
        Public Property AtmPressureInMetric As Double?

    End Class


End Class
