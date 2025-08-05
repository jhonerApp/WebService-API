Imports CtlThermokeyCondensers
Imports CtlThermokeyDataIII
Imports EnergyAnalysis.EAnalysisDetails
Imports System.Math


Public Class EAnalysis



    Dim thisTkFansEcDataAtWP As New CtlThermokeyDataIII.EcFans_EquationsForFanPropertiesAtWorkingPoint
    Dim TkCondenserCapacities As New ThermokeyCondenserCapacities
    Dim TkSecondThermodynamicEngine As New CardanoAdditionalCalculationEngine
    Dim TkCondenserSystemII1 As New CtlThermokeyDataIII.MicrochannelNewDataBase
    Dim ThkMicro25_NH3 As New CtlThermokeyDataIII.CalculationEngineNH3_TkMicro25
    Dim ThkMicro32_NH3 As New CtlThermokeyDataIII.CalculationEngineNH3_TkMicro32
    Dim TkSecondThermodynamicEngine_NH3 As New CtlThermokeyDataIII.CardanoAdditionalCalculationEngine_NH3
    Dim TkFanNoiseMachine As New FanNoiseMachine.FanNoiseMachine
    Dim TkEC_FansFlowRate As New CtlThermokeyDataIII.NEW_EcFansData
    Dim thisTkDpAir As Double = 0
    Dim VariationDeltaTemperature As Boolean = False
    Dim VariationCapacity As Boolean = False
    Private Function CalculateEnergyAnalysis(conderserId As Int32, condenserModel As String, isCalculateCapacity As Boolean, isCalculateAirFlow As Boolean, isSingleCaculation As Boolean, IntEACurrentFixCapacity As Int32, IntEANewFixCapacity As Int32, intEAStartingAir As Int32, intEAInletAirTemp As Int32, intEAFinalAir As Int32, intEAStep As Int32, intEADistance As Int32, intEACondensingTemp As Int32, distance As Int32, flowDirection As String,
          refRigerantType As String, _airflowRate As Double, _rpm As Double, _numberOfFans As Double, _power As Double, _currentFan As Double, _tubeVolume As Double, _weight As Double, _diameterInlet As String, _diameterOutlet As String, _price As Double, subCooling As Double, compressor As Double, atmPressureInMetric As Double, deltaTemperature As Double) As List(Of EAnalysisModel)

        Dim detailsList As New List(Of EAnalysisModel)

        Dim thisCalculatedAirFlowRate As Double = 0
        Dim thisDeltaTemperature As Double = 0
        Dim thisAirTemperature As Double = 0

        Try




            If isCalculateCapacity Then

                For thisRow = Int(intEAStep) + 1 To 2 Step -1

                    Dim detail As New EAnalysisModel()

                    thisAirTemperature = intEAStartingAir + (thisRow - 2) * (intEAFinalAir - intEAStartingAir) / intEAStep
                    thisDeltaTemperature = Val(intEACondensingTemp) - thisAirTemperature
                    '''Computation
                    'If deltaTemperature = 15 Then
                    '    thisCalculatedAirFlowRate = _airflowRate * CoefficientForAirFlowRate(thisDeltaTemperature / 15, refRigerantType)
                    'Else
                    '    thisCalculatedAirFlowRate = _airflowRate / CoefficientForAirFlowRate(deltaTemperature / 15, refRigerantType)
                    '    thisCalculatedAirFlowRate = thisCalculatedAirFlowRate * CoefficientForAirFlowRate(thisDeltaTemperature / 15, refRigerantType)

                    'End If


                    detail.AirTempInlet = thisAirTemperature
                    detail.Capacity = TkCoilCapacity(conderserId, thisDeltaTemperature, _airflowRate, refRigerantType, compressor, subCooling, atmPressureInMetric)
                    detail.AirFlow = _airflowRate
                    thisTkDpAir = TkCondenserCapacities.CoilStandardAirPressureDrop(Me.TkCondenserSystemII1.CoilType(conderserId - 1), Me.TkCondenserSystemII1.CoilLength(conderserId - 1), refRigerantType, (thisCalculatedAirFlowRate / 60) / Me.TkCondenserSystemII1.NumberOfCoils(conderserId - 1), atmPressureInMetric)
                    detail.DpAir = 1.45 * thisTkDpAir
                    detail.Spl = TkFanNoise(conderserId, condenserModel, flowDirection, distance)
                    detail.Rpm = _rpm
                    detail.Power = _numberOfFans * _power
                    detail.CurrentFans = _numberOfFans * _currentFan
                    detail.TubeVolume = _tubeVolume
                    detail.Weight = _weight
                    detail.ConnectDiamInlet = _diameterInlet
                    detail.ConnectDiamOutlet = _diameterOutlet
                    detail.Price = _price

                    detailsList.Add(detail)
                Next

            ElseIf isCalculateAirFlow Then


                For thisRow = Int(intEAStep) + 1 To 2 Step -1

                    Dim detail As New EAnalysisModel()
                    detail.AirTempInlet = thisAirTemperature
                    detail.Capacity = Val(IntEACurrentFixCapacity)

                    thisAirTemperature = intEAStartingAir + (thisRow - 2) * (intEAFinalAir - intEAStartingAir) / intEAStep
                    thisDeltaTemperature = Val(intEACondensingTemp) - thisAirTemperature

                    ''Computation
                    If deltaTemperature = 15 Then
                        thisCalculatedAirFlowRate = _airflowRate * CoefficientForAirFlowRate(thisDeltaTemperature / 15, refRigerantType)
                    Else
                        thisCalculatedAirFlowRate = _airflowRate / CoefficientForAirFlowRate(deltaTemperature / 15, refRigerantType)
                        thisCalculatedAirFlowRate = thisCalculatedAirFlowRate * CoefficientForAirFlowRate(thisDeltaTemperature / 15, refRigerantType)

                    End If



                    thisTkDpAir = TkCondenserCapacities.CoilStandardAirPressureDrop(Me.TkCondenserSystemII1.CoilType(conderserId - 1), Me.TkCondenserSystemII1.CoilLength(conderserId - 1), refRigerantType, (thisCalculatedAirFlowRate / 60) / Me.TkCondenserSystemII1.NumberOfCoils(conderserId - 1), atmPressureInMetric)
                    thisTkDpAir = 1.45 * thisTkDpAir
                    detail.AirFlow = thisCalculatedAirFlowRate
                    detail.DpAir = thisTkDpAir

                    'SPL
                    detail.Spl = TkFanNoise(conderserId, condenserModel, flowDirection, distance)


                    Select Case True

                        Case Microsoft.VisualBasic.Right(condenserModel, 2) = "B1"

                            detail.Rpm = _numberOfFans * Me.thisTkFansEcDataAtWP.RadialSpeed(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(conderserId - 1), thisCalculatedAirFlowRate, thisTkDpAir)

                            'Power
                            detail.Power = _numberOfFans * Me.thisTkFansEcDataAtWP.ElectricPower(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(conderserId - 1), thisCalculatedAirFlowRate, thisTkDpAir)

                            'Current
                            detail.CurrentFans = _numberOfFans * Me.thisTkFansEcDataAtWP.ElectricCurrent(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(conderserId - 1), thisCalculatedAirFlowRate, thisTkDpAir)



                        Case Microsoft.VisualBasic.Right(condenserModel, 2) = "B2"

                            detail.Rpm = _numberOfFans * Me.thisTkFansEcDataAtWP.RadialSpeed(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(conderserId - 1), thisCalculatedAirFlowRate, thisTkDpAir)

                            'Power
                            detail.Power = _numberOfFans * Me.thisTkFansEcDataAtWP.ElectricPower(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(conderserId - 1), thisCalculatedAirFlowRate, thisTkDpAir)

                            'Current
                            detail.CurrentFans = _numberOfFans * Me.thisTkFansEcDataAtWP.ElectricCurrent(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(conderserId - 1), thisCalculatedAirFlowRate, thisTkDpAir)

                        Case Else
                    End Select

                    detail.TubeVolume = _tubeVolume
                    detail.Weight = _weight
                    detail.ConnectDiamInlet = _diameterInlet
                    detail.ConnectDiamOutlet = _diameterOutlet
                    detail.Price = _price
                    detailsList.Add(detail)

                Next



            ElseIf isSingleCaculation Then

                Dim detail As New EAnalysisModel()
                detail.TubeVolume = _tubeVolume
                detail.Weight = _weight
                detail.ConnectDiamInlet = _diameterInlet
                detail.ConnectDiamOutlet = _diameterOutlet
                detail.Price = _price

                If IntEACurrentFixCapacity <> IntEANewFixCapacity Then

                    detail.AirTempInlet = Val(intEAInletAirTemp)
                    detail.Capacity = If(IntEACurrentFixCapacity <> IntEANewFixCapacity, IntEANewFixCapacity, Val(IntEACurrentFixCapacity))
                    thisDeltaTemperature = Val(intEACondensingTemp) - Val(intEAInletAirTemp)

                    ''Computation
                    If deltaTemperature = 15 Then
                        thisCalculatedAirFlowRate = _airflowRate * CoefficientForAirFlowRate(thisDeltaTemperature / 15, refRigerantType)
                    Else
                        thisCalculatedAirFlowRate = _airflowRate / CoefficientForAirFlowRate(deltaTemperature / 15, refRigerantType)
                        thisCalculatedAirFlowRate = thisCalculatedAirFlowRate * CoefficientForAirFlowRate(thisDeltaTemperature / 15, refRigerantType)

                    End If


                End If

                detail.AirFlow = thisCalculatedAirFlowRate
                thisTkDpAir = TkCondenserCapacities.CoilStandardAirPressureDrop(Me.TkCondenserSystemII1.CoilType(conderserId - 1), Me.TkCondenserSystemII1.CoilLength(conderserId - 1), refRigerantType, (thisCalculatedAirFlowRate / 60) / Me.TkCondenserSystemII1.NumberOfCoils(conderserId - 1), atmPressureInMetric)
                detail.DpAir = 1.45 * thisTkDpAir
                detail.Spl = TkFanNoise(conderserId, condenserModel, flowDirection, distance)



                Select Case True

                    Case Microsoft.VisualBasic.Right(condenserModel, 2) = "B1"

                        detail.Rpm = _numberOfFans * Me.thisTkFansEcDataAtWP.RadialSpeed(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(conderserId - 1), thisCalculatedAirFlowRate, thisTkDpAir)

                        'Power
                        detail.Power = _numberOfFans * Me.thisTkFansEcDataAtWP.ElectricPower(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(conderserId - 1), thisCalculatedAirFlowRate, thisTkDpAir)

                        'Current
                        detail.CurrentFans = _numberOfFans * Me.thisTkFansEcDataAtWP.ElectricCurrent(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(conderserId - 1), thisCalculatedAirFlowRate, thisTkDpAir)



                    Case Microsoft.VisualBasic.Right(condenserModel, 2) = "B2"

                        detail.Rpm = _numberOfFans * Me.thisTkFansEcDataAtWP.RadialSpeed(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(conderserId - 1), thisCalculatedAirFlowRate, thisTkDpAir)

                        'Power
                        detail.Power = _numberOfFans * Me.thisTkFansEcDataAtWP.ElectricPower(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(conderserId - 1), thisCalculatedAirFlowRate, thisTkDpAir)

                        'Current
                        detail.CurrentFans = _numberOfFans * Me.thisTkFansEcDataAtWP.ElectricCurrent(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(conderserId - 1), thisCalculatedAirFlowRate, thisTkDpAir)

                    Case Else
                End Select

                detailsList.Add(detail)

            End If


        Catch ex As Exception

            Return New List(Of EAnalysisModel)()

        End Try

        Return detailsList

    End Function

    Public Function TkCoilCapacity(ByVal _thisIdCondenser As Int16, ByVal _deltaTemperature As Double, ByVal _thisAirFlowRate As Double, ByVal _thisRefType As String, ByVal _thisCondenserDeSuperHeatDegrees As Double, ByVal _thisCondenserSubCoolDegrees As Double, ByVal _thisAtmosphericPressure As Double) As Double

        Dim thisC3 As Double = 0

        Dim _thisCapacity As Double = 0


        Select Case True

            Case ((_thisRefType = "R-32") Or (_thisRefType = "R-245fa") Or (_thisRefType = "R-407F") Or (_thisRefType = "R-449a") Or (_thisRefType = "R-513a") Or (_thisRefType = "R-600") Or (_thisRefType = "R-600a") Or (_thisRefType = "R-1234yf") Or (_thisRefType = "R-1234ze"))


                thisC3 = TkCondenserCapacities.ChangeRefrgerantTypeAdjustment(_thisRefType)



                If (_thisCondenserDeSuperHeatDegrees <> 25 Or _thisCondenserSubCoolDegrees <> 3) Then

                    _thisCapacity = TkCondenserCapacities.CoilStandardCapacity(Me.TkCondenserSystemII1.CoilType(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), "R-404A", (_thisAirFlowRate / 60) / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), (5 / 9) * _deltaTemperature, _thisAtmosphericPressure)


                Else

                    _thisCapacity = TkCondenserCapacities.CoilStandardCapacity(Me.TkCondenserSystemII1.CoilType(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), "R-404A", (_thisAirFlowRate / 60) / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), (5 / 9) * _deltaTemperature, _thisAtmosphericPressure)


                    _thisCapacity = _thisCapacity + TkSecondThermodynamicEngine.CapacityDeSuperheating(Me.TkCondenserSystemII1.CoilType(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), "R-404A", _thisAirFlowRate / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), 5 / 9 * _thisCondenserDeSuperHeatDegrees, _thisAtmosphericPressure)


                    _thisCapacity = _thisCapacity + TkSecondThermodynamicEngine.CapacitySubCooling(Me.TkCondenserSystemII1.CoilType(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), "R-404A", _thisAirFlowRate / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), 5 / 9 * _thisCondenserSubCoolDegrees, _thisAtmosphericPressure)
                End If



                _thisCapacity = thisC3 * _thisCapacity * Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1)


            Case (_thisRefType = "R717-(NH3)")

                If (Me.TkCondenserSystemII1.ModelSeries(_thisIdCondenser - 1) = "MC") Then


                    If (_thisCondenserDeSuperHeatDegrees <> 60 Or _thisCondenserSubCoolDegrees <> 3) Then

                        _thisCapacity = ThkMicro25_NH3.CoilCapacity_NH3_TkMicro25(Me.TkCondenserSystemII1.CoilType(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), _thisAirFlowRate / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), (5 / 9) * _deltaTemperature, _thisAtmosphericPressure)

                    Else

                        _thisCapacity = ThkMicro25_NH3.CoilCapacity_NH3_TkMicro25(Me.TkCondenserSystemII1.CoilType(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), _thisAirFlowRate / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), (5 / 9) * _deltaTemperature, _thisAtmosphericPressure)

                        _thisCapacity = _thisCapacity + TkSecondThermodynamicEngine_NH3.CapacityDeSuperheating_TkMicro25_NH3(Me.TkCondenserSystemII1.CoilType_NH3(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), _thisAirFlowRate / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), (5 / 9) * _thisCondenserDeSuperHeatDegrees, _thisAtmosphericPressure)

                        _thisCapacity = _thisCapacity + TkSecondThermodynamicEngine_NH3.CapacitySubCooling_TkMicro25_NH3(Me.TkCondenserSystemII1.CoilType_NH3(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), _thisAirFlowRate / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), (5 / 9) * _thisCondenserSubCoolDegrees, _thisAtmosphericPressure)
                    End If


                Else




                    If (_thisCondenserDeSuperHeatDegrees <> 60 Or _thisCondenserSubCoolDegrees <> 3) Then

                        _thisCapacity = ThkMicro32_NH3.CoilCapacity_NH3_TkMicro32(Me.TkCondenserSystemII1.CoilType_NH3(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), _thisAirFlowRate / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), (5 / 9) * _deltaTemperature, _thisAtmosphericPressure)

                    Else

                        _thisCapacity = ThkMicro32_NH3.CoilCapacity_NH3_TkMicro32(Me.TkCondenserSystemII1.CoilType_NH3(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), _thisAirFlowRate / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), (5 / 9) * _deltaTemperature, _thisAtmosphericPressure)

                        _thisCapacity = _thisCapacity + TkSecondThermodynamicEngine_NH3.CapacityDeSuperheating_TkMicro25_NH3(Me.TkCondenserSystemII1.CoilType_NH3(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), _thisAirFlowRate / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), (5 / 9) * _thisCondenserDeSuperHeatDegrees, _thisAtmosphericPressure)

                        _thisCapacity = _thisCapacity + TkSecondThermodynamicEngine_NH3.CapacitySubCooling_TkMicro25_NH3(Me.TkCondenserSystemII1.CoilType_NH3(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), _thisAirFlowRate / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), (5 / 9) * _thisCondenserSubCoolDegrees, _thisAtmosphericPressure)
                    End If


                End If


                _thisCapacity = _thisCapacity * Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1)



            Case Else




                If (_thisCondenserDeSuperHeatDegrees <> 25 Or _thisCondenserSubCoolDegrees <> 3) Then

                    _thisCapacity = TkCondenserCapacities.CoilStandardCapacity(Me.TkCondenserSystemII1.CoilType(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), _thisRefType, (_thisAirFlowRate / 60) / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), (5 / 9) * _deltaTemperature, _thisAtmosphericPressure)

                    _thisCapacity = _thisCapacity + TkSecondThermodynamicEngine.CapacityDeSuperheating(Me.TkCondenserSystemII1.CoilType(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), _thisRefType, _thisAirFlowRate / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), 5 / 9 * _thisCondenserDeSuperHeatDegrees, _thisAtmosphericPressure)

                    _thisCapacity = _thisCapacity + TkSecondThermodynamicEngine.CapacitySubCooling(Me.TkCondenserSystemII1.CoilType(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), _thisRefType, _thisAirFlowRate / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), 5 / 9 * _thisCondenserSubCoolDegrees, _thisAtmosphericPressure)
                Else

                    _thisCapacity = TkCondenserCapacities.CoilStandardCapacity(Me.TkCondenserSystemII1.CoilType(_thisIdCondenser - 1), Me.TkCondenserSystemII1.CoilLength(_thisIdCondenser - 1), _thisRefType, (_thisAirFlowRate / 60) / Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1), (5 / 9) * _deltaTemperature, _thisAtmosphericPressure)



                End If



                _thisCapacity = _thisCapacity * Me.TkCondenserSystemII1.NumberOfCoils(_thisIdCondenser - 1)

        End Select



        Return _thisCapacity
    End Function


    Private Function CoefficientForAirFlowRate(ByVal _RatiodeltaTemp As Double, ByVal _refr As String) As Double


        Dim AlphaAir As Double = 1

        Dim x As Double = _RatiodeltaTemp

        Select Case True

            Case _refr = "407A"
                AlphaAir = +-142.615561412993 * 1 + 666.546419357682 * Sqrt(x) + -1169.22293368639 * x + 949.45867786961 * x ^ 1.5 + -319.695686541857 * x * x + 16.5232874651517 * x ^ 3

            Case _refr = "407C"
                AlphaAir = +39.3587766534602 * 1 + -121.009006252359 * Sqrt(x) + 145.740548994363 * x + -79.5063739883611 * x ^ 1.5 + 16.4019837345159 * x * x

            Case _refr = "417A"

                AlphaAir = +39.3587766534602 * 1 + -121.009006252359 * Sqrt(x) + 145.740548994363 * x + -79.5063739883611 * x ^ 1.5 + 16.4019837345159 * x * x

            Case _refr = "422A"

                AlphaAir = 1378.11007996592 * 1 + -7372.78089412237 * Sqrt(x) + 15615.7018886801 * x + -15977.1996491215 * x ^ 1.5 + 7111.77462103134 * x * x + -829.317903281545 * x ^ 3 + 74.7158188200835 * x ^ 4

            Case _refr = "422D"

                AlphaAir = +5315.79782625918 * 1 + -33881.6424235814 * Sqrt(x) + 87555.1164283619 * x + -112621.793500282 * x ^ 1.5 + 65425.3477533468 * x * x + -15276.8416240691 * x ^ 3 + 4195.09086818093 * x ^ 4 + -777.191643583487 * x ^ 5 + 67.1068570043288 * x ^ 6

            Case _refr = "427A"

                AlphaAir = +-262.08658201086 * 1 + 1371.01117418658 * Sqrt(x) + -2780.32983299658 * x + 2702.52383607134 * x ^ 1.5 + -1139.82761478123 * x * x + 119.448591346983 * x ^ 3 + -9.74324799258113 * x ^ 4

            Case _refr = "502"

                AlphaAir = +447.627991035725 * 1 + -2890.22480784006 * Sqrt(_RatiodeltaTemp) + 7718.81180755342 * _RatiodeltaTemp + -10341.1812916353 * _RatiodeltaTemp ^ 1.5 + 6268.85321424461 * _RatiodeltaTemp * _RatiodeltaTemp + -1584.16298215804 * _RatiodeltaTemp ^ 3 + 462.529238338659 * _RatiodeltaTemp ^ 4 + -89.0374573138122 * _RatiodeltaTemp ^ 5 + 7.78839550979791 * _RatiodeltaTemp ^ 6


            Case Else

                AlphaAir = +447.627991035725 * 1 + -2890.22480784006 * Sqrt(_RatiodeltaTemp) + 7718.81180755342 * _RatiodeltaTemp + -10341.1812916353 * _RatiodeltaTemp ^ 1.5 + 6268.85321424461 * _RatiodeltaTemp * _RatiodeltaTemp + -1584.16298215804 * _RatiodeltaTemp ^ 3 + 462.529238338659 * _RatiodeltaTemp ^ 4 + -89.0374573138122 * _RatiodeltaTemp ^ 5 + 7.78839550979791 * _RatiodeltaTemp ^ 6


        End Select




        Return AlphaAir
    End Function


    Public Function TkFanNoise(ByVal _thisIdCondenser As Int16, condenserModel As String, ByVal _AirDirection As String, ByVal _distance As Int32) As Double

        Dim _thisTkFanNoise As Double = 0
        Dim thisTkCondensatoreScelto = Microsoft.VisualBasic.Right(condenserModel, 13)


        Select Case _AirDirection

            Case "Vertical"


                TkFanNoiseMachine.MachineHeight = Me.TkCondenserSystemII1.VerticalMachineHeight(_thisIdCondenser - 1) / 1000
                TkFanNoiseMachine.DistanceFromMachine = _distance
                TkFanNoiseMachine.MachineLength = Me.TkCondenserSystemII1.VerticalMachineLength(_thisIdCondenser - 1) / 1000
                TkFanNoiseMachine.MachineWidth = Me.TkCondenserSystemII1.VerticalMachineWidth(_thisIdCondenser - 1) / 1000

            Case "Horizontal"

                TkFanNoiseMachine.MachineHeight = Me.TkCondenserSystemII1.HorizontalMachineHeight(_thisIdCondenser - 1) / 1000
                TkFanNoiseMachine.DistanceFromMachine = _distance
                TkFanNoiseMachine.MachineLength = Me.TkCondenserSystemII1.HorizontalMachineLength(_thisIdCondenser - 1) / 1000
                TkFanNoiseMachine.MachineWidth = Me.TkCondenserSystemII1.HorizontalMachineWidth(_thisIdCondenser - 1) / 1000
            Case Else
        End Select


        Select Case True

            Case Else

        End Select



        Select Case True

            '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
            'EBM - PAPST - 3 Phases
            '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€

            'EBM-Papst - Curve 1 - C. Gnesutta, November 18th, 2020 - OK
            Case (thisTkCondensatoreScelto = "(EC)-[1]-" & "V" & "-B1")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve1_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve1_DpAir_EBMPapst(_thisIdCondenser))


                'EBM-Papst - Curve 2 - C. Gnesutta, November 18th, 2020 - OK
            Case (thisTkCondensatoreScelto = "(EC)-[2]-" & "V" & "-B1")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve2_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve2_DpAir_EBMPapst(_thisIdCondenser))


                'EBM-Papst - Curve 3 - C. Gnesutta, November 18th, 2020 - OK
            Case (thisTkCondensatoreScelto = "(EC)-[3]-" & "V" & "-B1")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve3_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve3_DpAir_EBMPapst(_thisIdCondenser))


                'EBM-Papst - Curve 4 - C. Gnesutta, November 18th, 2020 - OK
            Case (thisTkCondensatoreScelto = "(EC)-[4]-" & "V" & "-B1")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve4_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve4_DpAir_EBMPapst(_thisIdCondenser))

                'EBM-Papst - Curve 5 - C. Gnesutta, November 18th, 2020 - OK
            Case (thisTkCondensatoreScelto = "(EC)-[5]-" & "V" & "-B1")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve5_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve5_DpAir_EBMPapst(_thisIdCondenser))

                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020 - OK
            Case (thisTkCondensatoreScelto = "(EC)-[6]-" & "V" & "-B1")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve6_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve6_DpAir_EBMPapst(_thisIdCondenser))




                'EBM-Papst - Curve 1 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[1]-" & "H" & "-B1")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve1_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve1_DpAir_EBMPapst(_thisIdCondenser))


                'EBM-Papst - Curve 2 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[2]-" & "H" & "-B1")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve2_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve2_DpAir_EBMPapst(_thisIdCondenser))



                'EBM-Papst - Curve 3 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[3]-" & "H" & "-B1")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve3_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve3_DpAir_EBMPapst(_thisIdCondenser))


                'EBM-Papst - Curve 4 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[4]-" & "H" & "-B1")
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve4_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve4_DpAir_EBMPapst(_thisIdCondenser))

                'EBM-Papst - Curve 5 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[5]-" & "H" & "-B1")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve5_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve5_DpAir_EBMPapst(_thisIdCondenser))

                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[6]-" & "H" & "-B1")
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve6_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve6_DpAir_EBMPapst(_thisIdCondenser))


                '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
                'EBM - PAPST - MonoFase
                '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€



            Case thisTkCondensatoreScelto = "(EC-1Ph)-[1]-" & "V" & "-B1"

                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve1_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve1_DpAir_EBMPapst(_thisIdCondenser))


            Case thisTkCondensatoreScelto = "(EC-1Ph)-[2]-" & "V" & "-B1"

                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve2_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve2_DpAir_EBMPapst(_thisIdCondenser))


            Case thisTkCondensatoreScelto = "(EC-1Ph)-[3]-" & "V" & "-B1"


                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve3_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve3_DpAir_EBMPapst(_thisIdCondenser))



            Case thisTkCondensatoreScelto = "(EC-1Ph)-[4]-" & "V" & "-B1"

                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve4_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve4_DpAir_EBMPapst(_thisIdCondenser))


            Case thisTkCondensatoreScelto = "(EC-1Ph)-[5]-" & "V" & "-B1"

                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve5_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve5_DpAir_EBMPapst(_thisIdCondenser))



            Case thisTkCondensatoreScelto = "(EC-1Ph)-[6]-" & "V" & "-B1"

                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve6_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve6_DpAir_EBMPapst(_thisIdCondenser))





            Case thisTkCondensatoreScelto = "(EC-1Ph)-[1]-" & "H" & "-B1"

                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve1_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve1_DpAir_EBMPapst(_thisIdCondenser))


            Case thisTkCondensatoreScelto = "(EC-1Ph)-[2]-" & "H" & "-B1"

                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve2_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve2_DpAir_EBMPapst(_thisIdCondenser))


            Case thisTkCondensatoreScelto = "(EC-1Ph)-[3]-" & "H" & "-B1"

                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve3_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve3_DpAir_EBMPapst(_thisIdCondenser))


            Case thisTkCondensatoreScelto = "(EC-1Ph)-[4]-" & "H" & "-B1"

                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve4_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve4_DpAir_EBMPapst(_thisIdCondenser))


            Case thisTkCondensatoreScelto = "(EC-1Ph)-[5]-" & "H" & "-B1"

                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve5_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve5_DpAir_EBMPapst(_thisIdCondenser))


            Case thisTkCondensatoreScelto = "(EC-1Ph)-[6]-" & "H" & "-B1"

                'EBM-Papst - Curve 6 - C. Gnesutta, November 18th, 2020 - OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesEbmPapst(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve6_FlowRate_EBMPapst(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve6_DpAir_EBMPapst(_thisIdCondenser))


                '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
                'ZIEHL - ABEGG - 3 Phases
                '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€

                'Ziehl Abegg - Curve 1 - C. Gnesutta, November 18th, 2020 - OK
            Case (thisTkCondensatoreScelto = "(EC)-[1]-" & "V" & "-B2")



                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve1_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve1_DpAir_Ziehl(_thisIdCondenser))

                'Ziehl Abegg  - Curve 2 - C. Gnesutta, November 18th, 2020 - OK
            Case (thisTkCondensatoreScelto = "(EC)-[2]-" & "V" & "-B2")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve2_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve2_DpAir_Ziehl(_thisIdCondenser))

                'Ziehl Abegg  - Curve 3 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[3]-" & "V" & "-B2")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve3_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve3_DpAir_Ziehl(_thisIdCondenser))

                'Ziehl Abegg  - Curve 4 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[4]-" & "V" & "-B2")
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve4_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve4_DpAir_Ziehl(_thisIdCondenser))

                'Ziehl Abegg  - Curve 5 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[5]-" & "V" & "-B2")
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve5_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve5_DpAir_Ziehl(_thisIdCondenser))

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[6]-" & "V" & "-B2")
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve6_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve6_DpAir_Ziehl(_thisIdCondenser))




                'Ziehl Abegg - Curve 1 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[1]-" & "H" & "-B2")
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve1_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve1_DpAir_Ziehl(_thisIdCondenser))

                'Ziehl Abegg  - Curve 2 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[2]-" & "H" & "-B2")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve2_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve2_DpAir_Ziehl(_thisIdCondenser))

                'Ziehl Abegg  - Curve 3 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[3]-" & "H" & "-B2")

                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve3_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve3_DpAir_Ziehl(_thisIdCondenser))

                'Ziehl Abegg  - Curve 4 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[4]-" & "H" & "-B2")
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve4_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve4_DpAir_Ziehl(_thisIdCondenser))

                'Ziehl Abegg  - Curve 5 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[5]-" & "H" & "-B2")
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve5_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve5_DpAir_Ziehl(_thisIdCondenser))

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
            Case (thisTkCondensatoreScelto = "(EC)-[6]-" & "H" & "-B2")
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve6_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve6_DpAir_Ziehl(_thisIdCondenser))




                '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
                'ZIEHL - ABEGG - MonoFase
                '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€



            Case thisTkCondensatoreScelto = "(EC-1Ph)-[1]-" & "V" & "-B2"

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve1_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve1_DpAir_Ziehl(_thisIdCondenser))

            Case thisTkCondensatoreScelto = "(EC-1Ph)-[2]-" & "V" & "-B2"

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve2_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve2_DpAir_Ziehl(_thisIdCondenser))



            Case thisTkCondensatoreScelto = "(EC-1Ph)-[3]-" & "V" & "-B2"

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve3_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve3_DpAir_Ziehl(_thisIdCondenser))


            Case thisTkCondensatoreScelto = "(EC-1Ph)-[4]-" & "V" & "-B2"

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve4_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve4_DpAir_Ziehl(_thisIdCondenser))

            Case thisTkCondensatoreScelto = "(EC-1Ph)-[5]-" & "V" & "-B2"

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve5_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve5_DpAir_Ziehl(_thisIdCondenser))

            Case thisTkCondensatoreScelto = "(EC-1Ph)-[6]-" & "V" & "-B2"

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve6_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve6_DpAir_Ziehl(_thisIdCondenser))




            Case thisTkCondensatoreScelto = "(EC-1Ph)-[1]-" & "H" & "-B2"

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve1_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve1_DpAir_Ziehl(_thisIdCondenser))

            Case thisTkCondensatoreScelto = "(EC-1Ph)-[2]-" & "H" & "-B2"

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve2_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve2_DpAir_Ziehl(_thisIdCondenser))


            Case thisTkCondensatoreScelto = "(EC-1Ph)-[3]-" & "H" & "-B2"

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve3_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve3_DpAir_Ziehl(_thisIdCondenser))


            Case thisTkCondensatoreScelto = "(EC-1Ph)-[4]-" & "H" & "-B2"

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve4_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve4_DpAir_Ziehl(_thisIdCondenser))

            Case thisTkCondensatoreScelto = "(EC-1Ph)-[5]-" & "H" & "-B2"

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve5_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve5_DpAir_Ziehl(_thisIdCondenser))


            Case thisTkCondensatoreScelto = "(EC-1Ph)-[6]-" & "H" & "-B2"

                'Ziehl Abegg  - Curve 6 - C. Gnesutta, November 18th, 2020- OK
                TkFanNoiseMachine.TotalLWA = Me.thisTkFansEcDataAtWP.RadiatedNoise(Me.TkEC_FansFlowRate.EC_New_FanSeriesZiehl(_thisIdCondenser), Me.TkEC_FansFlowRate.EC_Curve6_FlowRate_Ziehl(_thisIdCondenser) / (Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser) * Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)), Me.TkEC_FansFlowRate.EC_Curve6_DpAir_Ziehl(_thisIdCondenser))


            Case Else

        End Select


        TkFanNoiseMachine.FanRowsNumber = Me.TkCondenserSystemII1.NumberOfFanRows(_thisIdCondenser)
        TkFanNoiseMachine.FanNumberPerEachRow = Me.TkCondenserSystemII1.NumberOfFansPerRow(_thisIdCondenser)

        _thisTkFanNoise = TkFanNoiseMachine.MachineFanNoise


        Return _thisTkFanNoise

    End Function

    'Query As EAnalysisQuery
    Public Function GetCalculateEnergyAnalysis(Query As EAnalysisQuery) As List(Of EAnalysisModel)

        Try


            'Dim ConderserId = 128
            'Dim CondenserModel = "TMKQ1163HTT(EC)-[1]-V-B2"
            'Dim IsCalculateCapacity = False
            'Dim IsCalculateAirFlow = False
            'Dim IsSingleCaculation = True
            'Dim IntEACurrentFixCapacity = 54.77
            'Dim IntEANewFixCapacity = 53.77
            'Dim IntEAStartingAir = 0
            'Dim IntEAInletAirTemp = 25
            'Dim IntEAFinalAir = 12
            'Dim IntEAStep = 12
            'Dim IntEADistance = 12
            'Dim IntEACondensingTemp = 40
            'Dim Distance = 10
            'Dim FlowDirection = "Vertical"
            'Dim RefRigerantType = "R-404A"
            'Dim AirflowRate = "13695"
            'Dim Rpm = 692
            'Dim NoOfFans = 1
            'Dim Power = 1045
            'Dim CurrentFan = 1.65
            'Dim TubeVolume = 5.47
            'Dim Weight = 133
            'Dim DiameterInlet = "1 x 35"
            'Dim DiameterOutlet = "1 x 35"
            'Dim Price = "4575"
            'Dim SubCooling = 3
            'Dim Compressor = 25
            'Dim AtmPressureInMetric = 101.325
            'Dim Condensing = 40
            'Dim DryBulb = 25
            'Dim DeltaTemperature = Condensing - DryBulb

            Dim CondenserId = Query.CondenserId
            Dim CondenserModel = Query.CondenserModel
            Dim IsCalculateCapacity = Query.IsCalculateCapacity
            Dim IsCalculateAirFlow = Query.IsCalculateAirFlow
            Dim IsSingleCaculation = Query.IsSingleCaculation
            Dim IntEACurrentFixCapacity = Query.IntEACurrentFixCapacity
            Dim IntEANewFixCapacity = Query.IntEANewFixCapacity
            Dim IntEAStartingAir = Query.IntEAStartingAir
            Dim IntEAInletAirTemp = Query.IntEAInletAirTemp
            Dim IntEAFinalAir = Query.IntEAFinalAir
            Dim IntEAStep = Query.IntEAStep
            Dim IntEADistance = Query.IntEADistance
            Dim IntEACondensingTemp = Query.IntEACondensingTemp
            Dim Distance = Query.Distance
            Dim FlowDirection = Query.FlowDirection
            Dim RefRigerantType = Query.refRigerantType
            Dim AirflowRate = Query.AirflowRate
            Dim Rpm = Query.Rpm
            Dim NoOfFans = Query.NoOfFans
            Dim Power = Query.Power
            Dim CurrentFan = Query.CurrentFan
            Dim TubeVolume = Query.TubeVolume
            Dim Weight = Query.Weight
            Dim DiameterInlet = Query.DiameterInlet
            Dim DiameterOutlet = Query.DiameterOutlet
            Dim Price = Query.Price
            Dim SubCooling = Query.SubCooling
            Dim Compressor = Query.Compressor
            Dim AtmPressureInMetric = Query.AtmPressureInMetric
            Dim Condensing = Query.Condensing
            Dim DryBulb = Query.DryBulb
            Dim DeltaTemperature = Condensing - DryBulb


            Dim resullt = CalculateEnergyAnalysis(CondenserId, CondenserModel, IsCalculateCapacity, IsCalculateAirFlow, IsSingleCaculation, IntEACurrentFixCapacity, IntEANewFixCapacity,
             IntEAStartingAir, IntEAInletAirTemp, IntEAFinalAir, IntEAStep, IntEADistance, IntEACondensingTemp, Distance, FlowDirection, RefRigerantType, AirflowRate,
             Rpm, NoOfFans, Power, CurrentFan, TubeVolume, Weight, DiameterInlet, DiameterOutlet, Price, SubCooling, Compressor, AtmPressureInMetric, DeltaTemperature)

            Return resullt

        Catch ex As Exception

            Return New List(Of EAnalysisModel)()

        End Try

    End Function


End Class
