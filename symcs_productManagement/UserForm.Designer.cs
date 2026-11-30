namespace symcs_productManagement
{
    partial class UserForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.productTabPage = new System.Windows.Forms.TabPage();
            this.productSearchButton = new System.Windows.Forms.Button();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.productSearchBox = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.requestTabPage = new System.Windows.Forms.TabPage();
            this.requestDay = new System.Windows.Forms.TextBox();
            this.requestMonth = new System.Windows.Forms.TextBox();
            this.requestYear = new System.Windows.Forms.TextBox();
            this.radioButton17 = new System.Windows.Forms.RadioButton();
            this.requestDeleteButton = new System.Windows.Forms.Button();
            this.requestModifyButton = new System.Windows.Forms.Button();
            this.requestAddButton = new System.Windows.Forms.Button();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.requestAmountTextBox = new System.Windows.Forms.TextBox();
            this.productIDTextBox2 = new System.Windows.Forms.TextBox();
            this.requestSearchButton = new System.Windows.Forms.Button();
            this.radioButton7 = new System.Windows.Forms.RadioButton();
            this.radioButton8 = new System.Windows.Forms.RadioButton();
            this.label24 = new System.Windows.Forms.Label();
            this.requestSearchBox = new System.Windows.Forms.TextBox();
            this.dataGridView4 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label22 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.productTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.requestTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(223, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(207, 15);
            this.label1.TabIndex = 8;
            this.label1.Text = "삼육서울병원 물품관리시스템";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(354, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 15);
            this.label2.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(570, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(149, 15);
            this.label3.TabIndex = 10;
            this.label3.Text = "간호부 | 환영합니다.";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.productTabPage);
            this.tabControl1.Controls.Add(this.requestTabPage);
            this.tabControl1.Location = new System.Drawing.Point(13, 66);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(775, 523);
            this.tabControl1.TabIndex = 11;
            // 
            // productTabPage
            // 
            this.productTabPage.Controls.Add(this.productSearchButton);
            this.productTabPage.Controls.Add(this.radioButton2);
            this.productTabPage.Controls.Add(this.radioButton1);
            this.productTabPage.Controls.Add(this.label4);
            this.productTabPage.Controls.Add(this.productSearchBox);
            this.productTabPage.Controls.Add(this.dataGridView1);
            this.productTabPage.Location = new System.Drawing.Point(4, 25);
            this.productTabPage.Name = "productTabPage";
            this.productTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.productTabPage.Size = new System.Drawing.Size(767, 494);
            this.productTabPage.TabIndex = 0;
            this.productTabPage.Text = "물품 조회";
            this.productTabPage.UseVisualStyleBackColor = true;
            // 
            // productSearchButton
            // 
            this.productSearchButton.Location = new System.Drawing.Point(658, 31);
            this.productSearchButton.Name = "productSearchButton";
            this.productSearchButton.Size = new System.Drawing.Size(103, 23);
            this.productSearchButton.TabIndex = 27;
            this.productSearchButton.Text = "검색";
            this.productSearchButton.UseVisualStyleBackColor = true;
            this.productSearchButton.Click += new System.EventHandler(this.productSearchButton_Click);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(187, 6);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(138, 19);
            this.radioButton2.TabIndex = 26;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "물품명으로 찾기";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(51, 6);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(138, 19);
            this.radioButton1.TabIndex = 25;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "물품코드로 찾기";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(6, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 15);
            this.label4.TabIndex = 22;
            this.label4.Text = "검색";
            // 
            // productSearchBox
            // 
            this.productSearchBox.Location = new System.Drawing.Point(6, 29);
            this.productSearchBox.Name = "productSearchBox";
            this.productSearchBox.Size = new System.Drawing.Size(646, 25);
            this.productSearchBox.TabIndex = 24;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(6, 60);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 27;
            this.dataGridView1.Size = new System.Drawing.Size(755, 428);
            this.dataGridView1.TabIndex = 23;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // requestTabPage
            // 
            this.requestTabPage.Controls.Add(this.requestDay);
            this.requestTabPage.Controls.Add(this.requestMonth);
            this.requestTabPage.Controls.Add(this.requestYear);
            this.requestTabPage.Controls.Add(this.radioButton17);
            this.requestTabPage.Controls.Add(this.requestDeleteButton);
            this.requestTabPage.Controls.Add(this.requestModifyButton);
            this.requestTabPage.Controls.Add(this.requestAddButton);
            this.requestTabPage.Controls.Add(this.label20);
            this.requestTabPage.Controls.Add(this.label21);
            this.requestTabPage.Controls.Add(this.requestAmountTextBox);
            this.requestTabPage.Controls.Add(this.label22);
            this.requestTabPage.Controls.Add(this.productIDTextBox2);
            this.requestTabPage.Controls.Add(this.requestSearchButton);
            this.requestTabPage.Controls.Add(this.radioButton7);
            this.requestTabPage.Controls.Add(this.radioButton8);
            this.requestTabPage.Controls.Add(this.label24);
            this.requestTabPage.Controls.Add(this.requestSearchBox);
            this.requestTabPage.Controls.Add(this.dataGridView4);
            this.requestTabPage.Location = new System.Drawing.Point(4, 25);
            this.requestTabPage.Name = "requestTabPage";
            this.requestTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.requestTabPage.Size = new System.Drawing.Size(767, 494);
            this.requestTabPage.TabIndex = 1;
            this.requestTabPage.Text = "물품 신청/내역조회";
            this.requestTabPage.UseVisualStyleBackColor = true;
            // 
            // requestDay
            // 
            this.requestDay.Location = new System.Drawing.Point(707, 178);
            this.requestDay.Name = "requestDay";
            this.requestDay.Size = new System.Drawing.Size(53, 25);
            this.requestDay.TabIndex = 68;
            // 
            // requestMonth
            // 
            this.requestMonth.Location = new System.Drawing.Point(658, 178);
            this.requestMonth.Name = "requestMonth";
            this.requestMonth.Size = new System.Drawing.Size(43, 25);
            this.requestMonth.TabIndex = 67;
            // 
            // requestYear
            // 
            this.requestYear.Location = new System.Drawing.Point(575, 178);
            this.requestYear.Name = "requestYear";
            this.requestYear.Size = new System.Drawing.Size(77, 25);
            this.requestYear.TabIndex = 66;
            // 
            // radioButton17
            // 
            this.radioButton17.AutoSize = true;
            this.radioButton17.Location = new System.Drawing.Point(338, 6);
            this.radioButton17.Name = "radioButton17";
            this.radioButton17.Size = new System.Drawing.Size(138, 19);
            this.radioButton17.TabIndex = 65;
            this.radioButton17.TabStop = true;
            this.radioButton17.Text = "신청일자로 찾기";
            this.radioButton17.UseVisualStyleBackColor = true;
            // 
            // requestDeleteButton
            // 
            this.requestDeleteButton.Location = new System.Drawing.Point(578, 458);
            this.requestDeleteButton.Name = "requestDeleteButton";
            this.requestDeleteButton.Size = new System.Drawing.Size(183, 30);
            this.requestDeleteButton.TabIndex = 64;
            this.requestDeleteButton.Text = "삭제";
            this.requestDeleteButton.UseVisualStyleBackColor = true;
            this.requestDeleteButton.Click += new System.EventHandler(this.requestDeleteButton_Click);
            // 
            // requestModifyButton
            // 
            this.requestModifyButton.Location = new System.Drawing.Point(578, 422);
            this.requestModifyButton.Name = "requestModifyButton";
            this.requestModifyButton.Size = new System.Drawing.Size(183, 30);
            this.requestModifyButton.TabIndex = 63;
            this.requestModifyButton.Text = "수정";
            this.requestModifyButton.UseVisualStyleBackColor = true;
            this.requestModifyButton.Click += new System.EventHandler(this.requestModifyButton_Click);
            // 
            // requestAddButton
            // 
            this.requestAddButton.Location = new System.Drawing.Point(578, 386);
            this.requestAddButton.Name = "requestAddButton";
            this.requestAddButton.Size = new System.Drawing.Size(183, 30);
            this.requestAddButton.TabIndex = 62;
            this.requestAddButton.Text = "추가";
            this.requestAddButton.UseVisualStyleBackColor = true;
            this.requestAddButton.Click += new System.EventHandler(this.requestAddButton_Click_1);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(575, 160);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(156, 15);
            this.label20.TabIndex = 59;
            this.label20.Text = "신청일자 (년도/월/일)";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(575, 111);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(67, 15);
            this.label21.TabIndex = 58;
            this.label21.Text = "신청수량";
            // 
            // requestAmountTextBox
            // 
            this.requestAmountTextBox.Location = new System.Drawing.Point(578, 129);
            this.requestAmountTextBox.Name = "requestAmountTextBox";
            this.requestAmountTextBox.Size = new System.Drawing.Size(183, 25);
            this.requestAmountTextBox.TabIndex = 57;
            // 
            // productIDTextBox2
            // 
            this.productIDTextBox2.Location = new System.Drawing.Point(578, 80);
            this.productIDTextBox2.Name = "productIDTextBox2";
            this.productIDTextBox2.Size = new System.Drawing.Size(183, 25);
            this.productIDTextBox2.TabIndex = 55;
            // 
            // requestSearchButton
            // 
            this.requestSearchButton.Location = new System.Drawing.Point(658, 31);
            this.requestSearchButton.Name = "requestSearchButton";
            this.requestSearchButton.Size = new System.Drawing.Size(103, 23);
            this.requestSearchButton.TabIndex = 52;
            this.requestSearchButton.Text = "검색";
            this.requestSearchButton.UseVisualStyleBackColor = true;
            this.requestSearchButton.Click += new System.EventHandler(this.requestSearchButton_Click);
            // 
            // radioButton7
            // 
            this.radioButton7.AutoSize = true;
            this.radioButton7.Location = new System.Drawing.Point(187, 6);
            this.radioButton7.Name = "radioButton7";
            this.radioButton7.Size = new System.Drawing.Size(153, 19);
            this.radioButton7.TabIndex = 51;
            this.radioButton7.TabStop = true;
            this.radioButton7.Text = "신청물품으로 찾기";
            this.radioButton7.UseVisualStyleBackColor = true;
            // 
            // radioButton8
            // 
            this.radioButton8.AutoSize = true;
            this.radioButton8.Location = new System.Drawing.Point(51, 6);
            this.radioButton8.Name = "radioButton8";
            this.radioButton8.Size = new System.Drawing.Size(138, 19);
            this.radioButton8.TabIndex = 50;
            this.radioButton8.TabStop = true;
            this.radioButton8.Text = "신청번호로 찾기";
            this.radioButton8.UseVisualStyleBackColor = true;
            // 
            // label24
            // 
            this.label24.Location = new System.Drawing.Point(6, 8);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(45, 15);
            this.label24.TabIndex = 47;
            this.label24.Text = "검색";
            // 
            // requestSearchBox
            // 
            this.requestSearchBox.Location = new System.Drawing.Point(6, 29);
            this.requestSearchBox.Name = "requestSearchBox";
            this.requestSearchBox.Size = new System.Drawing.Size(646, 25);
            this.requestSearchBox.TabIndex = 49;
            // 
            // dataGridView4
            // 
            this.dataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView4.Location = new System.Drawing.Point(6, 60);
            this.dataGridView4.Name = "dataGridView4";
            this.dataGridView4.RowHeadersWidth = 51;
            this.dataGridView4.RowTemplate.Height = 27;
            this.dataGridView4.Size = new System.Drawing.Size(563, 428);
            this.dataGridView4.TabIndex = 48;
            this.dataGridView4.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView4_CellClick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(658, 33);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(126, 27);
            this.button1.TabIndex = 12;
            this.button1.Text = "로그아웃";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::symcs_productManagement.Properties.Resources.image;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(205, 45);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(575, 62);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(67, 15);
            this.label22.TabIndex = 56;
            this.label22.Text = "물품코드";
            // 
            // UserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 598);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "UserForm";
            this.Text = "물품관리시스템";
            this.tabControl1.ResumeLayout(false);
            this.productTabPage.ResumeLayout(false);
            this.productTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.requestTabPage.ResumeLayout(false);
            this.requestTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage productTabPage;
        private System.Windows.Forms.TabPage requestTabPage;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button productSearchButton;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox productSearchBox;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox requestDay;
        private System.Windows.Forms.TextBox requestMonth;
        private System.Windows.Forms.TextBox requestYear;
        private System.Windows.Forms.RadioButton radioButton17;
        private System.Windows.Forms.Button requestDeleteButton;
        private System.Windows.Forms.Button requestModifyButton;
        private System.Windows.Forms.Button requestAddButton;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox requestAmountTextBox;
        private System.Windows.Forms.TextBox productIDTextBox2;
        private System.Windows.Forms.Button requestSearchButton;
        private System.Windows.Forms.RadioButton radioButton7;
        private System.Windows.Forms.RadioButton radioButton8;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox requestSearchBox;
        private System.Windows.Forms.DataGridView dataGridView4;
        private System.Windows.Forms.Label label22;
    }
}