Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Windows.Media
Imports Microsoft.EntityFrameworkCore

Namespace SerwisFinal

    Public Class MainWindow

#Region "Zmienne i właściwości"
        Private ReadOnly dashboard As New DashboardView()
        Private ReadOnly clients As New ClientsView()
        Private ReadOnly devicesView As New DevicesView()
        Private ReadOnly serviceOrders As New ServiceOrdersView()
        Private ReadOnly adminNotes As New AdminNotesView()
        Private ReadOnly settings As New SettingsView()
#End Region

#Region "Zdarzenia okna"
        Private Sub MainWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
            InitializeDatabaseAndSeedData()
            UpdateCopyright()
            MenuButton_Click(btnPulpit, Nothing)
        End Sub

        Private Sub Border_MouseDown(sender As Object, e As MouseButtonEventArgs)
            If e.ChangedButton = MouseButton.Left Then
                Me.DragMove()
            End If
        End Sub
#End Region

#Region "Logika przycisków"
        Private Sub btnClose_Click(sender As Object, e As RoutedEventArgs) Handles btnClose.Click
            Application.Current.Shutdown()
        End Sub

        Private Sub MenuButton_Click(sender As Object, e As RoutedEventArgs) Handles btnPulpit.Click, btnKlienci.Click, btnBaza.Click, btnZlecenia.Click, btnNotatki.Click, btnUstawienia.Click, btnZglos.Click, btnStatus.Click
            Dim clickedButton = CType(sender, Button)
            SetActiveButton(clickedButton)

            Select Case clickedButton.Name
                Case "btnPulpit"
                    SwitchView(dashboard)
                Case "btnKlienci"
                    SwitchView(clients)
                Case "btnBaza"
                    SwitchView(devicesView)
                Case "btnZlecenia"
                    SwitchView(serviceOrders)
                Case "btnNotatki"
                    SwitchView(adminNotes)
                Case "btnUstawienia"
                    SwitchView(settings)
                Case Else
                    ContentArea.Children.Clear()
            End Select
        End Sub
#End Region

#Region "Metody pomocnicze"
        Private Sub InitializeDatabaseAndSeedData()
            Try
                Using db As New AppContext()
                    db.Database.EnsureCreated()
                    If Not db.Clients.Any() Then SeedInitialClients(db)
                    If Not db.Categories.Any() Then SeedDeviceLibrary(db)
                    If db.Clients.Any() AndAlso Not db.Devices.Any() Then SeedInitialDevices(db)
                    If Not db.Priorities.Any() Then SeedPriorities(db)
                    If Not db.Technicians.Any() Then SeedTechnicians(db)
                    If db.Devices.Any() AndAlso Not db.OrderStatuses.Any() Then SeedStatusesAndOrders(db)
                End Using
            Catch ex As Exception
                Dim errorMessage As String = "Wystąpił krytyczny błąd podczas łączenia z bazą danych." & vbCrLf & vbCrLf
                errorMessage &= "Szczegóły: " & ex.Message
                If ex.InnerException IsNot Nothing Then
                    errorMessage &= vbCrLf & "Inner Exception: " & ex.InnerException.Message
                End If
                MessageBox.Show(errorMessage, "Błąd Bazy Danych", MessageBoxButton.OK, MessageBoxImage.Error)
                Application.Current.Shutdown()
            End Try
        End Sub

        Private Sub SeedInitialClients(db As AppContext)
            ' ... (bez zmian)
        End Sub

        Private Sub SeedDeviceLibrary(db As AppContext)
            ' ... (bez zmian)
        End Sub

        Private Sub SeedInitialDevices(db As AppContext)
            ' ... (bez zmian)
        End Sub

        Private Sub SeedPriorities(db As AppContext)
            ' ... (bez zmian)
        End Sub

        Private Sub SeedTechnicians(db As AppContext)
            ' ... (bez zmian)
        End Sub

        Private Sub SeedStatusesAndOrders(db As AppContext)
            ' ... (bez zmian)
        End Sub

        ' ############ ZMIANA TUTAJ ############
        Private Sub UpdateCopyright()
            Dim currentYear As Integer = DateTime.Now.Year
            Dim line1 As String = $"© {currentYear} Campanet by Icebox571"
            Dim line2 As String = "Code co-created with Google Gemini AI"
            lblCopyright.Text = line1 & vbCrLf & line2 ' vbCrLf to znak nowej linii
        End Sub

        Private Sub SwitchView(view As UIElement)
            ContentArea.Children.Clear()
            ContentArea.Children.Add(view)
        End Sub

        Private Sub SetActiveButton(activeButton As Button)
            Dim menuButtons As New List(Of Button) From {
                btnPulpit, btnKlienci, btnBaza, btnZlecenia,
                btnNotatki, btnUstawienia, btnZglos, btnStatus
            }
            For Each btn As Button In menuButtons
                If btn Is activeButton Then
                    btn.Background = New SolidColorBrush(Color.FromRgb(&H3B, &H82, &HF6))
                    btn.Foreground = Brushes.White
                Else
                    btn.Background = Brushes.Transparent
                    btn.Foreground = New SolidColorBrush(Color.FromRgb(&H94, &HA3, &HB8))
                End If
            Next
        End Sub
#End Region

    End Class

End Namespace