using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Calculator_kval_2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtResult;
        private Button btn7, btn8, btn9, btnDivide;
        private Button btn4, btn5, btn6, btnMultiply;
        private Button btn1, btn2, btn3, btnSubtract;
        private Button btn0, btnPoint, btnEquals, btnAdd;
        private Button btnClear, btnSqrt, btnPower;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtResult = new TextBox();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnDivide = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnMultiply = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnSubtract = new Button();
            btn0 = new Button();
            btnPoint = new Button();
            btnEquals = new Button();
            btnAdd = new Button();
            btnClear = new Button();
            btnSqrt = new Button();
            btnPower = new Button();
            SuspendLayout();
            // 
            // txtResult
            // 
            txtResult.Font = new Font("Segoe UI", 18F);
            txtResult.Location = new Point(14, 16);
            txtResult.Margin = new Padding(3, 4, 3, 4);
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(340, 47);
            txtResult.TabIndex = 0;
            txtResult.TextAlign = HorizontalAlignment.Right;
            // 
            // btn7
            // 
            btn7.Font = new Font("Segoe UI", 14F);
            btn7.Location = new Point(14, 93);
            btn7.Margin = new Padding(3, 4, 3, 4);
            btn7.Name = "btn7";
            btn7.Size = new Size(80, 67);
            btn7.TabIndex = 1;
            btn7.Text = "7";
            btn7.Click += ButtonNumber_Click;
            // 
            // btn8
            // 
            btn8.Font = new Font("Segoe UI", 14F);
            btn8.Location = new Point(101, 93);
            btn8.Margin = new Padding(3, 4, 3, 4);
            btn8.Name = "btn8";
            btn8.Size = new Size(80, 67);
            btn8.TabIndex = 2;
            btn8.Text = "8";
            btn8.Click += ButtonNumber_Click;
            // 
            // btn9
            // 
            btn9.Font = new Font("Segoe UI", 14F);
            btn9.Location = new Point(187, 93);
            btn9.Margin = new Padding(3, 4, 3, 4);
            btn9.Name = "btn9";
            btn9.Size = new Size(80, 67);
            btn9.TabIndex = 3;
            btn9.Text = "9";
            btn9.Click += ButtonNumber_Click;
            // 
            // btnDivide
            // 
            btnDivide.Font = new Font("Segoe UI", 14F);
            btnDivide.Location = new Point(274, 93);
            btnDivide.Margin = new Padding(3, 4, 3, 4);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(80, 67);
            btnDivide.TabIndex = 4;
            btnDivide.Text = "/";
            btnDivide.Click += btnDivide_Click;
            // 
            // btn4
            // 
            btn4.Font = new Font("Segoe UI", 14F);
            btn4.Location = new Point(14, 168);
            btn4.Margin = new Padding(3, 4, 3, 4);
            btn4.Name = "btn4";
            btn4.Size = new Size(80, 67);
            btn4.TabIndex = 5;
            btn4.Text = "4";
            btn4.Click += ButtonNumber_Click;
            // 
            // btn5
            // 
            btn5.Font = new Font("Segoe UI", 14F);
            btn5.Location = new Point(101, 168);
            btn5.Margin = new Padding(3, 4, 3, 4);
            btn5.Name = "btn5";
            btn5.Size = new Size(80, 67);
            btn5.TabIndex = 6;
            btn5.Text = "5";
            btn5.Click += ButtonNumber_Click;
            // 
            // btn6
            // 
            btn6.Font = new Font("Segoe UI", 14F);
            btn6.Location = new Point(187, 168);
            btn6.Margin = new Padding(3, 4, 3, 4);
            btn6.Name = "btn6";
            btn6.Size = new Size(80, 67);
            btn6.TabIndex = 7;
            btn6.Text = "6";
            btn6.Click += ButtonNumber_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.Font = new Font("Segoe UI", 14F);
            btnMultiply.Location = new Point(274, 168);
            btnMultiply.Margin = new Padding(3, 4, 3, 4);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(80, 67);
            btnMultiply.TabIndex = 8;
            btnMultiply.Text = "*";
            btnMultiply.Click += btnMultiply_Click;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 14F);
            btn1.Location = new Point(14, 243);
            btn1.Margin = new Padding(3, 4, 3, 4);
            btn1.Name = "btn1";
            btn1.Size = new Size(80, 67);
            btn1.TabIndex = 9;
            btn1.Text = "1";
            btn1.Click += ButtonNumber_Click;
            // 
            // btn2
            // 
            btn2.Font = new Font("Segoe UI", 14F);
            btn2.Location = new Point(101, 243);
            btn2.Margin = new Padding(3, 4, 3, 4);
            btn2.Name = "btn2";
            btn2.Size = new Size(80, 67);
            btn2.TabIndex = 10;
            btn2.Text = "2";
            btn2.Click += ButtonNumber_Click;
            // 
            // btn3
            // 
            btn3.Font = new Font("Segoe UI", 14F);
            btn3.Location = new Point(187, 243);
            btn3.Margin = new Padding(3, 4, 3, 4);
            btn3.Name = "btn3";
            btn3.Size = new Size(80, 67);
            btn3.TabIndex = 11;
            btn3.Text = "3";
            btn3.Click += ButtonNumber_Click;
            // 
            // btnSubtract
            // 
            btnSubtract.Font = new Font("Segoe UI", 14F);
            btnSubtract.Location = new Point(274, 243);
            btnSubtract.Margin = new Padding(3, 4, 3, 4);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(80, 67);
            btnSubtract.TabIndex = 12;
            btnSubtract.Text = "-";
            btnSubtract.Click += btnSubtract_Click;
            // 
            // btn0
            // 
            btn0.Font = new Font("Segoe UI", 14F);
            btn0.Location = new Point(14, 317);
            btn0.Margin = new Padding(3, 4, 3, 4);
            btn0.Name = "btn0";
            btn0.Size = new Size(80, 67);
            btn0.TabIndex = 13;
            btn0.Text = "0";
            btn0.Click += ButtonNumber_Click;
            // 
            // btnPoint
            // 
            btnPoint.Font = new Font("Segoe UI", 14F);
            btnPoint.Location = new Point(101, 317);
            btnPoint.Margin = new Padding(3, 4, 3, 4);
            btnPoint.Name = "btnPoint";
            btnPoint.Size = new Size(80, 67);
            btnPoint.TabIndex = 14;
            btnPoint.Text = ",";
            btnPoint.Click += btnPoint_Click;
            // 
            // btnEquals
            // 
            btnEquals.Font = new Font("Segoe UI", 14F);
            btnEquals.Location = new Point(187, 317);
            btnEquals.Margin = new Padding(3, 4, 3, 4);
            btnEquals.Name = "btnEquals";
            btnEquals.Size = new Size(80, 67);
            btnEquals.TabIndex = 15;
            btnEquals.Text = "=";
            btnEquals.Click += btnEquals_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 14F);
            btnAdd.Location = new Point(274, 317);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(80, 67);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "+";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 14F);
            btnClear.Location = new Point(14, 392);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(167, 67);
            btnClear.TabIndex = 17;
            btnClear.Text = "C";
            btnClear.Click += btnClear_Click;
            // 
            // btnSqrt
            // 
            btnSqrt.Font = new Font("Segoe UI", 14F);
            btnSqrt.Location = new Point(187, 392);
            btnSqrt.Margin = new Padding(3, 4, 3, 4);
            btnSqrt.Name = "btnSqrt";
            btnSqrt.Size = new Size(80, 67);
            btnSqrt.TabIndex = 18;
            btnSqrt.Text = "√";
            btnSqrt.Click += btnSqrt_Click;
            // 
            // btnPower
            // 
            btnPower.Font = new Font("Segoe UI", 14F);
            btnPower.Location = new Point(274, 392);
            btnPower.Margin = new Padding(3, 4, 3, 4);
            btnPower.Name = "btnPower";
            btnPower.Size = new Size(80, 67);
            btnPower.TabIndex = 19;
            btnPower.Text = "x^y";
            btnPower.Click += btnPower_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(369, 481);
            Controls.Add(btnPower);
            Controls.Add(btnSqrt);
            Controls.Add(btnClear);
            Controls.Add(btnAdd);
            Controls.Add(btnEquals);
            Controls.Add(btnPoint);
            Controls.Add(btn0);
            Controls.Add(btnSubtract);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btnMultiply);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btnDivide);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(txtResult);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Калькулятор";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}