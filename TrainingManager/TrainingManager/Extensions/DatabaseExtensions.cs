using Microsoft.EntityFrameworkCore;
using TrainingManager.Data;

namespace TrainingManager.Extensions
{
    public static class DatabaseExtensions
    {
        public static async Task EnsureDatabaseFieldsExistAsync(this ApplicationDbContext context)
        {
            // Script para asegurar que todos los campos de Funcionarios existan
            var sqlCommands = new[]
            {
                @"DO $$ 
                  BEGIN 
                      IF NOT EXISTS (SELECT 1 FROM information_schema.columns 
                                     WHERE table_name='Funcionarios' AND column_name='Observaciones') 
                      THEN 
                          ALTER TABLE ""Funcionarios"" ADD COLUMN ""Observaciones"" text;
                      END IF;
                  END $$;",

                @"DO $$ 
                  BEGIN 
                      IF NOT EXISTS (SELECT 1 FROM information_schema.columns 
                                     WHERE table_name='Funcionarios' AND column_name='TieneEnsinare') 
                      THEN 
                          ALTER TABLE ""Funcionarios"" ADD COLUMN ""TieneEnsinare"" boolean NOT NULL DEFAULT FALSE;
                      END IF;
                  END $$;",

                @"DO $$ 
                  BEGIN 
                      IF NOT EXISTS (SELECT 1 FROM information_schema.columns 
                                     WHERE table_name='Funcionarios' AND column_name='FechacreacionSAIL') 
                      THEN 
                          ALTER TABLE ""Funcionarios"" ADD COLUMN ""FechacreacionSAIL"" date;
                      END IF;
                  END $$;",

                @"DO $$ 
                  BEGIN 
                      IF NOT EXISTS (SELECT 1 FROM information_schema.columns 
                                     WHERE table_name='Funcionarios' AND column_name='FechacreacionI2') 
                      THEN 
                          ALTER TABLE ""Funcionarios"" ADD COLUMN ""FechacreacionI2"" date;
                      END IF;
                  END $$;",

                @"DO $$ 
                  BEGIN 
                      IF NOT EXISTS (SELECT 1 FROM information_schema.columns 
                                     WHERE table_name='Funcionarios' AND column_name='FechacreacionGuardian') 
                      THEN 
                          ALTER TABLE ""Funcionarios"" ADD COLUMN ""FechacreacionGuardian"" date;
                      END IF;
                  END $$;"
            };

            foreach (var sql in sqlCommands)
            {
                try
                {
                    await context.Database.ExecuteSqlRawAsync(sql);
                }
                catch (Exception ex)
                {
                    // Log error but continue
                    Console.WriteLine($"Error executing SQL: {ex.Message}");
                }
            }
        }
    }
}