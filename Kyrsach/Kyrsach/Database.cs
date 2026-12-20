using System;
using System.Collections.Generic;
using System.IO;
using Npgsql;

namespace Kyrsach
{
    public class Database
    {
        private readonly string serverConnectionString;

        public string ConnectionString { get; private set; } = string.Empty;

        public Database(string connectionString)
        {
            serverConnectionString = connectionString;
        }

        public void Initialize()
        {
            NpgsqlConnectionStringBuilder builder =
                new NpgsqlConnectionStringBuilder(serverConnectionString);

            builder.Database = "postgres";

            using (NpgsqlConnection connection =
                new NpgsqlConnection(builder.ConnectionString))
            {
                connection.Open();

                string sql = "SELECT EXISTS (SELECT 1 FROM pg_database WHERE datname = 'prodesk');";

                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    bool exists = (bool)command.ExecuteScalar()!;

                    if (!exists)
                    {
                        using (NpgsqlCommand createCommand =
                            new NpgsqlCommand("CREATE DATABASE prodesk;", connection))
                        {
                            createCommand.ExecuteNonQuery();
                        }
                    }
                }
            }

            builder.Database = "prodesk";
            ConnectionString = builder.ConnectionString;
        }

        public void InitializeSchema(string schemaPath)
        {
            if (!File.Exists(schemaPath))
            {
                throw new FileNotFoundException("Schema file not found.", schemaPath);
            }

            string sql = File.ReadAllText(schemaPath);

            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public void InitializeSeed(string seedPath)
        {
            if (!File.Exists(seedPath))
            {
                throw new FileNotFoundException("Seed file not found.", seedPath);
            }

            string sql = File.ReadAllText(seedPath);

            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Employee> GetEmployees()
        {
            List<Employee> employees = new List<Employee>();

            string sql = @"
                SELECT id, full_name, position, experience_years
                FROM employees
                ORDER BY full_name;
            ";

            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Employee employee = new Employee(
                            reader.GetGuid(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetInt32(3)
                        );

                        employees.Add(employee);
                    }
                }
            }

            return employees;
        }

        public List<Skill> GetSkills()
        {
            List<Skill> skills = new List<Skill>();

            string sql = @"
                SELECT id, title
                FROM skills
                ORDER BY title;
            ";

            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Skill skill = new Skill(
                            reader.GetGuid(0),
                            reader.GetString(1)
                        );

                        skills.Add(skill);
                    }
                }
            }

            return skills;
        }

        public List<EmployeeSkill> GetEmployeeSkills(Guid employeeId)
        {
            List<EmployeeSkill> employeeSkills = new List<EmployeeSkill>();

            string sql = @"
                SELECT employee_id, skill_id, level
                FROM employee_skills
                WHERE employee_id = @employeeId;
            ";

            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("employeeId", employeeId);

                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            EmployeeSkill employeeSkill = new EmployeeSkill
                            {
                                EmployeeId = reader.GetGuid(0),
                                SkillId = reader.GetGuid(1),
                                Level = reader.GetInt32(2)
                            };

                            employeeSkills.Add(employeeSkill);
                        }
                    }
                }
            }

            return employeeSkills;
        }

        public Guid CreateVacancy(string title)
        {
            string sql = @"
                INSERT INTO vacancies (title)
                VALUES (@title)
                RETURNING id;
            ";

            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("title", title);

                    return (Guid)command.ExecuteScalar()!;
                }
            }
        }

        public void AddVacancySkill(Guid vacancyId, Guid skillId, int minLevel)
        {
            string sql = @"
                INSERT INTO vacancy_skills (vacancy_id, skill_id, min_level)
                VALUES (@vacancyId, @skillId, @minLevel);
            ";

            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("vacancyId", vacancyId);
                    command.Parameters.AddWithValue("skillId", skillId);
                    command.Parameters.AddWithValue("minLevel", minLevel);

                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Employee> FindCandidates(Guid vacancyId)
        {
            List<Employee> candidates = new List<Employee>();

            string sql = @"
                SELECT e.id, e.full_name, e.position, e.experience_years
                FROM employees e
                WHERE EXISTS (
                    SELECT 1
                    FROM vacancy_skills vs
                    WHERE vs.vacancy_id = @vacancyId
                )
                AND NOT EXISTS (
                    SELECT 1
                    FROM vacancy_skills vs
                    WHERE vs.vacancy_id = @vacancyId
                    AND NOT EXISTS (
                        SELECT 1
                        FROM employee_skills es
                        WHERE es.employee_id = e.id
                        AND es.skill_id = vs.skill_id
                        AND es.level >= vs.min_level
                    )
                )
                ORDER BY e.full_name;
            ";

            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("vacancyId", vacancyId);

                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Employee employee = new Employee(
                                reader.GetGuid(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetInt32(3)
                            );

                            candidates.Add(employee);
                        }
                    }
                }
            }

            return candidates;
        }
    }
}
