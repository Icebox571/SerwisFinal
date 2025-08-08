Imports System.IO
Imports System.Windows

Namespace SerwisFinal
    Public Class AdminNotesView

        Private ReadOnly appDataFolder As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SerwisFinal")
        Private ReadOnly notesFilePath As String = Path.Combine(appDataFolder, "admin_notes.txt")

        Private Sub UserControl_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
            LoadNotesFromFile()
        End Sub

        Private Sub LoadNotesFromFile()
            Try
                If File.Exists(notesFilePath) Then
                    txtNotes.Text = File.ReadAllText(notesFilePath)
                End If
            Catch ex As Exception
                MessageBox.Show("Nie udało się odczytać pliku notatek." & vbCrLf & "Błąd: " & ex.Message, "Błąd Pliku", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End Sub

        Private Sub SaveNotesToFile()
            Try
                Directory.CreateDirectory(appDataFolder)
                File.WriteAllText(notesFilePath, txtNotes.Text)
                MessageBox.Show("Notatki zostały pomyślnie zapisane.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information)
            Catch ex As Exception
                MessageBox.Show("Nie udało się zapisać pliku notatek." & vbCrLf & "Błąd: " & ex.Message, "Błąd Pliku", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End Sub

        Private Sub btnSaveChanges_Click(sender As Object, e As RoutedEventArgs) Handles btnSaveChanges.Click
            SaveNotesToFile()
        End Sub

    End Class
End Namespace