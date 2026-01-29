'--------------- Imports ---------------
#Region "Imports"
Imports System
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Doccab
Imports System.Doccab.SqlClient
Imports System.Globalization
Imports System.IO
Imports System.Net
Imports System.Net.Mail
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Security
Imports System.Security.Permissions
Imports System.ServiceModel
Imports System.ServiceModel.Web
Imports System.Text.Encoding
Imports System.Web
Imports System.Web.Script.Serialization
Imports System.Web.Script.Services
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Web.UI.Page
Imports System.Xml
Imports System.Xml.Linq
Imports System.Xml.Serialization
Imports System.Xml.XPath
Imports System.Xml.Xsl
Imports fastJSON


#End Region

<System.Web.Script.Services.ScriptService()>
<System.Web.Services.WebService(Namespace:="http://localhost")>
<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
<ToolboxItem(False)>
Public Class Service
    Inherits System.Web.UI.Page

    '--------------- VARIÁVEIS ---------------
#Region "Variáveis"
    Public uBDPhc As String = ConfigurationManager.AppSettings.Item("BdPhc").ToString
    Public uMailServidor As String = ConfigurationManager.AppSettings.Item("Sender").ToString
    Public uLogPath As String = ConfigurationSettings.AppSettings.Item("LogPath").ToString
    Public uNdosB2C As String = ConfigurationManager.AppSettings.Item("ndosb2c").ToString
    Public uNdosB2B As String = ConfigurationManager.AppSettings.Item("ndosb2b").ToString

    Public PubConn As SqlConnection = New SqlConnection
    Public PubComm As SqlCommand = New SqlCommand
#End Region


    '--------------- FUNÇÕES PUBLICAS ---------------
#Region "Funções Publicas"

    <WebMethod(Description:="get product")>
    Public Function GetProduct() As String
        Dim uquery As String = ""
        Dim data As DataTable
        Dim dsphc As DataSet = CriaDs()
        Dim remoteip = IpAddress().trim

        Dim key As String = ""

        Dim datahora As String = ""
        Dim regini As String = ""
        Dim regfim As String = ""
        Dim ref As String = ""
        Dim forref As String = ""
        Dim cod As String = ""
        Dim nocl As String = ""
        Dim tpact As String = ""

        Try
            key = HttpContext.Current.Request.QueryString("api_auth_key")
        Catch ex As Exception
        End Try

        Dim uvalacesso As String = ValidaAcesso(remoteip, key).Trim

        Try
            If Left(uvalacesso, 5).ToLower <> "#erro" Then
                datahora = HttpContext.Current.Request.QueryString("datahora")
                regini = HttpContext.Current.Request.QueryString("ri")
                regfim = HttpContext.Current.Request.QueryString("rf")
                ref = HttpContext.Current.Request.QueryString("ref")
                forref = HttpContext.Current.Request.QueryString("forref")
                cod = HttpContext.Current.Request.QueryString("cod")
                nocl = HttpContext.Current.Request.QueryString("nocl")
                tpact = HttpContext.Current.Request.QueryString("tpact")


                If datahora Is Nothing Then
                    datahora = "19000101"
                End If

                If regini Is Nothing Then
                    regini = "1"
                End If

                If regfim Is Nothing Then
                    regfim = "999999999"
                End If

                If ref Is Nothing Then
                    ref = ""
                End If

                If cod Is Nothing Then
                    cod = ""
                End If

                If nocl Is Nothing Then
                    nocl = "0"
                End If

                If tpact Is Nothing Then
                    tpact = "4"
                End If

                'if datahora = "" then
                '    dsphc.tables(0).rows(0).item("success") = false
                '    dsphc.tables(0).rows(0).item("message") = "o campo 'datahora' tem que estar preenchido. por favor, corrija!"
                '    exit try
                'end if

                Try
                    uquery = "exec " & uBDPhc.Trim & ".[dbo].[sp_ws_GetArtigos] '" & datahora & "'," & regini & "," & regfim & ",'" & ref & "','" & forref & "','" & cod & "'," & nocl & "," & tpact

                    data = SQL_ExecDT(uquery, "data")

                    If data.Rows.Count > 0 Then
                        dsphc.Tables.Add(data)
                    Else
                        dsphc.Tables(0).Rows(0).Item("success") = False
                        dsphc.Tables(0).Rows(0).Item("message") = "sem dados"
                    End If
                Catch ex As Exception
                    dsphc.Tables(0).Rows(0).Item("success") = False
                    dsphc.Tables(0).Rows(0).Item("message") = ex.ToString
                End Try
            Else
                dsphc.Tables(0).Rows(0).Item("success") = False
                dsphc.Tables(0).Rows(0).Item("message") = "não autorizado"
            End If
        Catch ex As Exception
            dsphc.Tables(0).Rows(0).Item("success") = False
            dsphc.Tables(0).Rows(0).Item("message") = ex.ToString
        End Try

        Dim strjson As String

        strjson = DataSetToJSON(dsphc)

        Context.Response.ContentType = "application/json"
        Context.Response.Write(strjson)
        Context.Response.End()

    End Function



    '<WebMethod(Description:="Get Product List")>
    'Public Function GetProductList() As String
    '    Dim uQuery As String = ""
    '    Dim data As DataTable
    '    Dim DsPhc As DataSet = CriaDs()
    '    Dim RemoteIp = IpAddress().Trim

    '    Dim Key As String = ""
    '    Dim Body As String = ""

    '    Dim Id As String = ""
    '    Dim Ref As String = ""
    '    Dim Forref As String = ""
    '    Dim Cod As String = ""
    '    Dim Nocl As String = ""

    '    Try
    '        Key = HttpContext.Current.Request.QueryString("API_AUTH_KEY")
    '    Catch ex As Exception
    '    End Try

    '    Dim uValAcesso As String = ValidaAcesso(RemoteIp, Key).Trim

    '    Try
    '        If Left(uValAcesso, 5).ToLower <> "#erro" Then


    '            Dim reader As New StreamReader(HttpContext.Current.Request.InputStream)
    '            body = reader.ReadToEnd()

    '            Dim obj As Object = fastJSON.JSON.ToDynamic(Body)
    '            Dim artigos As Object = obj.data


    '            For Each artigo As Object In artigos
    '                Id = artigo.id.ToString
    '                Ref = artigo.ref
    '                Forref = artigo.forref
    '                Cod = artigo.cod
    '                Nocl = artigo.nocl

    '                If Ref = "" Then
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Referência tem que estar preenchida"
    '                Else
    '                    Try
    '                        uQuery = "exec " & uBDPhc.Trim & ".[dbo].[sp_ws_ConsultaArtigos] '19000101',0,999999,'" & Ref & "','" & Forref & "','" & Cod & "'," & Nocl & ", " & Id

    '                        data = SQL_ExecDT(uQuery, "data")

    '                        If data.Rows.Count > 0 Then
    '                            If DsPhc.Tables.Count = 1 Then
    '                                DsPhc.Tables.Add(data)
    '                            Else
    '                                For Each linha As DataRow In data.Rows
    '                                    DsPhc.Tables("data").Rows.Add()
    '                                    For Each col As DataColumn In data.Columns
    '                                        DsPhc.Tables("data").Rows(DsPhc.Tables("data").Rows.Count - 1).Item(col.ColumnName) = linha.Item(col.ColumnName)
    '                                    Next
    '                                Next
    '                            End If
    '                        Else
    '                            DsPhc.Tables(0).Rows(0).Item("success") = False
    '                            DsPhc.Tables(0).Rows(0).Item("message") = "Sem dados"
    '                        End If
    '                    Catch ex As Exception
    '                        DsPhc.Tables(0).Rows(0).Item("success") = False
    '                        DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '                    End Try
    '                End If
    '            Next

    '        Else
    '            DsPhc.Tables(0).Rows(0).Item("success") = False
    '            DsPhc.Tables(0).Rows(0).Item("message") = "Não autorizado"
    '        End If
    '    Catch ex As Exception
    '        DsPhc.Tables(0).Rows(0).Item("success") = False
    '        DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '    End Try

    '    Dim strJSON As String

    '    strJSON = DataSetToJSON(DsPhc)



    '    Context.Response.ContentType = "application/json"
    '    Context.Response.Write(strJSON)
    '    Context.Response.End()

    'End Function

    '<WebMethod(Description:="Get Product List by String")>
    'Public Function GetProductListbyString() As String
    '    Dim uQuery As String = ""
    '    Dim data As DataTable
    '    Dim DsPhc As DataSet = CriaDs()
    '    Dim RemoteIp = IpAddress().Trim

    '    Dim Key As String = ""
    '    Dim Body As String = ""

    '    Dim Id As String = ""
    '    Dim Refs As String = ""
    '    Dim Forref As String = ""
    '    Dim Cod As String = ""
    '    Dim Nocl As String = ""

    '    Try
    '        Key = HttpContext.Current.Request.QueryString("API_AUTH_KEY")
    '    Catch ex As Exception
    '    End Try

    '    Dim uValAcesso As String = ValidaAcesso(RemoteIp, Key).Trim

    '    Try
    '        If Left(uValAcesso, 5).ToLower <> "#erro" Then


    '            Dim reader As New StreamReader(HttpContext.Current.Request.InputStream)
    '            Body = reader.ReadToEnd()

    '            Dim obj As Object = fastJSON.JSON.ToDynamic(Body)
    '            Dim artigos As Object = obj.data

    '            Refs = ""

    '            For Each artigo As Object In artigos
    '                Refs = Refs + "''" + artigo.ref.ToString.Trim + "'',"
    '                Nocl = artigo.nocl
    '            Next

    '            If Refs = "" Then
    '                DsPhc.Tables(0).Rows(0).Item("success") = False
    '                DsPhc.Tables(0).Rows(0).Item("message") = "Referências tem que estar preenchida"
    '            Else
    '                Try

    '                    Refs = Left(Refs.Trim, Len(Refs.Trim) - 1)

    '                    uQuery = "exec " & uBDPhc.Trim & ".[dbo].[sp_ws_ConsultaArtigosByString] @refs = '" & Refs & "', @nocl = " & Nocl & ""

    '                    data = SQL_ExecDT(uQuery, "data")

    '                    If data.Rows.Count > 0 Then
    '                        If DsPhc.Tables.Count = 1 Then
    '                            DsPhc.Tables.Add(data)
    '                        Else
    '                            For Each linha As DataRow In data.Rows
    '                                DsPhc.Tables("data").Rows.Add()
    '                                For Each col As DataColumn In data.Columns
    '                                    DsPhc.Tables("data").Rows(DsPhc.Tables("data").Rows.Count - 1).Item(col.ColumnName) = linha.Item(col.ColumnName)
    '                                Next
    '                            Next
    '                        End If
    '                    Else
    '                        DsPhc.Tables(0).Rows(0).Item("success") = False
    '                        DsPhc.Tables(0).Rows(0).Item("message") = "Sem dados"
    '                    End If
    '                Catch ex As Exception
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '                End Try
    '            End If

    '        Else
    '            DsPhc.Tables(0).Rows(0).Item("success") = False
    '            DsPhc.Tables(0).Rows(0).Item("message") = "Não autorizado"
    '        End If
    '    Catch ex As Exception
    '        DsPhc.Tables(0).Rows(0).Item("success") = False
    '        DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '    End Try

    '    Dim strJSON As String

    '    strJSON = DataSetToJSON(DsPhc)

    '    Context.Response.ContentType = "application/json"
    '    Context.Response.Write(strJSON)
    '    Context.Response.End()

    'End Function

    '<WebMethod(Description:="Get Product Image")>
    'Public Function GetProductImage() As String
    '    Dim uQuery As String = ""
    '    Dim data As DataTable
    '    Dim DsPhc As DataSet = CriaDs()
    '    Dim RemoteIp = IpAddress().Trim

    '    Dim Key As String = ""

    '    Dim Datahora As String = ""
    '    Dim RegIni As String = ""
    '    Dim RegFim As String = ""
    '    Dim Ref As String = ""

    '    Try
    '        Key = HttpContext.Current.Request.QueryString("API_AUTH_KEY")
    '    Catch ex As Exception
    '    End Try

    '    Dim uValAcesso As String = ValidaAcesso(RemoteIp, Key).Trim

    '    Try
    '        If Left(uValAcesso, 5).ToLower <> "#erro" Then
    '            Datahora = HttpContext.Current.Request.QueryString("Datahora")
    '            RegIni = HttpContext.Current.Request.QueryString("RegIni")
    '            RegFim = HttpContext.Current.Request.QueryString("RegFim")
    '            Ref = HttpContext.Current.Request.QueryString("Ref")

    '            If Datahora Is Nothing Then
    '                Datahora = "19000101"
    '            End If

    '            If RegIni Is Nothing Then
    '                RegIni = "1"
    '            End If

    '            If RegFim Is Nothing Then
    '                RegFim = "999999999"
    '            End If

    '            If Ref Is Nothing Then
    '                Ref = ""
    '            End If

    '            Try
    '                uQuery = "exec " & uBDPhc.Trim & ".[dbo].[sp_ws_ConsultaImagens] '" & Datahora & "'," & RegIni & "," & RegFim & ",'" & Ref & "'"

    '                data = SQL_ExecDT(uQuery, "data")

    '                If data.Rows.Count > 0 Then
    '                    DsPhc.Tables.Add(data)
    '                Else
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Sem dados"
    '                End If
    '            Catch ex As Exception
    '                DsPhc.Tables(0).Rows(0).Item("success") = False
    '                DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '            End Try
    '        Else
    '            DsPhc.Tables(0).Rows(0).Item("success") = False
    '            DsPhc.Tables(0).Rows(0).Item("message") = "Não autorizado"
    '        End If
    '    Catch ex As Exception
    '        DsPhc.Tables(0).Rows(0).Item("success") = False
    '        DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '    End Try

    '    Dim strJSON As String

    '    strJSON = DataSetToJSON(DsPhc)

    '    Context.Response.ContentType = "application/json"
    '    Context.Response.Write(strJSON)
    '    Context.Response.End()

    'End Function

    '<WebMethod(Description:="Get Removed Product")>
    'Public Function GetRemovedProduct() As String
    '    Dim uQuery As String = ""
    '    Dim data As DataTable
    '    Dim DsPhc As DataSet = CriaDs()
    '    Dim RemoteIp = IpAddress().Trim

    '    Dim Key As String = ""

    '    Dim Datahora As String = ""

    '    Try
    '        Key = HttpContext.Current.Request.QueryString("API_AUTH_KEY")
    '    Catch ex As Exception
    '    End Try

    '    Dim uValAcesso As String = ValidaAcesso(RemoteIp, Key).Trim

    '    Try
    '        If Left(uValAcesso, 5).ToLower <> "#erro" Then
    '            Datahora = HttpContext.Current.Request.QueryString("Datahora")

    '            If Datahora Is Nothing Then
    '                Datahora = "19000101"
    '            End If

    '            Try
    '                uQuery = "exec " & uBDPhc.Trim & ".[dbo].[sp_ws_ConsultaArtigos] @datahora = '" & Datahora & "', @tpact = 3 "

    '                data = SQL_ExecDT(uQuery, "data")

    '                If data.Rows.Count > 0 Then
    '                    DsPhc.Tables.Add(data)
    '                Else
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Sem dados"
    '                End If
    '            Catch ex As Exception
    '                DsPhc.Tables(0).Rows(0).Item("success") = False
    '                DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '            End Try
    '        Else
    '            DsPhc.Tables(0).Rows(0).Item("success") = False
    '            DsPhc.Tables(0).Rows(0).Item("message") = "Não autorizado"
    '        End If
    '    Catch ex As Exception
    '        DsPhc.Tables(0).Rows(0).Item("success") = False
    '        DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '    End Try

    '    Dim strJSON As String

    '    strJSON = DataSetToJSON(DsPhc)

    '    Context.Response.ContentType = "application/json"
    '    Context.Response.Write(strJSON)
    '    Context.Response.End()

    'End Function

    '<WebMethod(Description:="Get Client")>
    'Public Function GetClient() As String
    '    Dim uQuery As String = ""
    '    Dim data As DataTable
    '    Dim DsPhc As DataSet = CriaDs()
    '    Dim RemoteIp = IpAddress().Trim

    '    Dim Key As String = ""

    '    Dim Datahora As String = ""
    '    Dim No As String = ""
    '    Dim Estab As String = ""

    '    Try
    '        Key = HttpContext.Current.Request.QueryString("API_AUTH_KEY")
    '    Catch ex As Exception
    '    End Try

    '    Dim uValAcesso As String = ValidaAcesso(RemoteIp, Key).Trim

    '    Try
    '        If Left(uValAcesso, 5).ToLower <> "#erro" Then
    '            Datahora = HttpContext.Current.Request.QueryString("Datahora")
    '            No = HttpContext.Current.Request.QueryString("No")
    '            Estab = HttpContext.Current.Request.QueryString("Estab")

    '            If Datahora Is Nothing Then
    '                Datahora = "19000101"
    '            End If

    '            If No Is Nothing Then
    '                No = "0"
    '            End If

    '            If Estab Is Nothing Then
    '                Estab = "0"
    '            End If

    '            Try
    '                uQuery = "exec " & uBDPhc.Trim & ".[dbo].[sp_ws_ConsultaClientes] '" & Datahora & "'," & No & "," & Estab

    '                data = SQL_ExecDT(uQuery, "data")

    '                If data.Rows.Count > 0 Then
    '                    DsPhc.Tables.Add(data)
    '                Else
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Sem dados"
    '                End If
    '            Catch ex As Exception
    '                DsPhc.Tables(0).Rows(0).Item("success") = False
    '                DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '            End Try
    '        Else
    '            DsPhc.Tables(0).Rows(0).Item("success") = False
    '            DsPhc.Tables(0).Rows(0).Item("message") = "Não autorizado"
    '        End If
    '    Catch ex As Exception
    '        DsPhc.Tables(0).Rows(0).Item("success") = False
    '        DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '    End Try

    '    Dim strJSON As String

    '    strJSON = DataSetToJSON(DsPhc)

    '    Context.Response.ContentType = "application/json"
    '    Context.Response.Write(strJSON)
    '    Context.Response.End()

    'End Function

    '<WebMethod(Description:="Get Client Checking Account")>
    'Public Function GetCheckingAccount() As String
    '    Dim uQuery As String = ""
    '    Dim data As DataTable
    '    Dim DsPhc As DataSet = CriaDs()
    '    Dim RemoteIp = IpAddress().Trim

    '    Dim Key As String = ""

    '    Dim No As String = ""
    '    Dim NReg As String = ""
    '    Dim DataIni As String = ""
    '    Dim DataFim As String = ""
    '    Try
    '        Key = HttpContext.Current.Request.QueryString("API_AUTH_KEY")
    '    Catch ex As Exception
    '    End Try

    '    Dim uValAcesso As String = ValidaAcesso(RemoteIp, Key).Trim

    '    Try
    '        If Left(uValAcesso, 5).ToLower <> "#erro" Then
    '            No = HttpContext.Current.Request.QueryString("No")
    '            NReg = HttpContext.Current.Request.QueryString("NReg")
    '            DataIni = HttpContext.Current.Request.QueryString("DataIni")
    '            DataFim = HttpContext.Current.Request.QueryString("DataFim")

    '            If No Is Nothing Then
    '                No = "0"
    '            End If
    '            If DataIni Is Nothing Then
    '                DataIni = "19000101"
    '            End If

    '            If DataFim Is Nothing Then
    '                DataFim = "19000101"
    '            End If

    '            If NReg Is Nothing Then
    '                NReg = "0"
    '            End If

    '            Try
    '                uQuery = "exec " & uBDPhc.Trim & ".[dbo].[sp_ws_ConsultaContaCorrente] " & No & "," & NReg & ",'" & DataIni & "','" & DataFim & "'"

    '                data = SQL_ExecDT(uQuery, "data")

    '                If data.Rows.Count > 0 Then
    '                    DsPhc.Tables.Add(data)
    '                Else
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Sem dados"
    '                End If
    '            Catch ex As Exception
    '                DsPhc.Tables(0).Rows(0).Item("success") = False
    '                DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '            End Try
    '        Else
    '            DsPhc.Tables(0).Rows(0).Item("success") = False
    '            DsPhc.Tables(0).Rows(0).Item("message") = "Não autorizado"
    '        End If
    '    Catch ex As Exception
    '        DsPhc.Tables(0).Rows(0).Item("success") = False
    '        DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '    End Try

    '    Dim strJSON As String

    '    strJSON = DataSetToJSON(DsPhc)

    '    Context.Response.ContentType = "application/json"
    '    Context.Response.Write(strJSON)
    '    Context.Response.End()

    'End Function

    '<WebMethod(Description:="Get Invoice")>
    'Public Function GetInvoice() As String

    '    Dim uQuery As String = ""
    '    Dim data As DataTable
    '    Dim DsPhc As DataSet = CriaDs()
    '    Dim RemoteIp = IpAddress().Trim

    '    Dim Key As String = ""

    '    Dim clno As Integer = 0
    '    Dim ftno As Integer = 0
    '    Dim ftstamp As String = ""
    '    Dim stref As String = ""

    '    Try
    '        Key = HttpContext.Current.Request.QueryString("API_AUTH_KEY")
    '    Catch ex As Exception
    '    End Try

    '    Dim uValAcesso As String = ValidaAcesso(RemoteIp, Key).Trim

    '    Try
    '        If Left(uValAcesso, 5).ToLower <> "#erro" Then

    '            clno = HttpContext.Current.Request.QueryString("clno")
    '            ftno = HttpContext.Current.Request.QueryString("ftno")
    '            stref = HttpContext.Current.Request.QueryString("ref")

    '            If String.IsNullOrEmpty(stref) Then
    '                stref = ""
    '            End If

    '            If clno = 0 Then
    '                DsPhc.Tables(0).Rows(0).Item("success") = False
    '                DsPhc.Tables(0).Rows(0).Item("message") = "O campo 'CLNO' tem que estar preenchido. Por favor, corrija!"
    '                Exit Try
    '            End If

    '            If ftno = 0 And stref.ToString.Trim = "" Then
    '                DsPhc.Tables(0).Rows(0).Item("success") = False
    '                DsPhc.Tables(0).Rows(0).Item("message") = "O campo 'FTNO' ou o campo 'REF' têm que estar preenchidos. Por favor, corrija!"
    '                Exit Try
    '            End If


    '            Try
    '                uQuery = "exec [dbo].[sp_ws_DocVenda] " & clno.ToString.Trim & "," & ftno.ToString.Trim & ",'" & stref.ToString.Trim & "'"

    '                data = SQL_ExecDT(uQuery, "data")

    '                If data.Rows.Count > 0 Then
    '                    DsPhc.Tables.Add(data)
    '                Else
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Sem dados"
    '                End If
    '            Catch ex As Exception
    '                DsPhc.Tables(0).Rows(0).Item("success") = False
    '                DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '            End Try
    '        Else
    '            DsPhc.Tables(0).Rows(0).Item("success") = False
    '            DsPhc.Tables(0).Rows(0).Item("message") = "Não autorizado"
    '        End If
    '    Catch ex As Exception
    '        DsPhc.Tables(0).Rows(0).Item("success") = False
    '        DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '    End Try

    '    Dim strJSON As String

    '    strJSON = DataSetToJSON(DsPhc)

    '    Context.Response.ContentType = "application/json"
    '    Context.Response.Write(strJSON)
    '    Context.Response.End()

    'End Function

    '<WebMethod(Description:="Get Invoice Detail")>
    'Public Function GetInvoiceDetail() As String

    '    Dim uQuery As String = ""
    '    Dim data As DataTable
    '    Dim DsPhc As DataSet = CriaDs()
    '    Dim RemoteIp = IpAddress().Trim

    '    Dim Key As String = ""

    '    Dim ftstamp As String = ""

    '    Try
    '        Key = HttpContext.Current.Request.QueryString("API_AUTH_KEY")
    '    Catch ex As Exception
    '    End Try

    '    Dim uValAcesso As String = ValidaAcesso(RemoteIp, Key).Trim

    '    Try
    '        If Left(uValAcesso, 5).ToLower <> "#erro" Then

    '            ftstamp = HttpContext.Current.Request.QueryString("ftstamp")
    '            If ftstamp Is Nothing Then
    '                ftstamp = ""
    '            End If

    '            If ftstamp = "" Then
    '                DsPhc.Tables(0).Rows(0).Item("success") = False
    '                DsPhc.Tables(0).Rows(0).Item("message") = "O campo 'ftstamp' tem que estar preenchido. Por favor, corrija!"
    '                Exit Try
    '            End If

    '            Try
    '                uQuery = "exec " & uBDPhc.Trim & ".[dbo].[sp_ws_LinhasDocVenda] '" & ftstamp & "'"

    '                data = SQL_ExecDT(uQuery, "data")

    '                If data.Rows.Count > 0 Then
    '                    DsPhc.Tables.Add(data)
    '                Else
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Sem dados"
    '                End If
    '            Catch ex As Exception
    '                DsPhc.Tables(0).Rows(0).Item("success") = False
    '                DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '            End Try
    '        Else
    '            DsPhc.Tables(0).Rows(0).Item("success") = False
    '            DsPhc.Tables(0).Rows(0).Item("message") = "Não autorizado"
    '        End If
    '    Catch ex As Exception
    '        DsPhc.Tables(0).Rows(0).Item("success") = False
    '        DsPhc.Tables(0).Rows(0).Item("message") = ex.ToString
    '    End Try

    '    Dim strJSON As String

    '    strJSON = DataSetToJSON(DsPhc)

    '    Context.Response.ContentType = "application/json"
    '    Context.Response.Write(strJSON)
    '    Context.Response.End()

    'End Function

    '<WebMethod(Description:="Insert Order")>
    'Public Function InsertOrder() As String

    '    Dim uQuery As String = ""
    '    Dim data As DataTable
    '    Dim DsPhc As DataSet = CriaDs()
    '    Dim RemoteIp = IpAddress().Trim

    '    Dim Key As String = ""

    '    Dim body As String = ""

    '    Try
    '        Key = HttpContext.Current.Request.QueryString("API_AUTH_KEY")
    '    Catch ex As Exception
    '    End Try

    '    Dim uValAcesso As String = ValidaAcesso(RemoteIp, Key).Trim

    '    Try
    '        If Left(uValAcesso, 5).ToLower <> "#erro" Then

    '            Dim reader As New StreamReader(HttpContext.Current.Request.InputStream)
    '            body = reader.ReadToEnd()

    '            Dim obj As Object = fastJSON.JSON.ToDynamic(body)
    '            Dim doc As Object = obj
    '            Dim destinatarios As Object = obj.delivery
    '            Dim linhas As Object = obj.lines

    '            If SQL_AbreConn(PubConn, PubComm) = False Then
    '                DsPhc.Tables(0).Rows(0).Item("success") = False
    '                DsPhc.Tables(0).Rows(0).Item("message") = "Erro ao criar a conexão"
    '                Exit Try
    '            End If

    '            Dim no As String = ""
    '            Dim estab As String = ""
    '            Dim dataobra As String = ""
    '            Dim obranome As String = ""
    '            Dim obs As String = ""

    '            Dim uErro As Boolean = False

    '            no = doc.no.ToString
    '            estab = doc.estab.ToString

    '            If no = "" Then
    '                no = "0"
    '            End If
    '            If estab = "" Then
    '                estab = "0"
    '            End If

    '            If Len(doc.obranome.Trim) > 20 Then
    '                DsPhc.Tables(0).Rows(0).Item("success") = False
    '                DsPhc.Tables(0).Rows(0).Item("message") = "Erro - Campo 'obranome' demasiado grande (20)"
    '                uErro = True
    '                Exit Try
    '            Else
    '                obranome = doc.obranome.Trim
    '            End If

    '            dataobra = doc.dataobra

    '            If Len(doc.obs.Trim) > 67 Then
    '                DsPhc.Tables(0).Rows(0).Item("success") = False
    '                DsPhc.Tables(0).Rows(0).Item("message") = "Erro - Campo 'obs' demasiado grande (67)"
    '                uErro = True
    '                Exit Try
    '            Else
    '                obs = doc.obs.Trim
    '            End If


    '            Dim _address As String
    '            Dim _location As String
    '            Dim _zipcode As String
    '            Dim _countrycode As String
    '            Dim _country As String

    '            For Each destinatario In destinatarios
    '                If Len(destinatario.address.Trim) > 55 Then
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Erro - Campo 'delivery.address' demasiado grande (55)"
    '                    uErro = True
    '                    Exit Try
    '                Else
    '                    _address = destinatario.address
    '                End If

    '                If Len(destinatario.location.Trim) > 43 Then
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Erro - Campo 'delivery.location' demasiado grande (43)"
    '                    uErro = True
    '                    Exit Try
    '                Else
    '                    _location = destinatario.location
    '                End If

    '                If Len(destinatario.zipcode.Trim) > 55 Then
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Erro - Campo 'delivery.zipcode' demasiado grande (45)"
    '                    uErro = True
    '                    Exit Try
    '                Else
    '                    _zipcode = destinatario.zipcode
    '                End If

    '                If Len(destinatario.countrycode.Trim) > 3 Then
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Erro - Campo 'delivery.countrycode' demasiado grande (2)"
    '                    uErro = True
    '                    Exit Try
    '                Else
    '                    _countrycode = destinatario.countrycode
    '                End If

    '                If Len(destinatario.country.Trim) > 55 Then
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Erro - Campo 'delivery.country' demasiado grande (55)"
    '                    uErro = True
    '                    Exit Try
    '                Else
    '                    _country = destinatario.country
    '                End If
    '            Next


    '            If uErro = False Then

    '                For Each line In linhas

    '                    Dim ref = line.ref
    '                    Dim design = line.design
    '                    Dim qtt = line.qtt

    '                    If Len(ref.Trim) > 18 Then
    '                        DsPhc.Tables(0).Rows(0).Item("success") = False
    '                        DsPhc.Tables(0).Rows(0).Item("message") = "Erro - Campo 'line.ref' demasiado grande (18)"
    '                        uErro = True
    '                        Exit Try
    '                    End If

    '                    If Len(design.Trim) > 60 Then
    '                        DsPhc.Tables(0).Rows(0).Item("success") = False
    '                        DsPhc.Tables(0).Rows(0).Item("message") = "Erro - Campo 'line.design' demasiado grande (60)"
    '                        uErro = True
    '                        Exit Try
    '                    End If

    '                Next

    '            End If

    '            If uErro = False Then

    '                If Not SQLExec(PubComm, "Begin tran") Then
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Erro ao criar encomenda"
    '                    Exit Try
    '                End If

    '                uQuery = "exec " & uBDPhc.Trim & ".[dbo].[sp_ws_NovoDossierB2B_Cab] " & no & "," & estab & ",'" & dataobra & "','" & obranome & "','" & obs & "'," & uNdosB2B

    '                Dim dtcab As DataTable = SQLExecDT(PubComm, uQuery, "dtcab")

    '                If dtcab.Rows.Count > 0 And Left(dtcab.Rows(0).Item("msg").ToString.Trim.ToLower, 5) = "#erro" Then
    '                    If SQLExec(PubComm, "rollback tran") Then
    '                    End If
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Erro ao criar encomenda - " & dtcab.Rows(0).Item("msg").ToString
    '                    Exit Try
    '                End If

    '                Dim bostamp As String = u_stamp("")

    '                bostamp = dtcab.Rows(0).Item("msg").ToString.Trim

    '                For Each line In linhas

    '                    Dim strivaincl As String = "0"
    '                    If line.ivaincl = True Then
    '                        strivaincl = "1"
    '                    End If

    '                    uQuery = "exec " & uBDPhc.Trim & ".[dbo].[sp_ws_NovoDossierB2B_Linha] '" & bostamp & "','" & line.ref & "','" & line.design & "'," & line.qtt.ToString & "," _
    '                        & line.armazem.ToString & "," & line.edebito.ToString.Replace(",", ".") & "," & line.desconto.ToString.Replace(",", ".") & "," & line.desc2.ToString.Replace(",", ".") & "," & line.desc3.ToString.Replace(",", ".") & "," _
    '                        & strivaincl & ",'" & obranome & "','" & dataobra & "'," & uNdosB2B

    '                    Dim dt As DataTable = SQLExecDT(PubComm, uQuery, "dt")

    '                    If dt.Rows.Count > 0 And Left(dt.Rows(0).Item("msg").ToString.Trim.ToLower, 5) = "#erro" Then
    '                        If SQLExec(PubComm, "rollback tran") Then
    '                        End If
    '                        DsPhc.Tables(0).Rows(0).Item("success") = False
    '                        DsPhc.Tables(0).Rows(0).Item("message") = "Erro ao criar encomenda - " & dt.Rows(0).Item("msg").ToString
    '                        Exit Try
    '                    End If
    '                Next


    '                Criar encomenda - reclaculo de totais
    '                uQuery = "exec [dbo].[sp_ws_DossierB2BRecalculaTotais] '" & bostamp & "'"

    '                Dim dtaux As DataTable = SQLExecDT(PubComm, uQuery, "dtaux")

    '                If dtaux.Rows.Count = 0 Or Left(dtaux.Rows(0).Item("msg").ToString.Trim.ToLower, 5) = "#erro" Then
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Erro ao criar encomenda - " & dtaux.Rows(0).Item("msg").ToString
    '                    If SQLExec(PubComm, "rollback tran") Then
    '                    End If
    '                    Exit Try
    '                End If


    '                If SQLExec(PubComm, "commit tran") = False Then
    '                    DsPhc.Tables(0).Rows(0).Item("success") = False
    '                    DsPhc.Tables(0).Rows(0).Item("message") = "Erro ao criar encomenda"
    '                    If SQLExec(PubComm, "rollback tran") Then
    '                    End If
    '                    Exit Try
    '                Else
    '                    DsPhc.Tables(0).Rows(0).Item("success") = True
    '                    DsPhc.Tables(0).Rows(0).Item("message") = ""
    '                End If

    '                uQuery = <string>
    '                        update bo set logi8 = 1
    '                        From bo
    '                        Where bostamp = '<%= bostamp %>'
    '                    </string>
    '                SQLExec(PubComm, uQuery)

    '                uQuery = <string>
    '                        Select bostamp as id,obrano as numero,ndos as serie,nmdos as tipo_documento 
    '                        From bo (nolock) 
    '                        Where bostamp = '<%= bostamp %>'
    '                    </string>

    '                data = SQL_ExecDT(uQuery, "data")

    '                DsPhc.Tables.Add(data)

    '            End If
    '        Else
    '            DsPhc.Tables(0).Rows(0).Item("success") = False
    '            DsPhc.Tables(0).Rows(0).Item("message") = "Não autorizado"
    '        End If
    '    Catch ex As Exception
    '        DsPhc.Tables(0).Rows(0).Item("success") = False
    '        DsPhc.Tables(0).Rows(0).Item("message") = "Erro ao criar encomenda - " & ex.Message
    '    End Try

    '    Try
    '        SQL_FechaConn(PubConn)
    '    Catch ex As Exception

    '    End Try

    '    Dim strJSON As String

    '    strJSON = DataSetToJSON(DsPhc)
    '    Context.Response.ContentType = "application/json"
    '    Context.Response.Write(strJSON)
    '    Context.Response.End()

    'End Function

#End Region


End Class

