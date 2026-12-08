using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bloknot2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void загрузитьToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK);
            {
                string filePath = openFileDialog1.FileName;

                try
                {
                    string fileContent = File.ReadAllText(filePath);
                    richTextBox1.Text = fileContent;
                }
                catch (Exception ex) 
                { 
                    Console.WriteLine(ex.Message); 
                }
            }
            
        }


        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

            if (saveFileDialog1.ShowDialog() == DialogResult.OK) ;
            {
                string filePath = saveFileDialog1.FileName;

                try
                {
                    string textToSave = richTextBox1.Text;
                    File.WriteAllText(filePath, textToSave);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void сохранитьToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK) ;
            {
                string filePath = saveFileDialog1.FileName;

                try
                {
                    string textToSave = richTextBox1.Text;
                    File.WriteAllText(filePath, textToSave);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private void печатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrintDocument printdoc = new PrintDocument();
            printdoc.PrintPage += PrintPageHandler;

            printDialog1.Document= printdoc;

            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    printdoc.Print();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        void PrintPageHandler (object sender, PrintPageEvenArgs e)
        {
            Bitmap bmp = new Bitmap(te)
        }
    }
}
