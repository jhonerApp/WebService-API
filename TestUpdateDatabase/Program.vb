Imports System
Imports Cardano.Database

Module Program
    Sub Main(args As String())

        Dim MicrochannelCondenserSystemII1 As New CtlThermokeyDataIII.ThermokeyCondenserAccessories
        Dim dbService As New DatabaseService()




        For i As Integer = 1 To MicrochannelCondenserSystemII1.WiringE.Length

            Dim dummy As New Accessories With {
                    .id = i,
                    .condenser_id = i
                }

            dbService.UpdateCondenser(dummy)
            Console.WriteLine(i)

        Next


    End Sub
End Module
