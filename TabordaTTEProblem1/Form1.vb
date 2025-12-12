Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient

Public Class Form1

    Dim connectionString As String = "server=localhost; userid=root; password=root; database=musicstudio_db;"


    Private Sub btnAddTrack_Click(sender As Object, e As EventArgs) Handles btnAddTrack.Click
        Dim query As String = "INSERT INTO tracks_tbl (title, artist, genre, duration) VALUES (@title, @artist, @genre, @duration)"

        If cbGenre.SelectedItem Is Nothing Then
            MsgBox("Please select a genre.")
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text)
                    cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", cbGenre.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@duration", txtDuration.Text)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Record added successfully!")
            LoadTable()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub



    Private Sub btnUpdateTrack_Click(sender As Object, e As EventArgs) Handles btnUpdateTrack.Click

        If TextBoxHiddenId.Text = "" Then
            MsgBox("No item selected!")
            Exit Sub
        End If

        If cbGenre.SelectedItem Is Nothing Then
            MsgBox("Please select a genre.")
            Exit Sub
        End If

        Dim query As String = "UPDATE tracks_tbl SET title = @title, artist= @artist, genre= @genre, duration = @duration WHERE id = @id"

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", CInt(TextBoxHiddenId.Text))
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text)
                    cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", cbGenre.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@duration", txtDuration.Text)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Record updated successfully.")
            LoadTable()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub btnDeleteTrack_Click(sender As Object, e As EventArgs) Handles btnDeleteTrack.Click

        If TextBoxHiddenId.Text = "" Then
            MsgBox("No item selected!")
            Exit Sub
        End If

        Dim query As String = "UPDATE tracks_tbl SET is_deleted = 1 WHERE id = @id;"

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", CInt(TextBoxHiddenId.Text))
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Record deleted successfully")
            LoadTable()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub


    Private Sub btnLoadTracks_Click(sender As Object, e As EventArgs) Handles btnLoadTracks.Click
        LoadTable()
    End Sub

    Private Sub LoadTable()
        Dim query As String = "SELECT id, title, artist, genre, duration, is_deleted FROM tracks_tbl WHERE is_deleted = 0"

        Try
            Using conn As New MySqlConnection(connectionString)
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)

                dgvAll.DataSource = table
                dgvAll.Columns("id").Visible = False
                dgvAll.Columns("is_deleted").Visible = False
            End Using

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub




    Private Sub dgvAll_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAll.CellDoubleClick
        If e.RowIndex >= 0 Then

            Dim selectedRow As DataGridViewRow = dgvAll.Rows(e.RowIndex)


            TextBoxHiddenId.Text = selectedRow.Cells("id").Value.ToString()

            txtTitle.Text = selectedRow.Cells("title").Value.ToString()
            txtArtist.Text = selectedRow.Cells("artist").Value.ToString()
            cbGenre.SelectedItem = selectedRow.Cells("genre").Value.ToString()
            txtDuration.Text = selectedRow.Cells("duration").Value.ToString()

        End If
    End Sub

End Class
