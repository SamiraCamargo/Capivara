namespace Rota_LivreWEB_API.Models
{
    public class Usuario_Grupo
    {
        // Chave primária (se você criá-la no banco)
        public int id_Usuario_Grupo {  get; set; }
        public int id_usuario { get; set; }
        public int id_grupo {  get; set; }
        //criar uma coluna para o token no banco de dados
        public string token { get; set; }

        public Usuario_Grupo(int Novo_id_Usuario, int Novo_id_grupo)
        {
            id_Usuario_Grupo = Novo_id_Usuario;

            id_usuario = Novo_id_Usuario;

            id_grupo = Novo_id_grupo;
        }
    }

}
