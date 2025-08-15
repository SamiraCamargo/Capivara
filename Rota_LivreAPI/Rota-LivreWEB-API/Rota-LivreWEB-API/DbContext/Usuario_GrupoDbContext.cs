using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Digests;
using Rota_LivreWEB_API.Models;

namespace Rota_LivreWEB_API.DbContext
{
    public class Usuario_GrupoDbContext
    {
     private const string StringDeConexao = "Server=rotalivre.c30u6uc8o0pe.us-east-2.rds.amazonaws.com;Port=3306;Database=rotalivre;Uid=admin;Pwd=$Rotalivre1;";

       public static string Gerar_Link(Usuario_Grupo NovoUsuarioGrupo)
        {
            try
            {
                // Gera um token único
                string token = Guid.NewGuid().ToString();

                // Monta o link de convite com o token
                string linkConvite = $"https://rotalivre.com/api/grupo/participar?token={token}";

                MySqlConnection conexao = new();
                conexao.ConnectionString = StringDeConexao;
                string query = "INSERT INTO usuario_grupo (id_usuario, id_grupo, token) VALUES (@id_usuario, @id_grupo, @token);";
                MySqlCommand comando = new(query, conexao);
                comando.Parameters.AddWithValue("@id_usuario", NovoUsuarioGrupo.id_usuario);
                comando.Parameters.AddWithValue("@id_grupo", NovoUsuarioGrupo.id_grupo);
                comando.Parameters.AddWithValue("@token", token);
                conexao.Open();
                comando.ExecuteNonQuery();
                conexao.Close();

                return linkConvite;
            }
            catch (Exception)
            {
                return "Falha";
            }

        }


        public static string Participar_Do_Grupo(string token)
        {
            try
            {
                MySqlConnection conexao = new();
                conexao.ConnectionString = StringDeConexao;
                string query = "SELECT COUNT(*) FROM usuario_grupo WHERE token = @Token";
                MySqlCommand comando = new(query, conexao);
                comando.Parameters.AddWithValue("@Token", token);
                conexao.Open();
                object resultado = comando.ExecuteScalar();
                conexao.Close();

                if (Convert.ToInt32(resultado) > 0)
                {
                    return "Participação confirmada!";
                }
                else
                {
                    return "Token inválido ou expirado.";
                }
            }
            catch (Exception)
            {
                return "Erro ao tentar participar do grupo.";
            }
        }
    }
}
