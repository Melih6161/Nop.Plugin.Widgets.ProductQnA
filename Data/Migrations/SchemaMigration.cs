using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using Nop.Plugin.Widgets.ProductQnA.Domain;

namespace Nop.Plugin.Widgets.ProductQnA.Data.Migrations
{
    /// <summary>
    /// Represents the product Q&A schema migration
    /// </summary>
    [NopMigration("2026/07/03 10:00:00", "Widgets.ProductQnA base schema", MigrationProcessType.Installation)]
    public class SchemaMigration : AutoReversingMigration
    {
        protected IMigrationManager _migrationManager;

        /// <summary>
        /// Ctor
        /// </summary>
        public SchemaMigration(IMigrationManager migrationManager)
        {
            _migrationManager = migrationManager;
        }

        /// <summary>
        /// Collect the up migration expressions
        /// </summary>
        public override void Up()
        {
            Create.TableFor<ProductQuestion>();
        }
    }
}