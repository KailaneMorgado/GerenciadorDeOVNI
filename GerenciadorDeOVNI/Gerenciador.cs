using BibliotecaOVNI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GerenciadorDeOVNI
{
    public partial class Gerenciador : Form
    {
        //Objetos globais:
        BibliotecaOVNI.OVNI ovni;

        public Gerenciador(BibliotecaOVNI.OVNI ovni) //Obrigatoriamente deve-se iniciar passando um OVNI
        {
            InitializeComponent();
            //"copiando" o Ovni vinda da outra janela para um objeto global:
            this.ovni = ovni;

            //Atualizar as informações:
            AtualizarInformacoes();

            //Popular o combobox com os planetas validos:
            cmbPlanetas.Items.AddRange(BibliotecaOVNI.OVNI.PlanetasValidos);
        }

        public void AtualizarInformacoes()
        {
            lblTripulantes.Text = $"Tripulantes: {ovni.QtdTripulantes}";
            lblAbduzidos.Text = $"Abduzidos: {ovni.QtdAbduzidos}";
            lblSituacao.Text = $"Situação: {(ovni.Situacao ? "Ligação" : "Desligado")}";
            lblPlaneta.Text = $"Planeta Atual: {ovni.PlanetaAtual}";
            cmbPlanetas.Text = ovni.PlanetaAtual;

            //Atualizar os botões ligar e desligar:
            btnDesligar.Enabled = ovni.Situacao;
            btnLigar.Enabled = !ovni.Situacao;

            //Ativar/Desativar o grb de acordo com o status da nave:
            grbAbduzidos.Enabled = ovni.Situacao;
            grbPlaneta.Enabled = ovni.Situacao;
            grbTripulantes.Enabled = ovni.Situacao;

            //Verificar se a nave está na terra
            if(ovni.PlanetaAtual == "Terra")
            {
                //Mudar a imagem:
                picboxTerra.Image = Properties.Resources.planeta;
            }
            else
            {
                picboxTerra.Image = null;
            }

            //outra opção de como poderia ser isso de verificar se a nave está na terra:
            //picboxTerra.Image = ovni.PlanetaAtual == "Terra" ? Properties.Resources.planeta : null;
        }

        private void btnLigar_Click(object sender, EventArgs e)
        {
            if (ovni.Ligar())
            {
                MessageBox.Show("O OVNI foi ligado!", "Sucesso!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("O já está ligado!", "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Atualizar as informações:
            AtualizarInformacoes();


        }

        private void btnDesligar_Click(object sender, EventArgs e)
        {
            if (ovni.Desligar())
            {
                MessageBox.Show("O OVNI foi desligado!", "Sucesso!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("O já está desligado!", "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Atualizar as informações:
            AtualizarInformacoes();

        }

        private void btnAddTripulante_Click(object sender, EventArgs e)
        {
            if (ovni.AdicionarTripulante())
            {
                MessageBox.Show("Tripulante Adicionado!", "Sucesso!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("A nave está lotada!", "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Atualizar as informações:
            AtualizarInformacoes();
        }

        private void btnRemoverTripulante_Click(object sender, EventArgs e)
        {
            if (ovni.RemoverTripulante())
            {
                MessageBox.Show("Tripulante Removido!", "Sucesso!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Não é possivel remover mais nenhum tripulante!", "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Atualizar as informações:
            AtualizarInformacoes();
        }

        private void AdicionarAbduzido_Click(object sender, EventArgs e)
        {
            if (ovni.Abduzir())
            {
                MessageBox.Show("Um ser foi abduzido!", "Sucesso!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Atingido quantidade maxima de abduzidos!", "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Atualizar as informações:
            AtualizarInformacoes();
        }

        private void btnRemoverAbduzido_Click(object sender, EventArgs e)
        {
            if (ovni.Desabduzir())
            {
                MessageBox.Show("Ser desabduzido, retornado ao planeta de origem!", "Sucesso!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Não há mais ninguem para desabduzir!", "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Atualizar as informações:
            AtualizarInformacoes();
        }

        private void btnMudarPlaneta_Click(object sender, EventArgs e)
        {
            if (ovni.PlanetaAtual != cmbPlanetas.Text)
            {
                if (ovni.MudarPlaneta(cmbPlanetas.Text))
                {
                    MessageBox.Show($"Você mudou para o planeta {ovni.PlanetaAtual}!", "Sucesso!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Você já está nesse planeta!", "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            

            //Atualizar as informações:
            AtualizarInformacoes();
        }

        private void btnRetornarPlaneta_Click(object sender, EventArgs e)
        {
            if (ovni.RetornarAoPlanetaDeOrigem())
            {
                MessageBox.Show($"Você retornou ao seu planeta de origem!", "Sucesso!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            //Atualizar as informações:
            AtualizarInformacoes();
        }

         
    }
}
