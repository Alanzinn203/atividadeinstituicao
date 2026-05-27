using Modelo;
using Servico;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SegundoProjeto
{
    public class DisciplinaForm : Form
    {
        
        private TextBox txtID; 
        private TextBox txtNome;
        private TextBox txtCargaHoraria;
        private Button buttonGravar;
        private DataGridView dgvDisciplinas;
        private Label lblNome;
        private Label lblCargaHoraria;

        
        private DisciplinaServico disciplinaServico;

        public DisciplinaForm()
        {
            CriarTelaViaCodigo();

            
            disciplinaServico = new DisciplinaServico();
            AtualizarDataGridView();
        }

        private void CriarTelaViaCodigo()
        {
            this.Size = new Size(400, 450);
            this.Text = "Cadastro de Disciplinas";
            this.StartPosition = FormStartPosition.CenterScreen;

            
            txtID = new TextBox() { Visible = false, Text = "0" };

            lblNome = new Label() { Text = "Nome:", Location = new Point(20, 20) };
            txtNome = new TextBox() { Location = new Point(20, 40), Width = 200 };

            lblCargaHoraria = new Label() { Text = "Carga Horária:", Location = new Point(20, 70) };
            txtCargaHoraria = new TextBox() { Location = new Point(20, 90), Width = 100 };

            buttonGravar = new Button() { Text = "Gravar", Location = new Point(20, 130) };
            buttonGravar.Click += buttonGravar_Click;

            dgvDisciplinas = new DataGridView()
            {
                Location = new Point(20, 170),
                Size = new Size(340, 200),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            
            this.Controls.Add(txtID);
            this.Controls.Add(lblNome);
            this.Controls.Add(txtNome);
            this.Controls.Add(lblCargaHoraria);
            this.Controls.Add(txtCargaHoraria);
            this.Controls.Add(buttonGravar);
            this.Controls.Add(dgvDisciplinas);
        }

        private void buttonGravar_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtCargaHoraria.Text))
                {
                    MessageBox.Show("Por favor, preencha todos os campos antes de gravar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var novaDisciplina = new Disciplina()
                {
                    
                    DisciplinaId = Convert.ToInt64(txtID.Text),
                    Nome = txtNome.Text,
                    CargaHoraria = Convert.ToInt32(txtCargaHoraria.Text),

                    
                    CursoId = 1
                };

                disciplinaServico.Gravar(novaDisciplina);

                MessageBox.Show("Gravação realizada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparControles();
                AtualizarDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao gravar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AtualizarDataGridView()
        {
            try
            {
                dgvDisciplinas.DataSource = null;
               
                dgvDisciplinas.DataSource = disciplinaServico.ObterTodas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar os dados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparControles()
        {
            txtID.Text = "0";
            txtNome.Clear();
            txtCargaHoraria.Clear();
            txtNome.Focus();
        }
    }
}