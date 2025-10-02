using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;


namespace ConsoleApp1
{
    public class FormaZaPrijavu : Form
    {
        Button Prijava = new Button();
        TextBox KorisnickoIme = new TextBox();
        TextBox Lozinka = new TextBox();
        Label KorisnickoImeLabela = new Label();
        Label LozinkaLabela = new Label();
        public FormaZaPrijavu()
        {
            this.Text = "Prijava";
            this.Size = new Size(300, 200);
            KorisnickoImeLabela.Text = "Korisničko ime:";
            KorisnickoImeLabela.Location = new Point(10, 20);
            KorisnickoIme.Location = new Point(120, 20);
            KorisnickoIme.Width = 150;
            LozinkaLabela.Text = "Lozinka:";
            LozinkaLabela.Location = new Point(10, 60);
            Lozinka.Location = new Point(120, 60);
            Lozinka.Width = 150;
            Lozinka.PasswordChar = '*';
            Prijava.Text = "Prijavi se";
            Prijava.Location = new Point(100, 100);
            Prijava.Click += new EventHandler(Prijava_Click);
            this.Controls.Add(KorisnickoImeLabela);
            this.Controls.Add(KorisnickoIme);
            this.Controls.Add(LozinkaLabela);
            this.Controls.Add(Lozinka);
            this.Controls.Add(Prijava);

        }
        private void Prijava_Click(object sender, EventArgs e)
        {
            string korisnickoIme = KorisnickoIme.Text;
            string lozinka = Lozinka.Text;
            if (korisnickoIme == "lucija.matkovic" && lozinka == "e")
            {
                MessageBox.Show("Uspješna prijava!");
            }
            else
            {
                MessageBox.Show("Neuspješna prijava. Pokušajte ponovo.");
            }
        }

    }
}

