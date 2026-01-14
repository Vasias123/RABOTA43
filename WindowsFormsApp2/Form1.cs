using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp2.FolderforModel;


namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static Model1 db = new Model1();
        
        List<Table_Motorbike> Motorbikes = db.Table_Motorbike.ToList();
        int AccNumber = 0;
        
        private void Loading()
        {
            userControlName1.Fill(Motorbikes[AccNumber]);
            userControlName2.Fill(Motorbikes[AccNumber + 1]);

        }

        private void Loading(bool Incr)
        {
            if (Incr == true && Motorbikes.Count > AccNumber + 2)
                AccNumber++;
            else if (Incr == false && 0 <= AccNumber - 1)
                AccNumber--;
            else
                return;
            Loading();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Loading();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Loading(true);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Loading(false);
        }

        private void userControlName1_Load(object sender, EventArgs e)
        {

        }

        private void userControlName2_Load(object sender, EventArgs e)
        {

        }

    }
}
