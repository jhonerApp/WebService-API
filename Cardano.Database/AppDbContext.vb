Imports Microsoft.EntityFrameworkCore

Public Class AppDbContext

    Inherits DbContext

    Public Property condensers As DbSet(Of CondenserList)
    Public Property company As DbSet(Of Company)
    Public Property condenserTypes As DbSet(Of CondenserType)
    Public Property condenserReTypes As DbSet(Of CondenserRetype)
    Public Property fanconnection As DbSet(Of FanConnection)
    Public Property accessories As DbSet(Of Accessories)

    Protected Overrides Sub OnConfiguring(optionsBuilder As DbContextOptionsBuilder)
        optionsBuilder.UseNpgsql("Host=localhost;Port=5433;Database=cardanodb;Username=postgres;Password=Appdev_mis1a")
    End Sub

End Class
