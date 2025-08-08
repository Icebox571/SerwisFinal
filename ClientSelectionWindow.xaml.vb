Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports Microsoft.EntityFrameworkCore

Namespace SerwisFinal
    Public Class ClientSelectionWindow

#Region "Zmienne i właściwości"
        Private allClients As List(Of Client)
        Public SelectedClient As Client
#End Region

#Region "Zdarzenia Okna"
        Private Sub Window_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
            LoadClients()
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            If e.LeftButton = MouseButtonState.Pressed Then
                DragMove()
            End If
        End Sub

        Private Sub btnClose_Click(sender As Object, e As RoutedEventArgs)
            Me.DialogResult = False
            Me.Close()
        End Sub
#End Region

#Region "Logika Danych"
        Private Sub LoadClients()
            Try
                Using db As New AppContext()
                    allClients = db.Clients.OrderBy(Function(c) c.LastName).ThenBy(Function(c) c.FirstName).ToList()
                    ' ############ POPRAWKA TUTAJ ############
                    ClientsListView.ItemsSource = allClients
                End Using
            Catch ex As Exception
                MessageBox.Show("Błąd ładowania klientów: " & ex.Message)
            End Try
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As TextChangedEventArgs)
            If allClients Is Nothing Then Return
            Dim searchText = txtSearch.Text.Trim().ToLower()
            If String.IsNullOrWhiteSpace(searchText) Then
                ' ############ POPRAWKA TUTAJ ############
                ClientsListView.ItemsSource = allClients
                Return
            End If
            Dim filteredList = allClients.Where(Function(c) c.FullName.ToLower().Contains(searchText) OrElse
                                                                (c.Email IsNot Nothing AndAlso c.Email.ToLower().Contains(searchText)) OrElse
                                                                (c.Phone IsNot Nothing AndAlso c.Phone.Contains(searchText))).ToList()
            ' ############ POPRAWKA TUTAJ ############
            ClientsListView.ItemsSource = filteredList
        End Sub
#End Region

#Region "Logika Wyboru"
        Private Sub btnSelect_Click(sender As Object, e As RoutedEventArgs)
            SelectAndClose()
        End Sub

        Private Sub ClientsListView_MouseDoubleClick(sender As Object, e As MouseButtonEventArgs)
            SelectAndClose()
        End Sub

        Private Sub SelectAndClose()
            ' ############ POPRAWKA TUTAJ ############
            If ClientsListView.SelectedItem IsNot Nothing Then
                SelectedClient = CType(ClientsListView.SelectedItem, Client)
                Me.DialogResult = True
                Me.Close()
            Else
                MessageBox.Show("Proszę wybrać klienta z listy.", "Brak wyboru", MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
        End Sub
#End Region

    End Class
End Namespace