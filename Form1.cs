using System.Reflection.Metadata;

namespace Interface
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        //Definition des interfaces
        interface IKlasse
        {
            void Klassensprecher();
            void Klassenlehrer();
        }



        //Definition einer Klasse mit dem Interface
        class TSE2 : IKlasse
        {
            public void Klassensprecher()
            {
                MessageBox.Show("Der Klassensprecher ist: Moritz");
            }

            public void Klassenlehrer()
            {
                MessageBox.Show("Der Klassenlehrer ist: Herr Deschner");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            //Objekt der Klasse TSE2 mit dem Interface
            IKlasse myTSE2 = new TSE2();
            myTSE2.Klassensprecher();
            myTSE2.Klassenlehrer();
        }
    }
}
