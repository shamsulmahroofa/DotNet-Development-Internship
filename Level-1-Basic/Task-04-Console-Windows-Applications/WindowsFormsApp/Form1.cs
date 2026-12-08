
using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp;

public partial class Form1 : Form
{
    private TextBox nameBox = new();
    private TextBox mark1Box = new();
    private TextBox mark2Box = new();
    private TextBox mark3Box = new();
    private Label resultLabel = new();

    public Form1()
    {
        Text = "Student Grade Management System";
        Size = new Size(550, 520);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.WhiteSmoke;

        Label heading = new Label
        {
            Text = "STUDENT GRADE CALCULATOR",
            Font = new Font("Arial", 17, FontStyle.Bold),
            ForeColor = Color.DarkBlue,
            Location = new Point(65, 25),
            Size = new Size(420, 40)
        };

        Controls.Add(heading);

        AddInput("Student Name:", nameBox, 100);
        AddInput("First Mark:", mark1Box, 160);
        AddInput("Second Mark:", mark2Box, 220);
        AddInput("Third Mark:", mark3Box, 280);

        Button calculateButton = new Button
        {
            Text = "Calculate Grade",
            Location = new Point(175, 350),
            Size = new Size(180, 40),
            BackColor = Color.DarkBlue,
            ForeColor = Color.White,
            Font = new Font("Arial", 11, FontStyle.Bold)
        };

        calculateButton.Click += CalculateButton_Click;
        Controls.Add(calculateButton);

        resultLabel.Location = new Point(65, 410);
        resultLabel.Size = new Size(420, 60);
        resultLabel.Font = new Font("Arial", 12, FontStyle.Bold);
        resultLabel.ForeColor = Color.DarkGreen;

        Controls.Add(resultLabel);
    }

    private void AddInput(string title, TextBox box, int y)
    {
        Label label = new Label
        {
            Text = title,
            Location = new Point(65, y),
            Size = new Size(120, 30),
            Font = new Font("Arial", 10)
        };

        box.Location = new Point(200, y);
        box.Size = new Size(220, 30);

        Controls.Add(label);
        Controls.Add(box);
    }

    private void CalculateButton_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(nameBox.Text))
        {
            MessageBox.Show("Please enter student name.");
            return;
        }

        if (!double.TryParse(mark1Box.Text, out double m1) ||
            !double.TryParse(mark2Box.Text, out double m2) ||
            !double.TryParse(mark3Box.Text, out double m3))
        {
            MessageBox.Show("Please enter valid marks.");
            return;
        }

        if (m1 < 0 || m1 > 100 ||
            m2 < 0 || m2 > 100 ||
            m3 < 0 || m3 > 100)
        {
            MessageBox.Show("Marks must be between 0 and 100.");
            return;
        }

        double average = (m1 + m2 + m3) / 3;

        string grade = average >= 75 ? "A" :
                       average >= 65 ? "B" :
                       average >= 55 ? "C" :
                       average >= 35 ? "S" : "F";

        resultLabel.Text =
            $"Student: {nameBox.Text}\n" +
            $"Average: {average:F2} | Grade: {grade}";
    }
}
