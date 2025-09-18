using System;
using System.Collections.Generic;
using Npgsql;
using potter.Classes;

namespace potter
{
    public class DbContext
    {
        private const string ConnectionString = "Host=localhost;Database=Potter;Username=postgres;Password=1234";

        public List<Project> GetProjects()
        {
            var projects = new List<Project>();

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, title, description, genre, status, word_count FROM projects", conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            projects.Add(new Project
                            {
                                Id = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Genre = reader.IsDBNull(3) ? null : reader.GetString(3),
                                Status = reader.GetString(4),
                                WordCount = reader.GetInt32(5)
                            });
                        }
                    }
                }
            }

            return projects;
        }

        public void AddProject(Project project)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("INSERT INTO projects (title, description, genre, status, word_count) VALUES (@title, @description, @genre, @status, @word_count)", conn))
                {
                    cmd.Parameters.AddWithValue("title", project.Title);
                    cmd.Parameters.AddWithValue("description", (object)project.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("genre", (object)project.Genre ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("status", "В работе");
                    cmd.Parameters.AddWithValue("word_count", 0);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteProject(int projectId)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new NpgsqlCommand("DELETE FROM projects WHERE id = @id", conn))
                        {
                            cmd.Parameters.AddWithValue("id", projectId);
                            cmd.ExecuteNonQuery(); // Остальные таблицы удаляются автоматически через ON DELETE CASCADE
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<Chapter> GetChaptersByProjectId(int projectId)
        {
            var chapters = new List<Chapter>();

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"SELECT id, project_id, parent_id, title, content, order_num, word_count, is_scene
                           FROM chapters
                           WHERE project_id = @projectId
                           ORDER BY parent_id NULLS FIRST, order_num";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("projectId", projectId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            chapters.Add(new Chapter
                            {
                                Id = reader.GetInt32(0),
                                ProjectId = reader.GetInt32(1),
                                ParentId = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                                Title = reader.GetString(3),
                                Content = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                OrderNum = reader.GetInt32(5),
                                WordCount = reader.GetInt32(6),
                                IsScene = reader.GetBoolean(7)
                            });
                        }
                    }
                }
            }
            return chapters;
        }

        public void UpdateChapterContent(int chapterId, string content)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("UPDATE chapters SET content = @content WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("content", content ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("id", chapterId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int GetNextOrderNum(int projectId, int? parentId)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(
                    "SELECT COALESCE(MAX(order_num), 0) + 1 FROM chapters WHERE project_id = @projectId AND (parent_id IS NOT DISTINCT FROM @parentId)",
                    conn))
                {
                    cmd.Parameters.AddWithValue("projectId", projectId);
                    cmd.Parameters.AddWithValue("parentId", (object)parentId ?? DBNull.Value);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void AddChapter(Chapter chapter)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(
                    "INSERT INTO chapters (title, content, project_id, parent_id, order_num) VALUES (@title, @content, @projectId, @parentId, @orderNum)",
                    conn))
                {
                    cmd.Parameters.AddWithValue("title", chapter.Title);
                    cmd.Parameters.AddWithValue("content", chapter.Content ?? "");
                    cmd.Parameters.AddWithValue("projectId", chapter.ProjectId);
                    cmd.Parameters.AddWithValue("parentId", (object)chapter.ParentId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("orderNum", chapter.OrderNum);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateChapterTitle(int chapterId, string newTitle)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("UPDATE chapters SET title = @title WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("title", newTitle);
                    cmd.Parameters.AddWithValue("id", chapterId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteChapterRecursive(int chapterId)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Получаем дочерние главы/сцены
                        var childIds = new List<int>();
                        using (var cmd = new NpgsqlCommand("SELECT id FROM chapters WHERE parent_id = @parentId", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("parentId", chapterId);
                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    childIds.Add(reader.GetInt32(0));
                                }
                            }
                        }

                        // Рекурсивно удаляем дочерние
                        foreach (var childId in childIds)
                        {
                            DeleteChapterRecursive(childId);
                        }

                        // Удаляем текущую главу/сцену
                        using (var cmd = new NpgsqlCommand("DELETE FROM chapters WHERE id = @id", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("id", chapterId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<Character> GetCharactersByProjectId(int projectId)
        {
            var characters = new List<Character>();

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT * FROM characters WHERE project_id = @projectId ORDER BY name", conn))
                {
                    cmd.Parameters.AddWithValue("projectId", projectId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            characters.Add(new Character
                            {
                                Id = reader.GetInt32(0),
                                ProjectId = reader.GetInt32(1),
                                Name = reader.GetString(2),
                                Role = reader.IsDBNull(3) ? null : reader.GetString(3),
                                Age = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                                Gender = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Appearance = reader.IsDBNull(6) ? null : reader.GetString(6),
                                Personality = reader.IsDBNull(7) ? null : reader.GetString(7),
                                Background = reader.IsDBNull(8) ? null : reader.GetString(8),
                                Motivation = reader.IsDBNull(9) ? null : reader.GetString(9),
                                Goals = reader.IsDBNull(10) ? null : reader.GetString(10),
                                Notes = reader.IsDBNull(11) ? null : reader.GetString(11)
                            });
                        }
                    }
                }
            }

            return characters;
        }

        public void AddCharacter(Character character)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(
                    @"INSERT INTO characters (project_id, name, role, age, gender, appearance, personality, background, motivation, goals, notes) 
              VALUES (@projectId, @name, @role, @age, @gender, @appearance, @personality, @background, @motivation, @goals, @notes)",
                    conn))
                {
                    cmd.Parameters.AddWithValue("projectId", character.ProjectId);
                    cmd.Parameters.AddWithValue("name", character.Name);
                    cmd.Parameters.AddWithValue("role", (object)character.Role ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("age", (object)character.Age ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("gender", (object)character.Gender ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("appearance", (object)character.Appearance ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("personality", (object)character.Personality ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("background", (object)character.Background ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("motivation", (object)character.Motivation ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("goals", (object)character.Goals ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("notes", (object)character.Notes ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateCharacter(Character character)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(
                    @"UPDATE characters SET 
                name = @name, 
                role = @role, 
                age = @age, 
                gender = @gender, 
                appearance = @appearance, 
                personality = @personality, 
                background = @background, 
                motivation = @motivation, 
                goals = @goals, 
                notes = @notes 
              WHERE id = @id",
                    conn))
                {
                    cmd.Parameters.AddWithValue("id", character.Id);
                    cmd.Parameters.AddWithValue("name", character.Name);
                    cmd.Parameters.AddWithValue("role", (object)character.Role ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("age", (object)character.Age ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("gender", (object)character.Gender ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("appearance", (object)character.Appearance ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("personality", (object)character.Personality ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("background", (object)character.Background ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("motivation", (object)character.Motivation ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("goals", (object)character.Goals ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("notes", (object)character.Notes ?? DBNull.Value);


                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteCharacter(int characterId)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DELETE FROM characters WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("id", characterId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Location> GetLocationsByProjectId(int projectId)
        {
            var locations = new List<Location>();

            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                const string sql = @"
            SELECT id, project_id, name, type, 
                   description, climate, important_objects 
            FROM locations 
            WHERE project_id = @projectId
            ORDER BY name";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@projectId", projectId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            locations.Add(new Location
                            {
                                Id = reader.GetInt32(0),
                                ProjectId = reader.GetInt32(1),
                                Name = reader.GetString(2),
                                Type = reader.IsDBNull(3) ? null : reader.GetString(3),
                                Description = reader.IsDBNull(4) ? null : reader.GetString(4),
                                Climate = reader.IsDBNull(5) ? null : reader.GetString(5),
                                ImportantObjects = reader.IsDBNull(6) ? null : reader.GetString(6)
                            });
                        }
                    }
                }
            }

            return locations;
        }

        public void AddLocation(Location location)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                const string sql = @"
            INSERT INTO locations 
                (project_id, name, type, description, climate, important_objects)
            VALUES 
                (@projectId, @name, @type, @description, @climate, @importantObjects)
            RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@projectId", location.ProjectId);
                    cmd.Parameters.AddWithValue("@name", location.Name);
                    cmd.Parameters.AddWithValue("@type", (object)location.Type ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@description", (object)location.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@climate", (object)location.Climate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@importantObjects", (object)location.ImportantObjects ?? DBNull.Value);

                    location.Id = (int)cmd.ExecuteScalar();
                }
            }
        }

        public void UpdateLocation(Location location)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                const string sql = @"
            UPDATE locations SET
                name = @name,
                type = @type,
                description = @description,
                climate = @climate,
                important_objects = @importantObjects
            WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", location.Id);
                    cmd.Parameters.AddWithValue("@name", location.Name);
                    cmd.Parameters.AddWithValue("@type", (object)location.Type ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@description", (object)location.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@climate", (object)location.Climate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@importantObjects", (object)location.ImportantObjects ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteLocation(int locationId)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                const string sql = "DELETE FROM locations WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", locationId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<CharacterRelation> GetCharacterRelations(int projectId)
        {
            var relations = new List<CharacterRelation>();

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
            SELECT cr.id, cr.project_id, cr.character1_id, cr.character2_id, 
                   cr.relation_type, cr.description,
                   c1.name as character1_name, c2.name as character2_name
            FROM character_relations cr
            JOIN characters c1 ON cr.character1_id = c1.id
            JOIN characters c2 ON cr.character2_id = c2.id
            WHERE cr.project_id = @projectId
            ORDER BY c1.name, c2.name";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("projectId", projectId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            relations.Add(new CharacterRelation
                            {
                                Id = reader.GetInt32(0),
                                ProjectId = reader.GetInt32(1),
                                Character1Id = reader.GetInt32(2),
                                Character2Id = reader.GetInt32(3),
                                RelationType = reader.GetString(4),
                                Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Character1Name = reader.GetString(6),
                                Character2Name = reader.GetString(7)
                            });
                        }
                    }
                }
            }

            return relations;
        }

        public void AddCharacterRelation(CharacterRelation relation)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
            INSERT INTO character_relations 
                (project_id, character1_id, character2_id, relation_type, description)
            VALUES 
                (@projectId, @character1Id, @character2Id, @relationType, @description)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("projectId", relation.ProjectId);
                    cmd.Parameters.AddWithValue("character1Id", relation.Character1Id);
                    cmd.Parameters.AddWithValue("character2Id", relation.Character2Id);
                    cmd.Parameters.AddWithValue("relationType", relation.RelationType);
                    cmd.Parameters.AddWithValue("description", (object)relation.Description ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateCharacterRelation(CharacterRelation relation)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
            UPDATE character_relations SET
                character1_id = @character1Id,
                character2_id = @character2Id,
                relation_type = @relationType,
                description = @description
            WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", relation.Id);
                    cmd.Parameters.AddWithValue("character1Id", relation.Character1Id);
                    cmd.Parameters.AddWithValue("character2Id", relation.Character2Id);
                    cmd.Parameters.AddWithValue("relationType", relation.RelationType);
                    cmd.Parameters.AddWithValue("description", (object)relation.Description ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteCharacterRelation(int relationId)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DELETE FROM character_relations WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("id", relationId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Note> GetNotesByProjectId(int projectId)
        {
            var notes = new List<Note>();

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
            SELECT n.id, n.project_id, n.chapter_id, n.title, n.content, n.created_at,
                   c.title as chapter_title
            FROM notes n
            LEFT JOIN chapters c ON n.chapter_id = c.id
            WHERE n.project_id = @projectId
            ORDER BY n.created_at DESC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("projectId", projectId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            notes.Add(new Note
                            {
                                Id = reader.GetInt32(0),
                                ProjectId = reader.GetInt32(1),
                                ChapterId = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                                Title = reader.GetString(3),
                                Content = reader.IsDBNull(4) ? null : reader.GetString(4),
                                CreatedAt = reader.GetDateTime(5),
                                ChapterTitle = reader.IsDBNull(6) ? null : reader.GetString(6)
                            });
                        }
                    }
                }
            }

            return notes;
        }

        public void AddNote(Note note)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
            INSERT INTO notes 
                (project_id, chapter_id, title, content)
            VALUES 
                (@projectId, @chapterId, @title, @content)
            RETURNING id, created_at";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("projectId", note.ProjectId);
                    cmd.Parameters.AddWithValue("chapterId", (object)note.ChapterId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("title", note.Title);
                    cmd.Parameters.AddWithValue("content", (object)note.Content ?? DBNull.Value);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            note.Id = reader.GetInt32(0);
                            note.CreatedAt = reader.GetDateTime(1);
                        }
                    }
                }
            }
        }

        public void UpdateNote(Note note)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
            UPDATE notes SET
                chapter_id = @chapterId,
                title = @title,
                content = @content
            WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", note.Id);
                    cmd.Parameters.AddWithValue("chapterId", (object)note.ChapterId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("title", note.Title);
                    cmd.Parameters.AddWithValue("content", (object)note.Content ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteNote(int noteId)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DELETE FROM notes WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("id", noteId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
