Imports System.ComponentModel.DataAnnotations
Public Class EAnalysisDetails

    Public Class EAnalysisModel

        Public Property AirTempInlet As Double
        Public Property Capacity As Double
        Public Property AirFlow As Double
        Public Property DpAir As Double
        Public Property Spl As Double
        Public Property Rpm As Double
        Public Property Power As Double
        Public Property CurrentFans As Double
        Public Property TubeVolume As Double
        Public Property Weight As Double
        Public Property ConnectDiamInlet As String
        Public Property ConnectDiamOutlet As String
        Public Property Price As Double

    End Class

    Public Class EAnalysisQuery

        <Required(ErrorMessage:="CondenserId is required.")>
        Public Property CondenserId As Integer?

        <Required(ErrorMessage:="CondenserModel is required.")>
        Public Property CondenserModel As String

        <Required(ErrorMessage:="IsCalculateCapacity is required.")>
        Public Property IsCalculateCapacity As Boolean?

        <Required(ErrorMessage:="IsCalculateAirFlow is required.")>
        Public Property IsCalculateAirFlow As Boolean?

        <Required(ErrorMessage:="IsSingleCaculation is required.")>
        Public Property IsSingleCaculation As Boolean?

        <Required(ErrorMessage:="IntEACurrentFixCapacity is required.")>
        Public Property IntEACurrentFixCapacity As Double?

        <Required(ErrorMessage:="IntEANewFixCapacity is required.")>
        Public Property IntEANewFixCapacity As Double?

        <Required(ErrorMessage:="IntEAStartingAir is required.")>
        Public Property IntEAStartingAir As Integer?

        <Required(ErrorMessage:="IntEAInletAirTemp is required.")>
        Public Property IntEAInletAirTemp As Integer?

        <Required(ErrorMessage:="IntEAFinalAir is required.")>
        Public Property IntEAFinalAir As Integer?

        <Required(ErrorMessage:="IntEAStep is required.")>
        Public Property IntEAStep As Integer?

        <Required(ErrorMessage:="IntEADistance is required.")>
        Public Property IntEADistance As Integer?

        <Required(ErrorMessage:="IntEACondensingTemp is required.")>
        Public Property IntEACondensingTemp As Integer?

        <Required(ErrorMessage:="Distance is required.")>
        Public Property Distance As Integer?

        <Required(ErrorMessage:="FlowDirection is required.")>
        Public Property FlowDirection As String

        <Required(ErrorMessage:="refRigerantType is required.")>
        Public Property refRigerantType As String

        <Required(ErrorMessage:="AirflowRate is required.")>
        Public Property AirflowRate As Double?

        <Required(ErrorMessage:="Rpm is required.")>
        Public Property Rpm As Double?

        <Required(ErrorMessage:="NoOfFans is required.")>
        Public Property NoOfFans As Double?

        <Required(ErrorMessage:="Power is required.")>
        Public Property Power As Double?

        <Required(ErrorMessage:="CurrentFan is required.")>
        Public Property CurrentFan As Double?

        <Required(ErrorMessage:="TubeVolume is required.")>
        Public Property TubeVolume As Double?

        <Required(ErrorMessage:="Weight is required.")>
        Public Property Weight As Double?

        <Required(ErrorMessage:="DiameterInlet is required.")>
        Public Property DiameterInlet As String

        <Required(ErrorMessage:="DiameterOutlet is required.")>
        Public Property DiameterOutlet As String

        <Required(ErrorMessage:="Price is required.")>
        Public Property Price As Double?

        <Required(ErrorMessage:="SubCooling is required.")>
        Public Property SubCooling As Double?

        <Required(ErrorMessage:="Compressor is required.")>
        Public Property Compressor As Double?

        <Required(ErrorMessage:="AtmPressureInMetric is required.")>
        Public Property AtmPressureInMetric As Double?

        <Required(ErrorMessage:="Condensing is required.")>
        Public Property Condensing As Double?

        <Required(ErrorMessage:="DryBulb is required.")>
        Public Property DryBulb As Double?


    End Class

End Class
