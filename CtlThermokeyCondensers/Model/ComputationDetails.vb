Imports System.ComponentModel.DataAnnotations

Public Class ComputationDetails

    Public Property Id As Int32
    Public Property ModelName As String
    Public Property Capacity As Double
    Public Property Airflow As Double
    Public Property Spl As Double
    Public Property No_fans As Double

    Public Property Rpm As Double
    Public Property Power As Double
    Public Property Current_a As String
    Public Property Internal_volume As Double
    Public Property Weights As Double
    Public Property Inlet_connection As String
    Public Property Outlet_connection As String

    Public Property Price As Double



End Class

Public Class ComputationQuery

    <Required(ErrorMessage:="CondenserType is required.")>
    Public Property CondenserType As String

    <Required(ErrorMessage:="CondenserModel is required.")>
    Public Property CondenserModel As String

    <Required(ErrorMessage:="FansConnection is required.")>
    Public Property FansConnection As String

    <Required(ErrorMessage:="AirFlowDirection is required.")>
    Public Property AirFlowDirection As String

    <Required(ErrorMessage:="UnitsType is required.")>
    Public Property UnitsType As String

    <Required(ErrorMessage:="Condensing is required.")>
    Public Property Condensing As Double?

    <Required(ErrorMessage:="RefrigerantType is required.")>
    Public Property RefrigerantType As String

    <Required(ErrorMessage:="AtmosphericPress is required.")>
    Public Property AtmosphericPress As Double?

    <Required(ErrorMessage:="SplValue is required.")>
    Public Property SplValue As Double?

    <Required(ErrorMessage:="Distance is required.")>
    Public Property Distance As Double?

    <Required(ErrorMessage:="ThermalCapacity is required.")>
    Public Property ThermalCapacity As Double?

    <Required(ErrorMessage:="Tolerance is required.")>
    Public Property Tolerance As Double?

    <Required(ErrorMessage:="Compressor is required.")>
    Public Property Compressor As Double?

    <Required(ErrorMessage:="SubCooling is required.")>
    Public Property SubCooling As Double?

    <Required(ErrorMessage:="DryBulb is required.")>
    Public Property DryBulb As Double?

End Class


Public Class PerformanceQuery

    <Required(ErrorMessage:="Id is required.")>
    Public Property Id As Integer?

    <Required(ErrorMessage:="CondenserType is required.")>
    Public Property CondenserType As String

    <Required(ErrorMessage:="CondenserModel is required.")>
    Public Property CondenserModel As String

    <Required(ErrorMessage:="FansConnection is required.")>
    Public Property FansConnection As String

    <Required(ErrorMessage:="AirFlowDirection is required.")>
    Public Property AirFlowDirection As String

    <Required(ErrorMessage:="UnitsType is required.")>
    Public Property UnitsType As String

    <Required(ErrorMessage:="Condensing is required.")>
    Public Property Condensing As Double?

    <Required(ErrorMessage:="RefrigerantType is required.")>
    Public Property RefrigerantType As String

    <Required(ErrorMessage:="AtmosphericPress is required.")>
    Public Property AtmosphericPress As Double?

    <Required(ErrorMessage:="SplValue is required.")>
    Public Property SplValue As Double?

    <Required(ErrorMessage:="Distance is required.")>
    Public Property Distance As Double?

    <Required(ErrorMessage:="ThermalCapacity is required.")>
    Public Property ThermalCapacity As Double?

    <Required(ErrorMessage:="Tolerance is required.")>
    Public Property Tolerance As Double?

    <Required(ErrorMessage:="Compressor is required.")>
    Public Property Compressor As Double?

    <Required(ErrorMessage:="SubCooling is required.")>
    Public Property SubCooling As Double?

    <Required(ErrorMessage:="DryBulb is required.")>
    Public Property DryBulb As Double?

    <Required(ErrorMessage:="Altitude is required.")>
    Public Property Altitude As Double?

    <Required(ErrorMessage:="relHumidity is required.")>
    Public Property relHumidity As Double?

End Class


Public Class ComputationReports

    'Remote Condensers
    Public Property ModelName As String
    Public Property Capacity As Double
    Public Property Thermal_capacity As Double
    Public Property Ratio As Double
    Public Property RefrigerantType As String
    Public Property InterAirTemp As Double
    Public Property Altitude As Double
    Public Property AirFlow As Double
    Public Property SPLinAccountEN1387 As Double
    Public Property AccousticPowerLevel As Double
    Public Property AirHumidity As Double
    Public Property Fin_Material As String

    Public Property At_Requested_Condensing_Temp As Double
    Public Property At_Real_Condensing_Temp As Double
    Public Property DesuperHeatTemp As Double
    Public Property SubCooling_Temp As Double
    Public Property OutletAir_Temp As Double
    Public Property RefrigerantTSidePressureDrop As Double
    Public Property AirSidePressureDrop As Double

    Public Property MaterialCasing As String
    Public Property MainMaterial As String
    Public Property Surface As Double
    Public Property Weights As Double
    Public Property Internal_vol As Double


    'INLETS & OUTLETS
    Public Property Inlet_connection As String
    Public Property Outlet_connection As String
    Public Property Position_connection As String

    'Fan Technical data
    Public Property No_fans As Double
    Public Property Link As String
    Public Property Rpm_wp As Double
    Public Property Rpm_max As Double
    Public Property Power_wp As Double
    Public Property Power_max As Double
    Public Property Current_a_wp As Double
    Public Property Current_a_max As Double

    Public Property Spl As Double
    Public Property Power_level As Double
    Public Property Voltage As Double
    Public Property Frequency As Double
    Public Property AtDistance As Double


    'Geometric Parameters (Vertical)
    Public Property lvl1 As Double
    Public Property lvl2 As Double
    Public Property lvl3 As Double
    Public Property lvl4 As Double
    Public Property lvl5 As Double
    Public Property Wv1 As Double
    Public Property Wv2 As Double
    Public Property Wv3 As Double
    Public Property Hv1 As Double
    Public Property Hv2 As Double
    Public Property Hv3 As Double
    Public Property Hv4 As Double
    Public Property P1 As Double
    Public Property Dv1 As Double



    'Geometric Parameters (Horizontal)
    Public Property lh1 As Double
    Public Property lh2 As Double
    Public Property lh3 As Double
    Public Property lh4 As Double
    Public Property lh5 As Double
    Public Property Wh1 As Double
    Public Property Wh2 As Double
    Public Property Wh3 As Double
    Public Property Wh4 As Double
    Public Property Hh1 As Double
    Public Property Hh2 As Double
    Public Property Hh3 As Double
    Public Property Hh4 As Double
    Public Property P2 As Double
    Public Property Dh1 As Double

    'Accessories

    Public Property Dimension_Inch As String
    Public Property Dimension_Mm As String
    Public Property Packaging As String


    'Error Message
    Public Property Refrigent_Error As String

End Class

Public Class Accessories
    Public Property Id As Integer
    Public Property Items As String
    Public Property IsDisabled As Boolean
    Public Property Type As String
End Class


Public Class AccessoriesQuery

    <Required(ErrorMessage:="Id is required.")>
    Public Property Id As Integer?

    <Required(ErrorMessage:="CondenserModel is required.")>
    Public Property CondenserModel As String

End Class


Public Class AccessoriesPrice
    Public Property Id As Integer
    Public Property CondenserModel As String
    Public Property AccessoriesPrice As Double
    Public Property UnitPrice As Double
    Public Property Discount As Double
    Public Property UnitDiscount As Double
    Public Property AccessoriesDiscount As Double
    Public Property TotalNetPrice As Double
    Public Property AccessoriesItems As List(Of AccessoriesItem)
End Class


Public Class AccessoriesItem
    Public Property Item As String
    Public Property Price As Double
End Class


Public Class AccessoriesPriceQuery

    <Required(ErrorMessage:="Id is required.")>
    Public Property Id As Integer?

    <Required(ErrorMessage:="CondenserModel is required.")>
    Public Property CondenserModel As String

    <Required(ErrorMessage:="RefRigerantType is required.")>
    Public Property RefRigerantType As String

    <Required(ErrorMessage:="FlowDirection is required.")>
    Public Property FlowDirection As String

    <Required(ErrorMessage:="AccessoriesDiscount is required.")>
    Public Property AccessoriesDiscount As Double?

    <Required(ErrorMessage:="UnitDiscount is required.")>
    Public Property UnitDiscount As Double?

    <Required(ErrorMessage:="SelectedItems is required.")>
    Public Property SelectedItems As Integer()

    <Required(ErrorMessage:="FansConnection is required.")>
    Public Property FansConnection As String

End Class



