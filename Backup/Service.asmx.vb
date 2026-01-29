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

<<<<<<< HEAD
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
                    uquery = "exec " & uBDPhc.Trim & ".[dbo].[sp_ws_GetArtigos] '" & datahora & "'," & regini & "," & regfim & ",'" & ref & "','" & forref & "','" & cod & "'," & nocl & tpact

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

    '<WebMethod(Description:="Pedido ao Armazem")>
    'Public Function NovoPedidoArmazem() As String

    '    Dim DsPhc As DataSet = CriaDs()

=======
=======
>>>>>>> 528d691d6b2afe14f34e65688e96cda28026591a
	<WebMethod(Description:="DSV - Create Shipment")>
	Public Function CreateShipmentDSV(DocStamp As String, DocOrigem As String) As String

		Dim Entidade As String = "DSV"
		Dim DsPhc As DataSet = CriaDs()
		Dim _token As String = Autenticacao("Entidade.Trim().ToUpper()")
		Dim Account As String = ""
		Dim DTTSEXP As DataRow = RegistaExpedicao(Entidade.Trim().ToUpper(), _token, DocStamp.Trim(), DocOrigem.Trim(), Account.Trim())

		Dim NovaExpedicao As String
		If flag2 Then
			DsPhc.Tables(0).Rows(0)("success") = False
			DsPhc.Tables(0).Rows(0)("message") = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DTTSEXP("msg"), Nothing, "Trim", New Object(-1) {}, Nothing, Nothing, Nothing))
			NovaExpedicao = Conversions.ToString(DsPhc.Tables(0).Rows(0)("message"))
		Else
			DsPhc.Tables(0).Rows(0)("success") = True
			DsPhc.Tables(0).Rows(0)("message") = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DTTSEXP("msg"), Nothing, "Trim", New Object(-1) {}, Nothing, Nothing, Nothing))
			Dim flag3 As Boolean = Operators.CompareString(DocOrigem.Trim().ToUpper(), "BO", False) = 0
			If flag3 Then
				Dim uQueryUPD As String = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update bo set trab5 = '" + Entidade.Trim().ToUpper() + "', serie = '", NewLateBinding.LateGet(DTTSEXP("numguia"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)), "' from bo where bostamp = '"), DocStamp.Trim()), "'"))
				Dim flag4 As Boolean = Operators.CompareString(FuncoesSql.SQL_Exec(uQueryUPD), "Ok", False) <> 0
				If flag4 Then
					DsPhc.Tables(0).Rows(0)("success") = False
					DsPhc.Tables(0).Rows(0)("message") = "Erro a registar Numero de DA na Base de Dados"
				Else
					uQueryUPD = "update bo3 set u_ETIQDA ='" & DTTSEXP("pdf") & "'from bo3 where bo3stamp = '" & DocStamp.Trim() & "'"
					Dim flag5 As Boolean = Operators.CompareString(FuncoesSql.SQL_Exec(uQueryUPD), "Ok", False) <> 0
					If flag5 Then
						DsPhc.Tables(0).Rows(0)("success") = False
						DsPhc.Tables(0).Rows(0)("message") = "Erro a registar Etiqueta de DA na Base de Dados"
					End If
				End If
			Else
				Dim uQueryUPD As String = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update ft set u_GUIATRAN = '", NewLateBinding.LateGet(DTTSEXP("numguia"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)), "' from ft where ftstamp = '"), DocStamp.Trim()), "'"))
				Dim flag6 As Boolean = Operators.CompareString(FuncoesSql.SQL_Exec(uQueryUPD), "Ok", False) <> 0
				If flag6 Then
					DsPhc.Tables(0).Rows(0)("success") = False
					DsPhc.Tables(0).Rows(0)("message") = "Erro a registar Numero de DA na Base de Dados"
				Else
					uQueryUPD = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update ft2 set u_ETIQDA ='", NewLateBinding.LateGet(DTTSEXP("pdf"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)), "'from ft2 where ftstamp = '"), DocStamp.Trim()), "'"))
					Dim flag7 As Boolean = Operators.CompareString(FuncoesSql.SQL_Exec(uQueryUPD), "Ok", False) <> 0
					If flag7 Then
						DsPhc.Tables(0).Rows(0)("success") = False
						DsPhc.Tables(0).Rows(0)("message") = "Erro a registar Etiqueta de DA na Base de Dados"
					End If
				End If
			End If
			NovaExpedicao = Conversions.ToString(DsPhc.Tables(0).Rows(0)("message"))
		End If
		Return NovaExpedicao
	End Function



	<WebMethod(Description:="Pedido ao Armazem")>
    Public Function NovoPedidoArmazem() As String
<<<<<<< HEAD
>>>>>>> 528d691d6b2afe14f34e65688e96cda28026591a
    '    Dim Entidade As String = ""
    '    Dim DocStamp As String = ""
    '    Dim DocOrigem As String = ""

    '    Try
    '        Entidade = HttpContext.Current.Request.QueryString("Entidade")
    '    Catch ex As Exception
    '    End Try

    '    Try
    '        DocStamp = HttpContext.Current.Request.QueryString("DocStamp")
    '    Catch ex As Exception
    '    End Try

    '    Try
    '        DocOrigem = HttpContext.Current.Request.QueryString("DocOrigem")
    '    Catch ex As Exception
    '    End Try


    '    Dim _token As String = Autenticacao(Entidade.Trim.ToUpper)

    '    Dim DTTSEXP As DataRow = RegistaPedidoArmazem(Entidade.Trim.ToUpper, _token, DocStamp.Trim, DocOrigem.Trim)


    '    If Left(DTTSEXP.Item("msg").Trim, 4) = "Erro" Then
    '        DsPhc.Tables(0).Rows(0).Item("success") = False
    '        DsPhc.Tables(0).Rows(0).Item("message") = DTTSEXP.Item("msg").Trim

    '        Return DsPhc.Tables(0).Rows(0).Item("message")

    '    Else
    '        DsPhc.Tables(0).Rows(0).Item("success") = True
    '        DsPhc.Tables(0).Rows(0).Item("message") = DTTSEXP.Item("msg").Trim
    '    End If

    '    'Dim strJSON As String

    '    'strJSON = DataSetToJSON(DsPhc)

    '    Dim uQueryUPD As String

    '    If DocOrigem.Trim.ToUpper = "BO" Then

    '        uQueryUPD = "update bo set trab5 = '" + DTTSEXP.Item("DocID").trim + "' from bo where bostamp = '" + DocStamp.Trim + "'"
    '        If SQL_Exec(uQueryUPD) <> "Ok" Then
    '            DsPhc.Tables(0).Rows(0).Item("success") = False
    '            DsPhc.Tables(0).Rows(0).Item("message") = "Erro a registar Numero de Pedido"
    '        End If
    '    End If

<<<<<<< HEAD
    '    Return DsPhc.Tables(0).Rows(0).Item("message")
=======
=======

        Dim DsPhc As DataSet = CriaDs()


        Dim Entidade As String = ""
        Dim DocStamp As String = ""
        Dim DocOrigem As String = ""

        Try
            Entidade = HttpContext.Current.Request.QueryString("Entidade")
        Catch ex As Exception
        End Try

        Try
            DocStamp = HttpContext.Current.Request.QueryString("DocStamp")
        Catch ex As Exception
        End Try

        Try
            DocOrigem = HttpContext.Current.Request.QueryString("DocOrigem")
        Catch ex As Exception
        End Try


        Dim _token As String = Autenticacao(Entidade.Trim.ToUpper)

        Dim DTTSEXP As DataRow = RegistaPedidoArmazem(Entidade.Trim.ToUpper, _token, DocStamp.Trim, DocOrigem.Trim)


        If Left(DTTSEXP.Item("msg").Trim, 4) = "Erro" Then
            DsPhc.Tables(0).Rows(0).Item("success") = False
            DsPhc.Tables(0).Rows(0).Item("message") = DTTSEXP.Item("msg").Trim

            Return DsPhc.Tables(0).Rows(0).Item("message")

        Else
            DsPhc.Tables(0).Rows(0).Item("success") = True
            DsPhc.Tables(0).Rows(0).Item("message") = DTTSEXP.Item("msg").Trim
        End If

        'Dim strJSON As String

        'strJSON = DataSetToJSON(DsPhc)

        Dim uQueryUPD As String

        If DocOrigem.Trim.ToUpper = "BO" Then

            uQueryUPD = "update bo set trab5 = '" + DTTSEXP.Item("DocID").trim + "' from bo where bostamp = '" + DocStamp.Trim + "'"
            If SQL_Exec(uQueryUPD) <> "Ok" Then
                DsPhc.Tables(0).Rows(0).Item("success") = False
                DsPhc.Tables(0).Rows(0).Item("message") = "Erro a registar Numero de Pedido"
            End If
        End If

        Return DsPhc.Tables(0).Rows(0).Item("message")

    End Function


>>>>>>> 528d691d6b2afe14f34e65688e96cda28026591a
	Public Function RegistaExpedicao(Entidade As String, Token As String, Stamp As String, Origem As String, Account As String) As DataRow
		Dim flag As Boolean = Operators.CompareString(Origem.Trim().ToUpper(), "BO", False) = 0
		Dim uQueryCab As String
		Dim uQueryPck As String
		If flag Then
			uQueryCab = String.Concat(New String() {"execute dbo.sp_TotalTransWS_etiqueta '", Entidade.Trim().ToUpper(), "','", Origem.Trim().ToUpper(), "','", Stamp.Trim(), "'"})
			Dim uQueryLin As String = "Select * from BI (nolock) where bostamp = '" + Stamp.Trim() + "'"
			uQueryPck = "execute dbo.sp_TotalTransWS_Packages '" + Stamp.Trim() + "'"
		End If
		Dim mchar As String = "<"
		Dim flag2 As Boolean = Operators.CompareString(Origem.Trim().ToUpper(), "FT", False) = 0
		If flag2 Then
			Dim xelement As XElement = New XElement(XName.[Get]("string", ""))
			xelement.Add(vbLf & vbTab & vbTab & vbTab & vbTab & "Select " & vbLf & "                    sender = e1.nomabrv, " & vbLf & "                    sender_email = e1.email," & vbLf & "                    sender_telefone = e1.telefone," & vbLf & "                    sender_morada = e1.morada," & vbLf & "                    sender_codpost = e1.codpost," & vbLf & "                    sender_local = e1.local," & vbLf & "                    encomenda = isnull((select " & vbLf & vbTab & vbTab & vbTab & vbTab & vbTab & "    case " & vbLf & vbTab & vbTab & vbTab & vbTab & vbTab & vbTab & "when td.docsimport = 1 AND FT3.InvoiceNoOri ")
			xelement.Add(mchar.Trim())
			xelement.Add(" > '' then FT3.InvoiceNoOri " & vbLf & vbTab & vbTab & vbTab & vbTab & vbTab & vbTab & "when MFT.ftano >= 2014 AND td.manternumero = 0 then rtrim(case when FT2.tiposaft = '' then td.tiposaft else FT2.tiposaft end) + ' ' + ltrim(str(MFT.ftano)) + 'A' + ltrim(str(MFT.ndoc)) + '/' + (case when MFT.fno ")
			xelement.Add(mchar.Trim())
			xelement.Add(" 0 then '0' else ltrim(str(MFT.fno)) end) " & vbLf & vbTab & vbTab & vbTab & vbTab & vbTab & vbTab & "else rtrim(case when FT2.tiposaft = '' then td.tiposaft else FT2.tiposaft end) + ' ' + + ltrim(str(MFT.ndoc)) + '/' + (case when MFT.fno ")
			xelement.Add(mchar.Trim())
			xelement.Add(" 0 then '0' else ltrim(str(MFT.fno))end) " & vbLf & "                        End" & vbLf & vbTab & vbTab & vbTab & vbTab & vbTab & "    from FT MFT (nolock) " & vbLf & vbTab & vbTab & vbTab & vbTab & vbTab & "    inner join FT2 (nolock) on MFT.FTstamp = FT2.FT2stamp " & vbLf & vbTab & vbTab & vbTab & vbTab & vbTab & "    inner join FT3 (nolock) on MFT.FTstamp=FT3.FT3stamp " & vbLf & vbTab & vbTab & vbTab & vbTab & vbTab & "    inner join td  (nolock) on MFT.ndoc=td.ndoc " & vbLf & vbTab & vbTab & "        " & vbTab & vbTab & "where MFT.FTstamp = FT.FTstamp),'')," & vbLf & vbTab & vbTab & "            nome = ft.nome," & vbLf & "                    no = ft.no," & vbLf & vbTab & vbTab & "            morada1 = FT.DESCAR," & vbLf & vbTab & vbTab & "            morada2 = isnull(szadrs.morada, ft.morada)," & vbLf & vbTab & vbTab & "            local = substring(ltrim(rtrim(isnull(szadrs.codpost, ft.codpost))),charindex(' ',ltrim(rtrim(isnull(szadrs.codpost, ft.codpost))),0),len(ltrim(rtrim(isnull(szadrs.codpost, ft.codpost)))))," & vbLf & vbTab & vbTab & "            codpost = left(ltrim(rtrim(isnull(szadrs.codpost, ft.codpost))),charindex(' ',ltrim(rtrim(isnull(szadrs.codpost, ft.codpost))),0)), " & vbLf & vbTab & vbTab & "            pais = isnull(szadrs.codpais, ft3.codpais)," & vbLf & vbTab & vbTab & "            contacto = isnull(left(SZADRS.contacto,32),'')," & vbLf & vbTab & vbTab & "            obsentrega = case when ft.no = 6911 then" & vbLf & vbTab & vbTab & vbTab & vbTab & vbTab & "    'ENTREGA ATÉ ' + isnull((select top 1 convert(varchar(10), bo.datafinal, 121) from bo (nolock) where bo.ndos = 151 and bo.obranome = ft.encomenda),'') + ' NO CAIS. ENC ' + ft.encomenda " & vbLf & vbTab & vbTab & vbTab & vbTab & "                else" & vbLf & vbTab & vbTab & vbTab & vbTab & vbTab & "convert(varchar(64), isnull(szadrs.obs,''))" & vbLf & "                    end,    " & vbLf & vbTab & vbTab & "            peso = convert(numeric(5,0), isnull(bo2.u_pesoreal, 0))," & vbLf & "                    volumes = convert(numeric(5,0), isnull(bo2.u_volume, 0))," & vbLf & "                    valor = convert(numeric(18,2), case when ft.tpdesc = 'Recebimento à Cobrança' then ft.etotal else 0 end)," & vbLf & vbTab & vbTab & "            dataEnc = Convert(char(10),getdate(),23)," & vbLf & vbTab & vbTab & "            email = case when ft.ndoc = 15 then ft2.email else isnull(szadrs.email,CL.email) end," & vbLf & vbTab & vbTab & "            telefone = case when ft.ndoc = 15 then replace(ft2.telefone,' ','') else isnull(replace(cl.telefone,' ',''),'') end," & vbLf & "                    telemovel = case when ft.ndoc = 15 then replace(ft2.telefone,' ','') else isnull(replace(cl.tlmvl,' ',''),'') end" & vbLf & "            from FT (nolock)" & vbLf & "                inner join FT2 (nolock) on ft2.ft2stamp = ft.ftstamp " & vbLf & "                inner join FT3 (nolock) on ft3.ft3stamp = ft.ftstamp " & vbLf & "                inner join CL (nolock) on cl.no = ft.no and cl.estab = ft.estab " & vbLf & "                left join bo2 (nolock) on bo2.bo2stamp = ft.u_bostamp" & vbLf & vbTab & vbTab & vbTab & vbTab & "left join SZADRS (nolock) on ft.descar = szadrs.szadrsdesc" & vbLf & "                inner join E1 (nolock) on e1.estab = 0" & vbLf & "            where ft.ftstamp = '")
			xelement.Add(Stamp.Trim())
			xelement.Add("'" & vbLf & "                ")
			uQueryCab = CStr(xelement)
			Dim uQueryLin As String = "Select * from FI (nolock) where ftstamp = '" + Stamp.Trim() + "'"
			uQueryPck = ""
		End If
		Dim DDocCab As DataTable = FuncoesSql.SQL_ExecDT(uQueryCab, "DDocCab")
		Dim DDocPck As DataTable = FuncoesSql.SQL_ExecDT(uQueryPck, "DDocPck")
		Dim uQuery As String = "Select cast(0 as bit) status, cast('' as nvarchar(MAX)) as pdf, Cast('' as nvarchar(30)) as numguia, Cast('' as nvarchar(200)) as msg "
		Dim DTTSEXPD As DataTable = FuncoesSql.SQL_ExecDT(uQuery, "DTTSEXPD")
		Dim flag3 As Boolean = Operators.CompareString(Entidade.Trim().ToUpper(), "DPD", False) = 0
		If flag3 Then
			Dim URL As String = Funcoes.DPD_Url.Trim() + "registarExpedicao"
			Dim EndPoint As String = URL.Trim()
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
			Dim hwrequest As HttpWebRequest = CType(WebRequest.Create(EndPoint), HttpWebRequest)
			Dim uri As Uri = New Uri(EndPoint)
			hwrequest.Timeout = 60000
			hwrequest.Method = "POST"
			hwrequest.ContentType = "application/json"
			hwrequest.Headers.Add("Authorization", Token.Trim())
			hwrequest.PreAuthenticate = True
			hwrequest.AuthenticationLevel = Global.System.Net.Security.AuthenticationLevel.MutualAuthRequired
			Dim flag4 As Boolean = Operators.CompareString(Account.Trim(), "", False) = 0
			If flag4 Then
				Account = Funcoes.DPD_SubAccount.Trim()
			End If
			Dim xelement As XElement = New XElement(XName.[Get]("string", ""))
			xelement.Add("{" & vbLf & """sub_account"":{""code"":""")
			xelement.Add(Account.ToString().Trim())
			xelement.Add("""}," & vbLf & """sender"":{""id"":null," & vbLf & """name"":""")
			xelement.Add(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(DDocCab.Rows(0)("sender"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)), 32))
			xelement.Add("""," & vbLf & """phone"":""")
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("sender_telefone"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & """phone_code"":null," & vbLf & """mobile"":""")
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("sender_telefone"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & """mobile_code"":null," & vbLf & """email"":""")
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("sender_email"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & """save"":false" & vbLf & "}," & vbLf & """shipper"":{""name"":""")
			xelement.Add(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(DDocCab.Rows(0)("sender"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)), 32))
			xelement.Add("""," & vbLf & """address"":""")
			xelement.Add(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(DDocCab.Rows(0)("sender_morada"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)), 32))
			xelement.Add("""," & vbLf & """zip_code"":""")
			xelement.Add(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(DDocCab.Rows(0)("sender_codpost"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)), 8))
			xelement.Add("""," & vbLf & """location"":""")
			xelement.Add(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(DDocCab.Rows(0)("sender_local"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)), 26))
			xelement.Add("""," & vbLf & """country"":{""id"":""PT""}" & vbLf & "}," & vbLf & """recipient"":{""id"":null," & vbLf & """name"":""")
			xelement.Add(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(DDocCab.Rows(0)("morada1"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)), 32))
			xelement.Add("""," & vbLf & """client_code"":""")
			xelement.Add(DDocCab.Rows(0)("no").ToString().Trim())
			xelement.Add("""," & vbLf & """save"":false" & vbLf & "}," & vbLf & """address"":{""id"":null," & vbLf & """country"":{""id"":""PT""," & vbLf & """iso2"":""PT""" & vbLf & "}," & vbLf & """address"":""")
			xelement.Add(Strings.Left(Conversions.ToString(DDocCab.Rows(0)("morada2")), 64).Trim())
			xelement.Add("""," & vbLf & """zip_code"":""")
			xelement.Add(Strings.Left(Conversions.ToString(DDocCab.Rows(0)("codpost")), 8).Trim())
			xelement.Add("""," & vbLf & """location"":""")
			xelement.Add(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(DDocCab.Rows(0)("local"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)), 26))
			xelement.Add("""," & vbLf & """save"":false" & vbLf & "}," & vbLf & """contact"":{""id"":null," & vbLf & """name"":""")
			xelement.Add(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(DDocCab.Rows(0)("contacto"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)), 32))
			xelement.Add("""," & vbLf & """phone"":""")
			xelement.Add(DDocCab.Rows(0)("telefone").ToString().Trim())
			xelement.Add("""," & vbLf & """phone_code"":""351""," & vbLf & """mobile"":""")
			xelement.Add(DDocCab.Rows(0)("telemovel").ToString().Trim())
			xelement.Add("""," & vbLf & """mobile_code"":""351""," & vbLf & """email"":""")
			xelement.Add(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(DDocCab.Rows(0)("email"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)), 60))
			xelement.Add("""," & vbLf & """save"":false" & vbLf & "}," & vbLf & vbLf & """destinatario_usar_endereco_pickup"":false," & vbLf & """recipient_pickup_store"":{""number"":""""" & vbLf & "}," & vbLf & """pickup_store_name"":""""," & vbLf & """pickup_store_mobile"":""""," & vbLf & """pickup_store_mobile_code"":""""," & vbLf & """pickup_store_email"":""""," & vbLf & """opcoes_servico_predict_para_entrega"":false," & vbLf & """encomenda_referencia"":""")
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("encomenda"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & """opcoes_servico_codigo_at"":null," & vbLf & """encomenda_observacao"":""")
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("obsentrega"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & """expedition_date"":""")
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("dataEnc"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & """expedition_time"":""23:59""," & vbLf & """encomenda_peso_envio"":")
			xelement.Add(DDocCab.Rows(0)("peso").ToString().Trim().Replace(",", "."))
			xelement.Add("," & vbLf & """encomenda_num_volumes"":")
			xelement.Add(DDocCab.Rows(0)("volumes").ToString().Trim().Replace(",", "."))
			xelement.Add("," & vbLf & """opcoes_servico_enviar_a_cobranca"":false," & vbLf & """opcoes_servico_montante"":null," & vbLf & """etiqueta_hide_nome"":false," & vbLf & """etiqueta_hide_telemovel"":false," & vbLf & """etiqueta_hide_email"":false," & vbLf & """etiqueta_formato"":{""id"":3" & vbLf & "}," & vbLf & """etiqueta_enviar_etiqueta_por_email"":false," & vbLf & """zpl_response"":false," & vbLf & """pdf_response"":true," & vbLf & """qr_response"":false" & vbLf & "}")
			Dim requestBody As String = CStr(xelement)
			Funcoes.GuardaLog("DPD", requestBody, "")
			Dim postData As Byte() = Encoding.UTF8.GetBytes(requestBody)
			hwrequest.GetRequestStream().Write(postData, 0, postData.Length)
			Dim hwresponse As HttpWebResponse = CType(hwrequest.GetResponse(), HttpWebResponse)
			Dim flag5 As Boolean = hwresponse.StatusCode = HttpStatusCode.OK
			If flag5 Then
				Dim responseStream As StreamReader = New StreamReader(hwresponse.GetResponseStream())
				Dim responseData As String = responseStream.ReadToEnd()
				Dim responseFromServer As String = "{""data"":" + responseData + "}"
				Dim obj As Object = RuntimeHelpers.GetObjectValue(JSON.ToDynamic(responseFromServer))
				Dim data As Object = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, Nothing, "data", New Object(-1) {}, Nothing, Nothing, Nothing))
				Dim status As String = NewLateBinding.LateGet(data, Nothing, "status_code", New Object(-1) {}, Nothing, Nothing, Nothing).ToString()
				Dim flag6 As Boolean = Conversions.ToDouble(status.Trim()) <> 200.0
				If flag6 Then
					DTTSEXPD.Rows(0)("status") = False
					DTTSEXPD.Rows(0)("pdf") = ""
					DTTSEXPD.Rows(0)("numguia") = ""
					DTTSEXPD.Rows(0)("msg") = Operators.AddObject("Erro ", NewLateBinding.LateGet(NewLateBinding.LateGet(data, Nothing, "message", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "Trim", New Object(-1) {}, Nothing, Nothing, Nothing))
				Else
					Dim result As Object = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(data, Nothing, "result", New Object(-1) {}, Nothing, Nothing, Nothing))
					DTTSEXPD.Rows(0)("pdf") = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(result, Nothing, "pdf", New Object(-1) {}, Nothing, Nothing, Nothing))
					Dim _numguia As Object = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(result, Nothing, "num_guia", New Object(-1) {}, Nothing, Nothing, Nothing))
					Try
						For Each obj3 As Object In CType(_numguia, IEnumerable)
							Dim guia As Object = RuntimeHelpers.GetObjectValue(obj3)
							DTTSEXPD.Rows(0)("numguia") = guia.ToString().Trim()
						Next
					Finally
						Dim enumerator As IEnumerator
						If TypeOf enumerator Is IDisposable Then
							TryCast(enumerator, IDisposable).Dispose()
						End If
					End Try
					DTTSEXPD.Rows(0)("status") = True
					DTTSEXPD.Rows(0)("msg") = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(data, Nothing, "message", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "Trim", New Object(-1) {}, Nothing, Nothing, Nothing))
				End If
			End If
		End If
		Dim flag7 As Boolean = Operators.CompareString(Entidade.Trim().ToUpper(), "DSV", False) = 0
		If flag7 Then
			Dim flag8 As Boolean = Operators.ConditionalCompareObjectEqual(DDocCab.Rows(0)("Volumes"), 0, False)
			If flag8 Then
				DTTSEXPD.Rows(0)("status") = False
				DTTSEXPD.Rows(0)("pdf") = ""
				DTTSEXPD.Rows(0)("numguia") = ""
				DTTSEXPD.Rows(0)("msg") = "Erro: Informação sobre volumes não preenchidos"
				Return DTTSEXPD.Rows(0)
			End If
			Dim URL2 As String = Funcoes.DSV_Url.Trim() + "my/booking/v2/bookings"
			Dim EndPoint2 As String = URL2
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
			Dim hwrequest2 As HttpWebRequest = CType(WebRequest.Create(EndPoint2), HttpWebRequest)
			Dim uri2 As Uri = New Uri(EndPoint2)
			hwrequest2.Timeout = 60000
			hwrequest2.Method = "POST"
			hwrequest2.ContentType = "application/json"
			hwrequest2.Headers.Add("Cache-Control", "no-cache")
			hwrequest2.Headers.Add("DSV-Service-Auth", Token)
			hwrequest2.Headers.Add("DSV-Subscription-Key", Funcoes.DSV_BookingKey)
			hwrequest2.PreAuthenticate = True
			hwrequest2.AuthenticationLevel = Global.System.Net.Security.AuthenticationLevel.MutualAuthRequired
			Dim xelement As XElement = New XElement(XName.[Get]("string", ""))
			xelement.Add("{" & vbTab & vbTab & vbLf & "        ""autobook"": true," & vbLf & "        ""incoterms"": {" & vbLf & "        ""code"": ""DAP""," & vbLf & "        ""location"": ""PORTUGAL""" & vbLf & "        }," & vbLf & "        ""pickupTime"": {" & vbLf & "            ""date"": """)
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("DataEnc"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""" & vbLf & "        }," & vbLf & "        ""parties"": {" & vbLf & "        ""sender"": {" & vbLf & "        ""address"": {" & vbLf & "        ""instructions"": """"," & vbLf & "        ""mdm"": """)
			xelement.Add(Funcoes.DSV_ClientID.Trim())
			xelement.Add("""" & vbLf & "        }," & vbLf & "        ""contact"": {" & vbLf & "        ""name"": """"," & vbLf & "        ""email"": """"," & vbLf & "        ""telephone"": """"" & vbLf & "        }" & vbLf & "        }," & vbLf & "        ""receiver"": {" & vbLf & "        ""address"": {" & vbLf & "        ""companyName"": """)
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("morada1"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & "        ""addressid"": """)
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("nome"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & "        ""addressLine1"": """)
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("morada2"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & "        ""addressLine2"": """)
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("local"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & "        ""addressLine3"": """"," & vbLf & "        ""city"": """)
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("local"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & "        ""countryCode"": ""PT""," & vbLf & "        ""zipCode"": """)
			xelement.Add(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(DDocCab.Rows(0)("codpost"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)), 8))
			xelement.Add("""," & vbLf & "        ""state"": """"," & vbLf & "        ""instructions"": """"" & vbLf & "        }," & vbLf & "        ""contact"": {" & vbLf & "        ""name"": """)
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("contacto"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & "        ""email"": """)
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("email"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & "        ""telephone"": """)
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("telefone"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""" & vbLf & "        }" & vbLf & "        }," & vbLf & "        ""bookingParty"": {" & vbLf & "        ""address"": {" & vbLf & "        ""mdm"": """)
			xelement.Add(Funcoes.DSV_ClientID.Trim())
			xelement.Add("""" & vbLf & "        }," & vbLf & "        ""contact"": {" & vbLf & "        ""name"": """)
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("contacto"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & "        ""email"": """)
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("email"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""," & vbLf & "        ""telephone"": """)
			xelement.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(DDocCab.Rows(0)("telefone"), Nothing, "trim", New Object(-1) {}, Nothing, Nothing, Nothing)))
			xelement.Add("""" & vbLf & "        }" & vbLf & "        }" & vbLf & "        }," & vbLf & "        ""product"": {" & vbLf & "        ""name"": ""Road""" & vbLf & "        }," & vbLf & "        ""references"": [{" & vbLf & "        ""value"": """)
			xelement.Add(DDocPck.Rows(0)("NPEDIDO").ToString().Trim())
			xelement.Add("""," & vbLf & "        ""type"": ""INVOICING_REFERENCE""" & vbLf & "        }]," & vbLf & "        ""packages"": [")
			Dim requestBody As String = CStr(xelement)
			Dim StrPackages As String = ""
			Dim mvolid As Integer = 1
			Dim num As Integer = DDocPck.Rows.Count - 1
			For i As Integer = 0 To num
				Dim flag9 As Boolean = Operators.CompareString(DDocPck.Rows(i)("IDEMB").ToString().Trim(), "", False) = 0
				Dim mcidemb As String
				If flag9 Then
					mvolid += 1
					mcidemb = "Vol." + mvolid.ToString().Trim()
				Else
					mcidemb = DDocPck.Rows(i)("IDEMB").ToString().Trim()
				End If
				Dim obj4 As Object = DDocPck.Rows(i)("CODEMB")
				Dim flag10 As Boolean = Operators.ConditionalCompareObjectEqual(obj4, "EUR", False)
				Dim mcpktype As String
				If flag10 Then
					mcpktype = "EUR"
				Else
					flag10 = Operators.ConditionalCompareObjectEqual(obj4, "HPL", False)
					If flag10 Then
						mcpktype = "HPL"
					Else
						flag10 = Operators.ConditionalCompareObjectEqual(obj4, "CLL", False)
						If flag10 Then
							mcpktype = "CLL"
						Else
							flag10 = Operators.ConditionalCompareObjectEqual(obj4, "CTN", False)
							If flag10 Then
								mcpktype = "CTN"
							Else
								mcpktype = ""
							End If
						End If
					End If
				End If
				Dim flag11 As Boolean = Strings.Len(StrPackages.ToString().Trim()) > 0
				If flag11 Then
					StrPackages = StrPackages.ToString().Trim() + ","
				End If
				Dim pesoStr As String = DDocPck.Rows(i)("PESO").ToString().Trim().Replace(",", ".")
				Dim pesoDecimal As Double = Double.Parse(pesoStr, CultureInfo.InvariantCulture)
				Dim pesoArredondadoStr As String = Math.Ceiling(pesoDecimal).ToString()
				xelement = New XElement(XName.[Get]("string", ""))
				xelement.Add(StrPackages.ToString().Trim())
				xelement.Add(vbLf & "                    {" & vbLf & "                    ""packageType"": """)
				xelement.Add(mcpktype.ToString().Trim())
				xelement.Add("""," & vbLf & "                    ""quantity"": 1," & vbLf & "                    ""netWeight"": ")
				xelement.Add(pesoArredondadoStr.Trim())
				xelement.Add("," & vbLf & "                    ""totalWeight"": ")
				xelement.Add(pesoArredondadoStr.Trim())
				xelement.Add("," & vbLf & "                    ""length"": ")
				xelement.Add(DDocPck.Rows(i)("COMPRIMENTO").ToString().Trim().Replace(",", "."))
				xelement.Add("," & vbLf & "                    ""height"": ")
				xelement.Add(DDocPck.Rows(i)("ALTURA").ToString().Trim().Replace(",", "."))
				xelement.Add("," & vbLf & "                    ""width"": ")
				xelement.Add(DDocPck.Rows(i)("LARGURA").ToString().Trim().Replace(",", "."))
				xelement.Add("," & vbLf & "                    ""stackable"": ""STACKABLE""," & vbLf & "                    ""description"": """)
				xelement.Add(mcidemb.ToString().Trim())
				xelement.Add("""," & vbLf & "                    ""shippingMarks"": """)
				xelement.Add(DDocPck.Rows(i)("NPEDIDO").ToString().Trim())
				xelement.Add("""" & vbLf & "                    }")
				StrPackages = CStr(xelement)
			Next
			StrPackages += "]"
			xelement = New XElement(XName.[Get]("string", ""))
			xelement.Add(" " & vbLf & "        ""units"": {" & vbLf & "            ""dimension"": ""CM""," & vbLf & "            ""weight"": ""KG""," & vbLf & "            ""volume"": ""M3""," & vbLf & "            ""loadingSpace"": ""LM""," & vbLf & "            ""temperature"": ""C""" & vbLf & "            }")
			Dim StrUnits As String = CStr(xelement)
			requestBody = String.Concat(New String() {requestBody, StrPackages, ",", StrUnits, "}"})
			Dim postData2 As Byte() = Encoding.UTF8.GetBytes(requestBody)
			hwrequest2.GetRequestStream().Write(postData2, 0, postData2.Length)
			Dim hwresponse2 As HttpWebResponse = CType(hwrequest2.GetResponse(), HttpWebResponse)
			Dim flag12 As Boolean = hwresponse2.StatusCode = HttpStatusCode.OK
			If flag12 Then
				Dim responseStream2 As StreamReader = New StreamReader(hwresponse2.GetResponseStream())
				Dim responseData2 As String = responseStream2.ReadToEnd()
				Dim responseFromServer As String = "{""data"":" + responseData2 + "}"
				Dim obj2 As Object = RuntimeHelpers.GetObjectValue(JSON.ToDynamic(responseFromServer))
				Dim data2 As Object = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj2, Nothing, "data", New Object(-1) {}, Nothing, Nothing, Nothing))
				Dim status2 As String = Conversions.ToString(CInt(hwresponse2.StatusCode))
				Dim flag13 As Boolean = Conversions.ToDouble(status2.Trim()) <> 200.0
				If flag13 Then
					DTTSEXPD.Rows(0)("status") = False
					DTTSEXPD.Rows(0)("pdf") = ""
					DTTSEXPD.Rows(0)("numguia") = ""
					DTTSEXPD.Rows(0)("msg") = Operators.AddObject("Erro ", NewLateBinding.LateGet(NewLateBinding.LateGet(data2, Nothing, "message", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "Trim", New Object(-1) {}, Nothing, Nothing, Nothing))
				Else
					Dim result2 As Object = RuntimeHelpers.GetObjectValue(data2)
					DTTSEXPD.Rows(0)("pdf") = ""
					DTTSEXPD.Rows(0)("numguia") = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(result2, Nothing, "bookingId", New Object(-1) {}, Nothing, Nothing, Nothing))
					DTTSEXPD.Rows(0)("msg") = "Guia Registada"
					DTTSEXPD.Rows(0)("status") = True
				End If
			End If
		End If
		Return DTTSEXPD.Rows(0)
	End Function
<<<<<<< HEAD
>>>>>>> 528d691d6b2afe14f34e65688e96cda28026591a
    'End Function
=======

>>>>>>> 528d691d6b2afe14f34e65688e96cda28026591a

#End Region


End Class

