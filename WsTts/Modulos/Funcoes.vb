Imports System.Data
Imports System.Data.SqlClient
Imports System.DirectoryServices
Imports System.Globalization
Imports System.IO
Imports System.Management
Imports System.Management.Instrumentation
Imports System.Net
Imports System.Net.Mail
Imports System.Runtime.CompilerServices
Imports System.Web.Script.Serialization
Imports System.Xml



Module Funcoes

    '--------------- VARIÁVEIS ---------------
    Public logFile As StreamWriter
    Public Licenca As String = ConfigurationManager.AppSettings.Item("Licenca").ToString
    Public uKey As String = ConfigurationManager.AppSettings.Item("Key").ToString
    Public uIPs As String = ConfigurationManager.AppSettings.Item("IPs").ToString
    Public Produto As String = "TtsWebDesktop"
    Public uContador As Integer = 0
    Public uLogPath As String = ConfigurationSettings.AppSettings.Item("LogPath").ToString
    Public OnlyErrorLog As Boolean = IIf(ConfigurationSettings.AppSettings.Item("OnlyErrorLog").ToString.ToUpper.Trim = "TRUE", True, False)
    Public SendEmailError As Boolean = IIf(ConfigurationSettings.AppSettings.Item("SendEmailError").ToString.ToUpper.Trim = "TRUE", True, False)
    Public Sender As String = ConfigurationSettings.AppSettings.Item("Sender").ToString
    Public SmtpServer As String = ConfigurationSettings.AppSettings.Item("SmtpServer").ToString
    Public EmailServiceDesk As String = ConfigurationSettings.AppSettings.Item("EmailServiceDesk").ToString
    Public LoginServer As String = ConfigurationSettings.AppSettings.Item("LoginServer").ToString
    Public PassServer As String = ConfigurationSettings.AppSettings.Item("PassServer").ToString
    Public EmailSubject As String = ConfigurationSettings.AppSettings.Item("EmailSubject").ToString
    Public DPD_ClientID As String = ConfigurationManager.AppSettings.Item("DPD_ClientID").ToString
    Public DPD_ClientKey As String = ConfigurationManager.AppSettings.Item("DPD_ClientKey").ToString
    Public DPD_Password As String = ConfigurationManager.AppSettings.Item("DPD_Password").ToString
    Public DPD_SubAccount As String = ConfigurationManager.AppSettings.Item("DPD_SubAccount").ToString
    Public DPD_TokenUrl As String = ConfigurationManager.AppSettings.Item("DPD_TokenUrl").ToString
    Public DPD_Url As String = ConfigurationManager.AppSettings.Item("DPD_Url").ToString
    Public DPD_Username As String = ConfigurationManager.AppSettings.Item("DPD_Username").ToString
    Public DSV_BookingKey As String = ConfigurationManager.AppSettings.Item("DSV_BookingKey").ToString
    Public DSV_ClientID As String = ConfigurationManager.AppSettings.Item("DSV_ClientID").ToString
    Public DSV_ClientKey As String = ConfigurationManager.AppSettings.Item("DSV_ClientKey").ToString
    Public DSV_LabelKey As String = ConfigurationManager.AppSettings.Item("DSV_LabelKey").ToString
    Public DSV_Url As String = ConfigurationManager.AppSettings.Item("DSV_Url").ToString
    Public DSV_TokenUrl As String = ConfigurationManager.AppSettings.Item("DSV_TokenUrl").ToString

    '--------------- FUNÇÕES LOCAIS ---------------

    Public Function Autenticacao(ByVal Entidade As String) As String

        Dim DsPhc As DataSet = CriaDs()
        Dim LStop As Boolean = False

        Dim uQuery As String = "Select cast('' as nvarchar(MAX)) as token, cast('' as nvarchar(MAX)) as refreshtoken, cast(0 as numeric(10)) as expira, Cast('' as nvarchar(200)) as msg "
        Dim DTTSAUT As DataTable = SQL_ExecDT(uQuery, "DTTSAUT")

        If Entidade.Trim().ToUpper() = "DPD" Then

            If Len(DPD_Url.Trim()) = 0 Then
                DsPhc.Tables(0).Rows(0).Item("success") = False
                DsPhc.Tables(0).Rows(0).Item("message") = "Url DPD não preenchido nas configurações!"
                LStop = True
            End If

            If Len(DPD_TokenUrl.Trim()) = 0 And Not LStop Then
                DsPhc.Tables(0).Rows(0).Item("success") = False
                DsPhc.Tables(0).Rows(0).Item("message") = "Url Token DPD não preenchido nas configurações!"
                LStop = True
            End If

            If If Len(DPD_Username.Trim()) = 0 And Not LStop Then
                DsPhc.Tables(0).Rows(0).Item("success") = False
                DsPhc.Tables(0).Rows(0).Item("message") = "Username DPD não preenchido nas configurações!"
                LStop = True
            End If

            If Len(DPD_Password.Trim()) = 0 And Not LStop Then
                DsPhc.Tables(0).Rows(0).Item("success") = False
                DsPhc.Tables(0).Rows(0).Item("message") = "Password DPD não preenchido nas configurações!"
                LStop = True
            End If

            If Len(DPD_ClientID.Trim()) = 0 And Not LStop Then
                DsPhc.Tables(0).Rows(0).Item("success") = False
                DsPhc.Tables(0).Rows(0).Item("message") = "ID do cliente DPD não preenchido nas configurações!"
                LStop = True
            End If

            If Len(DPD_ClientKey.Trim()) = 0 And Not LStop Then
                DsPhc.Tables(0).Rows(0).Item("success") = False
                DsPhc.Tables(0).Rows(0).Item("message") = "Key de cliente DPD não preenchido nas configurações!"
                LStop = True
            End If

            If Not LStop Then
                GetToken(DTTSAUT.Rows(0), DPD_TokenUrl.Trim(), DPD_Username.Trim(), DPD_Password.Trim(), DPD_ClientID.Trim(), DPD_ClientKey.Trim())
                Dim token As String = DTTSAUT.Rows(0).Item("token").ToString().Trim()
                Dim msg As String = DTTSAUT.Rows(0).Item("msg").ToString().Trim()
                Dim flag9 As Boolean = 

                If DTTSAUT.Rows(0)("msg").ToString().Trim() = "Token atribuído" Or DTTSAUT.Rows(0)("msg").ToString().Trim() = "Token actualizado" Then
                    DsPhc.Tables(0).Rows(0).Item("success") = True
                    DsPhc.Tables(0).Rows(0).Item("message") = "Bearer " + token
                Else
                    DsPhc.Tables(0).Rows(0).Item("success") = False
                    DsPhc.Tables(0).Rows(0).Item("message") = DTTSAUT.Rows(0)("msg").ToString().Trim()
                End If
            End If

        End If


        If Entidade.Trim().ToUpper() = "DSV" Then

            If Len(DSV_ClientKey.Trim) = 0 Then
                DsPhc.Tables(0).Rows(0).Item("success") = False
                DsPhc.Tables(0).Rows(0).Item("message") = "ID do cliente DSV não preenchido nas configurações!"
                LStop = True
            End If

            If Len(DSV_ClientKey.Trim) = 0 And LStop = False Then
                DsPhc.Tables(0).Rows(0).Item("success") = False
                DsPhc.Tables(0).Rows(0).Item("message") = "Client Key DSV não preenchido nas configurações!"
                LStop = True
            End If

            If Len(DSV_BookingKey.Trim) = 0 And LStop = False Then
                DsPhc.Tables(0).Rows(0).Item("success") = False
                DsPhc.Tables(0).Rows(0).Item("message") = "Booking Key DSV não preenchido nas configurações!"
                LStop = True
            End If

            If Len(DSV_LabelKey.Trim) = 0 And LStop = False Then
                DsPhc.Tables(0).Rows(0).Item("success") = False
                DsPhc.Tables(0).Rows(0).Item("message") = "Label Key DSV não preenchido nas configurações!"
                LStop = True
            End If

            If Len(DSV_Url.Trim) = 0 And LStop = False Then
                DsPhc.Tables(0).Rows(0).Item("success") = False
                DsPhc.Tables(0).Rows(0).Item("message") = "Url DSV não preenchido nas configurações!"
                LStop = True
            End If

            If Len(DSV_TokenUrl.Trim) = 0 And LStop = False Then
                DsPhc.Tables(0).Rows(0).Item("success") = False
                DsPhc.Tables(0).Rows(0).Item("message") = "Token Url DSV não preenchido nas configurações!"
                LStop = True
            End If

            If LStop = False Then
                DsPhc.Tables(0).Rows(0).Item("success") = True
                DsPhc.Tables(0).Rows(0).Item("message") = "Basic " + DSV_ClientKey.ToString().Trim()
            End If

        End If

        Return DsPhc.Tables(0).Rows(0).Item("message")

    End Function


    Public Function GetToken(ByVal DTTSAUT As DataRow, ByVal UrlLogin As String, ByVal Username As String, ByVal Password As String, ByVal client_id As String, ByVal client_secret As String) As DataRow
        Dim responseFromServer As String = ""
        Dim requestBody As String = ""
        Dim EndPoint As String = UrlLogin

        'GuardaLog("TOKEN", EndPoint.Trim, "")

        Try

            System.Net.ServicePointManager.SecurityProtocol = DirectCast(3072, SecurityProtocolType)
            Dim hwrequest As Net.HttpWebRequest = Net.WebRequest.Create(EndPoint)
            Dim uri As Uri = New Uri(EndPoint)
            hwrequest.Timeout = 60000
            hwrequest.Method = "POST"
            hwrequest.ContentType = "application/json"
            hwrequest.PreAuthenticate = True
            hwrequest.AuthenticationLevel = Net.Security.AuthenticationLevel.MutualAuthRequired

            requestBody = <string>
{
"username":"<%= Username.Trim %>",
"password":"<%= Password.Trim %>",
"client_id":"<%= client_id.Trim %>", 
"client_secret":"<%= client_secret.Trim %>",
"grant_type":"password"
}
</string>

            'GuardaLog("TOKEN", requestBody.Trim, "")

            ' Configuração do pedido
            'Dim hwrequest As Net.HttpWebRequest = CType(Net.WebRequest.Create(EndPoint), Net.HttpWebRequest)
            'hwrequest.Timeout = 60000
            'hwrequest.Method = "POST"
            'hwrequest.ContentType = "application/x-www-form-urlencoded"

            ' Corpo da requisição
            'requestBody = "username=" & Username.Trim() & "&password=" & Password.Trim() & "&client_id=" & client_id.Trim() & "&client_secret=" & client_secret.Trim() & "&grant_type=password"
            'GuardaLog("URL", requestBody, "")

            'Using hwresponse As Net.HttpWebResponse = CType(hwrequest.GetResponse(), Net.HttpWebResponse)
            '    If hwresponse.StatusCode = Net.HttpStatusCode.OK Then
            '        Using responseStream As IO.StreamReader = New IO.StreamReader(hwresponse.GetResponseStream())
            '            Dim responseData As String = responseStream.ReadToEnd()
            '            responseFromServer = "{{""data"":{" & responseData & "}}}"
            '        End Using


            ' Obter resposta do servidor
            Dim postData() As Byte = Encoding.UTF8.GetBytes(requestBody)
            hwrequest.GetRequestStream().Write(postData, 0, postData.Length)
            Dim hwresponse As Net.HttpWebResponse = hwrequest.GetResponse()
            Dim responseData As String = ""

            If hwresponse.StatusCode = Net.HttpStatusCode.OK Then
                Dim responseStream As IO.StreamReader = New IO.StreamReader(hwresponse.GetResponseStream())
                responseData = responseStream.ReadToEnd()

                responseFromServer = "{""data"":" + responseData + "}"

                ' Processar resposta JSON
                Dim obj As Object = fastJSON.JSON.ToDynamic(responseFromServer)
                Dim data As Object = obj.data
                Dim status As String = data.status_code.ToString()

                If status.Trim() <> "200" Then
                    DTTSAUT("token") = ""
                    DTTSAUT("refreshtoken") = ""
                    DTTSAUT("expira") = 0
                    DTTSAUT("msg") = "Erro: {" & data.message.Trim() & "}"
                Else
                    Dim result As Object = data.result
                    DTTSAUT("token") = result.access_token
                    DTTSAUT("refreshtoken") = result.refresh_token
                    DTTSAUT("expira") = result.expires_in
                    DTTSAUT("msg") = "Token atribuído"
                End If
            End If

        Catch ex As Exception
            DTTSAUT("msg") = "Erro ao obter token: {" & ex.Message & "}"
        End Try

        Return DTTSAUT
    End Function


    Public Function RegistaPedidoArmazem(ByVal Entidade As String, ByVal Token As String, ByVal Stamp As String, ByVal Origem As String) As DataRow

        Dim responseFromServer As String = ""
        Dim requestBody As String = ""
        Dim Erro As Boolean = False
        Dim uQueryCab As String
        Dim uQueryLin As String
        Dim uQueryPck As String
        Dim semerro As Boolean = True

        If Origem.Trim.ToUpper = "BO" Then

            uQueryCab = "Select bo.ndos, bo.obrano, bo.nome, bo.ncont, bo2.morada, bo2.email, bo2.local, bo2.codpost, 'PT' codpais from BO (nolock) inner join BO2 (nolock) on BO2.bo2stamp = bo.bostamp where bostamp = '" + Stamp.Trim + "'"

            uQueryLin = "Select * from BI (nolock) where bostamp = '" + Stamp.Trim + "' and bi.u_qttpick > 0 "

        End If

        Dim mchar As String = "<"

        ''GuardaLog("DDOCCAB", uQueryCab, "")
        ''GuardaLog("DSV", uQueryPck, "")

        Dim DDocCab As DataTable = SQL_ExecDT(uQueryCab, "DDocCab")
        Dim DDocLin As DataTable = SQL_ExecDT(uQueryLin, "DDocLin")

        Dim uQuery As String = "Select cast(0 as bit) status, Cast('' as nvarchar(100)) as DocID, Cast('' as nvarchar(100)) as PHCDocID, Cast('' as nvarchar(200)) as msg "

        Dim DTTSEXPD As DataTable = SQL_ExecDT(uQuery, "DTTSEXPD")

        If Entidade.Trim.ToUpper = "GOLOGISTICS" Then

            'Try
            Dim URL As String = GoLogistics_Url.Trim + "CreateOrder"

            'GuardaLog("DPD", URL.Trim, "")

            Dim EndPoint As String = URL.Trim
            System.Net.ServicePointManager.SecurityProtocol = DirectCast(3072, SecurityProtocolType)
            Dim hwrequest As Net.HttpWebRequest = Net.WebRequest.Create(EndPoint)
            Dim uri As Uri = New Uri(EndPoint)
            hwrequest.Timeout = 60000
            hwrequest.Method = "POST"
            hwrequest.ContentType = "application/json"
            hwrequest.Headers.Add("MP-APIKEY", Token.Trim)
            hwrequest.PreAuthenticate = True
            hwrequest.AuthenticationLevel = Net.Security.AuthenticationLevel.MutualAuthRequired


            'GuardaLog("DPD", Account.Trim, "")

            requestBody = <string>{
  "DestinationOrderId": "",
  "OriginOrderId": "<%= Origem.Trim & Left(DDocCab.Rows(0).Item("ndos").ToString.Trim, 10) & "-" & Left(DDocCab.Rows(0).Item("obrano").ToString.Trim, 10) %>",
  "OriginOrderName": "<%= Left(DDocCab.Rows(0).Item("marca").trim, 30) %>",
  "Description": "",
  "OriginClientId": "CLI-<%= Left(DDocCab.Rows(0).Item("ncont").trim, 30) %>",
  "ClientName": "<%= Left(DDocCab.Rows(0).Item("nome").trim, 60) %>",
  "ClientEmail": "<%= Left(DDocCab.Rows(0).Item("email").trim, 100) %>",
  "CreatedDate": "<%= Today.ToString.Trim %>",
  "UpdatedDate":  "<%= Today.ToString.Trim %>",
  "PaymentStatus": "Pago",
  "DeliveryStatus": "Pendente",
  "DeliveryMethod": "",
  "DeliveryAddress": {
    "Name": "<%= Left(DDocCab.Rows(0).Item("nome").trim, 60) %>",
    "AddressLine1": "<%= Left(DDocCab.Rows(0).Item("morada").trim, 60) %>",
    "AddressLine2": "",
    "City": "<%= Left(DDocCab.Rows(0).Item("local").trim, 20) %>",
    "State": "<%= Left(DDocCab.Rows(0).Item("local").trim, 20) %>",
    "Country": "<%= Left(DDocCab.Rows(0).Item("codpais").trim, 2) %>",
    "PostalCode": "<%= Left(DDocCab.Rows(0).Item("codpost").trim, 9) %>",
    "Phone": "<%= Left(DDocCab.Rows(0).Item("telefone").trim, 20) %>",
    "Email": "<%= Left(DDocCab.Rows(0).Item("email").trim, 100) %>",
  },
  "Items": [
    {
      "OriginProductId": "<%= Left(DDocLin.Rows(0).Item("ref").trim, 18) %>",
      "ProductName": "<%= Left(DDocLin.Rows(0).Item("design").trim, 55) %>",
      "Quantity": <%= Left(DDocLin.Rows(0).Item("qtt").ToString.Trim, 55) %>
    }
  ]
}
</string>

            GuardaLog("GOLOGITCS", requestBody, "")

            Dim postData() As Byte = Encoding.UTF8.GetBytes(requestBody)
            hwrequest.GetRequestStream().Write(postData, 0, postData.Length)
            Dim hwresponse As Net.HttpWebResponse = hwrequest.GetResponse()
            Dim responseData As String = ""

            If hwresponse.StatusCode = Net.HttpStatusCode.OK Then

                Dim responseStream As IO.StreamReader = New IO.StreamReader(hwresponse.GetResponseStream())
                responseData = responseStream.ReadToEnd()

                responseFromServer = "{""data"":" + responseData + "}"

                'GuardaLog("DPD", responseFromServer, "")

                Dim obj As Object = fastJSON.JSON.ToDynamic(responseFromServer)
                Dim data As Object = obj.data
                Dim status As String = data.status_code.ToString

                If status.Trim <> 200 Then

                    DTTSEXPD.Rows(0).Item("status") = False
                    DTTSEXPD.Rows(0).Item("DocID") = ""
                    DTTSEXPD.Rows(0).Item("PHCDocID") = ""
                    DTTSEXPD.Rows(0).Item("msg") = "Erro " + data.message.Trim

                Else

                    Dim result As Object = data.result
                    DTTSEXPD.Rows(0).Item("pdf") = result.DestinationOrderId
                    DTTSEXPD.Rows(0).Item("numguia") = result.OriginOrderId
                    DTTSEXPD.Rows(0).Item("status") = True
                    DTTSEXPD.Rows(0).Item("msg") = data.message.Trim

                End If
            End If

        End If

        'GuardaLog("STATUS", DTTSEXPD.Rows(0).Item("status").ToString, "")
        'GuardaLog("MESSAGE", DTTSEXPD.Rows(0).Item("msg"), "")

        Return DTTSEXPD.Rows(0)

    End Function


    Function TrataStringJson(ByVal StrIni As String, ByVal StrFim As String, ByVal Data As String) As String
        Dim uInicio As Integer = 0
        Dim encontrouVirg As Boolean = False
        Dim oldChar As String = ""
        Dim x As Integer = Len(Data.Trim) - 1
        Dim i As Integer = 0

        While i < x
            If Not encontrouVirg Then
                If Data.Substring(i, 1) = StrIni Then
                    encontrouVirg = True
                    uInicio = i
                End If
            Else
                If Data.Substring(i, 1) = StrFim Then
                    Data = Data.Remove(uInicio + 1, i - uInicio - 1)
                    x = x - (i - uInicio - 1)
                    encontrouVirg = False
                    uInicio = 0
                Else
                    If Data.Substring(i, 1) <> " " And Data.Substring(i, 1) <> vbCr And Data.Substring(i, 1) <> vbCrLf And Data.Substring(i, 1) <> vbLf _
                        And Data.Substring(i, 1) <> Chr(10) And Data.Substring(i, 1) <> Chr(13) Then
                        encontrouVirg = False
                        uInicio = 0
                    End If
                End If
            End If
            i = i + 1
        End While

        Return Data
    End Function

    Function CorrigeStringJson(ByVal Dados As String, ByVal nome As String) As String
        Dados = Dados.Replace(Chr(34) & " :", Chr(34) & ":")

        Dados = TrataStringJson("{", Chr(34), Dados)
        Dados = TrataStringJson("{", vbCr, Dados)
        Dados = TrataStringJson("{", vbCrLf, Dados)
        Dados = TrataStringJson("{", vbLf, Dados)
        Dados = TrataStringJson("{", Chr(10), Dados)
        Dados = TrataStringJson("{", Chr(13), Dados)
        Dados = TrataStringJson(Chr(34), "}", Dados)
        Dados = TrataStringJson(vbCr, "}", Dados)
        Dados = TrataStringJson(vbCrLf, "}", Dados)
        Dados = TrataStringJson(vbLf, "}", Dados)
        Dados = TrataStringJson(Chr(10), "}", Dados)
        Dados = TrataStringJson(Chr(13), "}", Dados)

        Dados = TrataStringJson(Chr(34), "}", Dados)
        Dados = TrataStringJson("{", nome, Dados)
        Dados = TrataStringJson(Chr(34), ":", Dados)
        Dados = TrataStringJson(":", "[", Dados)
        Dados = TrataStringJson("}", ",", Dados)
        Dados = TrataStringJson(",", "{", Dados)
        Dados = TrataStringJson(",", Chr(34), Dados)

        Dados = TrataStringJson(",", Chr(34), Dados)

        Dados = Dados.Replace("{" & nome & ":[", "").Replace("[", "").Replace("]", "")
        Dados = Dados.Replace("{" & Chr(34) & nome & Chr(34) & ":", "").Replace("}}", "}")

        Return Dados
    End Function

    Function ConvertJSONToDataTable(jsonString As String) As DataTable

        jsonString = TrataStringJson("}", ",", jsonString)
        jsonString = TrataStringJson(",", "{", jsonString)
        jsonString = TrataStringJson(",", Chr(34), jsonString)

        Dim dt As New DataTable
        'strip out bad characters
        Dim jsonParts As String() = jsonString.Replace("{" & Chr(34) & "data" & Chr(34) & ":[{", "{{").Replace("[", "").Replace("]", "").Split("},{")

        'hold column names
        Dim dtColumns As New List(Of String)

        'get columns
        For Each jp As String In jsonParts
            jp = jp.Replace("{", "").Replace("}", "")
            If jp.Length = 0 Then
                Exit For
            End If
            'only loop thru once to get column names
            Dim propData As String() = jp.Replace("{", "").Replace("}", "").Trim.Split(New String() {"," & Chr(34)}, StringSplitOptions.RemoveEmptyEntries)
            For Each rowData As String In propData
                Try
                    Dim idx As Integer = rowData.IndexOf(":")
                    Dim n As String = rowData.Substring(0, idx - 1).Trim
                    Dim v As String = rowData.Substring(idx + 1)
                    If Not dtColumns.Contains(n) Then
                        dtColumns.Add(n.Replace("""", ""))
                    End If
                Catch ex As Exception
                    Throw New Exception(String.Format("Error Parsing Column Name : {0}", rowData))
                End Try

            Next
            Exit For
        Next

        'build dt
        For Each c As String In dtColumns
            dt.Columns.Add(c)
        Next
        'get table data
        For Each jp As String In jsonParts
            If jp.Length = 0 Then
                Exit For
            End If
            Dim propData As String() = jp.Replace("{", "").Replace("}", "").Trim.Split(New String() {"," & Chr(34)}, StringSplitOptions.RemoveEmptyEntries)
            Dim nr As DataRow = dt.NewRow
            For Each rowData As String In propData
                Try
                    Dim idx As Integer = rowData.IndexOf(":")
                    Dim aspas As Integer = rowData.IndexOf("""")
                    Dim n As String = rowData.Substring(0, idx - 1).Replace("""", "").Trim
                    Dim v As String = ""
                    If aspas < 0 Then
                        v = rowData.Substring(idx + 1).Trim
                    Else
                        v = rowData.Substring(idx + 1).Trim
                    End If
                    nr(n) = ReformatCSVString(v)
                    dt.Rows.Add(nr)
                Catch ex As Exception
                    Continue For
                End Try

            Next
        Next
        Return dt
    End Function

    Function ReformatCSVString(ByVal strInput As String) As String
        Dim strOutput As String = ""

        ' Replace accented characters
        strInput = strInput.Replace("""", "")
        strInput = strInput.Replace("\/", "/")
        strInput = strInput.Replace("\u00ba", "º")
        strInput = strInput.Replace("\u00c0", "À")
        strInput = strInput.Replace("\u00c1", "Á")
        strInput = strInput.Replace("\u00c2", "Â")
        strInput = strInput.Replace("\u00c3", "Ã")
        strInput = strInput.Replace("\u00c4", "Ä")
        strInput = strInput.Replace("\u00c5", "Å")
        strInput = strInput.Replace("\u00c6", "Æ")
        strInput = strInput.Replace("\u00c7", "Ç")
        strInput = strInput.Replace("\u00c8", "È")
        strInput = strInput.Replace("\u00c9", "É")
        strInput = strInput.Replace("\u00ca", "Ê")
        strInput = strInput.Replace("\u00cb", "Ë")
        strInput = strInput.Replace("\u00cc", "Ì")
        strInput = strInput.Replace("\u00cd", "Í")
        strInput = strInput.Replace("\u00ce", "Î")
        strInput = strInput.Replace("\u00cf", "Ï")
        strInput = strInput.Replace("\u00d1", "Ñ")
        strInput = strInput.Replace("\u00d2", "Ò")
        strInput = strInput.Replace("\u00d3", "Ó")
        strInput = strInput.Replace("\u00d4", "Ô")
        strInput = strInput.Replace("\u00d5", "Õ")
        strInput = strInput.Replace("\u00d6", "Ö")
        strInput = strInput.Replace("\u00d8", "Ø")
        strInput = strInput.Replace("\u00d9", "Ù")
        strInput = strInput.Replace("\u00da", "Ú")
        strInput = strInput.Replace("\u00db", "Û")
        strInput = strInput.Replace("\u00dc", "Ü")
        strInput = strInput.Replace("\u00dd", "Ý")

        ' Now lower case accents
        strInput = strInput.Replace("\u00df", "ß")
        strInput = strInput.Replace("\u00e0", "à")
        strInput = strInput.Replace("\u00e1", "á")
        strInput = strInput.Replace("\u00e2", "â")
        strInput = strInput.Replace("\u00e3", "ã")
        strInput = strInput.Replace("\u00e4", "ä")
        strInput = strInput.Replace("\u00e5", "å")
        strInput = strInput.Replace("\u00e6", "æ")
        strInput = strInput.Replace("\u00e7", "ç")
        strInput = strInput.Replace("\u00e8", "è")
        strInput = strInput.Replace("\u00e9", "é")
        strInput = strInput.Replace("\u00ea", "ê")
        strInput = strInput.Replace("\u00eb", "ë")
        strInput = strInput.Replace("\u00ec", "ì")
        strInput = strInput.Replace("\u00ed", "í")
        strInput = strInput.Replace("\u00ee", "î")
        strInput = strInput.Replace("\u00ef", "ï")
        strInput = strInput.Replace("\u00f0", "ð")
        strInput = strInput.Replace("\u00f1", "ñ")
        strInput = strInput.Replace("\u00f2", "ò")
        strInput = strInput.Replace("\u00f3", "ó")
        strInput = strInput.Replace("\u00f4", "ô")
        strInput = strInput.Replace("\u00f5", "õ")
        strInput = strInput.Replace("\u00f6", "ö")
        strInput = strInput.Replace("\u00f8", "ø")
        strInput = strInput.Replace("\u00f9", "ù")
        strInput = strInput.Replace("\u00fa", "ú")
        strInput = strInput.Replace("\u00fb", "û")
        strInput = strInput.Replace("\u00fc", "ü")
        strInput = strInput.Replace("\u00fd", "ý")
        strInput = strInput.Replace("\u00ff", "ÿ")

        strOutput = strInput
        Return strOutput

    End Function

    Public Function CriaDs() As DataSet

        Dim result As DataTable
        Dim DsPhc As DataSet
        Dim uErro As Boolean = True
        Dim MensagemErro As String = ""
        Dim MensagemErroServidor As String = ""

        DsPhc = New DataSet("DsPhc")
        result = New DataTable("result")
        Dim success As DataColumn = New DataColumn("success", Type.GetType("System.Boolean"))
        Dim message As DataColumn = New DataColumn("message", Type.GetType("System.String"))
        result.Columns.Add(success)
        result.Columns.Add(message)
        result.Rows.Add()
        result.Rows(0).Item("success") = True
        result.Rows(0).Item("message") = ""

        DsPhc.Tables.Add(result)

        Return DsPhc
    End Function

    Public Function CriaDsPhc() As DataSet

        Dim DsResult = New DataSet("DsResult")
        Dim uErro As Boolean = True
        Dim MensagemErro As String = ""
        Dim MensagemErroServidor As String = ""

        DsResult = New DataSet("DsPhc")
        Dim TbAlertas = New DataTable("TbAlertas")
        TbAlertas.Columns.Add("Tipo")
        TbAlertas.Columns.Add("Status")
        TbAlertas.Columns.Add("Message")
        TbAlertas.Rows.Add()
        TbAlertas.Rows(0).Item("Tipo") = "0"
        TbAlertas.Rows(0).Item("Status") = "Success"
        TbAlertas.Rows(0).Item("Message") = "Pedido Concluído"

        DsResult.Tables.Add(TbAlertas)

        Return DsResult
    End Function

    Public Function ValidaAcesso(ByVal RemoteIp As String, ByVal Key As String) As String

        If uIPs.ToLower.IndexOf(RemoteIp.ToLower.Trim) >= 0 Or RemoteIp = "::1" Then
            If ValidaLicenca() = False Then
                GuardaLog("ValidaAcesso", "Licença inválida!! (pedir licença para o código :" & getSerialHdd().Trim & ", Produto: " & Produto & ")", "")
                Return "#ERRO:Licença inválida!! (pedir licença para o código :" & getSerialHdd().Trim & ", Produto: " & Produto & ")"
            Else
                If ValidaKey(Key) = False Then
                    GuardaLog("ValidaAcesso", "ValidaKey:" & Key, "")
                    Return "#ERRO:Não autorizado!!"
                Else
                    Return ""
                End If
            End If
        Else
            GuardaLog("ValidaAcesso", "Remote Ip -> " & RemoteIp, "")
            Return "#ERRO:Não autorizado!!"
        End If
    End Function

    Public Function log(ByVal Erro As Boolean, ByVal Msg As String) As Boolean

        logFile = New StreamWriter(uLogPath.Trim & "WsTts.log", True)
        Dim uMsgLog = ""
        If Erro = True Then
            uMsgLog = "#ERRO# -> " & Msg & " -> " & DateTime.Now
            logFile.WriteLine(uMsgLog)
            logFile.Flush()

            logFile.WriteLine("Envia email -> " & SendEmailError.ToString & " -> " & DateTime.Now)
            logFile.Flush()

            If SendEmailError = True Then
                If EnviaMail(Sender, EmailServiceDesk, "", EmailSubject & " YesSinc Error", uMsgLog, "") = False Then
                    uMsgLog = "#ERRO# -> Erro ao tentar enviar email -> " & DateTime.Now
                    logFile.WriteLine(uMsgLog)
                    logFile.Flush()
                End If
            End If

        Else
            If OnlyErrorLog = False Then
                uMsgLog = Msg & " -> " & DateTime.Now
                logFile.WriteLine(uMsgLog)
                logFile.Flush()
            End If
        End If
        logFile.Close()
        Return True
    End Function

    Function EnviaMail(ByVal EDe As String, ByVal EPara As String, ByVal ECC As String, ByVal EAssunto As String, ByVal ETexto As String, ByVal EAnexos As String) As Boolean
        Dim ConnSettings As New System.Configuration.AppSettingsReader

        Dim uServidorSMTP As String = ConfigurationManager.AppSettings.Item("SmtpServer").ToString
        Dim uLoginServidor As String = ConfigurationManager.AppSettings.Item("LoginServer").ToString
        Dim uPassServidor As String = ConfigurationManager.AppSettings.Item("PassServer").ToString

        'send the email 
        Dim debuggerto As String = ""
        Dim debuggertoserver As String = ""
        Dim debuggertologin As String = ""
        Dim debuggertopass As String = ""
        Dim uErro As Boolean = False

        Try
            Dim insMail As New MailMessage()
            Dim smtp As Net.Mail.SmtpClient = New Net.Mail.SmtpClient(uServidorSMTP)

            With insMail
                .From = New MailAddress(EDe)
                .To.Add(EPara)
                .Subject = EAssunto
                .Body = ETexto
                .IsBodyHtml = True
                If (Not ECC = "") Then
                    .CC.Add(ECC)
                End If
                If Not EAnexos.Equals(String.Empty) Then
                    Dim strFile As String
                    Dim strAttach() As String = EAnexos.Split(";")
                    For Each strFile In strAttach
                        .Attachments.Add(New Net.Mail.Attachment(strFile.Trim()))
                    Next
                End If
            End With

            smtp.Credentials = New System.Net.NetworkCredential(uLoginServidor, uPassServidor)
            smtp.Send(insMail)

        Catch e As Exception
            'Console.WriteLine(e.Message)
            uErro = True
        End Try

        Return uErro
    End Function

    Public Function Proper(ByVal uStringEnt As String) As String
        ' Função para devolver a primeira letra maiúscula e as restantes minúsculas

        uStringEnt = uStringEnt.Trim

        If Len(uStringEnt) > 1 Then
            uStringEnt = uStringEnt.Substring(0, 1).ToUpper & uStringEnt.Substring(1, Len(uStringEnt) - 1).ToLower
        Else
            uStringEnt = uStringEnt.ToUpper
        End If

        Return uStringEnt

    End Function

    Private Function RandomString(ByVal size As Integer) As String
        ' Função para criar String unica

        Dim uStringR As String = ""
        Dim random As New Random()
        Dim ch As Char
        Dim i As Integer
        For i = 0 To size - 1
            ch = Convert.ToChar(Convert.ToInt32((26 * random.NextDouble() + 65)))
            uStringR = uStringR & ch
        Next

        If uContador > 9999 Then
            uContador = 0
        End If
        uContador = uContador + 1

        Return uContador.ToString.Trim + uStringR
    End Function

    Public Function u_stamp(sUtilizador) As String
        ' Função para criar chave unica
        Dim uAux As String

        uAux = RandomString(5).Trim & sUtilizador.Trim & Date.Now.Millisecond.ToString.Trim & Date.Now.Year.ToString.Trim & Date.Now.Month.ToString.Trim & Date.Now.Day.ToString.Trim & Date.Now.Minute.ToString.Trim & Date.Now.Second.ToString.Trim

        If uAux.Length > 25 Then
            uAux = uAux.Substring(0, 25)
        End If

        Return uAux

    End Function

    Function Dtos(ByVal uData As Date) As String
        'Função que devolve data no formato aaaammdd

        If IsDBNull(uData) Then
            Return "19000101"
        End If

        Dim uDia, uMes, uAno As String
        uDia = Str(DatePart(DateInterval.Day, uData))
        uMes = Str(DatePart(DateInterval.Month, uData))
        uAno = Str(DatePart(DateInterval.Year, uData))

        Return LTrim(uAno) & Right("00" & LTrim(uMes), 2) & Right("00" & LTrim(uDia), 2)
    End Function

    Function Time() As String
        'Função que as horas actuais no fomato hh:mm:ss

        Dim uHora, uMin, uSec As String
        uHora = Str(DatePart(DateInterval.Hour, Now))
        uMin = Str(DatePart(DateInterval.Minute, Now))
        uSec = Str(DatePart(DateInterval.Second, Now))

        Return Right("00" & LTrim(uHora), 2) & ":" & Right("00" + LTrim(uMin), 2) & ":" & Right("00" + LTrim(uSec), 2)
    End Function

    Public Function DsToStringAsXml(ds As DataSet, NumTab As Integer) As String
        Dim sw As New StringWriter()
        ds.Tables(NumTab).WriteXml(sw, XmlWriteMode.WriteSchema)
        Dim s As String = sw.ToString()
        Return s
    End Function

    Public Function ConvertDatatableToJSON(ByVal dt As DataTable) As String
        ' output looks like:
        ' {"tablename":[{"fld1":"value1","fld2":"value2"},{"fld1":"value1","fld2":"value2"}]} 
        Dim rowsep As String = ""
        Dim sb As New StringBuilder()
        If dt.TableName <> "result" Then
            sb.Append("""" + dt.TableName + """:[{")
        End If

        For Each row As DataRow In dt.Rows
            Dim fldsep As String = String.Empty

            sb.Append(rowsep)
            For Each col As DataColumn In dt.Columns

                Dim uTipo As Type = col.DataType

                If uTipo.Name.ToString.ToUpper = "INTEGER" Or uTipo.Name.ToString.ToUpper = "INT32" Or uTipo.Name.ToString.ToUpper = "DECIMAL" Then
                    sb.AppendFormat("{0}""{1}"":{2}",
                                    fldsep,
                                    col.ColumnName,
                                    row(col).ToString().Trim.Replace(Chr(34), "").Replace(",", "."))
                Else
                    If uTipo.Name.ToString.ToUpper = "DATETIME" Then
                        sb.AppendFormat("{0}""{1}"":""{2}""",
                                        fldsep,
                                        col.ColumnName,
                                        row(col).ToString().Trim.Substring(0, 10).Replace("\", "/").Replace(Chr(34), "&#0034;").Replace(vbCrLf, "\n").Replace(vbCr, "\r").Replace(Chr(10), "\n").Replace(Chr(13), "\n").Replace(vbTab, "\t").Replace(vbBack, "\b").Replace(vbFormFeed, "\f"))
                    Else
                        If uTipo.Name.ToString.ToUpper = "BOOLEAN" Then
                            sb.AppendFormat("{0}""{1}"":{2}",
                                            fldsep,
                                            col.ColumnName,
                                            row(col).ToString().ToLower)
                        Else
                            Dim unicodeValues As String = row(col).ToString().Trim()
                            If unicodeValues.IndexOf("{""") = 0 Or unicodeValues.IndexOf("[") = 0 Then
                                'unicodeValues = System.Uri.EscapeDataString(unicodeValues)
                                'unicodeValues = unicodeValues.Replace("%7B", "{")
                                'unicodeValues = unicodeValues.Replace("%22", """")
                                'unicodeValues = unicodeValues.Replace("%3A", ":")
                                'unicodeValues = unicodeValues.Replace("%2C", ",")
                                'unicodeValues = unicodeValues.Replace("%7D", "}")
                                'unicodeValues = unicodeValues.Replace("%5B", "[")
                                'unicodeValues = unicodeValues.Replace("%5D", "]")
                                sb.AppendFormat("{0}""{1}"":{2}",
                                                fldsep,
                                                col.ColumnName, unicodeValues)
                            Else
                                'unicodeValues = System.Uri.EscapeDataString(unicodeValues)
                                sb.AppendFormat("{0}""{1}"":""{2}""",
                                               fldsep,
                                              col.ColumnName, unicodeValues.Trim.Replace("\", "/").Replace(vbCrLf, "\n").Replace(vbCr, "\r").Replace(Chr(10), "\n").Replace(Chr(13), "\n").Replace(vbTab, "\t").Replace(vbBack, "\b").Replace(vbFormFeed, "\f")) '
                            End If
                        End If
                    End If

                End If


                fldsep = ","
            Next
            sb.Append("")
            rowsep = "},{"
        Next
        If dt.TableName <> "result" Then
            sb.Append("}]")
        End If

        ConvertDatatableToJSON = sb.ToString()
    End Function

    Public Function ConvertDatatableToJSONFimLinha(ByVal dt As DataTable) As String
        ' output looks like:
        ' {"tablename":[{"fld1":"value1","fld2":"value2"},{"fld1":"value1","fld2":"value2"}]} 
        Dim rowsep As String = "{"
        Dim sb As New StringBuilder(String.Format("""{0}"":[", dt.TableName))

        For Each row As DataRow In dt.Rows
            Dim fldsep As String = String.Empty

            sb.Append(rowsep)
            For Each col As DataColumn In dt.Columns

                Dim uTipo As Type = col.DataType

                If uTipo.Name.ToString.ToUpper = "INTEGER" Or uTipo.Name.ToString.ToUpper = "INT32" Then
                    sb.AppendFormat("{0}""{1}"":{2}",
                                                   fldsep,
                                                   col.ColumnName,
                                                   row(col).ToString().Trim)
                Else
                    sb.AppendFormat("{0}""{1}"":""{2}""",
                                fldsep,
                                col.ColumnName,
                                row(col).ToString().Trim)
                End If

                fldsep = ","
            Next
            sb.Append("")
            rowsep = "},{"
        Next
        sb.Append("}]")

        ConvertDatatableToJSONFimLinha = sb.ToString()
    End Function

    Public Function DataSetToJSON(ByVal ds As DataSet) As String
        ' output looks like:
        Dim sb As New StringBuilder("{")
        Dim tblsep As String = String.Empty

        For Each dt In ds.Tables
            sb.Append(tblsep)
            sb.Append(ConvertDatatableToJSON(dt))
            tblsep = ","
        Next
        sb.Append("}")

        DataSetToJSON = sb.ToString()
    End Function

    Public Function DataSetToJSONFimLinha(ByVal ds As DataSet) As String
        ' output looks like:
        ' {"datasetname":[{"tablename":[{"fld1":"value1","fld2":"value2"},{"fld1":"value1","fld2":"value2"}]},{"tablename":[{"fld1":"value1","fld2":"value2"},{"fld1":"value1","fld2":"value2"}}]} 
        'Dim sb As New StringBuilder(String.Format("{{""{0}"":[", ds.DataSetName))
        Dim sb As New StringBuilder("{")
        Dim tblsep As String = String.Empty

        For Each dt In ds.Tables
            sb.Append(tblsep)
            sb.Append(ConvertDatatableToJSONFimLinha(dt))
            tblsep = ","
        Next
        sb.Append("}")

        DataSetToJSONFimLinha = sb.ToString()
    End Function

    Function DataSetToJSON2(ds As DataSet) As String

        Dim packet As New List(Of Dictionary(Of String, Object))()
        Dim dict As New Dictionary(Of String, Object)

        For Each dt As DataTable In ds.Tables
            Dim arr(dt.Rows.Count) As Object
            For Each dr As DataRow In dt.Rows
                dict = New Dictionary(Of String, Object)()
                For Each dc As DataColumn In dt.Columns
                    dict.Add(dc.ColumnName.Trim(), dr(dc))
                Next
                dict.Add(dt.TableName, dict)
                packet.Add(dict)
            Next
        Next

        Dim json As New JavaScriptSerializer
        Return json.Serialize(dict)
    End Function

    Public Function IpAddress()

        Dim strIpAddress As String = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")

        Dim Ip As String
        If strIpAddress.IsNullOrEmpty(strIpAddress) = False Then
            Dim ipRange As Array = strIpAddress.Split(",")
            Ip = ipRange(0)
        Else
            Ip = HttpContext.Current.Request.ServerVariables("REMOTE_ADDR")
        End If

        Return Ip
    End Function

    Function GuardaLog(ByVal uFuncao As String, ByVal uErro As String, ByVal uErroServidor As String)

        Dim uCaminho As String = ConfigurationManager.AppSettings.Item("LogPath").ToString
        Dim uFicheiro As String = uCaminho & "WsTts.txt"

        Dim oEscrever As IO.StreamWriter

        If File.Exists(uFicheiro) = False Then
            oEscrever = File.CreateText(uFicheiro)
            oEscrever.Close()
        End If

        Dim uString As String = ""

        uString = <string>
                      <%= Now.ToString.Trim %><%= vbCrLf %>
                      Função : <%= uFuncao.ToString.Trim %><%= vbCrLf %>
                      Erro : <%= uErro.ToString.Trim %><%= vbCrLf %>
                      Erro Servidor : <%= uErroServidor.ToString.Trim %><%= vbCrLf %>
                  </string>

        oEscrever = New IO.StreamWriter(uFicheiro, True)
        oEscrever.WriteLine(uString)
        oEscrever.Close()

        Return True
    End Function

    Function TrataColuna(ByVal uString As String) As String

        Dim retorno As String = ""
        Dim uAux As String = ""
        Dim AscAux As Integer = 0

        For uNumCaracteres = 0 To uString.Length - 1
            uAux = uString.Substring(uNumCaracteres, 1)
            AscAux = Asc(uAux)
            If ((AscAux >= 38) AndAlso (AscAux <= 58)) Or ((AscAux >= 64) AndAlso (AscAux <= 91)) Or ((AscAux >= 96) AndAlso (AscAux <= 123)) Then
                retorno = retorno + uAux
            Else
                retorno = retorno + "_"
            End If
        Next

        Return retorno
    End Function

    Public Function UnicodeToAscii(ByVal unicodeString As String) As String
        Dim local As Int32 = unicodeString.IndexOf("\u0")

        If local > 0 Then
            Dim auxstr As String = unicodeString.Substring(local, 6)
            Dim inistr As String = unicodeString.Substring(0, local)
            auxstr = AuxUnicodeToAscii(auxstr)
            Dim tamanho As Int32 = Len(unicodeString)
            Dim fimstr As String = unicodeString.Substring(local + 6, tamanho - local - 6)

            unicodeString = inistr + auxstr + fimstr
            Return UnicodeToAscii(unicodeString)
        Else
            Return unicodeString
        End If
    End Function

    Public Function AuxUnicodeToAscii(ByVal unicodeString As String) As String
        unicodeString = Right(unicodeString, 3)
        Dim istr As Integer = Val("&H" & unicodeString)
        Return Chr(istr)
    End Function

    Function Decript(ByVal uString As String) As String

        Dim bt64 As Byte() = Convert.FromBase64String(uString)
        uString = Encoding.UTF8.GetString(bt64)

        Dim retorno As String = ""
        Dim l As String = ""
        Dim cc As Integer = 0
        Dim c As Integer = 0
        Dim i As Integer = 0
        Dim t As Integer = uString.Length
        Dim uu As Integer = 0
        Dim u As String = ""
        Dim aux As Integer = 3
        Dim aux1 As Integer = 0

        If t < 4 Then
            retorno = uString
        Else

            Dim fin(t) As String

            For i = 0 To fin.Length - 1
                fin(i) = ""
            Next

            If (t Mod 3) = 0 Then
                If (t Mod 5) = 0 Then
                    If (t Mod 7) = 0 Then
                        aux = 4
                    Else
                        aux = 7
                    End If
                Else
                    aux = 5
                End If
            End If

            i = 0

            Do While i < t
                aux1 = 0
                u = uString.Substring(i, 1)

                uu = Asc(u)
                uu = uu - 5
                l = Chr(uu)
                i = i + 1
                fin(cc) = l

                Do While (aux1 < aux)
                    aux1 = aux1 + 1
                    cc = cc + 1
                Loop
                If (cc > t) Then
                    cc = (cc - t)
                End If

            Loop

            For i = 0 To fin.Length - 1
                retorno = retorno + fin(i)
            Next
        End If

        Return retorno
    End Function

    Function Base64(ByVal uString As String) As String

        Dim bt64 As Byte() = System.Text.Encoding.UTF8.GetBytes(uString)
        Return Convert.ToBase64String(bt64)
    End Function

    Function Encript(ByVal uString As String) As String

        Dim retorno As String = ""
        Dim t As Integer = uString.Length
        Dim l As String = ""
        Dim cc As Integer = 0
        Dim c As Integer = 0
        Dim i As Integer = 0
        Dim uu As Integer = 0
        Dim u As String = ""
        Dim aux As Integer = 3
        Dim aux1 As Integer = 0

        If t = 0 Then
            Return ""
        End If

        If t < 4 Then
            retorno = uString
        Else

            If (t Mod 3) = 0 Then
                If (t Mod 5) = 0 Then
                    If (t Mod 7) = 0 Then
                        aux = 4
                    Else
                        aux = 7
                    End If
                Else
                    aux = 5
                End If
            End If

            Do While cc < t
                i = c
                Do While i < t
                    aux1 = 0
                    l = uString.Substring(i, 1)
                    'uu = Asc(u)
                    'uu = uu + 5
                    'l = Chr(uu)

                    Do While (aux1 < aux)
                        aux1 = aux1 + 1
                        i = i + 1
                    Loop

                    If (aux1 = aux) Then
                        aux1 = 0
                    End If

                    retorno += l
                    cc = cc + 1
                Loop
                c = (i - t)
            Loop
        End If

        Dim bt64 As Byte() = System.Text.Encoding.UTF8.GetBytes(retorno)
        Return Convert.ToBase64String(bt64)
    End Function

    Public Function StrToHex(ByRef Data As String) As String
        Dim sVal As String
        Dim sHex As String = ""
        While Data.Length > 0
            sVal = Conversion.Hex(Strings.Asc(Data.Substring(0, 1).ToString()))
            Data = Data.Substring(1, Data.Length - 1)
            sHex = sHex & sVal
        End While
        Return sHex
    End Function

    Function ValidaLicenca() As Boolean
        Dim strlic = HexToString(Licenca)
        Dim uErro = False
        'Retirar Return - Apenas para testes
        Return True

        Try
            Dim bt64 As Byte() = Convert.FromBase64String(strlic)
            strlic = Encoding.UTF8.GetString(bt64)

            Dim Serial = strlic.Substring(0, 20)
            Dim Nome = strlic.Substring(20, 50)
            Dim Codigo = strlic.Substring(70, 50)
            Dim Data = strlic.Substring(120, 8)

            If Serial.Trim = getSerialHdd().Trim And Codigo.Trim = Produto.Trim And Dtos(Now).Trim <= Data.Trim Then
                uErro = False
            Else
                uErro = True
            End If

        Catch ex As Exception
            log(True, "Erro Licenca = " & ex.Message)
            uErro = True
        End Try
        If uErro = True Then
            Return False
        Else
            Return True
        End If

    End Function

    Function ValidaKey(Key) As Boolean
        If Key = uKey Then
            Return True
        Else
            Return False
        End If
    End Function

    Function HexToString(ByVal hex As String) As String
        Dim text As New System.Text.StringBuilder(hex.Length \ 2)
        For i As Integer = 0 To hex.Length - 2 Step 2
            text.Append(Chr(Convert.ToByte(hex.Substring(i, 2), 16)))
        Next
        Return text.ToString
    End Function

    Function getSerialHdd() As String

        Return DiscoRigido.NumeroSerial("C")

    End Function

    Public Class DiscoRigido

        Shared mo_HD As ManagementObject

        Private Shared Function DiscoInfo(ByVal strDrive As String) As ManagementObject
            'Verifica se a letra do drive foi informada. O padrão é a letra C
            If strDrive = "" OrElse strDrive Is Nothing Then
                strDrive = "C"
            End If
            Try
                'Usa Win32_LogicalDisk para obter as propriedades do HD
                Dim moHD As New ManagementObject("Win32_LogicalDisk.DeviceID=""" + strDrive + ":""")
                Return moHD
            Catch ex As Exception
                Throw
            End Try
        End Function

        Public Shared Function NumeroSerial(ByVal strDrive As String) As String
            Try
                mo_HD = DiscoInfo(strDrive)
                mo_HD.Get()
                'Pega o Serial
                Return mo_HD("VolumeSerialNumber").ToString()
            Catch ex As Exception
                Throw
            End Try
        End Function

        Public Shared Function Tamanho(ByVal strDrive As String) As Double
            Try
                mo_HD = DiscoInfo(strDrive)
                mo_HD.Get()
                'Pega o tamanho do HD
                Return Convert.ToDouble(mo_HD("Size"))
            Catch ex As Exception
                Throw
            End Try
        End Function

        Public Shared Function EspacoLivre(ByVal strDrive As String) As Double
            Try
                mo_HD = DiscoInfo(strDrive)
                mo_HD.Get()
                'Pega o espaço livre
                Return Convert.ToDouble(mo_HD("FreeSpace"))
            Catch ex As Exception
                Throw
            End Try
        End Function

        Public Shared Function TipoDrive(ByVal strDrive As String) As String
            Try
                mo_HD = DiscoInfo(strDrive)
                mo_HD.Get()
                'Pega o tipo de drive
                Return mo_HD("DriveType").ToString()
            Catch ex As Exception
                Throw
            End Try
        End Function

        Public Shared Function Sistema(ByVal strDrive As String) As String
            Try
                mo_HD = DiscoInfo(strDrive)
                mo_HD.Get()
                'Pega info do sistema
                Return mo_HD("FileSystem").ToString()
            Catch ex As Exception
                Throw
            End Try
        End Function

        Public Shared Function Modelo(ByVal strDrive As String) As String
            Try
                mo_HD = DiscoInfo(strDrive)
                mo_HD.Get()
                'Pega tipo da media
                Return mo_HD("MediaType").ToString()
            Catch ex As Exception
                Throw
            End Try
        End Function
    End Class

    Function PrepararQuery(ByVal tabela As String, ByVal bdorigem As String, ByVal bddestino As String, ByVal Stamp As String) As String

        Dim retorno As String = "delete from " + bddestino.Trim + ".dbo." + tabela.Trim + " where " + tabela.Trim + "stamp = '" + Stamp + "'"
        Return retorno

    End Function

    Public Function MyBinaryToString(ByVal Binary As String) As String

        Dim binString As String = ""
        Dim str As Array = Binary.Split(" ")

        For i = 0 To str.Length - 1
            binString = binString + Convert.ToInt16(str(i), 2)
        Next

        Return binString

    End Function

    Public Function BinaryToString(ByVal Binary As String) As String
        Dim Characters As String = System.Text.RegularExpressions.Regex.Replace(Binary, "[^01]", "")
        Dim ByteArray((Characters.Length / 8) - 1) As Byte
        For Index As Integer = 0 To ByteArray.Length - 1
            ByteArray(Index) = Convert.ToByte(Characters.Substring(Index * 8, 8), 2)
        Next
        Return System.Text.ASCIIEncoding.ASCII.GetString(ByteArray)
    End Function

    Private Function DecodeHex(ByVal HexString As String) As String
        Dim thisChar As String
        Dim ascii As Integer
        Dim ret As String
        'Keep going until we exhaust all the source string
        Do While Len(HexString) > 0
            'Get the next two-digit hex number
            If HexString.Length >= 2 Then
                thisChar = HexString.Substring(0, 2)
                HexString = HexString.Substring(2)
            Else
                thisChar = HexString.Substring(0, 1)
                HexString = HexString.Substring(1)
            End If
            'Get the value in decimal of this hex number
            ascii = CInt(Val("&H" & thisChar))
            'Convert it to a character
            ret &= Chr(ascii).ToString.Trim
        Loop
        'All done
        Return ret
    End Function

    Function ConvertHexToStr(ByVal st As String) As String  'Converts Hex to Binary
        Dim com As String
        For x = 0 To st.Length - 1
            Dim k As String = st.Substring(x, 1)
            com &= System.Convert.ToChar(System.Convert.ToUInt32(k, 16)).ToString()
        Next
        Return com
    End Function

    Function ConvertHexToBinN(ByVal a As String) As String  'Converts Hex to Binary

        Dim strRet As String = String.Empty

        Dim strB As String

        For j As Integer = 0 To a.Length - 1

            strB = "0000" & Convert.ToString(Convert.ToInt32(a.Substring(j, 1), 16), 2)

            strRet &= strB.Substring(strB.Length - 4, 4) & " "

        Next

        Return (strRet)

    End Function

    Function ConvertHexToBin(ByVal a As String) As String  'Converts Hex to Binary

        'Some error checking before I do anything

        If a = "" Then 'If the inputted text is blank then it shows a message box saying that you must enter a string first for the function to work.
            MsgBox("Enter a string value first.")
            Return (String.Empty)
        Else
            Return (Convert.ToString(Convert.ToInt32(a, 16), 2))

        End If

    End Function

    Private Function validadominio(ByVal valida As Boolean)
        If valida Then
            Dim lIP As String = HttpContext.Current.Request.ServerVariables("SERVER_NAME")
            Dim hIP As String = HttpContext.Current.Request.ServerVariables("HTTP_HOST")

            If lIP <> hIP Then
                Return False
            End If
        End If

        Return True
    End Function

    Function PhcScript(ByVal Code As String, ByVal Parameter As String) As String

        Dim DsPhc As DataSet = CriaDs()
        Dim RemoteIp = IpAddress().Trim
        Dim strJSON As String = ""

        Dim POSTdata As String = "<soap:Envelope xmlns:soap=""http://www.w3.org/2003/05/soap-envelope"" xmlns:phc=""http://www.phc.pt/"">"

        POSTdata += "   <soap:Header/>"
        POSTdata += "      <soap:Body>"
        POSTdata += "         <phc:RunCode>"
        POSTdata += "            <phc:userName>" + CsWebUSER + "</phc:userName>"
        POSTdata += "            <phc:password>" + CsWebPWD + "</phc:password>"
        POSTdata += "            <phc:code>" + Code + "</phc:code>"
        POSTdata += "            <phc:parameter>" + Parameter + "</phc:parameter>"
        POSTdata += "         </phc:RunCode>"
        POSTdata += "      </soap:Body>"
        POSTdata += "   </soap:Envelope>"

        strJSON = PostPHC(POSTdata)

        'GuardaLog("", POSTdata.ToString.Trim, "")

        Dim inicio As Integer = strJSON.ToString.ToLower.IndexOf("<runcoderesult>")
        Dim fim As Integer = strJSON.ToString.ToLower.IndexOf("</runcoderesult>")
        If inicio > 0 And fim > 0 Then
            strJSON = strJSON.Substring(inicio + 15, fim - (inicio + 15))
        Else
            strJSON = ""
        End If

        If strJSON = "" Then
            DsPhc.Tables(0).Rows(0).Item("success") = False
            DsPhc.Tables(0).Rows(0).Item("message") = "Erro ao executar!"
            strJSON = DataSetToJSON(DsPhc)
        End If

        Return strJSON

    End Function

    Function PostPHC(ByVal POSTdata As String) As String
        Dim responseData As String = ""

        Dim EndPoint As String = CsWebURL
        Dim hwrequest As Net.HttpWebRequest = Net.WebRequest.Create(EndPoint)
        hwrequest.Accept = "*/*"
        hwrequest.AllowAutoRedirect = True
        hwrequest.ContentType = "text/xml; charset=UTF-8"
        hwrequest.Timeout = 600000
        hwrequest.Method = "POST"

        Dim encoding As New Text.UTF8Encoding()
        Dim postByteArray() As Byte = encoding.GetBytes(POSTdata)
        hwrequest.ContentLength = postByteArray.Length

        Dim postStream As IO.Stream = hwrequest.GetRequestStream()
        postStream.Write(postByteArray, 0, postByteArray.Length)
        postStream.Close()

        Dim hwresponse As Net.HttpWebResponse = hwrequest.GetResponse()
        If hwresponse.StatusCode = Net.HttpStatusCode.OK Then
            Dim responseStream As IO.StreamReader = New IO.StreamReader(hwresponse.GetResponseStream())
            responseData = responseStream.ReadToEnd()
        Else
            responseData = "Error " + hwresponse.StatusDescription
        End If

        hwresponse.Close()

        Return responseData

    End Function


End Module
