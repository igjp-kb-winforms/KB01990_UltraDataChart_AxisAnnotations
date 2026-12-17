using Infragistics.Win.DataVisualization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UltraDataChart_AxisAnnotations_CS.Models;

namespace UltraDataChart_AxisAnnotations_CS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var data = new ProductSales();

            var xAxis = new CategoryXAxis
            {
                Label = "Month",
                DataSource = data
            };

            var yAxis = new NumericYAxis {
                MinimumValue = 0,
                MaximumValue = 700
            };

            //Y 軸
            ValueOverlay horizontalOverlay = new ValueOverlay()
            {
                Value = 400,
                Axis = yAxis,
                Thickness = 3,
                Brush = Brushes.Navy,
                IsAxisAnnotationEnabled = true //注釈の有効化
            };

            //X 軸
            ValueOverlay verticalOverlay = new ValueOverlay()
            {
                Value = 3,
                Axis = xAxis,
                Thickness = 3,
                Brush = Brushes.MediumVioletRed,
                IsAxisAnnotationEnabled = true //注釈の有効化
            };

            //クロスヘア
            CrosshairLayer crosshair = new CrosshairLayer() {
                Brush = Brushes.DarkOrange,
                IsAxisAnnotationEnabled = true //注釈の有効化
            };

            ColumnSeries series = new ColumnSeries();
            series.Brush = Brushes.LightBlue;
            series.Outline = Brushes.LightBlue;
            series.XAxis = xAxis;
            series.YAxis = yAxis;
            series.ValueMemberPath = "Value";
            series.DataSource = data;

            this.ultraDataChart1.Dock = DockStyle.Fill;
            this.ultraDataChart1.Axes.Add(xAxis);
            this.ultraDataChart1.Axes.Add(yAxis);
            this.ultraDataChart1.Series.Add(series);
            //軸注釈の追加
            this.ultraDataChart1.Series.Add(horizontalOverlay);
            this.ultraDataChart1.Series.Add(verticalOverlay);
            //クロスヘアの追加
            this.ultraDataChart1.Series.Add(crosshair);
        }
    }
}
