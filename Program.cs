using System;
using Dapper;
using Microsoft.Data.SqlClient;
using PocDapper.Models;

namespace PocDapper
{
    class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Conecatando");

            const string connectionString = "Server=localhost,1433;Database=Blog;User ID=sa;Password=1q2w3e4r@#$;Trusted_Connection=False; TrustServerCertificate=True;";




            using (var connection = new SqlConnection(connectionString))
            {
                Console.WriteLine("Conectado");


                //CreateCategory(connection);
                //UpdateCategory(connection);
                //DeleteCategory(connection);
                ListCategories(connection);

            }

            Console.WriteLine("Encerrando function");
        }


        static void ListCategories(SqlConnection connection)
        {
            var categories = connection.Query<Category2>("Select Id, Name as Title from dbo.Category2");

            foreach (var item in categories)
            {
                Console.WriteLine($" {item.Id} = {item.Title}");
            }
        }

        static void CreateCategory(SqlConnection connection)
        {
            var category = new Category2();
            category.Id = Guid.NewGuid();
            category.Title = "Amazon AWS";
            category.Slug = "aws";

            var insertSql = @"Insert into [Category2] 
                        VALUES (
                        @Id, 
                        @Name, 
                        @Slug)";

            var rows = connection.Execute(insertSql, new
            {
                category.Id,
                Name = category.Title,
                category.Slug
            });

            Console.WriteLine($"{rows} linhas inseridas");
        }

        static void UpdateCategory(SqlConnection connection)
        {

            var updateQuery = "UPDATE [Category2] Set [Name]= @Title Where [Id] = @id";

            var rows = connection.Execute(updateQuery, new
            {
                id = new Guid("05471aaa-d00d-4cc9-9631-c71d51c3109c"),
                Title = "Amazon AWS 2"
            });

            Console.WriteLine($"{rows} registros atualizados");
        }

        static void DeleteCategory(SqlConnection connection)
        {
            var deleteQuery = "Delete FROM [Category2]Where [Id] = @id";

            var rows = connection.Execute(deleteQuery, new
            {
                id = new Guid("05471aaa-d00d-4cc9-9631-c71d51c3109c"),
            });

            Console.WriteLine($"{rows} registros excluidos");
        }


    }

}

