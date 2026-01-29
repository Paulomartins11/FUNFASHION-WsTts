Imports System.Data
Imports System.Data.SqlClient
Imports System.Net.Mail
Imports System.IO

Module FuncoesSql

    '--------------- FUNÇÕES SQL ---------------

    Public Function SQL_AbreConn(ByVal PubConn As SqlConnection, ByVal PubComm As SqlCommand) As Boolean

        'Função para abrir conecção
        Dim s_ConnectionString As String = ConfigurationManager.AppSettings.Item("Connection").ToString

        Try
            PubConn.ConnectionString = s_ConnectionString
            PubConn.Open()
            PubComm.Connection = PubConn

            Return True

        Catch ex As Exception
            Return False
        End Try

    End Function

    Public Function SQL_FechaConn(ByVal PubConn As SqlConnection) As Boolean

        Dim uErro As Boolean = False

        Try
            PubConn.Close()
            PubConn.Dispose()

        Catch ex As Exception
            uErro = True
        End Try

        Return uErro

    End Function

    Public Function SQLExecDT(ByVal PubComm As SqlCommand, ByVal s_QueryString As String, ByVal Nome_Tabela As String) As DataTable

        'Função de execução de comando SQL com retorno do dataset resultado da query
        Dim myDS As New DataSet
        Dim myDA As New SqlDataAdapter
        Dim myDT As New DataTable()

        PubComm.CommandText = s_QueryString
        myDA.SelectCommand = PubComm

        Dim myTable As String = Nome_Tabela

        myDA.Fill(myDS, myTable)
        myDS.Tables(0).TableName = myTable
        myDA.TableMappings.Add("Table", myTable)
        myDT = myDS.Tables(myTable)

        myDS.Tables.Remove(myTable)

        PubComm.Dispose()

        Return myDT

    End Function

    Public Function SQLExec(ByVal PubComm As SqlCommand, ByVal s_QueryString As String) As Boolean

        Try
            PubComm.CommandText = s_QueryString
            PubComm.ExecuteNonQuery()

            PubComm.Dispose()

            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    Public Function SQL_ExecDT(ByVal s_QueryString As String, ByVal Nome_Tabela As String) As DataTable

        'Função de execução de comando SQL com retorno do dataset resultado da query
        Dim s_ConnectionString As String = ConfigurationManager.AppSettings.Item("Connection").ToString

        Dim myConn As New SqlConnection
        Dim myComm As New SqlCommand
        Dim myDS As New DataSet
        Dim myDA As New SqlDataAdapter
        Dim myDT As New DataTable()

        myConn.ConnectionString = s_ConnectionString
        myConn.Open()
        myComm.Connection = myConn
        myComm.CommandText = s_QueryString
        myDA.SelectCommand = myComm
        myDA.SelectCommand.CommandTimeout = 500

        Dim myTable As String = Nome_Tabela

        myDA.Fill(myDS, myTable)
        myDS.Tables(0).TableName = myTable
        myDA.TableMappings.Add("Table", myTable)
        myDT = myDS.Tables(myTable)

        myDS.Tables.Remove(myTable)

        myComm.Dispose()
        myConn.Close()
        myConn.Dispose()

        Return myDT

    End Function

    Public Function SQL_Exec(ByVal s_QueryString As String) As String

        Try
            Dim s_ConnectionString As String = ConfigurationManager.AppSettings.Item("Connection").ToString

            Dim myConn As New SqlConnection
            Dim myComm As New SqlCommand

            myConn.ConnectionString = s_ConnectionString
            myConn.Open()
            myComm.Connection = myConn
            myComm.CommandText = s_QueryString
            myComm.ExecuteNonQuery()

            myComm.Dispose()
            myConn.Close()
            myConn.Dispose()

            Return "Ok"
        Catch ex As Exception
            Return "#Erro: " & ex.Message
        End Try
    End Function

    '--------------- FUNÇÕES TRATAMENTO DE BASE DE DADOS SQL ---------------

    Public Function VerificaBd(ByVal BaseDados As String) As Boolean
        'Função que verifica se a base de dados existe

        Dim uString As String
        Dim DtBd As DataTable

        If BaseDados.Trim.Length = 0 Then
            Return False
        End If

        BaseDados = BaseDados.Replace("[", "").Replace("]", "")

        uString = <String>
                Select name
		        FROM master..sysdatabases
		        WHERE name = N'<%= BaseDados.Trim %>'
        </String>

        DtBd = SQL_ExecDT(uString, "DtBd")

        If DtBd.Rows.Count = 0 Then
            Return False
        Else
            Return True
        End If

    End Function

    Public Function CriaBd(ByVal BaseDados As String) As Boolean
        'Função que cria a base de dados 

        Dim uString As String

        If BaseDados.Trim.Length = 0 Then
            Return False
        End If

        BaseDados = BaseDados.Replace("[", "").Replace("]", "")

        uString = <String>
                    create database <%= BaseDados.Trim %>
                  </String>

        If SQL_Exec(uString).Trim.ToUpper = "OK" Then
            Return True
        Else
            Return False
        End If

    End Function

    Public Function VerificaTabela(ByVal Tabela As String, ByVal BaseDados As String) As Boolean
        'Função que verifica se a Tabela existe

        Dim uString As String
        Dim DtTab As DataTable

        If Tabela.Trim.Length = 0 Then
            Return False
        End If

        If BaseDados.Trim.Length = 0 Then
            BaseDados = ConfigurationManager.AppSettings.Item("BdPhc").ToString
        End If

        Tabela = Tabela.Replace("[", "").Replace("]", "")
        BaseDados = BaseDados.Replace("[", "").Replace("]", "")

        uString = <String>
                    Select table_name
		            FROM [<%= BaseDados.Trim %>].INFORMATION_SCHEMA.TABLES
		            Where table_name = '<%= Tabela.Trim %>'
                </String>

        Dim erro As String = ""
        Try
            DtTab = SQL_ExecDT(uString, "DtTab")
        Catch ex As Exception
            erro = ex.ToString
        End Try

        If Len(erro.Trim) > 0 Then
            Return False
        Else
            If DtTab.Rows.Count = 0 Then
                Return False
            Else
                Return True
            End If
        End If

    End Function

    Public Function VerificaTipoCampo(ByVal Campo As String, ByVal Tabela As String, ByVal BaseDados As String) As DataTable
        'Função que verifica se o Tipo de Campo

        Dim uString As String
        Dim DtCampo As DataTable

        If Campo.Trim.Length = 0 Then
            DtCampo = New DataTable("DtCampo")
            Dim Erro As DataColumn = New DataColumn("Erro", Type.GetType("System.Boolean"))
            DtCampo.Columns.Add("Erro")
            DtCampo.Rows.Add()
            DtCampo.Rows(0).Item("Erro") = True
            Return DtCampo
        End If

        If Tabela.Trim.Length = 0 Then
            DtCampo = New DataTable("DtCampo")
            Dim Erro As DataColumn = New DataColumn("Erro", Type.GetType("System.Boolean"))
            DtCampo.Columns.Add("Erro")
            DtCampo.Rows.Add()
            DtCampo.Rows(0).Item("Erro") = True
            Return DtCampo
        End If

        If BaseDados.Trim.Length = 0 Then
            BaseDados = ConfigurationManager.AppSettings.Item("BdPhc").ToString
        End If

        Tabela = Tabela.Replace("[", "").Replace("]", "")
        Campo = Campo.Replace("[", "").Replace("]", "")
        BaseDados = BaseDados.Replace("[", "").Replace("]", "")

        uString = <String>
		            SELECT convert(char(1),
			            Case when data_type='varchar' or data_type='char' then 'C' 
			            Else
				            Case when data_type='numeric' then 'N'
				            Else
					            Case when data_type='float' then 'F'
					            Else
						            Case when data_type='bit' then 'L'
						            Else
							            Case when data_type='datetime' then 'D'
							            Else
								            Case when data_type='text' then 'M'
								            Else
									            Case when data_type='int' then 'I'
									            Else
										            Case when data_type='nvarchar' then 'C'
										            Else
											            Case when data_type='image' then 'B'
                            End
                            End
                            End
                            End
                            End
                            End
                            End
                            End
			            End, 121) as tipo
			            ,Case when data_type='varchar' or data_type='char' then CHARACTER_MAXIMUM_LENGTH
			            Else
				            Case when data_type='numeric' Or data_type='float' then NUMERIC_PRECISION
				            Else
					            Case when data_type='nvarchar' then CHARACTER_MAXIMUM_LENGTH
					            Else 0
                            End
                            End
			            End as comprimento
			            ,Case when data_type='numeric' then NUMERIC_SCALE
				            Else
					            Case when data_type='float' then NUMERIC_PRECISION_RADIX 
					            Else 0
                            End
			            End as decimais,*
		            FROM [<%= BaseDados.Trim %>].INFORMATION_SCHEMA.COLUMNS
		            Where table_name = '<%= Tabela.Trim %>'
		            and column_name = '<%= Campo.Trim %>'
                </String>

        DtCampo = SQL_ExecDT(uString, "DtCampo")

        Return DtCampo

    End Function

    Public Function VerificaCampo(ByVal Tabela As String, ByVal Campo As String, ByVal BaseDados As String) As Boolean
        'Função que verifica se o Campo existe

        Dim uString As String
        Dim DtCp As DataTable

        If Campo.Trim.Length = 0 Then
            Return False
        End If

        If Tabela.Trim.Length = 0 Then
            Return False
        End If

        If BaseDados.Trim.Length = 0 Then
            BaseDados = ConfigurationManager.AppSettings.Item("BdPhc").ToString
        End If

        Tabela = Tabela.Replace("[", "").Replace("]", "")
        Campo = Campo.Replace("[", "").Replace("]", "")
        BaseDados = BaseDados.Replace("[", "").Replace("]", "")

        uString = <String>
                      Select column_name
		                FROM [<%= BaseDados.Trim %>].INFORMATION_SCHEMA.COLUMNS
		                Where table_name =  '<%= Tabela.Trim %>'
		                and column_name =  '<%= Campo.Trim %>'
                </String>

        DtCp = SQL_ExecDT(uString, "DtCp")

        If DtCp.Rows.Count = 0 Then
            Return False
        Else
            Return True
        End If

    End Function

    Public Function CriaTabela(ByVal Tabela As String, ByVal BaseDados As String) As Boolean
        'Função que cria a Tabela se não existir

        Dim uString As String

        If Tabela.Trim.Length = 0 Then
            Return False
        End If

        If BaseDados.Trim.Length = 0 Then
            BaseDados = ConfigurationManager.AppSettings.Item("BdPhc").ToString
        End If

        Tabela = Tabela.Replace("[", "").Replace("]", "")
        BaseDados = BaseDados.Replace("[", "").Replace("]", "")

        If VerificaTabela(Tabela, BaseDados) = False Then
            uString = <String>
			            Create table [<%= BaseDados.Trim %>]..[<%= Tabela.Trim %>]
			            (<%= Tabela.Trim %>stamp varchar(25) primary key default left(newid(),25)
			            ,usrinis varchar(30) not null default ''
			            ,usrdata datetime not null default CONVERT(datetime,REPLACE(CONVERT(CHAR(10),getdate(),121),'-',''),121)
			            ,usrhora varchar(8) not null default substring(convert(char(25),getdate(),121),12,8)
			            ,ousrinis varchar(30) not null default ''
			            ,ousrdata datetime not null default CONVERT(datetime,REPLACE(CONVERT(CHAR(10),getdate(),121),'-',''),121)
			            ,ousrhora varchar(8) not null default substring(convert(char(25),getdate(),121),12,8)
			            ,marcada bit not null default 0)
                </String>

            If SQL_Exec(uString).Trim.ToUpper = "OK" Then
                Return True
            Else
                Return False
            End If

        Else
            Return True
        End If

    End Function

    Public Function CriaCampo(ByVal Tabela As String, ByVal Campo As String, ByVal Lista As Boolean, ByVal Descricao As String, ByVal Tipo As String, ByVal Defeito As String, ByVal Comprimento As Integer, ByVal Decimais As Integer, ByVal BaseDados As String) As Boolean
        'Função que cria a Campo se não existir

        Dim uString As String = ""

        If Tabela.Trim.Length = 0 Then
            Return False
        End If

        If Campo.Trim.Length = 0 Then
            Return False
        End If

        If Tipo.Trim.Length = 0 Then
            Return False
        End If

        If BaseDados.Trim.Length = 0 Then
            BaseDados = ConfigurationManager.AppSettings.Item("BdPhc").ToString
        End If

        If VerificaBd(BaseDados) = False Then
            If CriaBd(BaseDados) = False Then
                Return False
            End If
        End If

        Tabela = Tabela.Replace("[", "").Replace("]", "")
        Campo = Campo.Replace("[", "").Replace("]", "")
        BaseDados = BaseDados.Replace("[", "").Replace("]", "")

        'Verifica se a rabela existe, ou se conseguiu criar
        If CriaTabela(Tabela, BaseDados) = True Then

            'Verifica se o campo não existe
            If VerificaCampo(Tabela, Campo, BaseDados) = False Then

                Select Case Tipo.Trim.ToUpper
                    Case "C"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Or Defeito.Trim.ToUpper = "0" Then
                            Defeito = "''"
                        End If

                        uString = <String>
                                    Alter table [<%= BaseDados.Trim %>]..[<%= Tabela.Trim %>]
						            add [<%= Campo.Trim %>]
						            varchar(<%= Comprimento.ToString.Trim %>)
						            not null default <%= Defeito.Trim %>
                                  </String>
                    Case "M"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Or Defeito.Trim.ToUpper = "0" Then
                            Defeito = "''"
                        End If

                        uString = <String>
                                    Alter table [<%= BaseDados.Trim %>]..[<%= Tabela.Trim %>]
						            add [<%= Campo.Trim %>]
						            text
						            not null default <%= Defeito.Trim %>
                                  </String>
                    Case "I"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Then
                            Defeito = "0"
                        End If

                        uString = <String>
                                    Alter table [<%= BaseDados.Trim %>]..[<%= Tabela.Trim %>]
						            add [<%= Campo.Trim %>]
						            int
						            not null default <%= Defeito.Trim %>
                                  </String>
                    Case "N"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Then
                            Defeito = "0"
                        End If

                        uString = <String>
                                    Alter table [<%= BaseDados.Trim %>]..[<%= Tabela.Trim %>]
						            add [<%= Campo.Trim %>]
						            numeric(<%= Comprimento.ToString.Trim %>,<%= Decimais.ToString.Trim %>)
						            not null default <%= Defeito.Trim %>
                                  </String>
                    Case "F"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Then
                            Defeito = "0"
                        End If

                        uString = <String>
                                    Alter table [<%= BaseDados.Trim %>]..[<%= Tabela.Trim %>]
						            add [<%= Campo.Trim %>]
						            float
						            not null default <%= Defeito.Trim %>
                                  </String>

                    Case "D"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Or Defeito.Trim.ToUpper = "0" Then
                            Defeito = "CONVERT(datetime,REPLACE(CONVERT(CHAR(10),getdate(),121),'-',''),121)"
                        End If

                        uString = <String>
                                    Alter table [<%= BaseDados.Trim %>]..[<%= Tabela.Trim %>]
						            add [<%= Campo.Trim %>]
						            datetime
						            not null default <%= Defeito.Trim %>
                                  </String>

                    Case "L"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Then
                            Defeito = "0"
                        End If

                        uString = <String>
                                    Alter table [<%= BaseDados.Trim %>]..[<%= Tabela.Trim %>]
						            add [<%= Campo.Trim %>]
						            bit
						            not null default <%= Defeito.Trim %>
                                  </String>
                    Case "B"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Or Defeito.Trim.ToUpper = "0" Then
                            Defeito = "''"
                        End If

                        uString = <String>
                                    Alter table [<%= BaseDados.Trim %>]..[<%= Tabela.Trim %>]
						            add [<%= Campo.Trim %>]
						            Image
						            not null default <%= Defeito.Trim %>
                                  </String>
                End Select


                If SQL_Exec(uString).Trim.ToUpper = "OK" Then
                    If CriaCampoDic(Tabela, Campo, Lista, Descricao, Tipo, Defeito, Comprimento, Decimais, BaseDados) = True Then
                        Return True
                    Else
                        Return False
                    End If
                Else
                    Return False
                End If

                'Se o campo já existe
            Else
                If CriaCampoDic(Tabela, Campo, Lista, Descricao, Tipo, Defeito, Comprimento, Decimais, BaseDados) = True Then
                    Return True
                Else
                    Return False
                End If
            End If

        Else
            Return False
        End If

    End Function

    Public Function CriaTabelaDic(ByVal BaseDados As String) As Boolean
        'Função que cria a Tabela se não existir

        Dim uString As String
        Dim Tabela As String = "WDIC"

        If BaseDados.Trim.Length = 0 Then
            BaseDados = ConfigurationManager.AppSettings.Item("BdPhc").ToString
        End If

        BaseDados = BaseDados.Replace("[", "").Replace("]", "")

        If VerificaTabela(Tabela, BaseDados) = False Then
            uString = <String>
			            Create table [<%= BaseDados.Trim %>]..[<%= Tabela.Trim %>]
			            (<%= Tabela.Trim %>stamp varchar(25) primary key default left(newid(),25)
			            ,Tabela varchar(20) not null default ''
			            ,Campo varchar(20) not null default ''
                        ,Lista bit not null default 0
			            ,Descricao varchar(50) not null default ''
			            ,Tipo varchar(1) not null default ''
			            ,Defeito varchar(100) not null default ''
			            ,Comprimento numeric(10) not null default 0
			            ,Decimais numeric(10) not null default 0
			            ,phc bit not null default 0
			            ,usrinis varchar(30) not null default ''
			            ,usrdata datetime not null default CONVERT(datetime,REPLACE(CONVERT(CHAR(10),getdate(),121),'-',''),121)
			            ,usrhora varchar(8) not null default substring(convert(char(25),getdate(),121),12,8)
			            ,ousrinis varchar(30) not null default ''
			            ,ousrdata datetime not null default CONVERT(datetime,REPLACE(CONVERT(CHAR(10),getdate(),121),'-',''),121)
			            ,ousrhora varchar(8) not null default substring(convert(char(25),getdate(),121),12,8)
			            ,marcada bit not null default 0)
                </String>

            If SQL_Exec(uString).Trim.ToUpper = "OK" Then
                Return True
            Else
                Return False
            End If

        Else
            Return True
        End If

    End Function

    Public Function VerificaCampoDic(ByVal Tabela As String, ByVal Campo As String, ByVal BaseDados As String) As Boolean
        'Função que verifica se o Campo existe

        Dim uString As String
        Dim DtCpDic As DataTable

        If Campo.Trim.Length = 0 Then
            Return False
        End If

        If Tabela.Trim.Length = 0 Then
            Return False
        End If

        If BaseDados.Trim.Length = 0 Then
            BaseDados = ConfigurationManager.AppSettings.Item("BdPhc").ToString
        End If

        Tabela = Tabela.Replace("[", "").Replace("]", "")
        Campo = Campo.Replace("[", "").Replace("]", "")
        BaseDados = BaseDados.Replace("[", "").Replace("]", "")

        uString = <String>
                      Select *
		                FROM [<%= BaseDados.Trim %>].DBO.WDIC
		                Where tabela =  '<%= Tabela.Trim %>'
		                and campo =  '<%= Campo.Trim %>'
                </String>

        DtCpDic = SQL_ExecDT(uString, "DtCpDic")

        If DtCpDic.Rows.Count = 0 Then
            Return False
        Else
            Return True
        End If

    End Function

    Public Function CriaCampoDic(ByVal Tabela As String, ByVal Campo As String, ByVal Lista As Boolean, ByVal Descricao As String, ByVal Tipo As String, ByVal Defeito As String, ByVal Comprimento As Integer, ByVal Decimais As Integer, ByVal BaseDados As String) As Boolean
        'Função que cria a Campo se não existir

        Dim uString As String = ""

        If Tabela.Trim.Length = 0 Then
            Return False
        End If

        If Campo.Trim.Length = 0 Then
            Return False
        End If

        If Descricao.Trim.Length = 0 Then
            Return False
        End If

        If Tipo.Trim.Length = 0 Then
            Return False
        End If

        If BaseDados.Trim.Length = 0 Then
            BaseDados = ConfigurationManager.AppSettings.Item("BdPhc").ToString
        End If

        If VerificaBd(BaseDados) = False Then
            If CriaBd(BaseDados) = False Then
                Return False
            End If
        End If

        Tabela = Tabela.Replace("[", "").Replace("]", "")
        Campo = Campo.Replace("[", "").Replace("]", "")
        BaseDados = BaseDados.Replace("[", "").Replace("]", "")

        'Verifica se a tabela de dicionário existe, ou se conseguiu criar
        If CriaTabelaDic(BaseDados) = True Then

            'Verifica se o campo não existe
            If VerificaCampoDic(Tabela, Campo, BaseDados) = False Then

                Select Case Tipo.Trim.ToUpper
                    Case "C"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Or Defeito.Trim.ToUpper = "0" Or Defeito.Trim.ToUpper = "''" Then
                            Defeito = "''''"
                        End If

                    Case "M"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Or Defeito.Trim.ToUpper = "0" Or Defeito.Trim.ToUpper = "''" Then
                            Defeito = "''''"
                        End If

                    Case "I"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Then
                            Defeito = "0"
                        End If

                    Case "N"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Then
                            Defeito = "0"
                        End If

                    Case "F"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Then
                            Defeito = "0"
                        End If

                    Case "D"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Or Defeito.Trim.ToUpper = "0" Or Defeito.Trim.ToUpper = "''" Then
                            Defeito = "CONVERT(datetime,REPLACE(CONVERT(CHAR(10),getdate(),121),''-'',''''),121)"
                        End If

                    Case "L"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Then
                            Defeito = "0"
                        End If

                    Case "B"

                        If Defeito.Trim.Length = 0 Or IsDBNull(Defeito) = True Or Defeito.Trim.ToUpper = "NULL" Or Defeito.Trim.ToUpper = "0" Or Defeito.Trim.ToUpper = "''" Then
                            Defeito = "''''"
                        End If

                End Select

                Dim uLista As String = "0"

                If Lista = True Then
                    uLista = "1"
                End If

                uString = <String>
                                Insert into [<%= BaseDados.Trim %>]..[WDIC] (wdicstamp,tabela,campo,lista,descricao,tipo,Defeito,Comprimento,Decimais) Values
                                (left(newid(),25)
                                ,'<%= Tabela.Trim %>'
                                ,'<%= Campo.Trim %>'
                                ,<%= uLista.Trim %>
                                ,'<%= Descricao.Trim %>'
                                ,'<%= Tipo.Trim %>'
                                ,'<%= Defeito.Trim.Replace("'", "''") %>'
                                ,<%= Comprimento.ToString %>
                                ,<%= Decimais.ToString %>
                                )
                          </String>

                If SQL_Exec(uString).Trim.ToUpper = "OK" Then
                    Return True
                Else
                    Return False
                End If

                'Se o campo já existe
            Else
                Return True
            End If

        Else
            Return False
        End If

    End Function

    Public Function ConvertDatatableToParameters(ByVal dt As DataTable, ByVal row As DataRow) As String
        Dim retorno As String = String.Empty

        For Each col As DataColumn In dt.Columns

            Dim Tipo As Type = col.DataType
            Dim Nome As String = col.ColumnName.Trim
            Dim Valor As String = ""

            If Tipo.ToString.ToLower.Trim = "system.date" Or Tipo.ToString.ToLower.Trim = "system.datetime" Then
                Valor = row(col).ToString().Substring(6, 4) & "-" & row(col).ToString().Substring(3, 2) & "-" & row(col).ToString().Substring(0, 2)
            Else
                If Tipo.ToString.ToLower.Trim = "system.decimal" Then
                    Valor = row(col).ToString().Trim.Replace(",", ".").Replace("&", "%26").Replace("+", "%2B")
                Else
                    Valor = row(col).ToString().Trim.Replace("&", "%26").Replace("+", "%2B")
                End If
            End If

            If Nome.Trim.ToLower <> "stamp" And Nome.Trim.ToLower <> "usrdata" And Nome.Trim.ToLower <> "usrhora" Then
                If retorno = "" Then
                    retorno = Nome & "=" & Valor
                Else
                    retorno = retorno & "&" & Nome & "=" & Valor
                End If
            End If
        Next

        Return retorno
    End Function

End Module
