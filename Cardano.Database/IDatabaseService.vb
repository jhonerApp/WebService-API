Public Interface IDatabaseService

    Function GetAllCondenser() As List(Of CondenserList)
    Function GetAllCompany() As List(Of Company)
    Function GetCondenserById(Of T As Class)(id As Integer) As T
    Sub UpdateCondenser(condenser As Accessories)
    Sub UpdateCompany(company As Company)
    Sub SaveCompany(company As Company)
    Function GetCompanyById(Of T As Class)(id As Integer) As T
End Interface
