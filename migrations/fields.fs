namespace Migrations

open Dapper
open FluentMigrator
open FluentMigrator.Runner

[<Migration(2026120601L,"add fields to products")>]
type AddFields() =
    inherit Migration()

    override _.Up() =
        base.Execute.Sql """
ALTER TABLE Products
ADD COLUMN Code TEXT NOT NULL DEFAULT '';

ALTER TABLE Products
ADD COLUMN Price INTEGER NULL;
        """

    override _.Down() =
         base.Delete.Column("Code").FromTable("Products") |> ignore
         base.Delete.Column("Price").FromTable("Products")|>ignore
