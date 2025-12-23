Public Class Form1
    ' 定义文件路径，这里建议放在 D 盘根目录方便查看
    Private filePath As String = AppDomain.CurrentDomain.BaseDirectory & "MyNotes.txt"

    ' 对应你图中的 Button1_Click (保存按钮)
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            ' 极速保存：将 TextBox1 的内容写入文件
            My.Computer.FileSystem.WriteAllText(filePath, TextBox1.Text, False)
            MsgBox("保存成功！")
        Catch ex As Exception
            MsgBox("保存出错：" & ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            ' 极速读取：先判断文件是否存在
            If My.Computer.FileSystem.FileExists(filePath) Then
                TextBox1.Text = My.Computer.FileSystem.ReadAllText(filePath)
            Else
                MsgBox("文件还没创建呢，请先输入内容并保存。")
            End If
        Catch ex As Exception
            MsgBox("读取出错：" & ex.Message)
        End Try
    End Sub
End Class
