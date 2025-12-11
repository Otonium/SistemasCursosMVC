
namespace Sistema_de_Cursos_MVC__Correcao_.Models
{
    public class Tecnico : Curso
    {
        // metodo de sobrecarga
        public Tecnico() {}

        public Tecnico(string nomeConstrutor, int horasConstrutor) : base(nomeConstrutor, horasConstrutor) {}

        //metodo de sobrescrita
        public override double CalcularPreco()
        {
            return Horas * 20;
        }
    }
}