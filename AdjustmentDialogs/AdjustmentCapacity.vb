Imports AdjustmentDialogs.Adjusment
Imports CtlThermokeyCondensers
Imports CtlThermokeyDataIII
Imports InstinctCodeII.Units


Public Class AdjustmentCapacity

    Dim thisC3 As Double = 0

    Dim EC_FansFlowRate As New CtlThermokeyDataIII.NEW_EcFansData
    Dim convertValue As New ConvertValue
    Dim MicrochannelCondenserSystemII1 As New CtlThermokeyDataIII.MicrochannelNewDataBase
    Dim CondenserHelper As New CtlThermokeyCondensers.CtlThermokeyCondensersWorkbookIICustomer

    Dim DefaultSubcooling As Double = CondenserDefaultTempCalc.DefaultSubcooling
    Dim DefaultDesuperheat As Double = CondenserDefaultTempCalc.DefaultDesuperheat
    Dim DefaultSubcooling_NH3 As Double = CondenserDefaultTempCalc.DefaultSubcooling_NH3
    Dim DefaultDesuperheat_NH3 As Double = CondenserDefaultTempCalc.DefaultDesuperheat_NH3
    Dim CardanoSecondThermodynamicEngine As New CardanoAdditionalCalculationEngine
    Dim TkMicro32_NH3 As New CtlThermokeyDataIII.CalculationEngineNH3_TkMicro32
    Dim TkMicro25_NH3 As New CtlThermokeyDataIII.CalculationEngineNH3_TkMicro25
    Dim SecondThermodynamicEngine_NH3 As New CtlThermokeyDataIII.CardanoAdditionalCalculationEngine_NH3

    Private Function ComputeCapacityAdjustment(conderserId As Int32, condenserModel As String, refRigerantType As String, unitsType As String, condensing As Double, PercentAdjustment As Int32, compressor As Double, subCooling As Double, dryBulb As Double, atmPressureInMetric As Double) As List(Of AdjustCapacity)

        Dim detailsList As New List(Of AdjustCapacity)
        Dim detail As New AdjustCapacity()

        Try


            Dim Id As Int16 = conderserId
            Dim sigma As String = refRigerantType
            Dim thisCorrectedCapacities As Double = 0
            Dim _metricCondTemper As Double = Me.convertValue.DegCfromDegF(condensing)

            Dim ThermokeyCondenserCapacities As New ThermokeyCondenserCapacities
            Dim CondenserNameForFanFlowAdjustment As String = condenserModel

            Dim airFlowEnglish As Double = 0
            Dim airFlowMetric As Double = 0

            If (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 3) = "-B1" Or Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 3) = "-B2") Then

                Select Case True

                        'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[1]-V-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve1_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve1_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[2]-V-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve2_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve2_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[3]-V-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve3_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve3_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[4]-V-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve4_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve4_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[5]-V-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve5_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve5_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[6]-V-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve6_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve6_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[1]-H-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve1_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve1_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[2]-H-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve2_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve2_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[3]-H-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve3_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve3_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[4]-H-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve4_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve4_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[5]-H-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve5_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve5_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[6]-H-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve6_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve6_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[1]-V-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve1_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve1_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[2]-V-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve2_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve2_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021..
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[3]-V-B2")


                        'C. Gnesutta on March 10th, 2021.1.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve3_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve3_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[4]-V-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve4_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve4_FlowRate_Ziehl(Id)

                            ' Modified again by C. Gnesutta on March 4th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[5]-V-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve5_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve5_FlowRate_Ziehl(Id)



                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[6]-V-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve6_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve6_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[1]-H-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve1_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve1_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[2]-H-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve2_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve2_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[3]-H-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve3_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve3_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021..
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[4]-H-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve4_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve4_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[5]-H-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve5_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve5_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 13) = "(EC)-[6]-H-B2")

                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve6_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve6_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[1]-V-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve1_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve1_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[2]-V-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve2_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve2_FlowRate_EBMPapst(Id)



                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[3]-V-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve3_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve3_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[4]-V-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve4_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve4_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[5]-V-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve5_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve5_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[6]-V-B1")

                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve6_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve6_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[1]-H-B1")

                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve1_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve1_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[2]-H-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve2_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve2_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[3]-H-B1")

                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve3_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve3_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[4]-H-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve4_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve4_FlowRate_EBMPapst(Id)

                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[5]-H-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve5_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve5_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[6]-H-B1")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve6_FlowRate_EBMPapst(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve6_FlowRate_EBMPapst(Id)


                            'C. Gnesutta on March 10th, 2021..
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[1]-V-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve1_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve1_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[2]-V-B2")

                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve2_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve2_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[3]-V-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve3_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve3_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[4]-V-B2")


                        'C. Gnesutta on March 10th, 2021..
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve4_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve4_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[5]-V-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve5_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve5_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021..
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[6]-V-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve6_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve6_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[1]-H-B2")

                        'C. Gnesutta on March 10th, 2021..
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve1_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve1_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[2]-H-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve2_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve2_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[3]-H-B2")


                        'C. Gnesutta on March 10th, 2021..
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve3_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve3_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[4]-H-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve4_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve4_FlowRate_Ziehl(Id)

                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[5]-H-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve5_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve5_FlowRate_Ziehl(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 17) = "(EC-1Ph)-[6]-H-B2")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.EC_FansFlowRate.EC_Curve6_FlowRate_Ziehl(Id)
                        airFlowMetric = Me.EC_FansFlowRate.EC_Curve6_FlowRate_Ziehl(Id)



                    Case Else
                End Select


            Else


                Select Case True

                        'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 2) = "DV")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.MicrochannelCondenserSystemII1.DeltaFansFlow(Id)
                        airFlowMetric = Me.MicrochannelCondenserSystemII1.DeltaFansFlow(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 2) = "DH")

                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.MicrochannelCondenserSystemII1.DeltaFansFlow(Id)
                        airFlowMetric = Me.MicrochannelCondenserSystemII1.DeltaFansFlow(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 2) = "YV")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.MicrochannelCondenserSystemII1.StarFansFlow(Id)
                        airFlowMetric = Me.MicrochannelCondenserSystemII1.StarFansFlow(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 2) = "YH")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.MicrochannelCondenserSystemII1.StarFansFlow(Id)
                        airFlowMetric = Me.MicrochannelCondenserSystemII1.StarFansFlow(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 2) = "MV")

                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.MicrochannelCondenserSystemII1.DeltaFansFlow(Id)
                        airFlowMetric = Me.MicrochannelCondenserSystemII1.DeltaFansFlow(Id)


                            'C. Gnesutta on March 10th, 2021.
                    Case (Microsoft.VisualBasic.Right(CondenserNameForFanFlowAdjustment, 2) = "MH")


                        'C. Gnesutta on March 10th, 2021.
                        airFlowEnglish = (ConvertValue.CubicFeetFromCubicMeter / 60) * Me.MicrochannelCondenserSystemII1.DeltaFansFlow(Id)
                        airFlowMetric = Me.MicrochannelCondenserSystemII1.DeltaFansFlow(Id)


                    Case Else
                End Select


            End If

            'If(unitsType = "I-P (English)", Math.Round(airFlowEnglish, 0), Math.Round(airFlowMetric, 0))
            Dim NewAirFlow = airFlowMetric
            detail.FanModel = Me.MicrochannelCondenserSystemII1.FanModel(Id)

            Dim ThermalCapacityCorrections As Single = MicrochannelCondenserSystemII1.CorrectionsDelta(Id)

            Select Case True

                    'Caso nuovi refrigeranti -  C. Gnesutta on March 10th, 2021.
                Case ((sigma = "R-32") Or (sigma = "R-245fa") Or (sigma = "R-407F") Or (sigma = "R-449a") Or (sigma = "R-513a") Or (sigma = "R-600") Or
                      (sigma = "R-600a") Or (sigma = "R-1234yf") Or (sigma = "R-1234ze"))


                    'Me.TubeWidthCalculation(Id + 1)


                    '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
                    'Refrigerant  correction factors (C3) according to RS 7/C/008 - 2018, Published on June 2018
                    'C. Gnesutta, 10 Marzo 2021.

                    thisC3 = ThermokeyCondenserCapacities.ChangeRefrgerantTypeAdjustment(sigma)
                    '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€


                    '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
                    '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
                    '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€


                    'OK - Controllato da C. Gnesutta il 30 Marzo 2021.
                    If (CondenserHelper.CondenserDeSuperHeatDegrees(unitsType, compressor) <> DefaultDesuperheat Or CondenserHelper.CondenserSubCoolDegrees(unitsType, subCooling) <> DefaultSubcooling) Then


                        'C. Gnesutta on March 10th, 2021.
                        'OK - Controllato da C. Gnesutta il 30 Marzo 2021.
                        thisCorrectedCapacities = ThermokeyCondenserCapacities.CoilStandardCapacity(Me.MicrochannelCondenserSystemII1.CoilType(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), "R-404A", (NewAirFlow / 60) / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), (5 / 9) * (CondenserHelper.CondensingTemperature(unitsType, condensing) - dryBulb), atmPressureInMetric)


                        'C. Gnesutta on March 10th, 2021.
                        'OK - Controllato da C. Gnesutta il 30 Marzo 2021.
                        thisCorrectedCapacities = thisCorrectedCapacities + CardanoSecondThermodynamicEngine.CapacityDeSuperheating(Me.MicrochannelCondenserSystemII1.CoilType(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), "R-404A", NewAirFlow / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), 5 / 9 * CondenserHelper.CondenserDeSuperHeatDegrees(unitsType, compressor), atmPressureInMetric)

                        'C. Gnesutta on March 10th, 2021.
                        'OK - Controllato da C. Gnesutta il 30 Marzo 2021.
                        thisCorrectedCapacities = thisCorrectedCapacities + CardanoSecondThermodynamicEngine.CapacitySubCooling(Me.MicrochannelCondenserSystemII1.CoilType(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), "R-404A", NewAirFlow / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), 5 / 9 * CondenserHelper.CondenserSubCoolDegrees(unitsType, subCooling), atmPressureInMetric)



                        '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
                        'C. Gnesutta on March 10th, 2021.
                        thisCorrectedCapacities = ThermalCapacityCorrections * thisCorrectedCapacities * Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id)
                        '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€


                    Else

                        'C. Gnesutta on March 10th, 2021.
                        'OK - Controllato da C. Gnesutta il 30 Marzo 2021.
                        thisCorrectedCapacities = ThermokeyCondenserCapacities.CoilStandardCapacity(Me.MicrochannelCondenserSystemII1.CoilType(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), "R-404A", (NewAirFlow / 60) / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), (5 / 9) * (CondenserHelper.CondensingTemperature(unitsType, condensing) - dryBulb), atmPressureInMetric)


                        '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€

                        'C. Gnesutta on March 10th, 2021.
                        thisCorrectedCapacities = ThermalCapacityCorrections * thisCorrectedCapacities * Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id)
                        '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€


                    End If


                    '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
                    'C. Gnesutta on March 10th, 2021.
                    thisCorrectedCapacities = thisC3 * thisCorrectedCapacities
                        '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€


                        '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
                        '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€

                Case (sigma = "R717-(NH3)")

                    If (Me.MicrochannelCondenserSystemII1.ModelSeries(Id) = "MC") Then

                        'C. Gnesutta on March 10th, 2021.
                        thisCorrectedCapacities = TkMicro25_NH3.CoilCapacity_NH3_TkMicro25(Me.MicrochannelCondenserSystemII1.CoilType_NH3(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), NewAirFlow / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), (5 / 9) * (CondenserHelper.CondensingTemperature(unitsType, condensing) - dryBulb), atmPressureInMetric)


                        If (CondenserHelper.CondenserDeSuperHeatDegrees(unitsType, compressor) <> DefaultDesuperheat_NH3 Or CondenserHelper.CondenserSubCoolDegrees(unitsType, subCooling) <> DefaultSubcooling_NH3) Then

                            'C. Gnesutta on March 10th, 2021.
                            thisCorrectedCapacities = thisCorrectedCapacities + SecondThermodynamicEngine_NH3.CapacityDeSuperheating_TkMicro25_NH3(Me.MicrochannelCondenserSystemII1.CoilType_NH3(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), NewAirFlow / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), (5 / 9) * CondenserHelper.CondenserDeSuperHeatDegrees(unitsType, compressor), atmPressureInMetric)

                            'C. Gnesutta on March 10th, 2021.
                            thisCorrectedCapacities = thisCorrectedCapacities + SecondThermodynamicEngine_NH3.CapacitySubCooling_TkMicro25_NH3(Me.MicrochannelCondenserSystemII1.CoilType_NH3(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), NewAirFlow / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), (5 / 9) * CondenserHelper.CondenserSubCoolDegrees(unitsType, subCooling), atmPressureInMetric)


                        Else

                        End If


                        '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
                        'C. Gnesutta on March 10th, 2021.

                        thisCorrectedCapacities = ThermalCapacityCorrections * thisCorrectedCapacities

                        thisCorrectedCapacities = thisCorrectedCapacities * Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id)
                        '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€

                    Else

                        'C. Gnesutta on March 10th, 2021
                        'OK - Controllato da C. Gnesutta il 30 Marzo 2021.
                        thisCorrectedCapacities = TkMicro32_NH3.CoilCapacity_NH3_TkMicro32(Me.MicrochannelCondenserSystemII1.CoilType_NH3(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), (NewAirFlow / 60) / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), (5 / 9) * (CondenserHelper.CondensingTemperature(unitsType, condensing) - dryBulb), atmPressureInMetric)

                        If (CondenserHelper.CondenserDeSuperHeatDegrees(unitsType, compressor) <> DefaultDesuperheat_NH3 Or CondenserHelper.CondenserSubCoolDegrees(unitsType, subCooling) <> DefaultSubcooling_NH3) Then

                            'C. Gnesutta on March 10th, 2021.
                            thisCorrectedCapacities = thisCorrectedCapacities + SecondThermodynamicEngine_NH3.CapacityDeSuperheating_TkMicro32_NH3(Me.MicrochannelCondenserSystemII1.CoilType_NH3(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), NewAirFlow / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), (5 / 9) * CondenserHelper.CondenserDeSuperHeatDegrees(unitsType, compressor), atmPressureInMetric)

                            'C. Gnesutta on March 10th, 2021.
                            thisCorrectedCapacities = thisCorrectedCapacities + SecondThermodynamicEngine_NH3.CapacitySubCooling_TkMicro32_NH3(Me.MicrochannelCondenserSystemII1.CoilType_NH3(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), NewAirFlow / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), (5 / 9) * CondenserHelper.CondenserSubCoolDegrees(unitsType, subCooling), atmPressureInMetric)


                        Else


                        End If

                    End If



                    '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
                    'C. Gnesutta on March 10th, 2021.
                    thisCorrectedCapacities = ThermalCapacityCorrections * thisCorrectedCapacities * Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id)
                    '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€




                    'Caso refrigeranti tradizionali
                Case Else

                    If (CondenserHelper.CondenserDeSuperHeatDegrees(unitsType, compressor) <> DefaultDesuperheat Or CondenserHelper.CondenserSubCoolDegrees(unitsType, subCooling) <> DefaultSubcooling) Then

                        'C. Gnesutta on March 10th, 2021.
                        thisCorrectedCapacities = ThermokeyCondenserCapacities.CoilStandardCapacity(Me.MicrochannelCondenserSystemII1.CoilType(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), refRigerantType, (NewAirFlow / 60) / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), (5 / 9) * (CondenserHelper.CondensingTemperature(unitsType, condensing) - dryBulb), atmPressureInMetric)

                        'C. Gnesutta on March 10th, 2021.
                        thisCorrectedCapacities = thisCorrectedCapacities + CardanoSecondThermodynamicEngine.CapacityDeSuperheating(Me.MicrochannelCondenserSystemII1.CoilType(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), refRigerantType, NewAirFlow / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), 5 / 9 * CondenserHelper.CondenserDeSuperHeatDegrees(unitsType, compressor), atmPressureInMetric)
                        'C. Gnesutta on March 10th, 2021.
                        thisCorrectedCapacities = thisCorrectedCapacities + CardanoSecondThermodynamicEngine.CapacitySubCooling(Me.MicrochannelCondenserSystemII1.CoilType(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), refRigerantType, NewAirFlow / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), 5 / 9 * CondenserHelper.CondenserSubCoolDegrees(unitsType, subCooling), atmPressureInMetric)


                        '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
                        'C. Gnesutta on March 10th, 2021.
                        thisCorrectedCapacities = ThermalCapacityCorrections * thisCorrectedCapacities * Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id)

                        '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€

                    Else

                        'C. Gnesutta on March 10th, 2021.
                        thisCorrectedCapacities = ThermokeyCondenserCapacities.CoilStandardCapacity(Me.MicrochannelCondenserSystemII1.CoilType(Id), Me.MicrochannelCondenserSystemII1.CoilLength(Id), refRigerantType, (NewAirFlow / 60) / Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id), (5 / 9) * (CondenserHelper.CondensingTemperature(unitsType, condensing) - dryBulb), atmPressureInMetric)


                        '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€
                        'OK - Checked by C. Gnesutta on July 31st, 2019. - NH3
                        thisCorrectedCapacities = ThermalCapacityCorrections * thisCorrectedCapacities * Me.MicrochannelCondenserSystemII1.NumberOfCoils(Id)
                        '€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€

                    End If

            End Select

            If unitsType = "I-P (English)" Then

                detail.NewCapacity = Math.Round(thisCorrectedCapacities * ConvertValue.BtuPerHrFromKW * (100 + PercentAdjustment) / 100, 0)

            Else

                detail.NewCapacity = Math.Round(thisCorrectedCapacities * (100 + PercentAdjustment) / 100, 1)

            End If

            detail.NewAirFlow = If(unitsType = "I-P (English)", Math.Round(airFlowEnglish, 0), Math.Round(airFlowMetric, 0))


            detailsList.Add(detail)

        Catch ex As Exception

        End Try


        Return detailsList

    End Function

    Public Function GetCapacityAdjustment(Query As AdjustQuery) As List(Of AdjustCapacity)

        Try

            Dim conderserId = Query.ConderserId
            Dim condenserModel = Query.CondenserModel
            Dim unitsType = Query.UnitsType
            Dim condensing = Me.convertValue.DegFfromDegC(Query.Condensing)
            Dim refRigerantType = Query.RefType
            Dim atmPressureInMetric = Query.AtmPressureInMetric
            Dim subCooling = Query.SubCooling
            Dim compressor = Query.Compressor
            Dim dryBulb = convertValue.DegFfromDegC(Query.DryBulb)
            Dim PercentAdjustment = Query.PercentAdjustment


            Dim resullt = ComputeCapacityAdjustment(conderserId, condenserModel, refRigerantType, unitsType, condensing, PercentAdjustment, compressor, subCooling, dryBulb, atmPressureInMetric)

            Return resullt

        Catch ex As Exception

            Return New List(Of AdjustCapacity)()

        End Try

    End Function

End Class
