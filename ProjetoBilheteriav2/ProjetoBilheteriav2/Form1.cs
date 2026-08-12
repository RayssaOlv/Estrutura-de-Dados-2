using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoBilheteriav2
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            this.AutoScroll = true;
            this.Text = "Sistema de Bilheteria - Teatro";
            this.Size = new System.Drawing.Size(1200, 700);

            GerarInterface();
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }
        public enum EstadoPoltrona
        {
            Vaga,
            Inteira,
            Meia
        }

        const int num_fileiras = 15;
        const int num_poltronas = 40;
        EstadoPoltrona[,] teatro = new EstadoPoltrona[num_fileiras, num_poltronas];
        private void GerarInterface()
        {
            int tamanhoBotao = 25;
            int espacamento = 5;
            int margemEsquerda = 20;
            int margemTopo = 20;
            for (int i = 0; i < num_fileiras; i++)
            {
                for (int j = 0; j < num_poltronas; j++)
                {
                    Button btnPoltrona = new Button();
                    btnPoltrona.Width = tamanhoBotao;
                    btnPoltrona.Height = tamanhoBotao;

                    int posX = margemEsquerda + (j * (tamanhoBotao + espacamento));
                    int posY = margemTopo + (i * (tamanhoBotao + espacamento));
                    btnPoltrona.Location = new System.Drawing.Point(posX, posY);

                    btnPoltrona.Tag = new int[] { i, j };

                    // Cor verde = vago
                    btnPoltrona.BackColor = System.Drawing.Color.LightGreen;
                    btnPoltrona.Click += Poltrona_Click;
                    this.Controls.Add(btnPoltrona);
                }
            }
            Button btnFaturamento = new Button();
            btnFaturamento.Text = "Faturamento";
            btnFaturamento.Size = new System.Drawing.Size(120, 40);
            btnFaturamento.Location = new System.Drawing.Point(margemEsquerda, margemTopo + (16 * (tamanhoBotao + espacamento)));
            btnFaturamento.Click += BtnFaturamento_Click;
            this.Controls.Add(btnFaturamento);

            Label lblResultado = new Label();
            lblResultado.Name = "lblResultado";
            lblResultado.AutoSize = true;
            lblResultado.Location = new System.Drawing.Point(margemEsquerda + 140, btnFaturamento.Location.Y + 10);
            lblResultado.Text = "Qtde de lugares ocupados: 0\nValor da bilheteria: R$ 0,00";
            Controls.Add(lblResultado);
        }

            private void Poltrona_Click(object sender, EventArgs e)
        {
            Button btnClicado = sender as Button;


            int[] coordenadas = (int[])btnClicado.Tag;
            int linha = coordenadas[0];
            int coluna = coordenadas[1];


            if (teatro[linha, coluna] != EstadoPoltrona.Vaga)
            {
                MessageBox.Show($"A poltrona F{linha + 1} P{coluna + 1} já está ocupada!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            // Usando um MessageBox com Sim/Não/Cancelar para escolhas
            DialogResult escolha = MessageBox.Show(
                "Selecione o tipo de ingresso:\n\n[SIM] para Inteira\n[NÃO] para Meia-Entrada",
                "Reserva",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (escolha == DialogResult.Yes)
            {
                teatro[linha, coluna] = EstadoPoltrona.Inteira;
                btnClicado.BackColor = System.Drawing.Color.Red; //Vermelho = Inteira
            }
            else if (escolha == DialogResult.No)
            {
                teatro[linha, coluna] = EstadoPoltrona.Meia;
                btnClicado.BackColor = System.Drawing.Color.Orange; //Laranja = Meia
            }
            // Se for Cancel não fazer nada
        }
        private void BtnFaturamento_Click(object sender, EventArgs e)
        {
            int lugaresOcupados = 0;
            double faturamentoTotal = 0.0;

            for (int i = 0; i < num_fileiras; i++)
            {
                for (int j = 0; j < num_poltronas; j++)
                {
                    if (teatro[i, j] != EstadoPoltrona.Vaga)
                    {
                        lugaresOcupados++;

                        double valorBase = 0;
                        if (i <= 4) valorBase = 50.0;
                        else if (i <= 9) valorBase = 30.0;
                        else valorBase = 15.0;

                        if (teatro[i, j] == EstadoPoltrona.Meia)
                        {
                            faturamentoTotal += (valorBase * 0.5);
                        }
                        else
                        {
                            faturamentoTotal += valorBase;
                        }
                    }
                }
            }

            Label lblResultado = (Label)this.Controls["lblResultado"];

            lblResultado.Text = $"Qtde de lugares ocupados: {lugaresOcupados}\nValor da bilheteria: R$ {faturamentoTotal:F2}";
        }
    }
}

