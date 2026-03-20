using System;
using System.Collections.Generic;
using System.Text;

namespace TestWinForms
{
    internal class Temperatura
    {
        double celsius;
        DateTime dataHora;
        public Temperatura(double celsius)
        {
            this.celsius = celsius;
            dataHora = DateTime.Now;
        }   
        public double Celsius
        {
            get { return celsius; }
            set { celsius = value; }
        }
        public DateTime DataHora
        {
            get { return dataHora; }
            set { dataHora = value; }
        }
    }
}
