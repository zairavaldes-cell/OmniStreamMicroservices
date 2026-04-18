namespace DescuentosService.Services
{
    public class MotorDescuentos
    {
        public decimal CalcularDescuento(string tipoUsuario, decimal precio)
        {
            if (tipoUsuario == "VIP")
                return precio * 0.8m;

            if (tipoUsuario == "Regular")
                return precio * 0.9m;

            return precio;
        }
    }
}