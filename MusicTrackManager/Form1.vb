Imports MySql.Data.MySqlClient


Module DbConnection
    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection("server=localhost;user id=root;password=root;database=musicstudio_db")
    End Function
End Module

Public Class Form1


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lstRecords.View = View.Details
        lstRecords.Columns.Add("ID", 50)
        lstRecords.Columns.Add("Title", 150)
        lstRecords.Columns.Add("Artist", 150)
        lstRecords.Columns.Add("Genre", 120)
        lstRecords.Columns.Add("Duration", 80)

        LoadTracks()
    End Sub



    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            Using conn = GetConnection()
                conn.Open()

                Dim sql As String = "INSERT INTO tracks_tbl (title, artist, genre, duration, is_deleted) 
                                     VALUES (@title, @artist, @genre, @duration, 0)"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text)
                    cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", cboGenre.Text)
                    cmd.Parameters.AddWithValue("@duration", txtDuration.Text)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Track added successfully!")
            LoadTracks()

        Catch ex As Exception
            MessageBox.Show("Error adding track: " & ex.Message)
        End Try
    End Sub




    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadTracks()
    End Sub

    Private Sub LoadTracks()
        lstRecords.Items.Clear()

        Try
            Using conn = GetConnection()
                conn.Open()

                Dim sql As String = "SELECT id, title, artist, genre, duration 
                                     FROM tracks_tbl 
                                     WHERE is_deleted = 0"

                Using cmd As New MySqlCommand(sql, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim item As New ListViewItem(reader("id").ToString())
                            item.SubItems.Add(reader("title").ToString())
                            item.SubItems.Add(reader("artist").ToString())
                            item.SubItems.Add(reader("genre").ToString())
                            item.SubItems.Add(reader("duration").ToString())
                            lstRecords.Items.Add(item)
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading tracks: " & ex.Message)
        End Try
    End Sub




    Private Sub lstRecords_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstRecords.SelectedIndexChanged
        If lstRecords.SelectedItems.Count = 0 Then Exit Sub

        Dim selected As ListViewItem = lstRecords.SelectedItems(0)

        txtTitle.Text = selected.SubItems(1).Text
        txtArtist.Text = selected.SubItems(2).Text
        cboGenre.Text = selected.SubItems(3).Text
        txtDuration.Text = selected.SubItems(4).Text
    End Sub



    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If lstRecords.SelectedItems.Count = 0 Then
            MessageBox.Show("Select a record to update.")
            Exit Sub
        End If

        Dim id As Integer = CInt(lstRecords.SelectedItems(0).SubItems(0).Text)

        Try
            Using conn = GetConnection()
                conn.Open()

                Dim sql As String =
                    "UPDATE tracks_tbl 
                     SET title=@title, artist=@artist, genre=@genre, duration=@duration 
                     WHERE id=@id"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text)
                    cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", cboGenre.Text)
                    cmd.Parameters.AddWithValue("@duration", txtDuration.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Track updated successfully!")
            LoadTracks()

        Catch ex As Exception
            MessageBox.Show("Error updating track: " & ex.Message)
        End Try
    End Sub


    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If lstRecords.SelectedItems.Count = 0 Then
            MessageBox.Show("Select a record to delete.")
            Exit Sub
        End If

        Dim id As Integer = CInt(lstRecords.SelectedItems(0).SubItems(0).Text)

        Try
            Using conn = GetConnection()
                conn.Open()

                Dim sql As String = "UPDATE tracks_tbl SET is_deleted = 1 WHERE id = @id"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Track deleted (soft deleted).")
            LoadTracks()

        Catch ex As Exception
            MessageBox.Show("Error deleting track: " & ex.Message)
        End Try
    End Sub

End Class
