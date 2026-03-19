using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoPessoalTC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ClickButton(object sender)
        {
            Button btn = (Button)sender;

            var nameButton = btn.Name;

            List<string> operacao = new List<string>();

            if (BoxText.Text != "")
            {
                operacao.Add(BoxText.Text);
            }

            if (nameButton != "btnResultado" && nameButton != "btnApagar" && nameButton != "btnMaisOuMenos")
                operacao.Add(btn.Text);

            List<string> valorApresentado;

            if (operacao.Count > 0 && !string.IsNullOrEmpty(operacao[0]))
            {
                valorApresentado = Regex.Matches(operacao[0], @"\d+\.?\d*|[+\-x÷%]")
                               .Cast<Match>()
                               .Select(m => m.Value)
                               .ToList();
            }
            else
                return;

            switch (nameButton)
            {
                case "btnApagar":
                    if (BoxText.Text != "")
                    {
                        valorApresentado = operacao[0].Select(x => x.ToString()).ToList();

                        valorApresentado.RemoveAt(valorApresentado.Count() - 1);

                        operacao = valorApresentado;
                    }
                    break;
                case "btnApagarTudo":
                    operacao.RemoveAll(x => x.Count() >= 1);
                    break;
                case "btnMaisOuMenos":
                    var posicaoValorAlterado = valorApresentado.Count()  - 1;

                    var valorPosicao = double.Parse(valorApresentado[posicaoValorAlterado]);

                    if (valorApresentado.Count() >= 0 || valorApresentado[valorApresentado.Count() - 2] != "-")
                        valorApresentado[posicaoValorAlterado] = "(" + -valorPosicao + ")";

                    operacao = valorApresentado;
                    break;
            }

            var resultado = new List<string> { string.Concat(operacao) };

            BoxText.Text = resultado[0];

            if (nameButton == "btnResultado")
            {
                try
                {

                    List<string> listaFinal = new List<string>();

                    var posicaoLista = 0;

                    foreach (var campos in valorApresentado)
                    {

                        listaFinal.Add(campos.Replace("x", "*").Replace("÷", "/").Replace(",", "."));

                        if (campos == "%")
                        {
                            double resultadoSoma = 0;

                            double valor = double.Parse(listaFinal[posicaoLista - 1]);

                            valor = valor / 100;


                            for (int i = 0; i < posicaoLista - 1; i++)
                            {
                                if (i % 2 == 0 || i == 0)
                                {
                                    double valorASerMultiplicado = double.Parse(listaFinal[i]);


                                    resultadoSoma = resultadoSoma == 0 ? valorASerMultiplicado * valor : resultadoSoma + valorASerMultiplicado * valor;
                                }
                            }

                            listaFinal[posicaoLista - 1] = resultadoSoma.ToString();

                            listaFinal.RemoveAt(posicaoLista);
                        }

                        posicaoLista++;
                    }

                    var contaFinal = new List<string>() { string.Concat(listaFinal) };

                    var valorRetorno = new DataTable().Compute(contaFinal[0], null);

                    BoxText.Text = valorRetorno.ToString();
                }
                catch(Exception)
                {
                    BoxText.Text = "Error";
                }
            }


        }


        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            ClickButton(sender);

        }

        private void btn8_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btnApagar_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btnSoma_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btnSubtracao_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btnResultado_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btnApagarTudo_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btnMultiplicacao_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btnDivisao_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btnVirgula_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btnPorcentagem_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }

        private void btnMaisOuMenos_Click(object sender, EventArgs e)
        {
            ClickButton(sender);
        }
    }
}
