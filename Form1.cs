using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ArtificialInteligenceProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int no = Convert.ToInt32(t1.Text);
            string name = t2.Text;
            int age = Convert.ToInt32(t3.Text);
            double blud = Convert.ToDouble(t4.Text);
            double brith= Convert.ToDouble(t5.Text);
            double temp = Convert.ToDouble(t6.Text);
            double heart = Convert.ToDouble(t7.Text);
            string sym = t8.Text;
            if (sym == "سعال" || sym == "صعوبة في التنفس" || sym == "حمى وتعرق ونفضان وارتجاف" || sym == "سرعة التنفس" || sym == "غثيانا و قيئا و إسهالا" && blud < 90 && brith >= 30 && temp < 37 && heart < 50 || heart > 100)
            {
                if (age <= 1)
                {
                    MessageBox.Show(name + " " + "هذ الطفل مصاب بمرض الإلتهاب الرئوي وهو في مرحلة الخطر يجب احتجازه بالمشفى لممارسة إجراءات العلاج");
                }
                else if (age >= 2 && age <= 10)
                {
                    MessageBox.Show(name +" "+"هذا الطفل مصاب بمرض الإلتهاب الرئوي وهو في مرحلة الخطر المرتفع ");
                }
                else if (age > 10 && age < 65)
                {
                    MessageBox.Show(name + " " + "انت مصاب بمرض الإلتهاب الرئوي ويمكنك تناول المضادات الحيوية وتستعمل أدوية خافظة للحرارة ولا داعي لذهابك إللى المشفى");
                }
                else if (age >= 65)
                {
                    MessageBox.Show(name + " " + "انت مصاب بمرض الإلتهاب الرئوي وتحتاج إلى الدخول إلى المشفى لانك في مرحلة الخطر");
                }
            }
            else
                MessageBox.Show(name+ " " + "انت لست مصاب بمرض الإلتهاب الرئوي ولكن يمكنك ان تقي نفسك بهذه الطرق:1-تلقي الأطفال التتطعيم.2-ممارسة النظافة الجيدة.3-الامتناع عن التدخين.4-الحصول على النوم الكافي.5-ممارسة التمارين الرياضية.6-اتباع نظام غذائي صحي. ");


        }
    }
}
