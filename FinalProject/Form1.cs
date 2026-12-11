using System;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            Shape[] shapeArray = {
                new Rectangle(0, 0, 10, 10),
                new Rectangle(0, 0, 2, 5),
                new Circle(0, 0, 15),
                new Circle(0, 0, 2),
                new Triangle(0, 0, 10, 10),
                new Triangle(0, 0, 3, 5),
            };

                for (int i = 0; i < shapeArray.Length; i++)
                {
                    if (shapeArray[i] is Rectangle)
                    {
                        ShapesListBox.Items.Add("Rectangle, Area: " + shapeArray[i].GetArea());
                }
                    else if (shapeArray[i] is Circle)
                    {
                        ShapesListBox.Items.Add("Circle, Area: " + shapeArray[i].GetArea());
                    }
                    else if (shapeArray[i] is Triangle)
                    {
                        ShapesListBox.Items.Add("Triangle, Area: " + shapeArray[i].GetArea());
                    }
                }

            studentsTableAdapter.Insert(1, "John", "Doe", 3.5m);
            studentsTableAdapter.Insert(2, "Jane", "Smith", 3.8m);
            studentsTableAdapter.Insert(3, "Bob", "Johnson", 3.2m);
            studentsTableAdapter.Insert(4, "Alice", "Williams", 3.9m);
            studentsTableAdapter.Insert(5, "Charlie", "Brown", 3.1m);

            studentsTableAdapter.Fill(studentsDataSet.Students);
        }

        private void ClearTextBoxes()
        {
            StudentIDTextBox.Clear();
            FirstNameTextBox.Clear();
            LastNameTextBox.Clear();
            GPATextBox.Clear();
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (StudentIDTextBox.Text == "") { return; }

            try
            {
                int studentID = int.Parse(StudentIDTextBox.Text);
                string firstName = FirstNameTextBox.Text;
                string lastName = LastNameTextBox.Text;
                decimal gpa = decimal.Parse(GPATextBox.Text);

                this.studentsTableAdapter.Insert(studentID, firstName, lastName, gpa);
                this.studentsTableAdapter.Fill(this.studentsDataSet.Students);

                ClearTextBoxes();
            }
            catch
            {

            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (StudentIDTextBox.Text == "") { return; }

            try
            {
                int studentID = int.Parse(StudentIDTextBox.Text);
                string firstName = FirstNameTextBox.Text;
                string lastName = LastNameTextBox.Text;
                decimal gpa = decimal.Parse(GPATextBox.Text);

                if (this.studentsTableAdapter.GetData().FindByStudentID(studentID) == null) { return; }

                this.studentsTableAdapter.Delete(studentID, firstName, lastName, gpa);
                this.studentsTableAdapter.Fill(this.studentsDataSet.Students);

                ClearTextBoxes();
            }
            catch
            {

            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (StudentIDTextBox.Text == "") { return; }

            try
            {
                int studentID = int.Parse(StudentIDTextBox.Text);
                string firstName = FirstNameTextBox.Text;
                string lastName = LastNameTextBox.Text;
                decimal gpa = decimal.Parse(GPATextBox.Text);

                if (this.studentsTableAdapter.GetData().FindByStudentID(studentID) == null) { return; }

                string originalFirstName = this.studentsTableAdapter.GetData().FindByStudentID(studentID).FirstName;
                string originalLastName = this.studentsTableAdapter.GetData().FindByStudentID(studentID).LastName;
                decimal originalGPA = this.studentsTableAdapter.GetData().FindByStudentID(studentID).GPA;

                this.studentsTableAdapter.Update(firstName, lastName, gpa, studentID, originalFirstName, originalLastName, originalGPA);
                this.studentsTableAdapter.Fill(this.studentsDataSet.Students);

                ClearTextBoxes();
            }
            catch
            {

            }
        }
    }
}

abstract class Shape
{
    public int X { get; set; }
    public int Y { get; set; }

    public Shape(int x, int y)
    {
        X = x;
        Y = y;
    }

    public abstract double GetArea();
}

class Rectangle : Shape
{

    public int Width { get; set; }
    public int Height { get; set; }

    public Rectangle(int x, int y, int width, int height) : base(x, y)
    {
        Width = width;
        Height = height;
    }


    public override double GetArea() { return Width * Height; }
}

class Circle : Shape
{

    public int Radius { get; set; }

    public Circle(int x, int y, int radius) : base(x, y)
    {
        Radius = radius;
    }

    public override double GetArea() { return Math.PI * Radius * Radius; }
}

class Triangle : Shape
{

    public int Base { get; set; }
    public int Height { get; set; }

    public Triangle(int x, int y, int base_, int height) : base(x, y)
    {
        Base = base_;
        Height = height;
    }

    public override double GetArea() { return Base * Height / 2F; }
}