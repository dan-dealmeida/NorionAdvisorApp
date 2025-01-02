using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Dapper;
using NorionAdvisor.Models;

namespace NorionAdvisor.Services
{
    public class MenuService
    {
        private readonly string _connectionString;

        public MenuService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<MenuItem> GetMenuItemsByNivel(int nivel)
        {
            try
            {
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();

                    // Updated query with the correct column names
                    string query = "SELECT idmenus, nome, proximoNivel FROM Menu WHERE nivel = @Nivel ORDER BY ordem";
                    return dbConnection.Query<MenuItem>(query, new { Nivel = nivel }).AsList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar opções de menu: {ex.Message}");
                return new List<MenuItem>();
            }
        }

    }

    
}
