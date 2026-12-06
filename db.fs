module DB
open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.Hosting
open FluentMigrator
open Dapper
open Microsoft.Data.Sqlite
open FluentMigrator.Runner
open System.ComponentModel.DataAnnotations;

type ProductInputDTO={
    Name:string
    Code:string
    Price: System.Nullable<int>
}
[<CLIMutable>]
type Product={
    [<Key>] Id:int64;
    ...ProductInputDTO
}

let makeProduct id (input:ProductInputDTO)=
    { Id=id; ...input}:Product // using F# 11 newest feature: record spread


let connectionString() =
    match System.Environment.GetEnvironmentVariable("DATABASE") with
    | null
    | "" -> failwith "DATABASE connection string is not set"
    | value -> value

let migrate (services:IServiceCollection) =
        services
            .AddFluentMigratorCore()
            .ConfigureRunner(fun runner ->
                runner
                    .AddSQLite()
                    .WithGlobalConnectionString(connectionString())
                    .ScanIn(typeof<Migrations.CreateProducts>.Assembly).For.Migrations() |> ignore)
            .AddLogging(fun logging -> logging.AddFluentMigratorConsole() |> ignore)
        |> ignore
        use serviceProvider = services.BuildServiceProvider()
        use scope = serviceProvider.CreateScope()
        let migrationRunner = ServiceProviderServiceExtensions.GetRequiredService<IMigrationRunner> scope.ServiceProvider
        migrationRunner.MigrateUp()

let createConnection() = new SqliteConnection(connectionString())
