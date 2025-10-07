namespace Alvaro.MultiDatabase.Model.Enums
{
    public enum RolEnum
    {
        Administrador = 1,
        Jefatura = 2,
        AsistenteSocial = 3,
        Contador = 4,
        Administrativo = 5,
        Afiliado = 6
    }
    public static class RolExtensions
    {
        public static int Value(this RolEnum enumThis)
        {
            return (int)enumThis;
        }

        public static string ToString(this RolEnum enumThis)
        {
            return enumThis.Value().ToString();
        }
    }
}
