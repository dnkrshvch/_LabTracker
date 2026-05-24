using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml.Serialization;

namespace VT5GraphicsEditor
{
    public class GraphicShape
    {
        public GraphicShape() { }

        public GraphicShape(Color background, Color foreground,
            int width, int height, int thickness)
        {
            Background = background;
            Foreground = foreground;
            ShapeWidth = width;
            ShapeHeight = height;
            Thickness = thickness;
        }

        public Color Background { get; set; }
        public Color Foreground { get; set; }
        public int ShapeWidth { get; set; }
        public int ShapeHeight { get; set; }
        public int Thickness { get; set; }

        public void Draw(Canvas canvas, Point point)
        {
            Polygon polygon = new Polygon();
            polygon.Points.Add(point);
            polygon.Points.Add(new Point(point.X - ShapeHeight, point.Y + ShapeHeight));
            polygon.Points.Add(new Point(point.X + ShapeWidth - ShapeHeight, point.Y + ShapeHeight));
            polygon.Points.Add(new Point(point.X + ShapeWidth, point.Y));
            polygon.Fill = new SolidColorBrush((Color)Background);
            polygon.Stroke = new SolidColorBrush((Color)Foreground);
            polygon.StrokeThickness = Thickness;
            canvas.Children.Add(polygon);
        }
        public void SaveFile()
        {
            SaveFileDialog File = new SaveFileDialog();
            File.Filter = "Файлы (xml)|*.xml|Все файлы|*.*";
            if (File.ShowDialog() != true) return;
            XmlSerializer serializer = new XmlSerializer(typeof(GraphicShape));
            using (FileStream fs = new FileStream(File.FileName, FileMode.Create))
            {
                serializer.Serialize(fs, this);
            }
        }
        public static GraphicShape LoadFile()
        {
            OpenFileDialog File = new OpenFileDialog();
            File.Filter = "Файлы (xml)|*.xml|Все файлы|*.*";
            if (File.ShowDialog() != true) return null;
            XmlSerializer serializer = new XmlSerializer(typeof(GraphicShape));
            GraphicShape shape;
            using (FileStream fs = new FileStream(File.FileName, FileMode.Open))
            {
                shape = (GraphicShape)serializer.Deserialize(fs);
            }
            return shape;
        }
        public override string? ToString()
        {
            return $"Thickness = {Thickness}, Background = {Background}, " +
                $"Foreground ={Foreground}," +
                $"Width = {ShapeWidth}, Height = {ShapeHeight}";
        }
    }
}
