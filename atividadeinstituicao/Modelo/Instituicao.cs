namespace Modelo
{
    public class Instituicao
    {
        public string Nome { get; set; }
        public Endereco Endereco { get; set; }
        public Departamento[] Departamentos { get; } = new Departamento[10];

        private int quantidadeDepartamentos = 0;

        public void RegistrarDepartamento(Departamento d)
        {
            if (quantidadeDepartamentos < 10)
                Departamentos[quantidadeDepartamentos++] = d;
        }
    }
}